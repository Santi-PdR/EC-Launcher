const test=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs/promises');
const os=require('node:os');
const path=require('node:path');
const {pathToFileURL}=require('node:url');
const packs=require('../src/packs.cjs');

test('publicación y sincronización incremental conservan los archivos personales',async()=>{
  const tmp=await fs.mkdtemp(path.join(os.tmpdir(),'ec-packs-'));
  try{
    const source=path.join(tmp,'source'),dest=path.join(tmp,'distribution'),root=path.join(tmp,'instances');
    await fs.mkdir(path.join(source,'mods'),{recursive:true});
    await fs.writeFile(path.join(source,'mods','example.jar'),'first');
    await fs.writeFile(path.join(source,'options.txt'),'default');
    const publication=await packs.publish({source,destination:dest,version:'1.0',id:'siege'});
    assert.equal(publication.count,2);
    const settings={root,instances:{siege:'Siege'},feeds:{siege:pathToFileURL(publication.manifest).href},preserve:['options.txt']};
    assert.equal((await packs.plan(settings,'siege')).files.length,2);
    await packs.sync(settings,'siege');
    const local=packs.instanceDir(settings,'siege');
    await fs.writeFile(path.join(local,'options.txt'),'personal');
    assert.equal((await packs.plan(settings,'siege')).files.length,0);
    await fs.writeFile(path.join(source,'mods','example.jar'),'second');
    await packs.publish({source,destination:dest,version:'1.1',id:'siege'});
    assert.deepEqual((await packs.plan(settings,'siege')).files.map(f=>f.path),['mods/example.jar']);
    await packs.sync(settings,'siege');
    assert.equal(await fs.readFile(path.join(local,'mods','example.jar'),'utf8'),'second');
    assert.equal(await fs.readFile(path.join(local,'options.txt'),'utf8'),'personal');
  }finally{await fs.rm(tmp,{recursive:true,force:true})}
});
test('rechaza rutas fuera de la instancia y publicaciones dentro del origen',async()=>{
  for(const p of ['../a','/a','a/../b','C:/a','a\\b'])assert.throws(()=>packs.relativePath(p));
  assert.equal(packs.relativePath('mods/a.jar'),'mods/a.jar');
  const tmp=await fs.mkdtemp(path.join(os.tmpdir(),'ec-path-'));
  try{await assert.rejects(packs.publish({source:tmp,destination:path.join(tmp,'out'),version:'1',id:'jobs'}))}
  finally{await fs.rm(tmp,{recursive:true,force:true})}
});
test('crea una instancia independiente sin reemplazar las existentes',async()=>{
  const tmp=await fs.mkdtemp(path.join(os.tmpdir(),'ec-instance-'));
  try{
    const settings={root:tmp};
    const options={id:'siege',name:'Siege',minecraft:'1.20.1',loader:'fabric',loaderVersion:'0.16.10'};
    await packs.createInstance(settings,options);
    const data=JSON.parse(await fs.readFile(path.join(tmp,'Siege','eternal-instance.json'),'utf8'));
    assert.equal(data.loader,'fabric');
    assert.equal(data.minecraft,'1.20.1');
    await assert.rejects(packs.createInstance(settings,options));
  }finally{await fs.rm(tmp,{recursive:true,force:true})}
});

test('actualiza solo mods oficiales intactos y conserva los personales',async()=>{
  const tmp=await fs.mkdtemp(path.join(os.tmpdir(),'ec-owned-'));
  try{
    const source=path.join(tmp,'source'),dest=path.join(tmp,'dist');
    await fs.mkdir(path.join(source,'mods'),{recursive:true});
    await fs.writeFile(path.join(source,'mods','official-1.jar'),'v1');
    let pub=await packs.publish({source,destination:dest,version:'1',id:'siege'});
    const settings={root:path.join(tmp,'instances'),instances:{siege:'Siege'},feeds:{siege:pathToFileURL(pub.manifest).href},preserve:[]};
    await packs.sync(settings,'siege');
    const mods=path.join(packs.instanceDir(settings,'siege'),'mods');
    await fs.writeFile(path.join(mods,'personal.jar'),'personal');
    await fs.unlink(path.join(source,'mods','official-1.jar'));
    await fs.writeFile(path.join(source,'mods','official-2.jar'),'v2');
    await packs.publish({source,destination:dest,version:'2',id:'siege'});
    const p=await packs.plan(settings,'siege');
    assert.deepEqual(p.removals.map(x=>x.path),['mods/official-1.jar']);
    await packs.sync(settings,'siege');
    assert.equal(await fs.readFile(path.join(mods,'personal.jar'),'utf8'),'personal');
    await assert.rejects(fs.access(path.join(mods,'official-1.jar')));
    assert.equal(await fs.readFile(path.join(mods,'official-2.jar'),'utf8'),'v2');
    await fs.writeFile(path.join(mods,'official-2.jar'),'modified');
    await fs.writeFile(path.join(source,'mods','official-2.jar'),'v3');
    await packs.publish({source,destination:dest,version:'3',id:'siege'});
    const conflict=await packs.plan(settings,'siege');
    assert.equal(conflict.conflicts.length,1);
    await assert.rejects(packs.sync(settings,'siege'));
    assert.equal(await fs.readFile(path.join(mods,'official-2.jar'),'utf8'),'modified');
    await assert.rejects(packs.sync(settings,'siege',Object.fromEntries(conflict.conflicts.map(x=>[x.path,x.sha256]))));
    assert.equal(await fs.readFile(path.join(mods,'official-2.jar'),'utf8'),'modified');
  }finally{await fs.rm(tmp,{recursive:true,force:true})}
});
test('una instalación antigua sin registro no elimina mods desconocidos',async()=>{
  const tmp=await fs.mkdtemp(path.join(os.tmpdir(),'ec-legacy-'));
  try{
    const source=path.join(tmp,'source'),dest=path.join(tmp,'dist');
    await fs.mkdir(source,{recursive:true});await fs.writeFile(path.join(source,'file.txt'),'ok');
    const pub=await packs.publish({source,destination:dest,version:'1',id:'jobs'});
    const settings={root:path.join(tmp,'instances'),instances:{jobs:'Jobs'},feeds:{jobs:pathToFileURL(pub.manifest).href}};
    const mods=path.join(packs.instanceDir(settings,'jobs'),'mods');await fs.mkdir(mods,{recursive:true});
    await fs.writeFile(path.join(mods,'unknown.jar'),'personal');
    await packs.sync(settings,'jobs');
    assert.equal(await fs.readFile(path.join(mods,'unknown.jar'),'utf8'),'personal');
  }finally{await fs.rm(tmp,{recursive:true,force:true})}
});

test('avisos, selección personal y restauración conservan archivos propios',async()=>{
 const tmp=await fs.mkdtemp(path.join(os.tmpdir(),'ec-update-'));
 try{
  const source=path.join(tmp,'src'),dest=path.join(tmp,'out');await fs.mkdir(path.join(source,'mods'),{recursive:true});
  await fs.writeFile(path.join(source,'mods','a.jar'),'one');
  const pub=await packs.publish({source,destination:dest,version:'1',id:'siege'});
  const settings={root:path.join(tmp,'instances'),instances:{siege:'Siege'},feeds:{siege:pathToFileURL(pub.manifest).href},preserve:[]};
  await packs.sync(settings,'siege');assert.equal((await packs.checkUpdates(settings)).length,0);
  const root=packs.instanceDir(settings,'siege');await fs.writeFile(path.join(root,'mods','personal.jar'),'mine');
  await packs.setPersonal(settings,'siege',['mods/personal.jar']);
  await fs.writeFile(path.join(source,'mods','a.jar'),'two');await packs.publish({source,destination:dest,version:'2',id:'siege',notes:'Cambios'});
  assert.equal((await packs.checkUpdates(settings))[0].version,'2');await packs.sync(settings,'siege');
  await packs.restoreLatest(settings,'siege');
  assert.equal(await fs.readFile(path.join(root,'mods','a.jar'),'utf8'),'one');
  assert.equal(await fs.readFile(path.join(root,'mods','personal.jar'),'utf8'),'mine');
 }finally{await fs.rm(tmp,{recursive:true,force:true})}
});

test('un mod preexistente sin registro sigue siendo personal aunque coincida con la publicación',async()=>{
 const tmp=await fs.mkdtemp(path.join(os.tmpdir(),'ec-personal-match-'));
 try{
  const source=path.join(tmp,'source'),dest=path.join(tmp,'out');await fs.mkdir(path.join(source,'mods'),{recursive:true});
  await fs.writeFile(path.join(source,'mods','same.jar'),'same');
  const pub=await packs.publish({source,destination:dest,version:'1',id:'siege'});
  const settings={root:path.join(tmp,'instances'),instances:{siege:'Siege'},feeds:{siege:pathToFileURL(pub.manifest).href},preserve:[]};
  const mods=path.join(packs.instanceDir(settings,'siege'),'mods');await fs.mkdir(mods,{recursive:true});
  await fs.writeFile(path.join(mods,'same.jar'),'same');await packs.sync(settings,'siege');
  assert.equal((await packs.listMods(settings,'siege'))[0].official,false);
  await fs.unlink(path.join(source,'mods','same.jar'));await packs.publish({source,destination:dest,version:'2',id:'siege'});
  assert.equal((await packs.plan(settings,'siege')).removals.length,0);await packs.sync(settings,'siege');
  assert.equal(await fs.readFile(path.join(mods,'same.jar'),'utf8'),'same');
 }finally{await fs.rm(tmp,{recursive:true,force:true})}
});

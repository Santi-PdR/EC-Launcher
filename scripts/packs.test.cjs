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

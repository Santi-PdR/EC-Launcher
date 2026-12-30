const test=require('node:test'),assert=require('node:assert/strict'),fs=require('node:fs/promises'),os=require('node:os'),path=require('node:path');
const owner=require('../src/owner-content.cjs');
test('stagea una carpeta, añade y quita mods solo en la copia de trabajo',async()=>{
 const root=await fs.mkdtemp(path.join(os.tmpdir(),'ec-owner-content-'));
 try{
  const source=path.join(root,'official-source');await fs.mkdir(path.join(source,'mods'),{recursive:true});await fs.writeFile(path.join(source,'mods','first.jar'),'first');await fs.writeFile(path.join(source,'config.txt'),'config');
  const result=await owner.stagePack({root,id:'siege',source});assert.equal(result.mods.length,1);assert.equal(result.totalBytes,11);
  const extra=path.join(root,'second.jar');await fs.writeFile(extra,'second');const added=await owner.addMod({root,id:'siege',file:extra});assert.equal(added.mods.length,2);
  const removed=await owner.removeMod({root,id:'siege',relative:'mods/first.jar'});assert.equal(removed.mods.length,1);
  assert.equal(await fs.readFile(path.join(source,'mods','first.jar'),'utf8'),'first');
  await assert.rejects(owner.stagePack({root,id:'siege',source}),/reemplazarla/);
 }finally{await fs.rm(root,{recursive:true,force:true})}
});
test('no admite rutas fuera de mods y normaliza anuncios fijados',async()=>{
 const root=await fs.mkdtemp(path.join(os.tmpdir(),'ec-owner-content-'));
 try{await owner.stagePack({root,id:'ghouls',source:(()=>{const d=path.join(root,'pack');require('node:fs').mkdirSync(d);return d})()});
  await assert.rejects(owner.removeMod({root,id:'ghouls',relative:'../x.jar'}));
 }finally{await fs.rm(root,{recursive:true,force:true})}
 const list=owner.addAnnouncement([],{title:'  Actualización ',text:'  Nuevo mod  ',pinned:true});
 assert.equal(list[0].title,'Actualización');assert.equal(list[0].text,'Nuevo mod');assert.equal(list[0].pinned,true);
});

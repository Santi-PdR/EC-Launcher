const test=require('node:test'),assert=require('node:assert/strict'),fs=require('node:fs/promises'),os=require('node:os'),path=require('node:path');
const {collect}=require('../src/diagnostics.cjs'),packs=require('../src/packs.cjs');
test('exporta registros recientes de la instancia elegida',async()=>{
 const tmp=await fs.mkdtemp(path.join(os.tmpdir(),'ec-diag-'));
 try{
  const settings={root:tmp,instances:{siege:'Siege'}},root=packs.instanceDir(settings,'siege');
  await fs.mkdir(path.join(root,'logs'),{recursive:true});await fs.writeFile(path.join(root,'logs','latest.log'),'Registro de ejemplo');
  const text=await collect(settings,'siege','1.0');assert.match(text,/Registro de ejemplo/);assert.match(text,/siege/);
 }finally{await fs.rm(tmp,{recursive:true,force:true})}
});

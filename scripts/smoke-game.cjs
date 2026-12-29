const fs=require('node:fs/promises');
const os=require('node:os');
const path=require('node:path');
const packs=require('../src/packs.cjs');
const game=require('../src/game.cjs');
(async()=>{
  const root=await fs.mkdtemp(path.join(os.tmpdir(),'eternal-game-smoke-'));
  const settings={root,instances:{siege:'Smoke'},javaMode:'custom'};
  try{
    await packs.createInstance(settings,{id:'siege',name:'Smoke',minecraft:'1.8.9',loader:'vanilla',loaderVersion:''});
    const result=await game.prepare(settings,'siege',console.log);
    const status=await game.installationStatus(settings,'siege');
    if(result.version!=='1.8.9'||!status.ready)throw new Error('La instalación de prueba no está lista.');
    const versions=await game.catalog();
    if(!versions.includes('1.8.9'))throw new Error('Catálogo incompleto.');
    await game.updateConfig(settings,'siege',{minecraft:'1.12.2',loader:'vanilla',loaderVersion:''});
    if((await game.installationStatus(settings,'siege')).ready)throw new Error('La versión modificada debe prepararse de nuevo.');
    console.log('Instalación y catálogo de Minecraft verificados');
  }finally{await fs.rm(root,{recursive:true,force:true})}
})().catch(e=>{console.error(e);process.exitCode=1});

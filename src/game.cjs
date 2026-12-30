const fs=require('node:fs/promises');
const path=require('node:path');
const crypto=require('node:crypto');
const packs=require('./packs.cjs');
const java=require('./java.cjs');
const library=require('./library.cjs');

function runtime(settings){
  if(!settings.root)throw new Error('Selecciona una carpeta de instalaciones.');
  return path.join(settings.root,'.eternal-runtime');
}
function configPath(settings,id){return path.join(path.dirname(packs.instanceDir(settings,id)),'eternal-instance.json')}
async function readConfig(settings,id){
  try{return JSON.parse(await fs.readFile(configPath(settings,id),'utf8'))}
  catch(e){if(e.code==='ENOENT')throw new Error('Instalación pendiente.');throw e}
}
async function installationStatus(settings,id){
  const config=await readConfig(settings,id);
  const marker=path.join(runtime(settings),'.ready',config.versionId||'pending');
  let ready=false;try{await fs.access(marker);await fs.access(path.join(runtime(settings),'versions',config.minecraft,config.minecraft+'.jar'));await fs.access(path.join(runtime(settings),'versions',config.versionId,config.versionId+'.json'));ready=!!config.javaComponent&&(settings.javaMode==='custom'||await java.managedReady(runtime(settings),config.javaComponent))}catch{}
  return {ready,minecraft:config.minecraft,loader:config.loader};
}
async function prepare(settings,id,progress=()=>{}){
  const config=await readConfig(settings,id),root=runtime(settings);
  const {Version}=require('@xmcl/core');
  const installer=require('@xmcl/installer');
  await fs.mkdir(root,{recursive:true});
  progress('Consultando versiones de Minecraft');
  const list=await installer.getVersionList();
  const meta=list.versions.find(v=>v.id===config.minecraft);
  if(!meta)throw new Error('La versión de Minecraft no está disponible.');
  progress('Preparando Minecraft');
  await installer.installVersion(meta,root);
  const base=await Version.parse(root,config.minecraft);
  const component=base.javaVersion?.component||'jre-legacy';
  const javaPath=settings.javaMode==='custom'?(settings.javaPath||'java'):await java.installManagedJava(root,component,{progress});
  let version=config.minecraft;
  if(config.loader==='fabric'){
    progress('Instalando Fabric');
    version=await installer.installFabric({minecraftVersion:config.minecraft,version:config.loaderVersion,minecraft:root});
  }else if(config.loader==='forge'){
    progress('Instalando Forge');
    version=await installer.installForge({mcversion:config.minecraft,version:config.loaderVersion},root,{java:javaPath});
  }else if(config.loader!=='vanilla')throw new Error('Cargador no compatible.');
  progress('Descargando recursos y bibliotecas');
  const resolved=await Version.parse(root,version);
  await installer.installDependencies(resolved);
  await fs.mkdir(path.join(root,'.ready'),{recursive:true});
  await fs.writeFile(path.join(root,'.ready',version),'ready');
  config.versionId=version;
  config.javaComponent=component;
  config.javaMajor=base.javaVersion?.majorVersion||8;
  await fs.writeFile(configPath(settings,id),JSON.stringify(config,null,2));
  return {version};
}
async function launchGame(settings,id){
  const config=await readConfig(settings,id);
  const name=(settings.username||'').trim();
  if(!/^[A-Za-z0-9_]{3,16}$/.test(name))throw new Error('Introduce un nombre offline de 3 a 16 caracteres.');
  if(!config.versionId)throw new Error('Prepara la instalación antes de jugar.');
  const profileFile=path.join(settings.root,'.offline-profile.json');
  let profile;try{profile=JSON.parse(await fs.readFile(profileFile,'utf8'))}catch(e){if(e.code!=='ENOENT')throw e;profile={}}
  if(profile.name!==name||!profile.id){profile={name,id:crypto.randomUUID().replaceAll('-','')};await fs.writeFile(profileFile,JSON.stringify(profile))}
  const {launch}=require('@xmcl/core');
  const server=settings.servers?.[id]||'';
  const profileSettings=library.performance(settings,id);
  const proc=await launch({
    gamePath:packs.instanceDir(settings,id),resourcePath:runtime(settings),
    javaPath:java.selectedJava(settings,runtime(settings),config.javaComponent),version:config.versionId,
    gameProfile:profile,accessToken:'0',userType:'legacy',
    launcherName:'Eternal Craft',launcherBrand:'Eternal Craft',
    minMemory:1024,maxMemory:profileSettings.memory,
    resolution:{width:profileSettings.width,height:profileSettings.height},
    ...(server?{quickPlayMultiplayer:server}:{})
  });
  
  await new Promise((resolve,reject)=>{if(proc.pid)resolve();else{proc.once('spawn',resolve);proc.once('error',reject)}});
  try{await require('./diagnostics.cjs').attach(proc,settings,id)}catch(e){console.warn('No se pudo iniciar el registro:',e.message);proc.stdout?.resume();proc.stderr?.resume()}
  return proc;
}
let catalogCache;
async function catalog(){
  if(catalogCache&&Date.now()-catalogCache.time<1800000)return catalogCache.versions;
  const response=await fetch('https://piston-meta.mojang.com/mc/game/version_manifest_v2.json',{signal:AbortSignal.timeout(15000)});
  if(!response.ok)throw new Error('No se pudo consultar el catálogo de Minecraft.');
  const data=await response.json();
  if(!Array.isArray(data.versions))throw new Error('Catálogo de Minecraft no válido.');
  const versions=data.versions.filter(v=>v.type==='release'&&typeof v.id==='string').map(v=>v.id);
  catalogCache={time:Date.now(),versions};return versions;
}
async function updateConfig(settings,id,{minecraft,loader,loaderVersion}){
  if(typeof minecraft!=='string'||!/^[\w.+-]+$/.test(minecraft)||!['vanilla','fabric','forge'].includes(loader)||
    (loader!=='vanilla'&&(typeof loaderVersion!=='string'||!/^[\w.+-]+$/.test(loaderVersion))))throw new Error('Versión o cargador no válidos.');
  const current=await readConfig(settings,id);
  if(current.minecraft===minecraft&&current.loader===loader&&(current.loaderVersion||'')===(loader==='vanilla'?'':loaderVersion))return false;
  const config={minecraft,loader,loaderVersion:loader==='vanilla'?'':loaderVersion};
  await fs.writeFile(configPath(settings,id),JSON.stringify(config,null,2));return true;
}
module.exports={runtime,readConfig,installationStatus,prepare,launchGame,catalog,updateConfig};

const fs=require('node:fs/promises');
const fsSync=require('node:fs');
const path=require('node:path');
const crypto=require('node:crypto');
const {Readable}=require('node:stream');
const {pipeline}=require('node:stream/promises');
const {relativePath}=require('./packs.cjs');
function inside(root,rel){return path.join(root,...relativePath(rel).split('/'))}

function componentName(name){
  if(typeof name!=='string'||!/^[a-zA-Z0-9_-]+$/.test(name))throw new Error('Componente Java no válido.');
  return name;
}
function javaDir(root,component){return path.join(root,'java',componentName(component))}
function javaExe(root,component){return path.join(javaDir(root,component),'bin','java.exe')}
function marker(root,component){return path.join(javaDir(root,component),'.eternal-ready.json')}
async function managedReady(root,component){
  if(!component)return false;
  try{await fs.access(marker(root,component));await fs.access(javaExe(root,component));return true}catch{return false}
}
async function fileHash(file){
  const h=crypto.createHash('sha1');
  for await(const chunk of fsSync.createReadStream(file))h.update(chunk);
  return h.digest('hex');
}
async function matches(file,info){
  try{const stat=await fs.stat(file);return stat.isFile()&&stat.size===info.size&&await fileHash(file)===info.sha1}
  catch(e){if(e.code==='ENOENT')return false;throw e}
}
const runtimeIndex='https://launchermeta.mojang.com/v1/products/java-runtime/2ec0cc96c44e5a76b9c8b7c39df7210883d12871/all.json';
async function fetchMojangManifest(component,request=fetch){
  const platform={x64:'windows-x64',ia32:'windows-x86',arm64:'windows-arm64'}[process.arch];
  if(!platform)throw new Error('Arquitectura de Windows no compatible con Java.');
  const indexResponse=await request(runtimeIndex);
  if(!indexResponse.ok)throw new Error('No se pudo consultar el índice de Java ('+indexResponse.status+').');
  const index=await indexResponse.json(),target=index[platform]?.[component]?.[0];
  if(!target?.manifest?.url)throw new Error('No hay una distribución Java disponible para esta arquitectura.');
  const response=await request(target.manifest.url);
  if(!response.ok)throw new Error('No se pudo consultar la distribución Java ('+response.status+').');
  const bytes=Buffer.from(await response.arrayBuffer());
  if(target.manifest.sha1&&crypto.createHash('sha1').update(bytes).digest('hex')!==target.manifest.sha1)throw new Error('El manifiesto Java está incompleto.');
  return {...JSON.parse(bytes.toString('utf8')),version:target.version};
}
async function installManagedJava(root,component,options={}){
  componentName(component);
  if(await managedReady(root,component))return javaExe(root,component);
  const progress=options.progress||(()=>{}),fetchFile=options.fetchFile||fetch;
  const getManifest=options.getManifest||((target)=>fetchMojangManifest(target,fetchFile));
  progress('Consultando Java para Minecraft');
  const manifest=await getManifest(component);
  if(!manifest?.files||!manifest.files['bin/java.exe'])throw new Error('No hay un Java compatible para Windows.');
  const dest=javaDir(root,component),files=[],links=[];
  for(const [rel,entry] of Object.entries(manifest.files)){
    relativePath(rel);
    if(rel==='.eternal-ready.json')throw new Error('Entrada Java no válida.');
    if(entry.type==='directory')continue;
    if(entry.type==='link'){links.push([rel,entry]);continue}
    const info=entry.downloads?.raw;
    if(entry.type!=='file'||!info||!/^([a-f0-9]{40})$/.test(info.sha1)||!Number.isSafeInteger(info.size)||info.size<0)throw new Error('Entrada Java no válida.');
    files.push([rel,entry,info]);
  }
  await fs.mkdir(dest,{recursive:true});
  await fs.rm(marker(root,component),{force:true});
  let next=0,done=0;
  async function worker(){
    while(next<files.length){
      const [rel,entry,info]=files[next++],target=inside(dest,rel),temp=target+'.ec-part';
      if(!await matches(target,info)){
        await fs.mkdir(path.dirname(target),{recursive:true});
        try{
          const response=await fetchFile(info.url);
          if(!response.ok||!response.body)throw new Error('No se pudo descargar Java ('+response.status+').');
          await pipeline(Readable.fromWeb(response.body),fsSync.createWriteStream(temp));
          if(!await matches(temp,info))throw new Error('El archivo Java descargado está incompleto.');
          await fs.rename(temp,target);
        }finally{await fs.rm(temp,{force:true})}
      }
      if(entry.executable&&process.platform!=='win32')await fs.chmod(target,0o755);
      done++;if(done===files.length||done%20===0)progress('Preparando Java · '+done+' / '+files.length);
    }
  }
  const results=await Promise.allSettled(Array.from({length:Math.min(8,files.length)},worker));
  const failure=results.find(r=>r.status==='rejected');if(failure)throw failure.reason;
  for(const [rel,entry] of links){
    if(typeof entry.target!=='string'||entry.target.includes('\\')||entry.target.includes(':')||entry.target.startsWith('/'))throw new Error('Enlace Java no válido.');
    const targetRel=path.posix.normalize(path.posix.join(path.posix.dirname(rel),entry.target));
    const source=inside(dest,targetRel),target=inside(dest,rel);
    await fs.mkdir(path.dirname(target),{recursive:true});
    await fs.copyFile(source,target);
  }
  await fs.access(javaExe(root,component));
  await fs.writeFile(marker(root,component),JSON.stringify({component,version:manifest.version?.name||''}));
  return javaExe(root,component);
}
function selectedJava(settings,root,component){
  if(settings.javaMode==='custom')return settings.javaPath||'java';
  return javaExe(root,component||'jre-legacy');
}
module.exports={installManagedJava,managedReady,selectedJava,javaDir,javaExe};

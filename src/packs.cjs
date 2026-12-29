const fs=require('node:fs/promises');
const fsSync=require('node:fs');
const path=require('node:path');
const crypto=require('node:crypto');
const {fileURLToPath}=require('node:url');
const {Readable}=require('node:stream');
const {pipeline}=require('node:stream/promises');

const ids=['siege','ghouls','eternal','jobs'];
function relativePath(value){
  if(typeof value!=='string'||!value||value.includes('\\')||value.includes(':')||value.startsWith('/')||value.split('/').some(p=>!p||p==='.'||p==='..'))throw new Error('Ruta de archivo no válida.');
  return value;
}
function inside(root,rel){return path.join(root,...relativePath(rel).split('/'))}
function instanceDir(settings,id){
  if(!ids.includes(id))throw new Error('Experiencia desconocida.');
  const name=settings.instances?.[id];
  if(!name||!/^[-\w. ]+$/.test(name)||name==='.'||name==='..')throw new Error('Configura un identificador de instancia válido.');
  if(!settings.root)throw new Error('Selecciona la carpeta de instancias.');
  return path.join(settings.root,name,'.minecraft');
}
async function hash(file){
  const h=crypto.createHash('sha256');
  for await(const chunk of fsSync.createReadStream(file))h.update(chunk);
  return h.digest('hex');
}
async function exists(file){try{return (await fs.stat(file)).isFile()}catch(e){if(e.code==='ENOENT')return false;throw e}}
function preserved(rel,rules){return (rules||[]).some(r=>{r=String(r).replaceAll('\\','/').replace(/^\/+|\/+$/g,'');return r&&(rel===r||rel.startsWith(r+'/'))})}
async function readUrl(url){
  const u=new URL(url);
  if(u.protocol==='file:')return fs.readFile(fileURLToPath(u),'utf8');
  if(!['https:','http:'].includes(u.protocol))throw new Error('La fuente debe utilizar HTTP o HTTPS.');
  const res=await fetch(u);if(!res.ok)throw new Error('No se pudo leer la fuente ('+res.status+').');return res.text();
}
async function getManifest(url){
  const m=JSON.parse(await readUrl(url));
  if(!m||!Array.isArray(m.files))throw new Error('Manifiesto de modpack no válido.');
  const seen=new Set();
  for(const f of m.files){
    relativePath(f.path);
    if(seen.has(f.path)||!/^([a-f0-9]{64})$/.test(f.sha256)||!Number.isSafeInteger(f.size)||f.size<0)throw new Error('Entrada de manifiesto no válida.');
    seen.add(f.path);
  }
  return m;
}
async function plan(settings,id){
  const root=instanceDir(settings,id),url=settings.feeds?.[id];
  if(!url)return {files:[],bytes:0,configured:false};
  const manifest=await getManifest(url),files=[];
  for(const f of manifest.files){
    const target=inside(root,f.path),present=await exists(target);
    if(present&&preserved(f.path,settings.preserve))continue;
    if(present&&(await fs.stat(target)).size===f.size&&await hash(target)===f.sha256)continue;
    files.push(f);
  }
  return {files,bytes:files.reduce((n,f)=>n+f.size,0),configured:true,version:manifest.version};
}
async function sync(settings,id){
  const p=await plan(settings,id),root=instanceDir(settings,id),base=settings.feeds[id];
  for(const f of p.files){
    const target=inside(root,f.path),tmp=target+'.ec-part';
    const u=new URL('files/'+f.path.split('/').map(encodeURIComponent).join('/'),base);
    await fs.mkdir(path.dirname(target),{recursive:true});
    try{
      if(u.protocol==='file:')await fs.copyFile(fileURLToPath(u),tmp);
      else{
        const res=await fetch(u);if(!res.ok||!res.body)throw new Error('No se pudo descargar '+f.path);
        await pipeline(Readable.fromWeb(res.body),fsSync.createWriteStream(tmp));
      }
      if((await fs.stat(tmp)).size!==f.size||await hash(tmp)!==f.sha256)throw new Error('El archivo descargado no coincide con el manifiesto: '+f.path);
      await fs.rename(tmp,target);
    }catch(e){await fs.rm(tmp,{force:true});throw e}
  }
  return {count:p.files.length};
}
async function walk(root,rel=''){
  const result=[];
  for(const entry of await fs.readdir(path.join(root,rel),{withFileTypes:true})){
    const p=rel?rel+'/'+entry.name:entry.name;
    if(entry.isDirectory())result.push(...await walk(root,p));
    else if(entry.isFile())result.push(p);
  }
  return result.sort();
}
async function publish({source,destination,version,id}){
  if(!ids.includes(id)||!version)throw new Error('Publicación no válida.');
  const src=path.resolve(source),dest=path.resolve(destination,id);
  const relation=path.relative(src,dest);
  if(!relation||(!relation.startsWith('..'+path.sep)&&relation!=='..'&&!path.isAbsolute(relation)))throw new Error('La publicación debe estar fuera de la carpeta de origen.');
  const files=[];
  for(const rel of await walk(src)){
    const from=inside(src,rel),to=inside(path.join(dest,'files'),rel);
    await fs.mkdir(path.dirname(to),{recursive:true});
    await fs.copyFile(from,to);
    files.push({path:rel,size:(await fs.stat(to)).size,sha256:await hash(to)});
  }
  await fs.mkdir(dest,{recursive:true});
  await fs.writeFile(path.join(dest,'manifest.json'),JSON.stringify({version,files},null,2));
  return {count:files.length,manifest:path.join(dest,'manifest.json')};
}
async function importFile({source,relative,file}){
  const dest=inside(source,relative);
  await fs.mkdir(path.dirname(dest),{recursive:true});
  await fs.copyFile(file,dest);
  return true;
}
async function createInstance(settings,{id,name,minecraft,loader,loaderVersion}){
  if(!ids.includes(id)||!/^[-\w. ]+$/.test(name)||name==='.'||name==='..'||!/^[\w.+-]+$/.test(minecraft))throw new Error('Completa un identificador y una versión de Minecraft válidos.');
  const loaders={fabric:'net.fabricmc.fabric-loader',forge:'net.minecraftforge',neoforge:'net.neoforged',quilt:'org.quiltmc.quilt-loader'};
  if(loader!=='vanilla'&&(!loaders[loader]||!/^[\w.+-]+$/.test(loaderVersion)))throw new Error('Indica el cargador y su versión.');
  if(!settings.root)throw new Error('Selecciona la carpeta de instancias.');
  await fs.mkdir(settings.root,{recursive:true});
  const dir=path.join(settings.root,name);
  await fs.mkdir(dir); // Existing instances are never overwritten.
  const components=[{uid:'net.minecraft',version:minecraft,important:true}];
  if(loader!=='vanilla')components.push({uid:loaders[loader],version:loaderVersion});
  await fs.writeFile(path.join(dir,'instance.cfg'),'[General]\nConfigVersion=1.2\nInstanceType=OneSix\nname='+name+'\n');
  await fs.writeFile(path.join(dir,'mmc-pack.json'),JSON.stringify({formatVersion:1,components},null,2));
  await fs.mkdir(path.join(dir,'.minecraft'));
  return true;
}
module.exports={ids,relativePath,instanceDir,hash,preserved,plan,sync,publish,importFile,createInstance,walk};

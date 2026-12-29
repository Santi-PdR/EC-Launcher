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
function isMod(rel){return /^mods\/[^/]+\.jar$/i.test(rel)}
function inventoryPath(root){return path.join(path.dirname(root),'eternal-official-mods.json')}
async function inventory(root){
  try{
    const data=JSON.parse(await fs.readFile(inventoryPath(root),'utf8'));
    return Object.fromEntries(Object.entries(data).filter(([p,h])=>{try{return relativePath(p)&&isMod(p)&&/^[a-f0-9]{64}$/.test(h)}catch{return false}}));
  }catch(e){if(e.code==='ENOENT')return {};throw e}
}
async function saveInventory(root,data){
  const file=inventoryPath(root);
  await fs.mkdir(path.dirname(file),{recursive:true});
  await fs.writeFile(file+'.tmp',JSON.stringify(data,null,2));
  await fs.rename(file+'.tmp',file);
}
async function plan(settings,id,providedManifest){
  const root=instanceDir(settings,id),url=settings.feeds?.[id];
  if(!url)return {files:[],removals:[],conflicts:[],bytes:0,configured:false};
  const manifest=providedManifest||await getManifest(url),files=[],removals=[],conflicts=[],adopt=[],owned=await inventory(root);
  const official=new Set(manifest.files.map(f=>f.path));
  for(const f of manifest.files){
    const target=inside(root,f.path),present=await exists(target);
    if(present&&preserved(f.path,settings.preserve))continue;
    if(present){
      const current=await hash(target);
      if(current===f.sha256&&(await fs.stat(target)).size===f.size){
        if(isMod(f.path)&&owned[f.path]!==current)adopt.push(f.path);
        continue;
      }
      if(isMod(f.path)&&owned[f.path]!==current)conflicts.push({path:f.path,sha256:current});
    }
    files.push(f);
  }
  for(const [rel,sha256] of Object.entries(owned)){
    if(official.has(rel)||preserved(rel,settings.preserve))continue;
    const target=inside(root,rel);
    if(await exists(target)&&await hash(target)===sha256)removals.push({path:rel,sha256});
  }
  return {files,removals,conflicts,adopt,bytes:files.reduce((n,f)=>n+f.size,0),configured:true,version:manifest.version};
}
async function sync(settings,id,approved={},progress=()=>{}){
  const base=settings.feeds[id];
  if(!base)return {count:0,removed:0};
  const manifest=await getManifest(base),p=await plan(settings,id,manifest),root=instanceDir(settings,id);
  if(p.conflicts.some(c=>approved[c.path]!==c.sha256))throw new Error('Hay mods personales en conflicto. Revisa los cambios antes de continuar.');
  const owned=await inventory(root),total=p.bytes;
  let completed=0;
  for(const f of p.files){
    const target=inside(root,f.path),tmp=target+'.ec-part';
    const u=new URL('files/'+f.path.split('/').map(encodeURIComponent).join('/'),base);
    await fs.mkdir(path.dirname(target),{recursive:true});
    progress({phase:'modpack',file:f.path,done:completed,total});
    try{
      if(u.protocol==='file:')await fs.copyFile(fileURLToPath(u),tmp);
      else{
        const res=await fetch(u);if(!res.ok||!res.body)throw new Error('No se pudo descargar '+f.path);
        let received=0;
        async function* chunks(){
          for await(const chunk of Readable.fromWeb(res.body)){
            received+=chunk.length;progress({phase:'modpack',file:f.path,done:completed+received,total});yield chunk;
          }
        }
        await pipeline(Readable.from(chunks()),fsSync.createWriteStream(tmp));
      }
      if((await fs.stat(tmp)).size!==f.size||await hash(tmp)!==f.sha256)throw new Error('El archivo descargado no coincide con el manifiesto: '+f.path);
      await fs.rename(tmp,target);
      if(isMod(f.path)){owned[f.path]=f.sha256;await saveInventory(root,owned)}
      completed+=f.size;progress({phase:'modpack',file:f.path,done:completed,total});
    }catch(e){await fs.rm(tmp,{force:true});throw e}
  }
  for(const f of manifest.files){
    if(!isMod(f.path)||preserved(f.path,settings.preserve))continue;
    const target=inside(root,f.path);
    if(await exists(target)&&await hash(target)===f.sha256)owned[f.path]=f.sha256;
  }
  for(const r of p.removals){
    const target=inside(root,r.path);
    if(await exists(target)&&await hash(target)===r.sha256){await fs.unlink(target);delete owned[r.path]}
  }
  await saveInventory(root,owned);
  return {count:p.files.length,removed:p.removals.length};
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
  if(!ids.includes(id)||!/^[-\w. ]+$/.test(name)||name==='.'||name==='..'||!/^[\w.+-]+$/.test(minecraft))throw new Error('Completa un nombre y una versión válidos.');
  if(!['vanilla','fabric','forge'].includes(loader)||(loader!=='vanilla'&&!/^[\w.+-]+$/.test(loaderVersion)))throw new Error('Selecciona un cargador compatible y su versión.');
  if(!settings.root)throw new Error('Selecciona una carpeta de instalaciones.');
  await fs.mkdir(settings.root,{recursive:true});
  const dir=path.join(settings.root,name);
  await fs.mkdir(dir);
  await fs.mkdir(path.join(dir,'.minecraft'));
  await fs.writeFile(path.join(dir,'eternal-instance.json'),JSON.stringify({minecraft,loader,loaderVersion:loaderVersion||''},null,2));
  return true;
}
module.exports={ids,relativePath,instanceDir,hash,preserved,plan,sync,publish,importFile,createInstance,walk};

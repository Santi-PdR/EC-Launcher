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
function statePath(root,name){return path.join(path.dirname(root),'eternal-'+name+'.json')}
async function readState(root,name,fallback){
  try{return JSON.parse(await fs.readFile(statePath(root,name),'utf8'))}catch(e){if(e.code==='ENOENT')return fallback;throw e}
}
async function writeState(root,name,data){
  const file=statePath(root,name);await fs.mkdir(path.dirname(file),{recursive:true});
  await fs.writeFile(file+'.tmp',JSON.stringify(data,null,2));await fs.rename(file+'.tmp',file);
}
function fingerprint(m){
  const files=m.files.map(f=>[f.path,f.sha256,f.size]).sort((a,b)=>a[0].localeCompare(b[0]));
  return crypto.createHash('sha256').update(JSON.stringify([m.version||'',files])).digest('hex');
}
async function personal(root){return new Set((await readState(root,'personal-mods',[])).filter(p=>typeof p==='string'&&isMod(p)))}
async function listMods(settings,id){
  const root=instanceDir(settings,id),owned=await inventory(root),marked=await personal(root);
  let entries;try{entries=await fs.readdir(path.join(root,'mods'),{withFileTypes:true})}catch(e){if(e.code==='ENOENT')return [];throw e}
  const result=[];
  for(const e of entries){if(!e.isFile()||!e.name.toLowerCase().endsWith('.jar'))continue;
    const rel='mods/'+e.name,sha=await hash(inside(root,rel));
    result.push({path:rel,official:!marked.has(rel)&&owned[rel]===sha,marked:marked.has(rel)});
  }
  return result.sort((a,b)=>a.path.localeCompare(b.path));
}
async function setPersonal(settings,id,paths){
  const root=instanceDir(settings,id),available=new Set((await listMods(settings,id)).map(x=>x.path));
  if(!Array.isArray(paths)||paths.some(p=>!available.has(p)))throw new Error('Selecciona mods existentes.');
  await writeState(root,'personal-mods',[...new Set(paths)]);return true;
}
async function addPersonal(settings,id,file){
  if(typeof file!=='string'||!file.toLowerCase().endsWith('.jar'))throw new Error('Selecciona un archivo JAR.');
  const root=instanceDir(settings,id),rel='mods/'+path.basename(file);relativePath(rel);
  const dest=inside(root,rel);await fs.mkdir(path.dirname(dest),{recursive:true});
  await fs.copyFile(file,dest,fsSync.constants.COPYFILE_EXCL);
  const marked=await personal(root);marked.add(rel);await writeState(root,'personal-mods',[...marked]);return rel;
}
async function checkUpdates(settings){
  const result=[];
  for(const id of ids){
    if(!settings.instances?.[id]||!settings.feeds?.[id])continue;
    try{
      const root=instanceDir(settings,id);if(!(await fs.stat(root)).isDirectory())continue;
      const m=await getManifest(settings.feeds[id]),applied=await readState(root,'pack-state',{});
      if(applied.fingerprint!==fingerprint(m))result.push({id,version:String(m.version||''),notes:String(m.notes||''),fingerprint:fingerprint(m)});
    }catch(e){if(e.code!=='ENOENT')console.warn('No se pudo consultar '+id,e.message)}
  }
  return result;
}
async function plan(settings,id,providedManifest){
  const root=instanceDir(settings,id),url=settings.feeds?.[id];
  if(!url)return {files:[],removals:[],conflicts:[],bytes:0,configured:false};
  const manifest=providedManifest||await getManifest(url),files=[],removals=[],conflicts=[],adopt=[],owned=await inventory(root),marked=await personal(root);
  const official=new Set(manifest.files.map(f=>f.path));
  for(const f of manifest.files){
    const target=inside(root,f.path),present=await exists(target);
    if(present&&preserved(f.path,settings.preserve))continue;
    if(present&&isMod(f.path)&&marked.has(f.path)){const sha=await hash(target);if(sha!==f.sha256)conflicts.push({path:f.path,sha256:sha});continue}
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
    if(official.has(rel)||marked.has(rel)||preserved(rel,settings.preserve))continue;
    const target=inside(root,rel);
    if(await exists(target)&&await hash(target)===sha256)removals.push({path:rel,sha256});
  }
  const applied=await readState(root,'pack-state',{});
  return {needsRecord:applied.fingerprint!==fingerprint(manifest),files,removals,conflicts,adopt,bytes:files.reduce((n,f)=>n+f.size,0),configured:true,version:manifest.version,notes:manifest.notes||'',fingerprint:fingerprint(manifest)};
}
async function backupPack(root,owned,marked){
  const previous=await readState(root,'pack-state',{});
  const files=Array.isArray(previous.files)?previous.files:Object.entries(owned).map(([path,sha256])=>({path,sha256}));
  if(!files.length)return;
  const name=Date.now()+'-'+crypto.randomUUID(),dest=path.join(path.dirname(root),'.eternal-backups',name),saved=[];
  for(const f of files){
    relativePath(f.path);if(marked.has(f.path))continue;
    const from=inside(root,f.path);if(!await exists(from)||await hash(from)!==f.sha256)continue;
    const to=inside(path.join(dest,'files'),f.path);await fs.mkdir(path.dirname(to),{recursive:true});await fs.copyFile(from,to);saved.push(f);
  }
  if(!saved.length)return;
  await fs.writeFile(path.join(dest,'snapshot.json'),JSON.stringify({previous,owned,files:saved},null,2));
  await writeState(root,'latest-backup',name);
}
async function restoreLatest(settings,id){
  const root=instanceDir(settings,id),name=await readState(root,'latest-backup','');
  if(!/^[0-9]+-[a-f0-9-]+$/.test(name))throw new Error('No hay una copia anterior.');
  const dir=path.join(path.dirname(root),'.eternal-backups',name),snap=JSON.parse(await fs.readFile(path.join(dir,'snapshot.json'),'utf8'));
  const current=await readState(root,'pack-state',{}),marked=await personal(root),old=new Map(snap.files.map(f=>[f.path,f])),now=new Map((current.files||[]).map(f=>[f.path,f])),changes=[];
  for(const rel of new Set([...old.keys(),...now.keys()])){
    relativePath(rel);if(marked.has(rel)||preserved(rel,settings.preserve))continue;
    const target=inside(root,rel),present=await exists(target),sha=present?await hash(target):null;
    if(present&&sha!==old.get(rel)?.sha256&&sha!==now.get(rel)?.sha256)throw new Error('Archivo personalizado en conflicto: '+rel);
    if(old.has(rel)&&await hash(inside(path.join(dir,'files'),rel))!==old.get(rel).sha256)throw new Error('Copia incompleta: '+rel);
    changes.push({rel,target,restore:old.has(rel),present});
  }
  for(const c of changes){
    if(c.restore){await fs.mkdir(path.dirname(c.target),{recursive:true});await fs.copyFile(inside(path.join(dir,'files'),c.rel),c.target)}
    else if(c.present)await fs.unlink(c.target);
  }
  await saveInventory(root,Object.fromEntries(Object.entries(snap.owned||{}).filter(([p])=>old.has(p)&&!marked.has(p))));
  await writeState(root,'pack-state',{...snap.previous,files:snap.files});await writeState(root,'latest-backup','');
  return {version:snap.previous.version||''};
}
async function sync(settings,id,approved={},progress=()=>{}){
  const base=settings.feeds[id];
  if(!base)return {count:0,removed:0};
  const manifest=await getManifest(base),p=await plan(settings,id,manifest),root=instanceDir(settings,id);
  if(p.conflicts.length)throw new Error('Hay mods personales en conflicto. Renómbralos antes de actualizar.');
  const owned=await inventory(root),marked=await personal(root),total=p.bytes;
  await backupPack(root,owned,marked);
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
    if(!isMod(f.path)||marked.has(f.path)||preserved(f.path,settings.preserve))continue;
    const target=inside(root,f.path);
    if(await exists(target)&&await hash(target)===f.sha256)owned[f.path]=f.sha256;
  }
  for(const r of p.removals){
    const target=inside(root,r.path);
    if(await exists(target)&&await hash(target)===r.sha256){await fs.unlink(target);delete owned[r.path]}
  }
  await saveInventory(root,owned);
  await writeState(root,'pack-state',{fingerprint:fingerprint(manifest),version:manifest.version||'',files:manifest.files,notes:manifest.notes||''});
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
async function publish({source,destination,version,id,notes=''}){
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
  const manifest=path.join(dest,'manifest.json');
  await fs.writeFile(manifest+'.tmp',JSON.stringify({version,notes:String(notes).slice(0,4000),files},null,2));
  await fs.rename(manifest+'.tmp',manifest);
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
module.exports={ids,relativePath,instanceDir,hash,preserved,plan,sync,publish,importFile,createInstance,walk,checkUpdates,listMods,setPersonal,addPersonal,restoreLatest,fingerprint};

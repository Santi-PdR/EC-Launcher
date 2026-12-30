const fs=require('node:fs/promises'),path=require('node:path');
const packs=require('./packs.cjs');
function safeId(id){if(!packs.ids.includes(id))throw new Error('Experiencia desconocida.');return id}
function stagePath(root,id){return path.join(root,'owner-packs',safeId(id))}
function inside(root,rel){return path.join(root,...packs.relativePath(rel).split('/'))}
async function inspectPack(root,id){
 const dir=stagePath(root,id);let files;
 try{files=await packs.walk(dir)}catch(e){if(e.code==='ENOENT')return {ready:false,path:'',totalBytes:0,mods:[]};throw e}
 const mods=[];
 for(const rel of files.filter(x=>/^mods\/[^/]+\.jar$/i.test(x))){const stat=await fs.stat(inside(dir,rel));mods.push({path:rel,size:stat.size})}
 return {ready:true,path:dir,totalBytes:files.reduce((sum,f)=>sum+statSize(inside(dir,f)),0),files:files.length,mods}
}
function statSize(file){return require('node:fs').statSync(file).size}
async function stagePack({root,id,source,replace=false}){
 const target=stagePath(root,id),origin=path.resolve(source);
 const stat=await fs.stat(origin);if(!stat.isDirectory())throw new Error('Selecciona una carpeta de modpack.');
 if(origin===path.resolve(target)||path.resolve(target).startsWith(origin+path.sep))throw new Error('El área de trabajo no puede estar dentro del origen.');
 const parent=path.dirname(target),temp=target+'.incoming-'+Date.now(),backup=target+'.previous-'+Date.now();
 await fs.mkdir(parent,{recursive:true});
 let existed=false;
 try{await fs.access(target);existed=true}catch(e){if(e.code!=='ENOENT')throw e}
 if(existed&&!replace)throw new Error('Ya existe una copia de trabajo. Elige reemplazarla de forma explícita.');
 await fs.mkdir(temp,{recursive:true});
 try{
  for(const rel of await packs.walk(origin)){const from=inside(origin,rel),to=inside(temp,rel);await fs.mkdir(path.dirname(to),{recursive:true});await fs.copyFile(from,to)}
  if(existed)await fs.rename(target,backup);
  try{await fs.rename(temp,target)}catch(e){if(existed)await fs.rename(backup,target);throw e}
  if(existed)await fs.rm(backup,{recursive:true,force:true});
 }catch(e){await fs.rm(temp,{recursive:true,force:true});throw e}
 return inspectPack(root,id)
}
async function addMod({root,id,file}){
 const target=stagePath(root,id);await fs.access(target);const stat=await fs.stat(file);if(!stat.isFile()||path.extname(file).toLowerCase()!=='.jar')throw new Error('Elige un archivo .jar.');
 const rel='mods/'+path.basename(file),dest=inside(target,rel);await fs.mkdir(path.dirname(dest),{recursive:true});
 try{await fs.copyFile(file,dest,require('node:fs').constants.COPYFILE_EXCL)}catch(e){if(e.code==='EEXIST')throw new Error('Ya existe un mod con ese nombre. Quita o renombra el anterior antes de añadirlo.');throw e}
 return inspectPack(root,id)
}
async function removeMod({root,id,relative}){
 const target=stagePath(root,id),rel=packs.relativePath(relative);await fs.access(target);
 if(!/^mods\/[^/]+\.jar$/i.test(rel))throw new Error('Solo puedes quitar archivos .jar de la carpeta mods.');
 await fs.unlink(inside(target,rel));return inspectPack(root,id)
}
function normalizeAnnouncement({title,text,author='Eternal Craft',date,pinned=false}={}){
 const clean=(v,max)=>typeof v==='string'?v.trim().slice(0,max):'';
 title=clean(title,120);text=clean(text,2000);author=clean(author,80)||'Eternal Craft';
 if(!title||!text)throw new Error('Escribe un título y el mensaje del anuncio.');
 return {title,text,author,date:clean(date,40)||new Date().toISOString(),pinned:pinned===true}
}
function addAnnouncement(list,entry){return [normalizeAnnouncement(entry),...(Array.isArray(list)?list:[])].slice(0,50)}
module.exports={stagePath,inspectPack,stagePack,addMod,removeMod,normalizeAnnouncement,addAnnouncement};

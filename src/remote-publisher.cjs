const fs=require('node:fs/promises'),fsSync=require('node:fs'),os=require('node:os'),path=require('node:path');
const packs=require('./packs.cjs');
function remoteUrl(base,segments){
 const root=new URL(base);if(root.protocol!=='https:')throw new Error('WebDAV requiere HTTPS.');
 root.pathname=root.pathname.replace(/\/+$/,'')+'/';
 const relative=segments.map(x=>encodeURIComponent(x)).join('/');
 return new URL(relative,root);
}
async function publishRemote({source,id,version,notes,endpoint,publicBase,username,password,fetchImpl=fetch,progress=()=>{}}){
 if(!packs.ids.includes(id))throw new Error('Experiencia desconocida.');
 const base=new URL(endpoint);if(base.protocol!=='https:'||base.username||base.password||base.search||base.hash)throw new Error('Configura una URL WebDAV segura.');
 if(typeof username!=='string'||!username||typeof password!=='string'||!password)throw new Error('Faltan las credenciales WebDAV.');
 const temporary=await fs.mkdtemp(path.join(os.tmpdir(),'ec-webdav-'));
 try{
  const local=path.join(temporary,'publication');
  const prepared=await packs.publish({source,destination:local,version,id,notes});
  const folder=path.join(local,id),files=await packs.walk(path.join(folder,'files'));
  const total=files.reduce((n,f)=>n+fsSync.statSync(path.join(folder,'files',f)).size,0),auth='Basic '+Buffer.from(username+':'+password).toString('base64');
  let done=0;
  for(const relative of files){
   const file=path.join(folder,'files',relative),size=fsSync.statSync(file).size,url=remoteUrl(endpoint,[id,'files',...relative.split('/')]);
   progress({phase:'remote-publish',file:relative,done,total});
   const response=await fetchImpl(url,{method:'PUT',headers:{authorization:auth,'content-type':'application/octet-stream'},body:fsSync.createReadStream(file),duplex:'half',redirect:'manual',signal:AbortSignal.timeout(120000)});
   if(response.status<200||response.status>=300)throw new Error(response.status===401||response.status===403?'WebDAV rechazó las credenciales.':'No se pudo subir '+relative+' (HTTP '+response.status+').');
   done+=size;progress({phase:'remote-publish',file:relative,done,total});
  }
  const manifest=await fs.readFile(path.join(folder,'manifest.json'));
  const target=remoteUrl(endpoint,[id,'manifest.json']);
  const response=await fetchImpl(target,{method:'PUT',headers:{authorization:auth,'content-type':'application/json'},body:manifest,redirect:'manual',signal:AbortSignal.timeout(30000)});
  if(response.status<200||response.status>=300)throw new Error(response.status===401||response.status===403?'WebDAV rechazó las credenciales.':'No se pudo publicar manifest.json (HTTP '+response.status+').');
  const publicUrl=new URL(id+'/manifest.json',publicBase);
  return {count:prepared.count,bytes:total,manifestUrl:publicUrl.href};
 }finally{await fs.rm(temporary,{recursive:true,force:true})}
}
async function publishJsonRemote({endpoint,publicBase,username,password,data,filename='community-feed.json',fetchImpl=fetch}){
 if(!/^[a-z0-9][a-z0-9._-]{0,100}$/i.test(filename))throw new Error('Nombre de feed no válido.');
 const target=remoteUrl(endpoint,[filename]),body=Buffer.from(JSON.stringify(data,null,2));
 const response=await fetchImpl(target,{method:'PUT',headers:{authorization:'Basic '+Buffer.from(username+':'+password).toString('base64'),'content-type':'application/json; charset=utf-8','cache-control':'no-cache'},body,redirect:'manual',signal:AbortSignal.timeout(30000)});
 if(response.status<200||response.status>=300)throw new Error(response.status===401||response.status===403?'WebDAV rechazó las credenciales.':'No se pudo publicar el feed (HTTP '+response.status+').');
 const root=new URL(publicBase);if(root.protocol!=='https:'||root.username||root.password||root.search||root.hash)throw new Error('La URL pública debe usar HTTPS.');
 if(!root.pathname.endsWith('/'))root.pathname+='/';
 return {url:new URL(filename,root).href,bytes:body.length};
}
module.exports={publishRemote,publishJsonRemote,remoteUrl};

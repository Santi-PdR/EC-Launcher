const fs=require('node:fs/promises'),fsSync=require('node:fs'),os=require('node:os'),path=require('node:path');
const packs=require('./packs.cjs');
const {S3Client,PutObjectCommand}=require('@aws-sdk/client-s3');
function objectContentType(file){
 const extension=path.extname(file).toLowerCase();
 if(extension==='.jar'||extension==='.zip')return 'application/zip';
 if(extension==='.json')return 'application/json; charset=utf-8';
 if(['.cfg','.properties','.toml','.txt'].includes(extension))return 'text/plain; charset=utf-8';
 return undefined;
}
function publicObjectUrl(base,id){
 const root=new URL(base);if(root.protocol!=='https:'||root.username||root.password||root.search||root.hash)throw new Error('La URL pública debe usar HTTPS y no incluir credenciales ni parámetros.');
 if(!root.pathname.endsWith('/'))root.pathname+='/';
 return new URL(encodeURIComponent(id)+'/manifest.json',root).href;
}
async function publishS3({source,id,version,notes,endpoint,publicBase,bucket,region,accessKeyId,password,clientFactory,progress=()=>{}}){
 if(!packs.ids.includes(id))throw new Error('Experiencia desconocida.');
 const url=new URL(endpoint);if(url.protocol!=='https:'||url.username||url.password||url.search||url.hash)throw new Error('El endpoint S3 debe usar HTTPS y no incluir credenciales ni parámetros.');
 const manifestUrl=publicObjectUrl(publicBase,id);
 if(typeof bucket!=='string'||! /^[a-z0-9][a-z0-9.-]{1,61}[a-z0-9]$/.test(bucket))throw new Error('El nombre del bucket no es válido.');
 if(!region||!accessKeyId||!password)throw new Error('Faltan las credenciales S3.');
 const temporary=await fs.mkdtemp(path.join(os.tmpdir(),'ec-s3-'));
 let client;
 try{
  const local=path.join(temporary,'publication');
  const prepared=await packs.publish({source,destination:local,version,id,notes});
  const folder=path.join(local,id),files=await packs.walk(path.join(folder,'files'));
  const total=files.reduce((n,f)=>n+fsSync.statSync(path.join(folder,'files',f)).size,0);
  client=clientFactory?clientFactory({endpoint:url.href,region,accessKeyId,secretAccessKey:password}):new S3Client({endpoint:url.href,region,forcePathStyle:true,requestChecksumCalculation:'WHEN_REQUIRED',responseChecksumValidation:'WHEN_REQUIRED',credentials:{accessKeyId,secretAccessKey:password}});
  let done=0;
  for(const relative of files){
   const file=path.join(folder,'files',relative),size=fsSync.statSync(file).size,key=id+'/files/'+relative.split(path.sep).join('/');
   progress({phase:'remote-publish',file:relative,done,total});
   await client.send(new PutObjectCommand({Bucket:bucket,Key:key,Body:fsSync.createReadStream(file),ContentLength:size,ContentType:objectContentType(file)}));
   done+=size;progress({phase:'remote-publish',file:relative,done,total});
  }
  const manifest=await fs.readFile(path.join(folder,'manifest.json'));
  await client.send(new PutObjectCommand({Bucket:bucket,Key:id+'/manifest.json',Body:manifest,ContentLength:manifest.length,ContentType:'application/json; charset=utf-8',CacheControl:'no-cache'}));
  return {count:prepared.count,bytes:total,manifestUrl};
 }finally{
  if(client?.destroy)client.destroy();
  await fs.rm(temporary,{recursive:true,force:true});
 }
}
async function publishJsonS3({endpoint,publicBase,bucket,region,accessKeyId,password,data,clientFactory,filename='community-feed.json'}){
 if(!/^[a-z0-9][a-z0-9._-]{0,100}$/i.test(filename))throw new Error('Nombre de feed no válido.');
 const url=new URL(endpoint);if(url.protocol!=='https:'||url.username||url.password||url.search||url.hash)throw new Error('El endpoint S3 debe usar HTTPS.');
 const objectUrl=new URL(publicBase);if(!objectUrl.pathname.endsWith('/'))objectUrl.pathname+='/';
 const publicUrl=new URL(encodeURIComponent(filename),objectUrl).href;
 const body=Buffer.from(JSON.stringify(data,null,2));
 const client=clientFactory?clientFactory({endpoint:url.href,region,accessKeyId,secretAccessKey:password}):new S3Client({endpoint:url.href,region,forcePathStyle:true,requestChecksumCalculation:'WHEN_REQUIRED',responseChecksumValidation:'WHEN_REQUIRED',credentials:{accessKeyId,secretAccessKey:password}});
 try{await client.send(new PutObjectCommand({Bucket:bucket,Key:filename,Body:body,ContentLength:body.length,ContentType:'application/json; charset=utf-8',CacheControl:'no-cache'}));return {url:publicUrl,bytes:body.length}}
 finally{if(client.destroy)client.destroy()}
}
module.exports={publishS3,publishJsonS3,publicObjectUrl,objectContentType};

const test=require('node:test'),assert=require('node:assert/strict'),fs=require('node:fs/promises'),os=require('node:os'),path=require('node:path');
const {publishS3,publishJsonS3,publicObjectUrl}=require('../src/s3-publisher.cjs');
test('sube objetos oficiales y el manifiesto como último objeto',async()=>{
 const temp=await fs.mkdtemp(path.join(os.tmpdir(),'ec-s3-test-'));
 try{
  const source=path.join(temp,'source');await fs.mkdir(path.join(source,'mods'),{recursive:true});await fs.writeFile(path.join(source,'mods','hello world.jar'),'jar');
  const uploaded=[];
  const clientFactory=config=>({send:async command=>{
   const input=command.input,body=input.Body;
   if(body&&typeof body[Symbol.asyncIterator]==='function'){let chunks=[];for await(const chunk of body)chunks.push(chunk);uploaded.push({key:input.Key,body:Buffer.concat(chunks).toString(),contentType:input.ContentType,config})}
   else uploaded.push({key:input.Key,body:Buffer.from(body).toString(),contentType:input.ContentType,config});
   return {}
  },destroy(){this.closed=true}});
  const progress=[];
  const result=await publishS3({source,id:'siege',version:'1',endpoint:'https://account.r2.cloudflarestorage.com',publicBase:'https://assets.example/packs/',bucket:'eternal-modpacks',region:'auto',accessKeyId:'id',password:'secret',clientFactory,progress:x=>progress.push(x)});
  assert.equal(result.count,1);assert.equal(result.manifestUrl,'https://assets.example/packs/siege/manifest.json');
  assert.equal(uploaded.length,2);assert.match(uploaded[0].key,/hello world.jar$/);assert.equal(uploaded[0].contentType,'application/zip');assert.equal(uploaded[1].key,'siege/manifest.json');
  assert.equal(JSON.parse(uploaded[1].body).version,'1');assert.equal(uploaded[0].config.endpoint,'https://account.r2.cloudflarestorage.com/');
  assert.ok(progress.some(x=>x.done===0));assert.ok(progress.some(x=>x.done===3));
 }finally{await fs.rm(temp,{recursive:true,force:true})}
});
test('valida endpoints y construye URL pública de manifiesto',()=>{
 assert.equal(publicObjectUrl('https://assets.example/packs','siege'),'https://assets.example/packs/siege/manifest.json');
 assert.throws(()=>publicObjectUrl('http://assets.example','siege'));
});

test('publica el feed de anuncios como JSON con URL estable',async()=>{
 let input;const result=await publishJsonS3({endpoint:'https://account.r2.cloudflarestorage.com',publicBase:'https://assets.example/ec/',bucket:'eternal-modpacks',region:'auto',accessKeyId:'id',password:'secret',data:{channels:[]},clientFactory:()=>({send:async command=>{input=command.input},destroy(){}})});
 assert.equal(input.Key,'community-feed.json');assert.match(input.ContentType,/application\/json/);assert.equal(result.url,'https://assets.example/ec/community-feed.json');
});

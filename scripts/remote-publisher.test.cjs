const test=require('node:test'),assert=require('node:assert/strict'),fs=require('node:fs/promises'),os=require('node:os'),path=require('node:path');
const {publishRemote,remoteUrl}=require('../src/remote-publisher.cjs');
test('publica los archivos antes que el manifiesto final',async()=>{
 const temp=await fs.mkdtemp(path.join(os.tmpdir(),'ec-dav-test-'));
 try{
  const source=path.join(temp,'source');await fs.mkdir(path.join(source,'mods'),{recursive:true});await fs.writeFile(path.join(source,'mods','hello world.jar'),'jar');
  const order=[],seen=[];
  const fetchImpl=async(url,options)=>{
   order.push(String(url));let body=options.body;
   if(body&&typeof body[Symbol.asyncIterator]==='function'){let chunks=[];for await(const chunk of body)chunks.push(chunk);seen.push(Buffer.concat(chunks).toString())}
   else seen.push(Buffer.from(body).toString());
   return {status:201};
  };
  const result=await publishRemote({source,id:'siege',version:'1',endpoint:'https://dav.example.org/root/',publicBase:'https://cdn.example.org/packs/',username:'owner',password:'secret',fetchImpl});
  assert.equal(result.count,1);assert.equal(result.manifestUrl,'https://cdn.example.org/packs/siege/manifest.json');assert.equal(order.length,2);assert.match(order[0],/mods/);assert.match(order[1],/manifest\.json$/);
  assert.equal(JSON.parse(seen[1]).version,'1');assert.match(decodeURIComponent(order[0]),/hello world\.jar/);
 }finally{await fs.rm(temp,{recursive:true,force:true})}
});
test('rechaza destinos inseguros y codifica rutas',()=>{
 assert.throws(()=>remoteUrl('http://dav.example.org/',['a']));
 assert.equal(remoteUrl('https://dav.example.org/root/',['mods','a b.jar']).pathname,'/root/mods/a%20b.jar');
});

test('publica el feed JSON por WebDAV y devuelve su URL pública estable',async()=>{
 let seen;
 const result=await require('../src/remote-publisher.cjs').publishJsonRemote({endpoint:'https://dav.example/root/',publicBase:'https://cdn.example/ec/',username:'alex',password:'secret',data:{channels:[]},fetchImpl:async(url,options)=>{seen={url:String(url),options};return {status:201}}});
 assert.equal(seen.url,'https://dav.example/root/community-feed.json');assert.deepEqual(JSON.parse(seen.options.body.toString()),{channels:[]});assert.equal(result.url,'https://cdn.example/ec/community-feed.json');
});

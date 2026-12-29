const test=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs/promises');
const os=require('node:os');
const path=require('node:path');
const crypto=require('node:crypto');
const java=require('../src/java.cjs');

function entry(body){
  return {type:'file',downloads:{raw:{url:'https://example.invalid/java',size:Buffer.byteLength(body),sha1:crypto.createHash('sha1').update(body).digest('hex')}}};
}
test('instala Java y reutiliza los archivos existentes al reanudar',async t=>{
  const root=await fs.mkdtemp(path.join(os.tmpdir(),'eternal-java-test-'));
  t.after(()=>fs.rm(root,{recursive:true,force:true}));
  let downloads=0;
  const options={getManifest:async()=>({files:{'bin/java.exe':entry('java')}}),fetchFile:async()=>{downloads++;return new Response('java')}};
  const exe=await java.installManagedJava(root,'jre-legacy',options);
  assert.equal(await fs.readFile(exe,'utf8'),'java');
  assert.equal(await java.managedReady(root,'jre-legacy'),true);
  await java.installManagedJava(root,'jre-legacy',options);
  await fs.rm(path.join(java.javaDir(root,'jre-legacy'),'.eternal-ready.json'));
  await java.installManagedJava(root,'jre-legacy',options);
  assert.equal(downloads,1);
});
test('rechaza rutas inválidas y descargas incompletas',async t=>{
  const root=await fs.mkdtemp(path.join(os.tmpdir(),'eternal-java-test-'));
  t.after(()=>fs.rm(root,{recursive:true,force:true}));
  await assert.rejects(java.installManagedJava(root,'../other'));
  await assert.rejects(java.installManagedJava(root,'test',{getManifest:async()=>({files:{'bin/java.exe':entry('java'),'../outside':entry('x')}})}));
  await assert.rejects(java.installManagedJava(root,'test',{getManifest:async()=>({files:{'bin/java.exe':entry('java')}}),fetchFile:async()=>new Response('bad')}));
  assert.equal(await java.managedReady(root,'test'),false);
});
test('permite un ejecutable personalizado',()=>{
  assert.equal(java.selectedJava({javaMode:'custom',javaPath:'C:\\Java\\bin\\java.exe'},'root','test'),'C:\\Java\\bin\\java.exe');
});

const test=require('node:test'),assert=require('node:assert/strict'),fs=require('node:fs/promises'),os=require('node:os'),path=require('node:path');
const {OwnerVault}=require('../src/owner-vault.cjs');
function secure(){return {isEncryptionAvailable:()=>true,encryptString:s=>Buffer.from('protected:'+s),decryptString:b=>{const s=b.toString();if(!s.startsWith('protected:'))throw Error('bad');return s.slice(10)}}}
test('configura una frase, cierra la sesión y limita intentos',async()=>{
 const dir=await fs.mkdtemp(path.join(os.tmpdir(),'ec-owner-'));
 try{const v=new OwnerVault({file:path.join(dir,'vault.json'),safeStorage:secure()});await v.init();
  await assert.rejects(v.setup('short'));await v.setup('secure pass phrase');assert.equal(v.authenticated(),true);v.logout();assert.equal(v.authenticated(),false);
  await assert.rejects(v.login('wrong'));await v.login('secure pass phrase');assert.equal(v.authenticated(),true);
 }finally{await fs.rm(dir,{recursive:true,force:true})}
});
test('guarda las credenciales remotas cifradas y nunca las devuelve al renderer',async()=>{
 const dir=await fs.mkdtemp(path.join(os.tmpdir(),'ec-owner-'));
 try{const v=new OwnerVault({file:path.join(dir,'vault.json'),safeStorage:secure()});await v.init();await v.setup('secure pass phrase');
  const result=await v.saveRemote({endpoint:'https://dav.example.com/packs',publicBase:'https://cdn.example.com/packs',username:'alex',password:'secret'});
  assert.equal(result.endpoint,'https://dav.example.com/packs/');assert.equal(result.configured,true);
  assert.deepEqual(v.remote(),{provider:'webdav',endpoint:'https://dav.example.com/packs/',publicBase:'https://cdn.example.com/packs/',username:'alex',accessKeyId:'',bucket:'',region:'',configured:true});
  assert.equal(v.remoteCredentials().password,'secret');await assert.rejects(v.saveRemote({endpoint:'http://dav.example.com',username:'a',password:'b'}));
  const s3=await v.saveRemote({provider:'s3',endpoint:'https://account.r2.cloudflarestorage.com',publicBase:'https://assets.example/packs/',bucket:'eternal-modpacks',region:'auto',accessKeyId:'key-id',password:'s3-secret'});
  assert.equal(s3.provider,'s3');assert.equal(s3.configured,true);assert.equal(v.remoteCredentials().password,'s3-secret');assert.deepEqual(v.remote(),{provider:'s3',endpoint:'https://account.r2.cloudflarestorage.com/',publicBase:'https://assets.example/packs/',username:'',accessKeyId:'key-id',bucket:'eternal-modpacks',region:'auto',configured:true});
 }finally{await fs.rm(dir,{recursive:true,force:true})}
});

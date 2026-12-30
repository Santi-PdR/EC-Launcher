const fs=require('node:fs/promises'),crypto=require('node:crypto');
class OwnerVault{
 constructor({file,safeStorage,now=()=>Date.now()}){this.file=file;this.safeStorage=safeStorage;this.now=now;this.data={};this.failed=0;this.lockUntil=0;this.sessionUntil=0}
 async init(){try{this.data=JSON.parse(await fs.readFile(this.file,'utf8'))}catch(e){if(e.code!=='ENOENT')throw e;this.data={}}}
 async save(){await fs.mkdir(require('node:path').dirname(this.file),{recursive:true});let tmp=this.file+'.tmp';await fs.writeFile(tmp,JSON.stringify(this.data,null,2));await fs.rename(tmp,this.file)}
 ready(){return !!this.data.adminSecret}
 authenticated(){return this.sessionUntil>this.now()}
 require(){if(!this.authenticated())throw new Error('Desbloquea las herramientas del propietario.')}
 encrypt(value){if(!this.safeStorage.isEncryptionAvailable())throw new Error('El cifrado seguro de Windows no está disponible.');return this.safeStorage.encryptString(value).toString('base64')}
 decrypt(value){return this.safeStorage.decryptString(Buffer.from(value,'base64'))}
 async setup(password){
  if(this.ready())throw new Error('La clave del propietario ya está configurada.');
  if(typeof password!=='string'||password.length<12||password.length>256)throw new Error('Usa una frase de acceso de al menos 12 caracteres.');
  this.data.adminSecret=this.encrypt(password);await this.save();this.failed=0;this.sessionUntil=this.now()+15*60*1000;return true
 }
 async login(password){
  if(!this.ready())throw new Error('Configura primero una clave del propietario.');
  if(this.lockUntil>this.now())throw new Error('Demasiados intentos. Espera un minuto e inténtalo otra vez.');
  const expected=Buffer.from(this.decrypt(this.data.adminSecret)),actual=Buffer.from(String(password||''));
  const valid=expected.length===actual.length&&crypto.timingSafeEqual(expected,actual);
  if(!valid){this.failed++;if(this.failed>=5){this.failed=0;this.lockUntil=this.now()+60*1000}throw new Error('La frase de acceso no coincide.')}
  this.sessionUntil=this.now()+15*60*1000;return true
 }
 logout(){this.sessionUntil=0}
 remote(){
  this.require();const r=this.data.remote||{};
  return {endpoint:r.endpoint||'',publicBase:r.publicBase||'',username:r.username||'',configured:!!r.secret}
 }
 async saveRemote({endpoint,publicBase,username,password}){
  this.require();
  let url;try{url=new URL(endpoint)}catch{throw new Error('Escribe una URL válida de WebDAV.')}
  if(url.protocol!=='https:'||url.username||url.password||url.search||url.hash)throw new Error('El destino WebDAV debe usar HTTPS y no incluir credenciales ni parámetros.');
  if(!url.pathname.endsWith('/'))url.pathname+='/';
  let publicUrl;try{publicUrl=new URL(publicBase)}catch{throw new Error('Escribe la URL pública de manifiestos.')}
  if(publicUrl.protocol!=='https:'||publicUrl.username||publicUrl.password||publicUrl.search||publicUrl.hash)throw new Error('La URL pública debe usar HTTPS y no incluir credenciales ni parámetros.');
  if(!publicUrl.pathname.endsWith('/'))publicUrl.pathname+='/';
  if(typeof username!=='string'||!username||username.length>256)throw new Error('Escribe el usuario de WebDAV.');
  let secret=password;
  if(!secret&&this.data.remote?.secret)secret=this.decrypt(this.data.remote.secret);
  if(typeof secret!=='string'||!secret)throw new Error('Escribe la clave o el token de WebDAV.');
  this.data.remote={endpoint:url.href,publicBase:publicUrl.href,username,secret:this.encrypt(secret)};
  await this.save();return {endpoint:url.href,publicBase:publicUrl.href,username,configured:true}
 }
 remoteCredentials(){this.require();const r=this.data.remote;if(!r?.secret)throw new Error('Configura el destino WebDAV.');return {endpoint:r.endpoint,publicBase:r.publicBase,username:r.username,password:this.decrypt(r.secret)}}
}
module.exports={OwnerVault};

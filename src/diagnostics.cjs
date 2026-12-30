const fs=require('node:fs/promises');
const sync=require('node:fs');
const path=require('node:path');
const crypto=require('node:crypto');
const packs=require('./packs.cjs');
function logDir(settings,id){return path.join(path.dirname(packs.instanceDir(settings,id)),'eternal-logs')}
async function attach(proc,settings,id){
 const dir=logDir(settings,id);await fs.mkdir(dir,{recursive:true});
 const file=path.join(dir,new Date().toISOString().replace(/[:.]/g,'-')+'-'+crypto.randomUUID().slice(0,8)+'.log');
 const out=sync.createWriteStream(file);
 out.on('error',e=>console.warn('No se pudo guardar el registro de sesión:',e.message));
 proc.stdout?.pipe(out,{end:false});proc.stderr?.pipe(out,{end:false});
 proc.once('close',code=>{if(!out.destroyed){out.write('\nCódigo de salida: '+code+'\n');out.end()}});
}
async function tail(file,limit=2*1024*1024){
 try{
  const f=await fs.open(file,'r');
  try{const st=await f.stat(),n=Math.min(limit,st.size),b=Buffer.alloc(n);await f.read(b,0,n,st.size-n);return b.toString('utf8')}finally{await f.close()}
 }catch(e){if(e.code==='ENOENT')return '';throw e}
}
async function latest(dir,pattern){
 let entries;try{entries=await fs.readdir(dir,{withFileTypes:true})}catch(e){if(e.code==='ENOENT')return null;throw e}
 const files=[];
 for(const e of entries)if(e.isFile()&&pattern.test(e.name)){const f=path.join(dir,e.name);files.push({file:f,time:(await fs.stat(f)).mtimeMs})}
 return files.sort((a,b)=>b.time-a.time)[0]?.file||null;
}
async function collect(settings,id,version){
 const root=packs.instanceDir(settings,id);
 const sources=[['Sesión del launcher',await latest(logDir(settings,id),/\.log$/i)],
  ['Minecraft latest.log',path.join(root,'logs','latest.log')],
  ['Último informe de cierre',await latest(path.join(root,'crash-reports'),/\.txt$/i)]];
 let text='Eternal Craft Launcher '+version+'\nExperiencia: '+id+'\nExportado: '+new Date().toISOString()+'\n';
 for(const [label,file] of sources){if(!file)continue;const content=await tail(file);if(content)text+='\n===== '+label+' =====\n'+content+'\n'}
 return text;
}
module.exports={attach,collect,tail};

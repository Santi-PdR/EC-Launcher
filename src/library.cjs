const fs=require('node:fs/promises');
const path=require('node:path');
const crypto=require('node:crypto');
const {pathToFileURL}=require('node:url');
const packs=require('./packs.cjs');
const imageExt=/\.(png|jpe?g|webp)$/i,videoExt=/\.(mp4|webm|mov)$/i;
async function listMedia(settings){
  const list=[];
  for(const id of packs.ids){
    if(!settings.instances?.[id])continue;
    const root=packs.instanceDir(settings,id);
    const folders=[path.join(root,'screenshots'),path.join(root,'eternal-media'),...(settings.mediaFolders?.[id]||[])];
    for(const folder of [...new Set(folders)]){
      let entries;try{entries=await fs.readdir(folder,{withFileTypes:true})}catch(e){if(e.code==='ENOENT')continue;throw e}
      for(const entry of entries){
        if(!entry.isFile()||(!imageExt.test(entry.name)&&!videoExt.test(entry.name)))continue;
        const file=path.join(folder,entry.name),stat=await fs.stat(file);
        list.push({file,url:pathToFileURL(file).href,experience:id,name:entry.name,kind:videoExt.test(entry.name)?'video':'image',date:stat.mtimeMs});
      }
    }
  }
  return list.sort((a,b)=>b.date-a.date).slice(0,2000);
}
async function importMedia(settings,id,files){
  const dest=path.join(packs.instanceDir(settings,id),'eternal-media');
  await fs.mkdir(dest,{recursive:true});
  let count=0;
  for(const file of files){
    const ext=path.extname(file);
    if(!imageExt.test(ext)&&!videoExt.test(ext))continue;
    const base=path.basename(file,ext);
    await fs.copyFile(file,path.join(dest,base+'-'+crypto.randomUUID().slice(0,8)+ext),require('node:fs').constants.COPYFILE_EXCL);count++;
  }
  return count;
}
async function clipboardImage(settings,id,data){
  const dest=path.join(packs.instanceDir(settings,id),'eternal-media');
  await fs.mkdir(dest,{recursive:true});
  await fs.writeFile(path.join(dest,'clipboard-'+Date.now()+'-'+crypto.randomUUID().slice(0,8)+'.png'),data);
  return 1;
}
function validateSkin(data){
  if(data.length<33||data.length>1048576||!data.subarray(0,8).equals(Buffer.from([137,80,78,71,13,10,26,10]))||data.toString('ascii',12,16)!=='IHDR')throw new Error('Selecciona una skin PNG válida.');
  const width=data.readUInt32BE(16),height=data.readUInt32BE(20);
  if(width!==64||![32,64].includes(height))throw new Error('La skin debe medir 64 × 64 o 64 × 32 píxeles.');
  return data;
}
async function readSkin(dir){
  try{return 'data:image/png;base64,'+(await fs.readFile(path.join(dir,'preview-skin.png'))).toString('base64')}catch(e){if(e.code==='ENOENT')return '';throw e}
}
async function saveSkin(dir,file){
  const data=validateSkin(await fs.readFile(file));
  await fs.mkdir(dir,{recursive:true});await fs.writeFile(path.join(dir,'preview-skin.png'),data);return readSkin(dir);
}
function performance(settings,id){
  const p=settings.performance?.[id]||{};
  const presets={balanced:{memory:4096,width:1280,height:720},quality:{memory:6144,width:1920,height:1080},light:{memory:2048,width:960,height:540}};
  const base=presets[p.preset]||{memory:Number(settings.memory)||4096,width:1280,height:720};
  const clamp=(v,min,max,fallback)=>Number.isSafeInteger(Number(v))&&Number(v)>=min&&Number(v)<=max?Number(v):fallback;
  return {memory:clamp(p.memory,1024,65536,base.memory),width:clamp(p.width,640,7680,base.width),height:clamp(p.height,480,4320,base.height)};
}
function createStats(file){
  let pending=Promise.resolve(),active=new Map();
  const account=name=>String(name||'').toLowerCase();
  async function read(name){
    await pending.catch(()=>{});
    let data={};try{data=JSON.parse(await fs.readFile(file,'utf8'))}catch(e){if(e.code!=='ENOENT')throw e}
    const key=account(name),result=JSON.parse(JSON.stringify(data.profiles?.[key]||{}));
    for(const entry of active.values()){
      if(entry.account!==key)continue;
      const row=result[entry.id]??={milliseconds:0,sessions:0};row.milliseconds+=Date.now()-entry.start;row.sessions++;row.lastPlayed=new Date(entry.start).toISOString();
    }
    return result;
  }
  function track(id,proc,name){
    const key=Symbol(),start=Date.now(),profile=account(name);active.set(key,{id,start,account:profile});
    proc.once('close',()=>{
      if(!active.has(key))return;
      active.delete(key);const duration=Math.max(0,Date.now()-start);
      pending=pending.catch(()=>{}).then(async()=>{
        let data={};try{data=JSON.parse(await fs.readFile(file,'utf8'))}catch(e){if(e.code!=='ENOENT')throw e}
        data.profiles??={};const rows=data.profiles[profile]??={};
        const row=rows[id]??={milliseconds:0,sessions:0};row.milliseconds+=duration;row.sessions++;row.lastPlayed=new Date(start).toISOString();
        await fs.mkdir(path.dirname(file),{recursive:true});await fs.writeFile(file,JSON.stringify(data));
      });pending.catch(e=>console.warn('No se pudieron guardar las estadísticas',e.message));
    });
  }
  return {read,track};
}
module.exports={listMedia,importMedia,clipboardImage,validateSkin,readSkin,saveSkin,performance,createStats};

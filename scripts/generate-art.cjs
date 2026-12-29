// Prepare credited background images for the desktop application.
const fs=require('node:fs/promises');
const path=require('node:path');
const crypto=require('node:crypto');
const sources=require('./background-sources.json');
const dir=path.join(__dirname,'..','assets','backgrounds');
function format(b){
  if(b.length>12&&b.toString('ascii',0,4)==='RIFF'&&b.toString('ascii',8,12)==='WEBP')return 'webp';
  if(b.length>8&&b.subarray(0,8).equals(Buffer.from([137,80,78,71,13,10,26,10])))return 'png';
  if(b.length>3&&b[0]===255&&b[1]===216&&b[2]===255)return 'jpg';
  return '';
}
async function download(entry){
  for(const ext of ['webp','jpg','png']){
    try{const b=await fs.readFile(path.join(dir,entry.id+'.'+ext));if(format(b)===ext)return {entry,file:entry.id+'.'+ext,bytes:b}}catch(e){if(e.code!=='ENOENT')throw e}
  }
  let response=await fetch(entry.url,{signal:AbortSignal.timeout(18000)});
  if(!response.ok&&entry.fallbackUrl)response=await fetch(entry.fallbackUrl,{signal:AbortSignal.timeout(18000)});
  if(!response.ok)throw new Error('HTTP '+response.status);
  const bytes=Buffer.from(await response.arrayBuffer()),ext=format(bytes);
  if(!ext||bytes.length<1024||bytes.length>20*1024*1024)throw new Error('Formato de imagen no válido');
  const file=entry.id+'.'+ext;
  await fs.writeFile(path.join(dir,file),bytes);return {entry,file,bytes};
}
async function extraModImages(){
  const result=[];
  for(const [slug,prefix] of [['the-midnight-lurker','lurker'],['the-man-from-the-fog-fabric','man-fog'],['cave-dweller-fabric','cave']]){
    try{
      const response=await fetch('https://api.modrinth.com/v2/project/'+slug,{signal:AbortSignal.timeout(12000)});
      if(!response.ok)continue;
      const p=await response.json(),license=p.license?.id;
      if(!['MIT','CC-BY-4.0','CC-BY-NC-SA-4.0','Apache-2.0','GPL-3.0-only'].includes(license))continue;
      for(const [i,g] of (p.gallery||[]).slice(0,3).entries()){
        if(!g.raw_url)continue;
        result.push({id:'jobs-'+prefix+'-'+(i+1),experience:'jobs',label:p.title+' · '+(g.title||'Imagen '+(i+1)),url:g.raw_url,source:'https://modrinth.com/project/'+p.id,credit:p.title+' · Modrinth · '+license});
      }
    }catch(e){console.warn('Galería opcional no disponible: '+slug)}
  }
  return result;
}
async function prepare(){
  await fs.mkdir(dir,{recursive:true});
  const entries=[...sources,...await extraModImages()],results=new Array(entries.length);
  let next=0;
  async function worker(){
    while(next<entries.length){
      const i=next++,entry=entries[i];
      try{results[i]=await download(entry);console.log('Fondo preparado: '+entry.id)}
      catch(e){console.warn('Fondo omitido: '+entry.id+' · '+e.message)}
    }
  }
  await Promise.all(Array.from({length:4},worker));
  const seen=new Set(),catalog=[];
  for(const result of results){
    if(!result)continue;
    const digest=crypto.createHash('sha256').update(result.bytes).digest('hex');
    if(seen.has(digest))continue;
    seen.add(digest);
    const {id,experience,label,source,credit}=result.entry;
    catalog.push({id,experience,label,source,credit,file:result.file});
  }
  for(const [id,min] of [['siege',4],['jobs',3],['ghouls',1],['eternal',1]]){
    const count=catalog.filter(x=>x.experience===id).length;
    console.log('Fondos '+id+': '+count);
    if(count<min)throw new Error('Fondos insuficientes para '+id);
  }
  await fs.writeFile(path.join(dir,'catalog.js'),'window.EC_BACKGROUNDS='+JSON.stringify(catalog)+';\n');
  require('./generate-icon.cjs');
}
module.exports=prepare();
if(require.main===module)module.exports.catch(e=>{console.error(e.message);process.exitCode=1});

// Backgrounds are retrieved from their credited sources during preparation.
const fs=require('node:fs/promises');
const path=require('node:path');
const sources=require('./background-sources.json');
const dir=path.join(__dirname,'..','assets','backgrounds');
const sleep=ms=>new Promise(resolve=>setTimeout(resolve,ms));
function matches(name,b){
  if(name.endsWith('.webp'))return b.length>12&&b.toString('ascii',0,4)==='RIFF'&&b.toString('ascii',8,12)==='WEBP';
  if(name.endsWith('.png'))return b.length>8&&b.subarray(0,8).equals(Buffer.from([137,80,78,71,13,10,26,10]));
  return b.length>3&&b[0]===255&&b[1]===216&&b[2]===255;
}
async function prepare(){
  await fs.mkdir(dir,{recursive:true});
  for(const [name,source] of Object.entries(sources)){
    const file=path.join(dir,name);
    try{const cached=await fs.readFile(file);if(matches(name,cached))continue}catch(e){if(e.code!=='ENOENT')throw e}
    let error;
    for(let attempt=0;attempt<3;attempt++){
      try{
        const response=await fetch(source.url,{signal:AbortSignal.timeout(30000)});
        if(!response.ok)throw new Error('HTTP '+response.status);
        const bytes=Buffer.from(await response.arrayBuffer());
        if(bytes.length<1024||bytes.length>20*1024*1024||!matches(name,bytes))throw new Error('Formato de imagen inesperado');
        await fs.writeFile(file,bytes);console.log('Fondo preparado: '+name);error=null;break;
      }catch(e){error=e;if(attempt<2)await sleep(1000*(attempt+1))}
    }
    if(error)throw new Error('No se pudo obtener '+name+': '+error.message);
  }
  require('./generate-icon.cjs');
}
module.exports=prepare();
if(require.main===module)module.exports.catch(e=>{console.error(e.message);process.exitCode=1});

const fs=require('node:fs/promises'),sharp=require('sharp');
const old=JSON.parse(require('node:fs').readFileSync('scripts/rotation-old.json','utf8'));
async function get(url){let r=await fetch(url,{signal:AbortSignal.timeout(30000)});if(!r.ok)throw Error('HTTP '+r.status);return Buffer.from(await r.arrayBuffer())}
(async()=>{
 const place=8657806289,source='https://www.roblox.com/games/'+place+'/Dummies-vs-Noobs';
 const universe=JSON.parse((await get('https://apis.roblox.com/universes/v1/places/'+place+'/universe')).toString()).universeId;
 console.log('DvN universe '+universe);
 let data=JSON.parse((await get('https://thumbnails.roblox.com/v1/games/multiget/thumbnails?universeIds='+universe+'&countPerUniverse=20&defaults=true&size=768x432&format=Webp&isCircular=false')).toString());
 const prints=[];async function fp(b){return sharp(b).resize(16,9,{fit:'fill'}).greyscale().raw().toBuffer()}
 for(const c of old){try{prints.push(await fp(await fs.readFile('assets/covers/'+c.file)))}catch{}}
 const dir='artifacts/dvn';await fs.mkdir(dir,{recursive:true});let catalog=[],n=0;
 for(let t of data.data?.[0]?.thumbnails||[]){
  if(t.state!=='Completed'||!t.imageUrl)continue;
  try{
   let jpg=await sharp(await get(t.imageUrl)).resize(1280,720,{fit:'inside',withoutEnlargement:true}).jpeg({quality:78,mozjpeg:true}).toBuffer(),f=await fp(jpg);
   if(prints.some(v=>v.length===f.length&&v.reduce((a,x,i)=>a+Math.abs(x-f[i]),0)/f.length<5))continue;
   prints.push(f);n++;let id='dvn-official-'+n,file=id+'.jpg',label='DvN · Escena '+(n+4);
   await fs.writeFile(dir+'/'+file,jpg);catalog.push({id,experience:'siege',label,file,source,credit:label});
  }catch(e){console.log('IMAGE_MISSING '+e.message)}
 }
 console.log('EC_META|'+Buffer.from(JSON.stringify(catalog)).toString('base64'));
 for(const c of catalog){let b=(await fs.readFile(dir+'/'+c.file)).toString('base64');for(let i=0;i<b.length;i+=400)console.log('EC_ART|'+c.id+'|'+b.slice(i,i+400))}
})().catch(e=>{console.error(e);process.exitCode=1});

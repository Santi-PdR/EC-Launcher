const fs=require('node:fs/promises'),sharp=require('sharp'),crypto=require('node:crypto');
const old=JSON.parse(require('node:fs').readFileSync('scripts/rotation-old.json','utf8'));
const candidates=[];
const roblox=(experience,id,place,universe)=>({experience,id,place,universe});
async function get(url){let r=await fetch(url,{signal:AbortSignal.timeout(30000)});if(!r.ok)throw Error('HTTP '+r.status);return Buffer.from(await r.arrayBuffer())}
(async()=>{
 for(const g of [roblox('siege','dvn',8657806289,4342047058),roblox('ghouls','gb',12334109280,0)]){
  try{
   if(!g.universe)g.universe=JSON.parse((await get('https://apis.roblox.com/universes/v1/places/'+g.place+'/universe')).toString()).universeId;
   let data=JSON.parse((await get('https://thumbnails.roblox.com/v1/games/multiget/thumbnails?universeIds='+g.universe+'&countPerUniverse=20&defaults=true&size=768x432&format=Webp&isCircular=false')).toString());
   let n=0;for(let t of data.data?.[0]?.thumbnails||[]){if(t.state!=='Completed'||!t.imageUrl)continue;n++;candidates.push({id:g.id+'-scene-'+n,experience:g.experience,label:(g.id==='dvn'?'DvN':'Guts & Blackpowder')+' · Escena '+n,url:t.imageUrl,source:'https://www.roblox.com/games/'+g.place})}
  }catch(e){console.log('GAME_MISSING '+g.id+' '+e.message)}
 }
 for(const [id,app,label] of [['jobs-complex',1942120,'The Complex'],['jobs-backrooms-2',1825160,'The Backrooms'],['jobs-complex-hero',1942120,'The Complex · Hero']]){
  candidates.push({id,experience:'jobs',label,url:'https://cdn.akamai.steamstatic.com/steam/apps/'+app+'/'+(id.endsWith('hero')?'library_hero.jpg':'header.jpg'),source:'https://store.steampowered.com/app/'+app+'/'})
 }
 for(const [id,slug,label] of [['eternal-garden','the-garden-awakens-is-here','The Garden Awakens'],['eternal-nether','the-nether-update-out-today-java','The Nether Update'],['eternal-deep','the-wild-update-is-here','The Wild Update'],['eternal-ocean','the-update-aquatic-is-out-on-java','Update Aquatic'],['eternal-village','village---pillage-out-on-java','Village & Pillage']]){
  try{
   let source='https://www.minecraft.net/en-us/article/'+slug,html=(await get(source)).toString();
   let tags=html.match(/<meta[^>]+>/gi)||[],tag=tags.find(t=>/(?:property|name)=["']og:image["']/i.test(t));
   let url=tag?.match(/content=["']([^"']+)["']/i)?.[1]?.replaceAll('&amp;','&');
   if(url)candidates.push({id,experience:'eternal',label,url:new URL(url,source).href,source});
  }catch(e){console.log('ARTICLE_MISSING '+id+' '+e.message)}
 }
 const fingerprints=[];
 async function fingerprint(b){return await sharp(b).resize(16,9,{fit:'fill'}).greyscale().raw().toBuffer()}
 for(const c of old){try{fingerprints.push(await fingerprint(await fs.readFile('assets/covers/'+c.file)))}catch{}}
 const dir='artifacts/rotation';await fs.mkdir(dir,{recursive:true});let catalog=[],counts={};
 for(const c of candidates){
  try{
   let cap={siege:7,ghouls:7,jobs:4,eternal:4}[c.experience];if((counts[c.experience]||0)>=cap)continue;
   let jpg=await sharp(await get(c.url)).resize(1280,720,{fit:'inside',withoutEnlargement:true}).jpeg({quality:78,mozjpeg:true}).toBuffer();
   let f=await fingerprint(jpg);if(fingerprints.some(v=>v.length===f.length&&v.reduce((a,x,i)=>a+Math.abs(x-f[i]),0)/f.length<5))continue;
   fingerprints.push(f);counts[c.experience]=(counts[c.experience]||0)+1;
   await fs.writeFile(dir+'/'+c.id+'.jpg',jpg);
   catalog.push({id:c.id,experience:c.experience,label:c.label,file:c.id+'.jpg',source:c.source,credit:c.label});
  }catch(e){console.log('COVER_MISSING '+c.id+' '+e.message)}
 }
 console.log('EC_META|'+Buffer.from(JSON.stringify(catalog)).toString('base64'));
 for(const f of catalog){let b=(await fs.readFile(dir+'/'+f.file)).toString('base64');for(let i=0;i<b.length;i+=400)console.log('EC_ART|'+f.id+'|'+b.slice(i,i+400))}
 if(!catalog.length)throw Error('No hay portadas nuevas');
})().catch(e=>{console.error(e);process.exitCode=1});

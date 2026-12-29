const fs=require('node:fs/promises'),sharp=require('sharp');
const old=JSON.parse(require('node:fs').readFileSync('scripts/rotation-old.json','utf8'));
async function get(url){let r=await fetch(url,{signal:AbortSignal.timeout(25000),headers:{'User-Agent':'EternalCraftLauncherArtReview/1.0'}});if(!r.ok)throw Error('HTTP '+r.status);return Buffer.from(await r.arrayBuffer())}
(async()=>{
 let candidates=[];
 try{
  let api='https://gbp.miraheze.org/w/api.php?action=query&titles=San_Sebastian%7CVardohus_Fortress%7CLeipzig%7CKaub%7CLa_Haye_Sainte%7CBerezina%7CTyrolean_Village%7CHougoumont%7CRoscoff%7CCatacombes_de_Paris&prop=images&imlimit=500&format=json';
  let d=JSON.parse((await get(api)).toString()),files=[];
  for(let p of Object.values(d.query?.pages||{}))for(let i of p.images||[])if(/art|load|poster|map/i.test(i.title))files.push(i.title);
  for(let i=0;i<files.length;i+=30){
   let url='https://gbp.miraheze.org/w/api.php?action=query&prop=imageinfo&iiprop=url&format=json&titles='+encodeURIComponent(files.slice(i,i+30).join('|'));
   let q=JSON.parse((await get(url)).toString());for(let p of Object.values(q.query?.pages||{}))if(p.imageinfo?.[0]?.url)candidates.push({experience:'ghouls',label:p.title.replace(/^File:/,'').replace(/\.[^.]+$/,''),url:p.imageinfo[0].url,source:'https://gbp.miraheze.org/wiki/'+encodeURIComponent(p.title.replace(/^File:/,'File:'))});
  }
 }catch(e){console.log('WIKI_MISSING '+e.message)}
 for(const [slug,label] of [['key-art-update','Minecraft Key Art'],['the-garden-awakens-is-here','Garden Awakens'],['village---pillage-out-java-','Village & Pillage'],['craft-your-own-adventure--wild-tales','Wild Tales']]){
  try{
   let source='https://www.minecraft.net/en-us/article/'+slug,html=(await get(source)).toString();
   let urls=(html.match(/https?:\/\/[^"'\s<>]+?\.(?:jpg|jpeg|png|webp)/gi)||[]).map(x=>x.replaceAll('&amp;','&'));
   for(let url of [...new Set(urls)])if(/key.art|wallpaper|collection.carousel/i.test(url)&&!/logo|icon|thumbnail/i.test(url)){
    candidates.push({experience:'eternal',label,source,url:new URL(url,source).href});
   }
  }catch(e){console.log('ARTICLE_MISSING '+slug+' '+e.message)}
 }
 try{
  let source='https://steamcommunity.com/sharedfiles/filedetails/?id=2905414342',html=(await get(source)).toString();
  let urls=[...html.matchAll(/https?:\/\/images\.steamusercontent\.com\/ugc\/[^"'\s<>]+/gi)].map(x=>x[0].replaceAll('&amp;','&'));
  for(let url of [...new Set(urls)].slice(0,12))candidates.push({experience:'ghouls',label:'Left 4 Dead 2 · Campaña',url,source});
 }catch(e){console.log('GUIDE_MISSING '+e.message)}
 const prints=[];async function fp(b){return sharp(b).resize(16,9,{fit:'fill'}).greyscale().raw().toBuffer()}
 for(const c of old){try{prints.push(await fp(await fs.readFile('assets/covers/'+c.file)))}catch{}}
 const dir='artifacts/rotation2';await fs.mkdir(dir,{recursive:true});let catalog=[],counts={};
 for(const c of candidates){
  if((counts[c.experience]||0)>=5)continue;
  try{
   let b=await get(c.url),m=await sharp(b).metadata();if(m.width<600||m.width/m.height<1.15)continue;
   let jpg=await sharp(b).resize(1280,720,{fit:'inside',withoutEnlargement:true}).jpeg({quality:78,mozjpeg:true}).toBuffer(),f=await fp(jpg);
   if(prints.some(v=>v.length===f.length&&v.reduce((a,x,i)=>a+Math.abs(x-f[i]),0)/f.length<5))continue;
   prints.push(f);counts[c.experience]=(counts[c.experience]||0)+1;
   let id=c.experience+'-extra-'+counts[c.experience],file=id+'.jpg';await fs.writeFile(dir+'/'+file,jpg);catalog.push({id,experience:c.experience,label:c.label,file,source:c.source,credit:c.label});
  }catch{}
 }
 console.log('EC_META|'+Buffer.from(JSON.stringify(catalog)).toString('base64'));
 for(const c of catalog){let b=(await fs.readFile(dir+'/'+c.file)).toString('base64');for(let i=0;i<b.length;i+=400)console.log('EC_ART|'+c.id+'|'+b.slice(i,i+400))}
})().catch(e=>{console.error(e);process.exitCode=1});

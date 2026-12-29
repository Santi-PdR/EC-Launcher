const fs=require('node:fs/promises'),crypto=require('node:crypto'),sharp=require('sharp');
const sources=[
 ['siege-main','siege','DvN · Portada','repo:assets/covers/siege.jpg','https://www.roblox.com/games/8657806289/Dummies-vs-Noobs'],
 ['siege-anniversary','siege','DvN · Aniversario','https://tr.rbxcdn.com/180DAY-09cf45077d71f27d4641ef13f372065a/768/432/Image/Webp/noFilter','https://www.roblox.com/games/8657806289/Dummies-vs-Noobs'],
 ['siege-current','siege','DvN · Miniatura','https://tr.rbxcdn.com/180DAY-6a17ee5959013e267311573792301e04/768/432/Image/Webp/noFilter','https://www.roblox.com/games/8657806289/Dummies-vs-Noobs'],
 ['siege-card','siege','DvN · Ficha','https://tr.rbxcdn.com/180DAY-77e316e611d421353fe0fed777690bd6/500/280/Image/Jpeg/noFilter','https://www.roblox.com/games/8657806289/Dummies-vs-Noobs'],
 ['ghouls-gb','ghouls','Guts & Blackpowder','repo:assets/covers/ghouls.jpg','https://www.sportskeeda.com/roblox-news/5-best-classes-guts-blackpowder'],
 ['ghouls-l4d2-capsule','ghouls','Left 4 Dead 2 · Portada','https://cdn.akamai.steamstatic.com/steam/apps/550/capsule_616x353.jpg','https://store.steampowered.com/app/550/Left_4_Dead_2/'],
 ['ghouls-l4d2','ghouls','Left 4 Dead 2','https://cdn.akamai.steamstatic.com/steam/apps/550/header.jpg','https://store.steampowered.com/app/550/Left_4_Dead_2/'],
 ['ghouls-l4d2-hero','ghouls','Left 4 Dead 2 · Hero','https://cdn.akamai.steamstatic.com/steam/apps/550/library_hero.jpg','https://store.steampowered.com/app/550/Left_4_Dead_2/'],
 ['jobs-backrooms','jobs','Dimensión · Laberinto','https://cdn.akamai.steamstatic.com/steam/apps/1943950/header.jpg','https://store.steampowered.com/app/1943950/Escape_the_Backrooms/'],
 ['jobs-escape','jobs','Dimensión · Escape','https://xforgeassets002.xboxlive.com/pf-title-b63a0803d3653643-20ca2/a2eab870-682a-4f79-bb6a-fc9e169e0164/thebackrooms_thumbnail_0.jpg','https://www.minecraft.net/en-us/marketplace/pdp/razzleberries/the-backrooms/9bc84c95-a1a6-4f43-8cec-82cab9bdc289'],
 ['jobs-depths','jobs','Dimensión · Profundidad','https://cdn.akamai.steamstatic.com/steam/apps/1943950/library_hero.jpg','https://store.steampowered.com/app/1943950/Escape_the_Backrooms/'],
 ['eternal-trails','eternal','Trails & Tales','https://www.minecraft.net/content/dam/minecraftnet/games/minecraft/key-art/Vanilla-PMP_Collection-Carousel-0_Trails-and-Tales_1280x768.jpg','https://www.minecraft.net/en-us/about-minecraft'],
 ['eternal-caves','eternal','Caves & Cliffs','https://www.minecraft.net/content/dam/minecraftnet/games/minecraft/key-art/Vanilla-PMP_Collection-Carousel-0_Caves-and-Cliffs_1280x768.jpg','https://www.minecraft.net/en-us/about-minecraft'],
 ['eternal-wild','eternal','The Wild Update','https://cdn.neowin.com/news/images/uploaded/2022/05/1653582497_ftsv3nlwqaeffxj.jpg','https://www.neowin.com/news/minecraft-the-wild-update-comes-out-on-june-7/']
];
async function read(url){
 if(url.startsWith('repo:'))return fs.readFile(url.slice(5));
 let r=await fetch(url,{signal:AbortSignal.timeout(35000)});if(!r.ok)throw Error('HTTP '+r.status);return Buffer.from(await r.arrayBuffer());
}
(async()=>{
 try{
  const r=await fetch('https://thumbnails.roblox.com/v1/games/multiget/thumbnails?universeIds=4342047058&countPerUniverse=10&defaults=true&size=768x432&format=Webp&isCircular=false',{signal:AbortSignal.timeout(15000)});
  if(r.ok){const data=await r.json();const thumbs=data.data?.[0]?.thumbnails||[];let n=0;for(const t of thumbs){if(t.imageUrl&&t.state==='Completed'&&n<3){n++;sources.push(['ghouls-gb-'+n,'ghouls','Guts & Blackpowder · '+n,t.imageUrl,'https://www.roblox.com/games/12334109280/Guts-Blackpowder'])}}}
 }catch(e){console.log('Roblox thumbnails unavailable '+e.message)}
 const dir='artifacts/covers';await fs.mkdir(dir,{recursive:true});const catalog=[],seen=new Set();
 for(const [id,experience,label,url,source] of sources){
  try{
   let b=await read(url),jpg=await sharp(b).resize(1440,810,{fit:'inside',withoutEnlargement:true}).jpeg({quality:80,mozjpeg:true}).toBuffer();
   let hash=crypto.createHash('sha256').update(jpg).digest('hex');if(seen.has(hash))continue;seen.add(hash);
   await fs.writeFile(dir+'/'+id+'.jpg',jpg);catalog.push({id,experience,label,file:id+'.jpg',source,credit:label});
  }catch(e){console.log('COVER_MISSING '+id+' '+e.message)}
 }
 for(const [id,min] of [['siege',3],['ghouls',3],['jobs',2],['eternal',2]]){
  if(catalog.filter(x=>x.experience===id).length<min)throw Error('Faltan portadas '+id);
 }
 console.log('EC_META|'+Buffer.from(JSON.stringify(catalog)).toString('base64'));
 for(const f of catalog){
  let b=(await fs.readFile(dir+'/'+f.file)).toString('base64');
  for(let i=0;i<b.length;i+=200)console.log('EC_ART|'+f.id+'|'+b.slice(i,i+200));
 }
})().catch(e=>{console.error(e);process.exitCode=1});

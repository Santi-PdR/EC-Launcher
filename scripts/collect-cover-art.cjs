const fs=require('node:fs/promises');
const path=require('node:path');
const sharp=require('sharp');
const AdmZip=require('adm-zip');
const out=path.join('artifacts','cover-art');
async function get(url){
  const r=await fetch(url,{signal:AbortSignal.timeout(30000)});
  if(!r.ok)throw Error(url+' HTTP '+r.status);
  return Buffer.from(await r.arrayBuffer());
}
async function json(url){return JSON.parse((await get(url)).toString())}
async function image(name,urls){
  for(const url of urls)try{
    const b=await get(url);
    await sharp(b).resize(1200,675,{fit:'cover'}).jpeg({quality:87,mozjpeg:true}).toFile(path.join(out,name+'.jpg'));
    console.log('COVER_SOURCE '+name+' '+url);return;
  }catch(e){console.log('Source unavailable '+name+' '+e.message)}
  throw Error('No se pudo obtener '+name);
}
async function main(){
  await fs.mkdir(out,{recursive:true});
  await image('siege',['https://tr.rbxcdn.com/180DAY-436fbbe5a341fdb4293653da659ebe0a/768/432/Image/Webp/noFilter']);
  await image('ghouls',['https://staticg.sportskeeda.com/editor/2024/05/14bd5-17158893506852-1920.jpg','https://static.tvtropes.org/pmwiki/pub/images/guts_and_blackpowder.jpg']);
  let project;
  for(const slug of ['the-man-from-the-fog','the-man-from-the-fog-fabric','cave-dweller-fabric']){
    try{project=await json('https://api.modrinth.com/v2/project/'+slug);if(project.icon_url)break}catch{}
  }
  if(!project?.icon_url)throw Error('No se encontró el arte de JOBS');
  await image('jobs',[project.icon_url]);
  const versions=await json('https://piston-meta.mojang.com/mc/game/version_manifest_v2.json');
  const meta=await json(versions.versions.find(v=>v.id==='1.20.1').url);
  const jar=new AdmZip(await get(meta.downloads.client.url));
  const entry=jar.getEntry('assets/minecraft/textures/entity/player/wide/steve.png')||
    jar.getEntry('assets/minecraft/textures/entity/steve.png');
  if(!entry)throw Error('No se encontró Steve en los recursos de Minecraft');
  await fs.writeFile(path.join(out,'steve.png'),entry.getData());
  for(const name of ['siege.jpg','ghouls.jpg','jobs.jpg','steve.png']){
    const data=(await fs.readFile(path.join(out,name))).toString('base64');
    for(let i=0;i<data.length;i+=120)console.log('EC_ART|'+name+'|'+data.slice(i,i+120));
  }
}
main().catch(e=>{console.error(e);process.exitCode=1});

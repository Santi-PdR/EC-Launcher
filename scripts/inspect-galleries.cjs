const pages={
  robloxdb:'https://robloxdb.com/all-games/game/3794',
  namu:'https://www.namu.moe/w/Dummies%20vs%20Noobs',
  roblox:'https://www.roblox.com/games/8657806289/Dummies-vs-Noobs',
  'roblox-thumbnails':'https://thumbnails.roblox.com/v1/games/3293525400/thumbnails?size=768x432&format=Webp&isCircular=false',
  'modrinth-knocker':'https://api.modrinth.com/v2/project/the-knocker',
  'modrinth-fog':'https://api.modrinth.com/v2/project/from-the-fog',
  'modrinth-cave':'https://api.modrinth.com/v2/project/cave-dweller'
};
(async()=>{
  for(const [name,url] of Object.entries(pages)){
    try{
      const r=await fetch(url,{signal:AbortSignal.timeout(20000)});console.log('PAGE',name,r.status);
      if(!r.ok)continue;
      if(name.startsWith('modrinth')){
        const p=await r.json();console.log('GALLERY',name,JSON.stringify(p.gallery?.map(x=>({url:x.url,title:x.title}))));continue;
      }
      if(name==='roblox-thumbnails'){console.log('THUMBNAILS',JSON.stringify(await r.json()));continue}
      const html=(await r.text()).replaceAll('\\/','/').replaceAll('&amp;','&');
      const images=[...html.matchAll(/<img\b[^>]*>/gi)].map(m=>m[0].slice(0,700));
      console.log('IMAGES',name,JSON.stringify(images.slice(0,35)));
      const cdn=[...new Set(html.match(/https?:\/\/[^"'\s<>\\]*?(?:rbxcdn\.com|wikia\.nocookie\.net|namu\.la)[^"'\s<>\\]*/gi)||[])];
      console.log('CDN',name,JSON.stringify(cdn.slice(0,45)));
    }catch(e){console.log('ERROR',name,e.message)}
  }
})();

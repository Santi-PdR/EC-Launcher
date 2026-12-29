(async()=>{
  const pages={
    'dev-17':'https://devforum.roblox.com/t/1769629.json',
    'dev-18':'https://devforum.roblox.com/t/1802446.json',
    'dev-19':'https://devforum.roblox.com/t/2044381.json',
    'dev-20':'https://devforum.roblox.com/t/2395600.json',
    'dev-lore':'https://devforum.roblox.com/t/1708428.json',
    'robloxgo':'https://www.robloxgo.com/game/8657806289/Dummies-vs-Noobs',
    'namu-modes':'https://www.namu.moe/w/Dummies%20vs%20Noobs/%EA%B2%8C%EC%9E%84%20%EB%AA%A8%EB%93%9C'
  };
  for(const [name,url] of Object.entries(pages)){
    try{
      const r=await fetch(url,{signal:AbortSignal.timeout(20000)});console.log('PAGE',name,r.status);if(!r.ok)continue;
      let html=await r.text();
      if(name.startsWith('dev-')){const data=JSON.parse(html);html=(data.post_stream?.posts||[]).map(p=>p.cooked).join('\n')}
      const tags=[...html.matchAll(/<img\b[^>]*>/gi)].map(m=>m[0]).filter(t=>!/\.svg|avatar|emoji|one-pixel/i.test(t));
      console.log('TAGS',name,JSON.stringify(tags.slice(0,40)));
      if(name==='robloxgo')console.log('ROBLOXGO',JSON.stringify([...new Set(html.match(/https?:[^"'\s<>\\]*?thumbnail[_\d/.-]+[^"'\s<>\\]*/gi)||[])].slice(0,35)));
    }catch(e){console.log('ERROR',name,e.message)}
  }
})();

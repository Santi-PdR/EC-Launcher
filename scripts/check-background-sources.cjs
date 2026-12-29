const sources=require('./background-sources.json');
const extra={
  'dvn-tvtropes':'https://static.tvtropes.org/pmwiki/pub/images/screenshot_2024_05_10_183416_9.png',
  'dvn-thumbnails':'https://thumbnails.roblox.com/v1/games/multiget/thumbnails?universeIds=3293525400&size=768x432&format=Webp&isCircular=false',
  'ghouls-thumbnails':'https://thumbnails.roblox.com/v1/games/multiget/thumbnails?universeIds=4342047058&size=768x432&format=Webp&isCircular=false',
  'dvn-anniversary':'https://tr.rbxcdn.com/180DAY-09cf45077d71f27d4641ef13f372065a/768/432/Image/Webp/noFilter'
};
(async()=>{
  for(const [name,url] of Object.entries({...Object.fromEntries(Object.entries(sources).map(([k,v])=>[k,v.url])),...extra})){
    try{
      const r=await fetch(url,{signal:AbortSignal.timeout(20000)});
      if(name.endsWith('thumbnails')&&r.ok){console.log(name,r.status,JSON.stringify(await r.json()));continue}
      const b=Buffer.from(await r.arrayBuffer());
      console.log(name,r.status,r.headers.get('content-type'),b.length,b.subarray(0,12).toString('hex'));
    }catch(e){console.log(name,e.message)}
  }
})();

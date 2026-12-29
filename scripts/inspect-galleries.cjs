(async()=>{
  const r=await fetch('https://www.namu.moe/w/Dummies%20vs%20Noobs',{signal:AbortSignal.timeout(30000)});
  if(!r.ok)throw Error('Namu '+r.status);
  const html=await r.text(),seen=new Set(),images=[];
  for(const m of html.matchAll(/<img\b[^>]*>/gi)){
    const tag=m[0],alt=tag.match(/alt=['"]([^'"]+)['"]/i)?.[1],src=tag.match(/data-original=['"]([^'"]+)['"]/i)?.[1];
    if(!alt||!src||/\.svg/i.test(alt)||seen.has(src))continue;
    seen.add(src);images.push({alt,url:src.startsWith('//')?'https:'+src:src});
  }
  console.log('NAMU_IMAGES',JSON.stringify(images));
  for(const slug of ['from-the-fog','the-knocker']){
    const res=await fetch('https://api.modrinth.com/v2/project/'+slug);
    if(res.ok){const p=await res.json();console.log('MOD_GALLERY',slug,JSON.stringify(p.gallery?.slice(0,4)))}
  }
})().catch(e=>console.error(e.message));

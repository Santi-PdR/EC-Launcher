(function(root,factory){const api=factory();if(typeof module==='object'&&module.exports)module.exports=api;else root.ecCommunity=api})(globalThis,function(){
function normalizeFeed(data){
 const str=(v,max)=>typeof v==='string'?v.slice(0,max):'';
 const source=Array.isArray(data)?[{name:'Noticias',messages:data}]:Array.isArray(data?.channels)?data.channels:[];
 return {channels:source.slice(0,20).filter(c=>c&&typeof c==='object').map((c,i)=>({
  id:'channel-'+i,name:str(c.name,80)||'Canal '+(i+1),description:str(c.description,180),url:str(c.url,500),
  messages:(Array.isArray(c.messages)?c.messages:[]).slice(0,50).filter(m=>m&&typeof m.text==='string').map(m=>({
   title:str(m.title,120),text:str(m.text,2000),author:str(m.author,80)||'Eternal Craft',date:str(m.date,40)
  }))
 }))};
}
return {normalizeFeed};
});

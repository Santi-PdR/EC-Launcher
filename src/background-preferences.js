(function(root,factory){
  const api=factory();
  if(typeof module==='object'&&module.exports)module.exports=api;
  else root.ecBackgroundPreferences=api;
})(globalThis,function(){
  function rotate(catalog,current={},favorites=[],mode='off',random=Math.random){
    const next={...current};
    if(mode!=='all'&&mode!=='favorites')return next;
    const preferred=new Set(favorites);
    for(const experience of new Set(catalog.map(x=>x.experience))){
      const pool=catalog.filter(x=>x.experience===experience&&(mode==='all'||preferred.has(x.id)));
      if(pool.length<2)continue;
      const active=current[experience]||catalog.find(x=>x.experience===experience)?.id;
      const alternatives=pool.filter(x=>x.id!==active);
      if(!alternatives.length)continue;
      const index=Math.min(alternatives.length-1,Math.max(0,Math.floor(random()*alternatives.length)));
      next[experience]=alternatives[index].id;
    }
    return next;
  }
  return {rotate};
});

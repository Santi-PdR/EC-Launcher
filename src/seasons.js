(function(root,factory){
  const api=factory();
  if(typeof module==='object'&&module.exports)module.exports=api;
  else root.ecSeasons=api;
})(globalThis,function(){
  function current(mode='auto',date=new Date()){
    if(['normal','winter','yearend'].includes(mode))return mode;
    const m=date.getMonth()+1,d=date.getDate();
    if((m===12&&d>=26)||(m===1&&d<=7))return 'yearend';
    return [12,1,2].includes(m)?'winter':'normal';
  }
  return {current};
});

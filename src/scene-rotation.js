(function(root,factory){
  const api=factory();
  if(typeof module==='object'&&module.exports)module.exports=api;
  else root.ecScenes=api;
})(globalThis,function(){
  const quotes={
    siege:['Nothing to say, after all this time?','Make way!','What? Check again.','Hopefully this should be enough.','Complete the objectives.'],
    ghouls:['Hold steady!','Give them hell, brothers!','I know where we are!','Don’t sweat it, Ellis, at least you got us out of that mall.'],
    eternal:['And the universe said I love you.','Block by block!','Also try Terraria!'],
    jobs:['Find your way back to the Overworld.','Another floor. Another chance.','Complete the objectives to ascend.','The exit is one dimension closer.','Beyond this door, the next level awaits.','Keep climbing. Home is above.']
  };
  function quote(id,index=0){const list=quotes[id]||[];return list.length?list[((index%list.length)+list.length)%list.length]:''}
  function nextCover(catalog,experience,current,favorites=[],mode='all',step=1){
    if(mode==='off')return current;
    const all=catalog.filter(x=>x.experience===experience);
    const list=mode==='favorites'?all.filter(x=>favorites.includes(x.id)):all;
    if(!list.length||(mode==='favorites'&&list.length<2))return current;
    const i=list.findIndex(x=>x.id===current);
    return list[i<0?0:(i+step+list.length)%list.length].id;
  }
  function seconds(value){return [8,15,30,60].includes(Number(value))?Number(value):15}
  return {quotes,quote,nextCover,seconds};
});

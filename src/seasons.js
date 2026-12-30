(function(root,factory){const api=factory();if(typeof module==='object'&&module.exports)module.exports=api;else root.ecSeasons=api})(globalThis,function(){
function easter(year){
 const a=year%19,b=Math.floor(year/100),c=year%100,d=Math.floor(b/4),e=b%4,f=Math.floor((b+8)/25),g=Math.floor((b-f+1)/3);
 const h=(19*a+b-d-g+15)%30,i=Math.floor(c/4),k=c%4,l=(32+2*e+2*i-h-k)%7,m=Math.floor((a+11*h+22*l)/451);
 const n=h+l-7*m+114;return new Date(year,Math.floor(n/31)-1,n%31+1);
}
function current(mode='auto',date=new Date()){
 if(['normal','winter','yearend','christmas','halloween','easter'].includes(mode))return mode;
 const month=date.getMonth()+1,day=date.getDate(),key=month*100+day;
 if(key>=1024&&key<=1102)return 'halloween';
 if(key>=1215&&key<=1225)return 'christmas';
 if(key>=1226||key<=107)return 'yearend';
 const pasqua=easter(date.getFullYear()),today=new Date(date.getFullYear(),date.getMonth(),day);
 const distance=Math.round((today-pasqua)/86400000);
 if(Math.abs(distance)<=3)return 'easter';
 if(month===12||month===1||month===2)return 'winter';
 return 'normal';
}
return {current,easter};
});

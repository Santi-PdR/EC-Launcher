const fs = require('node:fs');
const path = require('node:path');
const out = path.join(__dirname, '..', 'assets');
fs.mkdirSync(out, { recursive: true });

const themes = {
  siege: { sky: ['#102b50','#438ba6','#e6ae81'], far:'#52758e', mid:'#34556d', land:['#47545d','#58636a','#384650'], grass:['#557567','#49685c','#648173'], stone:['#697b88','#526675','#81919a'], roof:['#29577a','#367395','#233f59'], glow:'#ffcf83', seed: 72 },
  ghouls: { sky: ['#181b34','#514363','#bd816e'], far:'#695974', mid:'#433e56', land:['#49434d','#58515a','#35313c'], grass:['#454d46','#53584c','#3d493f'], stone:['#635663','#514855','#79636c'], roof:['#382e45','#47354c','#302c40'], glow:'#ffb568', seed: 98 },
  eternal: { sky: ['#162651','#4269a2','#a6a3cd'], far:'#627ca5', mid:'#405984', land:['#445775','#526685','#394964'], grass:['#497788','#58899b','#386879'], stone:['#6e79a1','#596588','#8991b4'], roof:['#624b99','#795bb0','#4a387d'], glow:'#a1e9ff', seed: 127 },
  jobs: { sky: ['#153b51','#4e9294','#f0c78c'], far:'#76918d', mid:'#4b6e70', land:['#655548','#756254','#51473c'], grass:['#698256','#577448','#7c925e'], stone:['#827968','#6b6358','#9b907c'], roof:['#79503c','#945e45','#613e32'], glow:'#ffd48a', seed: 42 }
};
function render(name, t) {
  let seed=t.seed;
  function rand(){seed=(seed*1664525+1013904223)>>>0;return seed/4294967296}
  function pick(a){return a[Math.floor(rand()*a.length)]}
  let s=[];
  const rect=(x,y,w,h,c,op=1)=>s.push(`<rect x="${x}" y="${y}" width="${w}" height="${h}" fill="${c}" opacity="${op}"/>`);
  const poly=(p,c,op=1)=>s.push(`<polygon points="${p.map(v=>v.map(n=>n.toFixed(1)).join(',')).join(' ')}" fill="${c}" opacity="${op}"/>`);
  function shade(hex,k){let n=parseInt(hex.slice(1),16);return '#'+[n>>16,(n>>8)&255,n&255].map(v=>Math.max(0,Math.min(255,Math.round(v*k))).toString(16).padStart(2,'0')).join('')}
  s.push(`<svg xmlns="http://www.w3.org/2000/svg" width="1200" height="520" viewBox="0 0 1200 520"><defs><linearGradient id="sky" x2="0" y2="1"><stop stop-color="${t.sky[0]}"/><stop offset=".57" stop-color="${t.sky[1]}"/><stop offset="1" stop-color="${t.sky[2]}"/></linearGradient><radialGradient id="light"><stop stop-color="${t.sky[2]}" stop-opacity=".65"/><stop offset="1" stop-color="${t.sky[2]}" stop-opacity="0"/></radialGradient></defs><rect width="1200" height="520" fill="url(#sky)"/><ellipse cx="980" cy="165" rx="330" ry="210" fill="url(#light)"/> `);
  // A stepped sun and long, broken voxel cloud banks.
  for(let y=-30;y<=30;y+=5){let w=Math.floor(Math.sqrt(32*32-y*y)/5)*5;rect(1014-w,109+y,w*2,5,t.sky[2],.8)}
  for(let i=0;i<36;i++){
    let x=rand()*1260-60,y=24+rand()*160,w=20+rand()*95;
    rect(x,y,w,3,'#c4d7df',.12+rand()*.12);
    rect(x+8,y-3,w*.64,3,'#c4d7df',.14);
  }
  for(let layer=0;layer<3;layer++){
    let base=235+layer*45,pts=[[0,520],[0,base]];
    for(let x=0;x<=1220;x+=12){
      let y=base- 22*Math.sin(x*.013+layer*2)-14*Math.sin(x*.034+layer)-rand()*9;
      pts.push([x,Math.round(y/6)*6]);
      pts.push([x+12,Math.round(y/6)*6]);
    }
    pts.push([1220,520]);poly(pts,[t.far,t.mid,shade(t.mid,.8)][layer]);
  }
  // The valley continues behind the foreground structures.
  let valley=[[0,520],[0,383]];
  for(let x=0;x<=1212;x+=12){
    let y=Math.round((383+15*Math.sin(x*.018)+9*Math.sin(x*.039))/6)*6;
    valley.push([x,y],[x+12,y]);
  }
  valley.push([1224,520]);poly(valley,shade(t.mid,.70));
  for(let i=0;i<130;i++){
    let x=rand()*1200,y=402+rand()*118;
    rect(x,y,4+rand()*14,2,shade(t.mid,.78),.5);
  }
  // World-space blocks are drawn back to front in an isometric projection.
  let blocks=[];
  function block(x,z,y,c,kind='solid'){blocks.push({x,z,y,c,kind})}
  const surface=(x,z)=>0;
  for(let x=-3;x<29;x++) for(let z=-3;z<23;z++){
    let edge=(x<0||z<0||x>25||z>19);
    if(edge && rand()<.38)continue;
    let pathTile=Math.abs(z-10)<2 || Math.abs(x-13)<1.4;
    block(x,z,surface(x,z),pick(pathTile?t.land:t.grass),'ground');
    if(z>16 || x>24) for(let d=1;d<3;d++)block(x,z,-d,pick(t.land));
  }
  function tower(cx,cz,h,r,roof=true){
    for(let x=cx-r;x<=cx+r;x++)for(let z=cz-r;z<=cz+r;z++){
      if(x===cx-r||x===cx+r||z===cz-r||z===cz+r)
        for(let y=1;y<=h;y++){
          let window=y>3&&y<h-1&&y%5<3&&((x===cx&&z===cz+r)||(z===cz&&x===cx+r));
          block(x,z,y,window?t.glow:pick(t.stone),window?'light':'brick');
        }
      if(roof){
        let dist=Math.max(Math.abs(x-cx),Math.abs(z-cz));
        for(let y=0;y<r+2-dist;y++)block(x,z,h+1+y,pick(t.roof),'brick');
      } else if((x+z)%2===0)block(x,z,h+1,pick(t.stone),'brick');
    }
  }
  function wall(x1,x2,z,h){
    for(let x=x1;x<=x2;x++)for(let y=1;y<=h;y++)block(x,z,y,pick(t.stone),'brick');
    for(let x=x1;x<=x2;x+=2)block(x,z,h+1,pick(t.stone),'brick');
  }
  function tree(x,z,h){
    for(let y=1;y<h;y++)block(x,z,y,'#665548','brick');
    for(let a=-2;a<=2;a++)for(let b=-2;b<=2;b++)for(let c=0;c<3;c++)
      if(Math.abs(a)+Math.abs(b)+c<4 && rand()>.09)block(x+a,z+b,h+c,pick(t.grass),'leaf');
  }
  if(name==='siege'){
    wall(5,22,3,6);tower(6,3,11,2,false);tower(21,3,13,2,false);
    tower(15,1,10,2,true);
    // Two block-built sentries in the foreground.
    function sentry(x,z,coat){
      for(let y=1;y<=3;y++)for(let a=0;a<2;a++)block(x+a,z,y,y===1?'#344557':coat,'brick');
      for(let a=0;a<2;a++)for(let b=0;b<2;b++){
        block(x+a,z+b,4,'#be9a77','light');block(x+a,z+b,5,coat,'brick');
      }
      for(let y=2;y<=3;y++){block(x-1,z,y,coat);block(x+2,z,y,coat)}
    }
    sentry(12,14,'#3c7197');sentry(18,12,'#986650');
    for(let i=0;i<8;i++)tree(2+Math.floor(rand()*23),Math.floor(rand()*5)-3,4+Math.floor(rand()*3));
  }else if(name==='ghouls'){
    wall(3,24,5,4);tower(7,5,15,2,true);tower(19,4,18,2,true);tower(13,2,11,2,true);
    for(let x=7;x<21;x+=5)tree(x,13+Math.floor(rand()*4),5);
    for(let x=5;x<25;x+=3)for(let y=1;y<4;y++)block(x,17,y,pick(t.stone),'brick');
  }else if(name==='eternal'){
    tower(13,5,13,3,true);tower(5,8,8,2,true);tower(22,7,10,2,true);
    for(let i=0;i<16;i++){let x=3+Math.floor(rand()*22),z=10+Math.floor(rand()*9),h=2+Math.floor(rand()*5);for(let y=1;y<=h;y++)block(x,z,y,pick(t.roof),'light')}
    for(const [cx,cz,h] of [[9,12,10],[11,13,7],[8,14,5]]){
      for(let y=1;y<=h;y++){
        const radius=y<h-2?1:0;
        for(let a=-radius;a<=radius;a++)for(let b=-radius;b<=radius;b++)
          block(cx+a,cz+b,y,y>h-3?'#a4dfff':pick(['#7968c6','#8e79de','#59b5dd']),'light');
      }
    }
  }else{
    for(let x of [5,13,21])tower(x,5,6,2,true);
    for(let x=3;x<25;x+=5)tree(x,12+Math.floor(rand()*5),5);
    for(let x=8;x<18;x++)for(let z=10;z<13;z++)block(x,z,1,pick(t.land),'brick');
    // Market awnings and timber posts.
    for(const cx of [7,17]){
      for(const x of [cx,cx+3])for(const z of [11,14])for(let y=1;y<=4;y++)block(x,z,y,'#795239','brick');
      for(let x=cx;x<=cx+3;x++)for(let z=11;z<=14;z++)block(x,z,5,(x-cx)%2?'#e3b87c':'#ad5844','brick');
    }
  }
  blocks.sort((a,b)=>(a.x+a.z)-(b.x+b.z)||a.y-b.y||a.x-b.x);
  const X=13,Y=5.5,H=14;
  function p(x,z,y){return [858+(x-z)*X,234+(x+z)*Y-y*H]}
  for(let b of blocks){
    let {x,z,y,c,kind}=b;
    let top=p(x,z,y),r=p(x+1,z,y),f=p(x+1,z+1,y),l=p(x,z+1,y);
    let rb=p(x+1,z,y-1),fb=p(x+1,z+1,y-1),lb=p(x,z+1,y-1);
    poly([r,f,fb,rb],shade(c,.76));poly([l,f,fb,lb],shade(c,.55));poly([top,r,f,l],shade(c,1.13));
    if(kind==='brick'||kind==='ground'){
      // Small pixel marks give each face a cut-stone texture.
      if(rand()>.35)rect((top[0]+f[0])/2-3,(top[1]+f[1])/2-1,4,1,shade(c,.82),.65);
      if(kind==='brick'&&rand()>.42)rect(l[0]+3,l[1]+4,4,1,shade(c,.8),.65);
    }
  }
  if(name==='siege'){
    // Foreground player, built from articulated voxel armor.
    const P=(x,z,y)=>[794+(x-z)*21,480+(x+z)*8-y*25];
    function box(x,z,y,w,d,h,c){
      let a=P(x,z,y+h),b=P(x+w,z,y+h),f=P(x+w,z+d,y+h),l=P(x,z+d,y+h);
      let bb=P(x+w,z,y),ff=P(x+w,z+d,y),ll=P(x,z+d,y);
      poly([b,f,ff,bb],shade(c,.70));poly([l,f,ff,ll],shade(c,.48));poly([a,b,f,l],shade(c,1.17));
      poly([a,b, [b[0],b[1]+1.2],[a[0],a[1]+1.2]],shade(c,1.34));
    }
    box(-.1,0,0,1.35,1.8,1.1,'#263749');
    box(1.55,.25,0,1.35,1.8,1.1,'#263749');
    box(0,0,1.1,1.25,1.6,2.5,'#435a70');
    box(1.65,.25,1.1,1.25,1.6,2.5,'#435a70');
    box(-.15,-.1,3.5,3.2,2,3.2,'#245780');
    box(-.15,-.1,3.6,3.2,2,.35,'#d39b4f');
    box(-1.25,-.05,3.9,1.1,1.9,2.5,'#3877a2');
    box(3.05,-.05,4.1,1.1,1.9,2.4,'#3877a2');
    box(-1.35,-.12,6,1.35,2.1,.8,'#568bb0');
    box(3,-.12,6,1.35,2.1,.8,'#568bb0');
    box(.2,1.91,4.2,2.5,.12,1.7,'#316c94');
    box(.45,2.04,5.45,.65,.07,.28,'#81b7d4');
    box(1.85,2.04,5.45,.65,.07,.28,'#81b7d4');
    box(.1,-.05,6.7,2.7,2.15,2.65,'#386f99');
    // Visor on the front of the helmet.
    box(.3,2.1,7.55,2.3,.12,.85,'#192e44');
    box(.48,2.23,7.83,.65,.08,.22,'#8adfff');
    box(1.67,2.23,7.83,.65,.08,.22,'#8adfff');
    box(.2,-.08,9.35,2.5,2.1,.18,'#70a9ca');
  }
  s.push('</svg>');
  fs.writeFileSync(path.join(out,name+'.svg'),s.join(''));
}
for(const [name,t] of Object.entries(themes))render(name,t);
require('./generate-icon.cjs');

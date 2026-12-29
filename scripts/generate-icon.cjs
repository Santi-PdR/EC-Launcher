const fs=require('node:fs'),path=require('node:path'),zlib=require('node:zlib');
const n=256,pixels=Buffer.alloc(n*n*4);
const shapes=[
  [[[22,1],[42,12],[22,24],[2,12]],'#83c6ff'],
  [[[2,12],[2,35],[22,47],[22,24]],'#3188ee'],
  [[[42,12],[42,35],[22,47],[22,24]],'#1756a5'],
  [[[22,5],[35,12],[22,20],[9,12]],'#d3ecff'],
  [[[6,17],[18,24],[18,40],[6,33]],'#5baaff'],
  [[[26,26],[38,19],[38,32],[26,40]],'#2d78cf'],
  [[[22,10],[27,13],[22,16],[17,13]],'#0e2850']
];
function inside(x,y,pts){
  let yes=false;
  for(let i=0,j=pts.length-1;i<pts.length;j=i++){
    let [a,b]=pts[i],[c,d]=pts[j];
    if((b>y)!==(d>y)&&x<(c-a)*(y-b)/(d-b)+a)yes=!yes;
  }
  return yes;
}
for(let y=0;y<n;y++)for(let x=0;x<n;x++){
  let px=(x/n*52)-4,py=(y/n*56)-4,color=null;
  for(const [pts,c] of shapes)if(inside(px,py,pts))color=c;
  if(color){let v=parseInt(color.slice(1),16),k=(y*n+x)*4;pixels[k]=v>>16;pixels[k+1]=(v>>8)&255;pixels[k+2]=v&255;pixels[k+3]=255}
}
function crc(b){let c=~0;for(let v of b){c^=v;for(let j=0;j<8;j++)c=(c>>>1)^((c&1)?0xedb88320:0)}return (~c)>>>0}
function chunk(type,data){let t=Buffer.from(type),b=Buffer.alloc(data.length+12);b.writeUInt32BE(data.length);t.copy(b,4);data.copy(b,8);b.writeUInt32BE(crc(Buffer.concat([t,data])),8+data.length);return b}
let header=Buffer.alloc(13);header.writeUInt32BE(n);header.writeUInt32BE(n,4);header[8]=8;header[9]=6;
let rows=[];for(let y=0;y<n;y++)rows.push(Buffer.from([0]),pixels.subarray(y*n*4,(y+1)*n*4));
let png=Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),chunk('IHDR',header),chunk('IDAT',zlib.deflateSync(Buffer.concat(rows))),chunk('IEND',Buffer.alloc(0))]);
let ico=Buffer.alloc(22);ico.writeUInt16LE(1,2);ico.writeUInt16LE(1,4);ico.writeUInt16LE(1,10);ico.writeUInt16LE(32,12);ico.writeUInt32LE(png.length,14);ico.writeUInt32LE(22,18);
const dir=path.join(__dirname,'..','assets');fs.mkdirSync(dir,{recursive:true});fs.writeFileSync(path.join(dir,'icon.ico'),Buffer.concat([ico,png]));

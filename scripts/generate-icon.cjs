const fs=require('node:fs'),path=require('node:path');
const {Resvg}=require('@resvg/resvg-js');
const dir=path.join(__dirname,'..','assets');
const source=fs.readFileSync(path.join(dir,'eternal-mark.svg'),'utf8');
const winter=source.replace('</svg>','<path d="M15 37 35 18 49 28 58 40 48 35 35 25 23 37ZM70 40 79 28 93 18 113 37 105 37 93 25 80 35Z" fill="#e4fbff"/><path d="m17 91 3-5 3 5-3 5Zm88 0 3-5 3 5-3 5Z" fill="#a8eaff"/></svg>');
fs.writeFileSync(path.join(dir,'eternal-mark-winter.svg'),winter);
function build(svg,name){
  const sizes=[256,64,48,32,16],images=sizes.map(size=>new Resvg(svg,{fitTo:{mode:'width',value:size}}).render().asPng());
  const header=Buffer.alloc(6+16*sizes.length);header.writeUInt16LE(1,2);header.writeUInt16LE(sizes.length,4);
  let offset=header.length;
  images.forEach((b,i)=>{const p=6+16*i;header[p]=sizes[i]===256?0:sizes[i];header[p+1]=header[p];header.writeUInt16LE(1,p+4);header.writeUInt16LE(32,p+6);header.writeUInt32LE(b.length,p+8);header.writeUInt32LE(offset,p+12);offset+=b.length});
  fs.writeFileSync(path.join(dir,name),Buffer.concat([header,...images]));
}
build(source,'icon.ico');build(winter,'icon-winter.ico');

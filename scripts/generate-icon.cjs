const fs=require('node:fs'),path=require('node:path');
const {PNG}=require('pngjs');
const dir=path.join(__dirname,'..','assets');
function render(source,size){
  const out=new PNG({width:size,height:size}),side=Math.min(source.width,source.height);
  const ox=(source.width-side)/2,oy=(source.height-side)/2,r=size*.105;
  function sample(x,y,c){
    x=Math.max(0,Math.min(source.width-1,x));y=Math.max(0,Math.min(source.height-1,y));
    const x0=Math.floor(x),y0=Math.floor(y),x1=Math.min(x0+1,source.width-1),y1=Math.min(y0+1,source.height-1),a=x-x0,b=y-y0;
    const at=(xx,yy)=>source.data[(yy*source.width+xx)*4+c];
    return (at(x0,y0)*(1-a)+at(x1,y0)*a)*(1-b)+(at(x0,y1)*(1-a)+at(x1,y1)*a)*b;
  }
  for(let y=0;y<size;y++)for(let x=0;x<size;x++){
    const k=(y*size+x)*4,sx=ox+(x+.5)*side/size-.5,sy=oy+(y+.5)*side/size-.5;
    const qx=Math.max(r-x-.5,0,x+.5-(size-r)),qy=Math.max(r-y-.5,0,y+.5-(size-r));
    const alpha=Math.max(0,Math.min(1,r+.5-Math.hypot(qx,qy)));
    for(let c=0;c<3;c++){
      const v=sample(sx,sy,c),blur=(sample(sx-1,sy,c)+sample(sx+1,sy,c)+sample(sx,sy-1,c)+sample(sx,sy+1,c))/4;
      out.data[k+c]=Math.max(0,Math.min(255,Math.round((v-128)*1.045+128+(v-blur)*.35)));
    }
    out.data[k+3]=Math.round(255*alpha);
  }
  return PNG.sync.write(out);
}
function build(input,pngName,icoName){
  const source=PNG.sync.read(fs.readFileSync(path.join(dir,input)));
  const sizes=[256,64,48,32,16],images=sizes.map(s=>render(source,s));
  fs.writeFileSync(path.join(dir,pngName),images[0]);
  const header=Buffer.alloc(6+16*sizes.length);header.writeUInt16LE(1,2);header.writeUInt16LE(sizes.length,4);
  let offset=header.length;
  images.forEach((b,i)=>{const p=6+16*i;header[p]=sizes[i]===256?0:sizes[i];header[p+1]=header[p];header.writeUInt16LE(1,p+4);header.writeUInt16LE(32,p+6);header.writeUInt32LE(b.length,p+8);header.writeUInt32LE(offset,p+12);offset+=b.length});
  fs.writeFileSync(path.join(dir,icoName),Buffer.concat([header,...images]));
}
build('eternal-server.png','eternal-icon.png','icon.ico');
build('eternal-winter.png','eternal-icon-winter.png','icon-winter.ico');

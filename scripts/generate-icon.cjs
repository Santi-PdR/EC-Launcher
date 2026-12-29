const fs=require('node:fs'),path=require('node:path');
const {PNG}=require('pngjs');
const dir=path.join(__dirname,'..','assets');
const source=PNG.sync.read(fs.readFileSync(path.join(dir,'eternal-server.png')));
const n=256,out=new PNG({width:n,height:n});
const scale=Math.min(n/source.width,n/source.height),w=source.width*scale,h=source.height*scale,ox=(n-w)/2,oy=(n-h)/2;
for(let y=0;y<n;y++)for(let x=0;x<n;x++){
  if(x<ox||x>=ox+w||y<oy||y>=oy+h)continue;
  const sx=Math.min(source.width-1,Math.max(0,(x-ox)/scale)),sy=Math.min(source.height-1,Math.max(0,(y-oy)/scale));
  const x0=Math.floor(sx),y0=Math.floor(sy),x1=Math.min(x0+1,source.width-1),y1=Math.min(y0+1,source.height-1),fx=sx-x0,fy=sy-y0;
  for(let c=0;c<4;c++){
    const a=source.data[(y0*source.width+x0)*4+c]*(1-fx)+source.data[(y0*source.width+x1)*4+c]*fx;
    const b=source.data[(y1*source.width+x0)*4+c]*(1-fx)+source.data[(y1*source.width+x1)*4+c]*fx;
    out.data[(y*n+x)*4+c]=Math.round(a*(1-fy)+b*fy);
  }
}
const png=PNG.sync.write(out),ico=Buffer.alloc(22);
ico.writeUInt16LE(1,2);ico.writeUInt16LE(1,4);ico.writeUInt16LE(1,10);ico.writeUInt16LE(32,12);ico.writeUInt32LE(png.length,14);ico.writeUInt32LE(22,18);
fs.writeFileSync(path.join(dir,'icon.ico'),Buffer.concat([ico,png]));

// Interactive, textured Minecraft skin model.
window.ECSkinView=(()=>{
  const faces=(u,v,w,h,d)=>({
    front:[u+d,v+d,w,h],back:[u+2*d+w,v+d,w,h],
    right:[u,v+d,d,h],left:[u+d+w,v+d,d,h],
    top:[u+d,v,w,d],bottom:[u+d+w,v,w,d]
  });
  function mount(host,src,slim=false){
    if(!host||!src)return;
    const image=new Image();
    image.onload=()=>{
      if(!host.isConnected)return;
      const stage=document.createElement('div');stage.className='skin-stage';host.replaceChildren(stage);
      const k=7,arm=slim?3:4;
      const parts=[
        [0,4,8,8,8,0,0,32,0],
        [0,14,8,12,4,16,16,16,32],
        [-(4+arm/2),14,arm,12,4,40,16,40,32],
        [4+arm/2,14,arm,12,4,32,48,48,48],
        [-2,26,4,12,4,0,16,0,32],
        [2,26,4,12,4,16,48,0,48]
      ];
      function cube(part,outer){
        const [x,y,w,h,d,u,v,ou,ov]=part;
        if(outer&&image.height!==64&&ou!==32)return;
        const grow=outer?0.35:0,W=(w+grow*2)*k,H=(h+grow*2)*k,D=(d+grow*2)*k;
        const box=document.createElement('div');box.className='skin-cube';
        Object.assign(box.style,{left:(x-w/2-grow)*k+'px',top:(y-16-h/2-grow)*k+'px',width:W+'px',height:H+'px'});
        const legacyMirror=image.height===32&&!outer&&x>0;
        const uv=legacyMirror?faces(x>2?40:0,16,w,h,d):faces(outer?ou:u,outer?ov:v,w,h,d);
        const transforms={
          front:[W,H,0,0,'translateZ('+D/2+'px)'],
          back:[W,H,0,0,'rotateY(180deg) translateZ('+D/2+'px)'],
          right:[D,H,(W-D)/2,0,'rotateY(-90deg) translateZ('+W/2+'px)'],
          left:[D,H,(W-D)/2,0,'rotateY(90deg) translateZ('+W/2+'px)'],
          top:[W,D,0,(H-D)/2,'rotateX(90deg) translateZ('+H/2+'px)'],
          bottom:[W,D,0,(H-D)/2,'rotateX(-90deg) translateZ('+H/2+'px)']
        };
        for(const name of Object.keys(transforms)){
          const [fw,fh,left,top,transform]=transforms[name],r=uv[legacyMirror?(name==='right'?'left':name==='left'?'right':name):name];
          const canvas=document.createElement('canvas');canvas.width=r[2];canvas.height=r[3];
          const ctx=canvas.getContext('2d');ctx.imageSmoothingEnabled=false;
          if(r[1]+r[3]<=image.height){
            if(legacyMirror){ctx.translate(r[2],0);ctx.scale(-1,1)}
            ctx.drawImage(image,...r,0,0,r[2],r[3]);
          }
          const face=document.createElement('div');face.className='skin-face';face.dataset.face=name;
          Object.assign(face.style,{width:fw+'px',height:fh+'px',left:left+'px',top:top+'px',transform,backgroundImage:'url('+canvas.toDataURL()+')'});
          box.append(face);
        }
        stage.append(box);
      }
      for(const p of parts){cube(p,false);cube(p,true)}
      let yaw=-24,pitch=-8,drag=null;
      const update=()=>stage.style.transform='rotateX('+pitch+'deg) rotateY('+yaw+'deg)';
      update();host.onpointerdown=e=>{drag=[e.clientX,e.clientY,yaw,pitch];host.setPointerCapture(e.pointerId)};
      host.onpointermove=e=>{if(!drag)return;yaw=drag[2]+(e.clientX-drag[0])*.7;pitch=Math.max(-65,Math.min(65,drag[3]-(e.clientY-drag[1])*.5));update()};
      host.onpointerup=host.onpointercancel=()=>{drag=null};
      host.onkeydown=e=>{if(e.key==='ArrowLeft'||e.key==='ArrowRight'){e.preventDefault();yaw+=e.key==='ArrowLeft'?-15:15;update()}};
    };
    image.onerror=()=>{host.textContent='No se pudo abrir la skin.'};image.src=src;
  }
  function head(src){
    return new Promise((resolve,reject)=>{
      const im=new Image();im.onload=()=>{
        const c=document.createElement('canvas');c.width=c.height=8;const ctx=c.getContext('2d');
        ctx.imageSmoothingEnabled=false;ctx.drawImage(im,8,8,8,8,0,0,8,8);
        ctx.drawImage(im,40,8,8,8,0,0,8,8);resolve(c.toDataURL());
      };im.onerror=reject;im.src=src;
    });
  }
  return {mount,head};
})();

window.ECSkinEditor=(function installSkinEditor(){
 const parts={
  head:[8,8,8,[0,0],[32,0]],body:[8,12,4,[16,16],[16,32]],
  rightArm:[4,12,4,[40,16],[40,32]],leftArm:[4,12,4,[32,48],[48,48]],
  rightLeg:[4,12,4,[0,16],[0,32]],leftLeg:[4,12,4,[16,48],[0,48]]
 };
 function faceRect(part,face,outer,slim){
  let [w,h,d,base,overlay]=parts[part];if(slim&&part.endsWith('Arm'))w=3;
  const [u,v]=outer?overlay:base;
  return {front:[u+d,v+d,w,h],back:[u+2*d+w,v+d,w,h],right:[u,v+d,d,h],left:[u+d+w,v+d,d,h],top:[u+d,v,w,d],bottom:[u+d+w,v,w,d]}[face];
 }
 function mount(host,src,slim){
  host.innerHTML=`<div class="editor-tools"><label>Parte<select data-part>${Object.keys(parts).map((p,i)=>`<option value="${p}">${['Cabeza','Torso','Brazo derecho','Brazo izquierdo','Pierna derecha','Pierna izquierda'][i]}</option>`).join('')}</select></label>
  <label>Cara<select data-face>${[['front','Frente'],['back','Espalda'],['right','Derecha'],['left','Izquierda'],['top','Superior'],['bottom','Inferior']].map(([v,l])=>`<option value="${v}">${l}</option>`).join('')}</select></label>
  <label>Capa<select data-layer><option value="base">Base</option><option value="outer">Exterior</option></select></label>
  <label>Color<input data-color type="color" value="#428bd1"></label>
  <label>Herramienta<select data-tool><option value="brush">Pincel</option><option value="erase">Borrador</option><option value="pick">Cuentagotas</option></select></label></div>
  <div class="editor-workspace"><div class="editor-canvas-wrap"><canvas aria-label="Píxeles de la cara seleccionada"></canvas></div><div class="editor-preview"><div class="skin-view" tabindex="0" aria-label="Vista 3D de la skin"></div><span>Vista 3D</span></div></div>
  <div class="editor-tools"><button class="secondary" data-undo>Deshacer</button><button class="secondary" data-redo>Rehacer</button><span data-status>Cargando skin…</span></div>`;
  const q=s=>host.querySelector(s),view=q('canvas'),v=view.getContext('2d'),sheet=document.createElement('canvas');sheet.width=sheet.height=64;
  const ctx=sheet.getContext('2d',{willReadFrequently:true});
  function preview(){if(ready)window.ECSkinView.mount(q('.editor-preview .skin-view'),sheet.toDataURL('image/png'),slim)}
  let ready=false,rect=[0,0,8,8],undo=[],redo=[],drawing=false;
  function draw(){
   const r=faceRect(q('[data-part]').value,q('[data-face]').value,q('[data-layer]').value==='outer',slim);
   rect=r;const [x,y,w,h]=r,k=22;view.width=w*k;view.height=h*k;v.imageSmoothingEnabled=false;
   for(let j=0;j<h;j++)for(let i=0;i<w;i++){v.fillStyle=(i+j)%2?'#25364a':'#34485c';v.fillRect(i*k,j*k,k,k)}
   if(q('[data-layer]').value==='outer'){
    const base=faceRect(q('[data-part]').value,q('[data-face]').value,false,slim);
    v.drawImage(sheet,...base,0,0,w*k,h*k);
   }
   v.drawImage(sheet,x,y,w,h,0,0,w*k,h*k);
   v.strokeStyle='#0c172580';v.lineWidth=1;v.beginPath();
   for(let i=0;i<=w;i++){v.moveTo(i*k,0);v.lineTo(i*k,h*k)}
   for(let j=0;j<=h;j++){v.moveTo(0,j*k);v.lineTo(w*k,j*k)}v.stroke();
   q('[data-undo]').disabled=!undo.length;q('[data-redo]').disabled=!redo.length;
  }
  const snap=()=>ctx.getImageData(0,0,64,64);
  function paint(e){
   if(!ready)return;const box=view.getBoundingClientRect(),[x,y,w,h]=rect;
   const i=Math.floor((e.clientX-box.left)/box.width*w),j=Math.floor((e.clientY-box.top)/box.height*h);
   if(i<0||j<0||i>=w||j>=h)return;
   const tool=q('[data-tool]').value;
   if(tool==='pick'||e.altKey){
    const d=ctx.getImageData(x+i,y+j,1,1).data;
    if(d[3])q('[data-color]').value='#'+[...d].slice(0,3).map(n=>n.toString(16).padStart(2,'0')).join('');
    return;
   }
   if(tool==='erase')ctx.clearRect(x+i,y+j,1,1);
   else{ctx.fillStyle=q('[data-color]').value;ctx.fillRect(x+i,y+j,1,1)}draw();
  }
  view.onpointerdown=e=>{
   if(!ready)return;e.preventDefault();
   if(q('[data-tool]').value!=='pick'&&!e.altKey){undo.push(snap());if(undo.length>100)undo.shift();redo=[];drawing=true;view.setPointerCapture(e.pointerId)}
   paint(e);
  };
  view.onpointermove=e=>{if(drawing)paint(e)};
  view.onpointerup=view.onpointercancel=()=>{drawing=false;preview()};
  for(const el of host.querySelectorAll('select'))el.onchange=draw;
  q('[data-undo]').onclick=()=>{if(undo.length){redo.push(snap());ctx.putImageData(undo.pop(),0,0);draw();preview()}};
  q('[data-redo]').onclick=()=>{if(redo.length){undo.push(snap());ctx.putImageData(redo.pop(),0,0);draw();preview()}};
  const image=new Image();
  image.onload=()=>{
   if(image.width!==64||image.height!==64){q('[data-status]').textContent='Para editar, importa una skin de 64 × 64.';return}
   ctx.drawImage(image,0,0);ready=true;q('[data-status]').textContent='Alt + clic toma un color.';draw();preview();
  };
  image.onerror=()=>q('[data-status]').textContent='No se pudo abrir la skin.';image.src=src;
  return {data(){if(!ready)throw new Error('La skin todavía no está lista.');return sheet.toDataURL('image/png')}};
 }
 return {mount,faceRect};
})();

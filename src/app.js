const icons = {
  home:'<path d="m3 10 9-7 9 7v10a1 1 0 0 1-1 1h-5v-7H9v7H4a1 1 0 0 1-1-1z"/>',
  layers:'<path d="m12 3 9 5-9 5-9-5 9-5Zm-9 9 9 5 9-5M3 16l9 5 9-5"/>',
  image:'<rect x="3" y="4" width="18" height="16" rx="2"/><circle cx="8.5" cy="9" r="1.5"/><path d="m4 17 5-5 4 4 3-3 5 5"/>',
  settings:'<path d="m10 3-.6 2.4-2 .9-2.2-1.1-2 3.5 1.8 1.7v2.2l-1.8 1.7 2 3.5 2.2-1.1 2 .9L10 21h4l.6-2.4 2-.9 2.2 1.1 2-3.5-1.8-1.7v-2.2l1.8-1.7-2-3.5-2.2 1.1-2-.9L14 3z"/><circle cx="12" cy="12" r="3"/>',
  collapse:'<path d="M4 4h16v16H4zM9 4v16m7-12-4 4 4 4"/>',
  user:'<circle cx="12" cy="8" r="4"/><path d="M4 21v-2a8 8 0 0 1 16 0v2"/>',
  down:'<path d="m7 10 5 5 5-5"/>',
  right:'<path d="m9 6 6 6-6 6"/>',
  play:'<path d="m8 4 13 8-13 8z" fill="currentColor" stroke="none"/>',
  cube:'<path d="m12 3 9 5-9 5-9-5 9-5Zm-9 5v9l9 5 9-5V8m-9 5v9"/>',
  globe:'<circle cx="12" cy="12" r="9"/><path d="M3 12h18M12 3a16 16 0 0 1 0 18 16 16 0 0 1 0-18"/>',
  folder:'<path d="M3 6h7l2 3h9v10H3z"/>',
  grid:'<rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/>',
  check:'<path d="m4 12 5 5L20 6"/>',
  x:'<path d="m6 6 12 12M18 6 6 18"/>',
  refresh:'<path d="M20 8a9 9 0 1 0 1 7M20 3v6h-6"/>',
  tool:'<path d="M14 5a6 6 0 0 0-7 8l-5 5 4 4 5-5a6 6 0 0 0 8-7l-4 4-4-4z"/>'
};
function icon(name,size=20){return `<svg width="${size}" height="${size}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${icons[name]||''}</svg>`}
const logo=`<svg class="brand-mark" viewBox="0 0 44 48" aria-hidden="true"><path fill="#83c6ff" d="m22 1 20 11-20 12L2 12z"/><path fill="#3188ee" d="M2 12v23l20 12V24z"/><path fill="#1756a5" d="M42 12v23L22 47V24z"/><path fill="#d3ecff" d="m22 5 13 7-13 8-13-8z"/><path fill="#5baaff" d="m6 17 12 7v16L6 33z"/><path fill="#2d78cf" d="m26 26 12-7v13l-12 8z"/><path fill="#0e2850" d="m22 10 5 3-5 3-5-3z"/></svg>`;
const experiences=[
  {id:'siege',name:'SIEGE',sub:'Asedio táctico',tag:'Combate por equipos',desc:'Defiende la fortaleza y coordina a tu equipo en batallas de asedio inspiradas en Dummies vs Noobs.'},
  {id:'ghouls',name:'GHOULS',sub:'Supervivencia cooperativa',tag:'Supervivencia',desc:'Avanza junto a tu escuadrón por escenarios oscuros y sobrevive a las hordas de una epidemia implacable.'},
  {id:'eternal',name:'ETERNAL · SEASON 3',sub:'Mundo de temporada',tag:'Aventura',desc:'Explora un mundo de temporada lleno de lugares por descubrir, recursos y aventuras en comunidad.'},
  {id:'jobs',name:'JOBS',sub:'Economía y profesiones',tag:'Economía',desc:'Construye tu trayectoria en la comunidad con profesiones, recursos y una economía compartida.'}
];
const navItems=[['home','Portada','home'],['installs','Instalaciones','layers'],['shots','Capturas','image'],['settings','Ajustes','settings']];
const backgroundsFor=id=>(window.EC_BACKGROUNDS||[]).filter(x=>x.experience===id);
function currentBackground(id){
  const list=backgroundsFor(id);
  return list.find(x=>x.id===state.backgrounds?.[id])||list[0];
}
const art=id=>'../assets/backgrounds/'+(currentBackground(id)?.file||id+'.webp');
const esc=v=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const defaults={compact:false,motion:true,backgrounds:{},backgroundFavorites:[],backgroundRotation:'off',theme:'glacier',username:'',selected:'siege',javaMode:'managed',javaPath:'java',memory:4096,root:'',updateUrl:'',instances:{},servers:{},feeds:{},preserve:['saves','screenshots','options.txt','resourcepacks','shaderpacks']};
const desktop=window.ecDesktop;
let state={...defaults}, page='home', selected='siege', shots=[], busy=false, toastTimer;
function previewLoad(){try{return JSON.parse(localStorage.getItem('ec-state')||'{}')}catch{return {}}}
async function call(method,...args){
  if(desktop)return desktop[method](...args);
  if(method==='load')return previewLoad();
  if(method==='save'){localStorage.setItem('ec-state',JSON.stringify(args[0]));return true}
  if(method==='shots')return [];
  if(method==='plan')return {files:[],bytes:0,configured:false};
  throw new Error('Esta acción requiere abrir la aplicación de escritorio.');
}
function toast(msg){const el=document.querySelector('#toast');el.textContent=msg;el.classList.add('show');clearTimeout(toastTimer);toastTimer=setTimeout(()=>el.classList.remove('show'),4000)}
function closeDialog(){document.querySelector('#overlay').innerHTML=''}
function dialog(title,body,actions){
  document.querySelector('#overlay').innerHTML=`<div class="backdrop"><section class="dialog" role="dialog" aria-modal="true" aria-label="${esc(title)}"><div class="row spread"><h2>${esc(title)}</h2><button class="close" data-action="close" aria-label="Cerrar">${icon('x')}</button></div>${body}<div class="dialog-actions">${actions}</div></section></div>`;
  document.querySelector('.dialog input, .dialog button')?.focus();
}
const btn=(label,action,primary=false,extra='')=>`<button class="${primary?'primary':'secondary'}" data-action="${action}" ${extra}>${label}</button>`;
function heading(title,sub){return `<div class="page-heading"><h1>${title}</h1><p>${sub}</p></div>`}
function render(){
  document.body.dataset.theme=state.theme;
  document.body.dataset.motion=state.motion===false?'off':'on';
  let current=navItems.find(n=>n[0]===page)?.[1]||'Administración';
  document.querySelector('#app').innerHTML=`<div class="shell ${state.compact?'compact':''}"><aside class="sidebar"><div class="brand">${logo}<div class="brand-copy"><div class="brand-name">Eternal Craft</div><div class="brand-sub">LAUNCHER</div></div></div>
  <div class="nav-caption">NAVEGACIÓN</div><nav class="nav" aria-label="Navegación principal">${navItems.map(([id,label,ic])=>`<button data-page="${id}" title="${label}" class="${page===id?'active':''}" ${page===id?'aria-current="page"':''}>${icon(ic)}<span class="nav-label">${label}</span></button>`).join('')}</nav>
  <div class="sidebar-bottom"><div class="sidebar-version">Eternal Craft &nbsp;·&nbsp; v0.2.0</div><button class="collapse" data-action="collapse" title="Plegar o desplegar navegación">${icon('collapse')}<span>Minimizar menú</span></button></div></aside>
  <div class="workspace"><header class="topbar"><div class="breadcrumb"><span>Eternal Craft</span>${icon('right',14)}<strong>${current}</strong></div><button class="account" data-action="account"><span class="avatar">${icon('user',21)}</span><span><div class="account-name">${esc(state.username||'Invitado')}</div><div class="account-meta">${state.username?'Perfil local':'Cuenta Minecraft'}</div></span><span class="chevron">${icon('down',16)}</span></button></header>
  <main class="content">${page==='home'?home():page==='installs'?installs():page==='shots'?captures():page==='settings'?settings():admin()}</main></div></div>`;
}
function home(){
  const e=experiences.find(x=>x.id===selected)||experiences[0], index=experiences.indexOf(e)+1;
  return heading('Portada','Elige una experiencia y entra al mundo de Eternal Craft.')+
  `<section class="hero" data-experience="${e.id}" data-background="${esc(currentBackground(e.id)?.id||'')}" aria-label="Experiencia seleccionada"><div class="hero-art" style="background-image:url('${art(e.id)}')"></div><div class="hero-shade"></div>
  <div class="scene-particles" aria-hidden="true">${Array.from({length:12},(_,i)=>'<i style="--n:'+i+'"></i>').join('')}</div>
  <div class="scene-label" aria-hidden="true" title="${esc(currentBackground(e.id)?.credit||'')}">${esc(currentBackground(e.id)?.label||e.name)}</div>
  <div class="hero-content"><div class="hero-tag">${icon('cube',15)} ${e.tag}</div><h2>${e.name}</h2><p class="hero-description">${e.desc}</p>
  <div class="hero-meta"><span>${icon('globe',16)} Multijugador</span><span>${icon('layers',16)} Modpack oficial</span></div>
  <button class="primary play" data-action="play" data-id="${e.id}">${icon('play',19)} JUGAR</button></div><div class="hero-index">${String(index).padStart(2,'0')} / 04</div>${backgroundsFor(e.id).length>1?`<div class="scene-controls"><button data-action="cycle-background" data-id="${e.id}" data-step="-1" aria-label="Fondo anterior">${icon('right',16)}</button><span>Fondo ${backgroundsFor(e.id).findIndex(x=>x.id===currentBackground(e.id)?.id)+1} / ${backgroundsFor(e.id).length}</span><button data-action="cycle-background" data-id="${e.id}" data-step="1" aria-label="Fondo siguiente">${icon('right',16)}</button><button data-action="open-background" data-id="${e.id}" aria-label="Abrir galería de fondos" title="Galería de fondos">${icon('grid',16)}</button></div>`:''}</section>
  <div class="section-head"><h2>Experiencias</h2><span>4 disponibles</span></div>
  <div class="experience-grid">${experiences.map(e=>`<button data-action="select" data-id="${e.id}" aria-pressed="${e.id===selected}" class="experience ${e.id===selected?'selected':''}"><div class="card-art" style="background-image:url('${art(e.id)}')"></div><div class="card-info"><div class="card-title">${e.name}</div><div class="card-sub">${e.sub}</div></div></button>`).join('')}</div>`;
}
function installs(){
  return heading('Instalaciones','Cada experiencia utiliza su propia carpeta de juego.')+
  `<section class="panel">${experiences.map(e=>`<div class="install-row"><div class="mini-art" style="background-image:url('${art(e.id)}')"></div><div class="grow"><h3>${e.name}</h3><div class="hint">${esc(state.instances[e.id]||'Instancia sin configurar')}</div></div><button class="secondary" data-action="new-instance" data-id="${e.id}">Crear</button><button class="secondary" data-action="instance" data-id="${e.id}">Configurar</button></div>`).join('')}</section>
  <button class="secondary" data-action="go-settings">${icon('settings',16)} Ajustes de instalaciones</button>`;
}
function captures(){
  return heading('Capturas','Tus capturas de las instancias de Eternal Craft.')+
  (shots.length?`<div class="shots">${shots.map((s,i)=>`<button data-action="shot" data-index="${i}" aria-label="Abrir captura"><img src="${esc(s.url)}" alt="Captura de ${esc(s.experience)}"></button>`).join('')}</div>`:
  `<section class="panel empty"><div>${icon('image',34)}<h2>No hay capturas todavía</h2><p>Las capturas de tus instancias aparecerán aquí cuando estén disponibles.</p><button class="secondary" data-action="refresh-shots">Actualizar</button></div></section>`);
}
function settings(){
  return heading('Ajustes','Configura tu experiencia de escritorio.')+`<div class="settings-grid">
  <section class="panel"><h2>Cuenta</h2><p>${state.username?'Perfil local: '+esc(state.username):'No hay un perfil local seleccionado.'}</p><button class="secondary" data-action="account">Gestionar cuenta</button></section>
  <section class="panel"><h2>Apariencia</h2><p>Interfaz oscura de Eternal Craft.</p><div class="row"><button class="secondary" data-action="scene-settings">Elegir fondos</button><button class="secondary" data-action="rotation-settings">Rotación de fondos</button><button class="secondary" data-action="theme">Color de acento</button><button class="secondary" data-action="motion" aria-pressed="${state.motion!==false}">Animaciones ${state.motion!==false?'activadas':'desactivadas'}</button><button class="secondary" data-action="collapse">${state.compact?'Expandir':'Minimizar'} navegación</button></div></section>
  <section class="panel"><h2>Lanzamiento</h2><p>Configura Java y la memoria para ejecutar Minecraft directamente.</p><button class="secondary" data-action="runtime-settings">Configurar Java</button></section>
  <section class="panel"><h2>Modpacks</h2><p>Configura las fuentes y los archivos personales que deben conservarse.</p><div class="row"><button class="secondary" data-action="feeds">Configurar fuentes</button><button class="secondary" data-action="root">Carpeta de instancias</button></div></section>
  <section class="panel"><h2>Administración local</h2><p>Prepara una publicación de modpack desde una carpeta de archivos.</p><button class="secondary" data-action="go-admin">Abrir herramientas</button></section>
  <section class="panel"><h2>Actualizaciones</h2><p>Comprueba la versión publicada del launcher.</p><button class="secondary" data-action="update-settings">Configurar y comprobar</button></section></div>`;
}
function admin(){return heading('Administración local','Prepara los archivos de distribución desde este equipo.')+`<section class="panel"><h2>Publicar modpack</h2><p>Selecciona una carpeta de origen y una carpeta de publicación. Se generará un manifiesto con las versiones de cada archivo.</p><label class="field">Experiencia<select id="admin-id">${experiences.map(e=>`<option value="${e.id}">${e.name}</option>`).join('')}</select></label>
  <label class="field">Carpeta de origen<div class="row"><input id="source" class="grow" readonly placeholder="Seleccionar carpeta"><button class="secondary" data-action="pick-source">Elegir</button></div></label>
  <label class="field">Carpeta de publicación<div class="row"><input id="destination" class="grow" readonly placeholder="Seleccionar carpeta"><button class="secondary" data-action="pick-destination">Elegir</button></div></label>
  <label class="field">Versión<input id="pack-version" value="1.0.0"></label>
  <div class="row"><button class="secondary" data-action="import-file">Añadir o reemplazar archivo</button><button class="primary" data-action="publish">Generar publicación</button></div></section>`;}
async function save(){await call('save',state)}
async function loadShots(){try{shots=await call('shots')}catch{shots=[]}if(page==='shots')render()}
function field(label,id,value='',type='text',hint=''){return `<label class="field">${label}<input id="${id}" type="${type}" value="${esc(value)}">${hint?`<small>${hint}</small>`:''}</label>`}
function value(id){return document.getElementById(id)?.value.trim()||''}
function accountDialog(){dialog('Cuenta de Minecraft',`<p>Configura tu perfil local para servidores que admitan modo offline.</p>${field('Nombre del perfil offline','username',state.username,'text','Entre 3 y 16 letras, números o guiones bajos.')}<p class="hint">El inicio de sesión Microsoft todavía no está disponible.</p>`,btn('Guardar perfil','save-account',true))}
function versionForm(id,config=null){
  const editing=!!config,loader=config?.loader||'vanilla';
  const body=(editing?'':field('Identificador de instancia','new-name',state.instances[id]||id))+
    '<label class="field">Versión de Minecraft<input id="mc-version" list="mc-catalog" value="'+esc(config?.minecraft||'')+'" placeholder="Por ejemplo 1.20.1" autocomplete="off"><datalist id="mc-catalog"></datalist></label>'+
    '<p class="hint" id="catalog-status">Consultando versiones oficiales…</p>'+
    '<label class="field">Cargador<select id="loader">'+['vanilla','fabric','forge'].map(v=>'<option value="'+v+'" '+(v===loader?'selected':'')+'>'+v[0].toUpperCase()+v.slice(1)+'</option>').join('')+'</select></label>'+
    field('Versión del cargador','loader-version',config?.loaderVersion||'','text','Déjalo vacío para Vanilla.');
  dialog(editing?'Modificar versión':'Crear instalación',body,btn(editing?'Guardar versión':'Crear instalación',editing?'save-version':'confirm-instance',true,'data-id="'+id+'"'));
  call('catalog').then(versions=>{
    const list=document.getElementById('mc-catalog'),status=document.getElementById('catalog-status');
    if(!list||!status)return;
    list.innerHTML=versions.map(v=>'<option value="'+esc(v)+'"></option>').join('');
    status.textContent='Selecciona una versión publicada o escribe su identificador.';
  }).catch(()=>{const status=document.getElementById('catalog-status');if(status)status.textContent='Catálogo no disponible. Puedes escribir la versión.'});
}
function backgroundDialog(experience,reset=true){
  if(reset){
    window.pendingBackgrounds={...state.backgrounds};
    window.pendingFavorites=[...(state.backgroundFavorites||[])];
    window.backgroundFavoritesOnly=false;
  }
  const all=backgroundsFor(experience);
  const selected=window.pendingBackgrounds[experience]||currentBackground(experience)?.id;
  const list=window.backgroundFavoritesOnly?all.filter(x=>window.pendingFavorites.includes(x.id)):all;
  const options=experiences.map(e=>'<option value="'+e.id+'" '+(e.id===experience?'selected':'')+'>'+esc(e.name)+'</option>').join('');
  const tiles=list.map(x=>{
    const favorite=window.pendingFavorites.includes(x.id);
    return '<div class="background-option"><button class="background-tile" data-action="pick-background" data-id="'+esc(x.id)+'" aria-pressed="'+(x.id===selected)+'"><img src="../assets/backgrounds/'+esc(x.file)+'" alt=""><span>'+esc(x.label)+'</span><small>'+esc(x.credit)+'</small></button>'+
      '<button class="favorite-background" data-action="toggle-favorite" data-id="'+esc(x.id)+'" aria-label="'+(favorite?'Quitar de favoritos':'Añadir a favoritos')+'" aria-pressed="'+favorite+'">'+(favorite?'★':'☆')+'</button></div>';
  }).join('');
  const filter='<button class="secondary favorite-filter" data-action="filter-favorites" aria-pressed="'+window.backgroundFavoritesOnly+'">★ Solo favoritos</button>';
  dialog('Fondos de experiencias','<label class="field">Experiencia<select id="background-experience">'+options+'</select></label>'+filter+
    '<div class="background-picker">'+(tiles||'<p class="hint">Todavía no hay favoritos para esta experiencia.</p>')+'</div>',btn('Cancelar','close')+btn('Guardar','save-background',true));
}
function rotationDialog(){
  dialog('Rotación de fondos','<label class="field">Al abrir el launcher<select id="rotation-mode"><option value="off">Mantener el fondo elegido</option><option value="all">Elegir entre todos los fondos</option><option value="favorites">Elegir solo entre favoritos</option></select></label><p>La rotación se realiza una vez al abrir. Si hay menos de dos fondos disponibles, se conserva la elección.</p>',btn('Cancelar','close')+btn('Guardar','save-rotation',true));
  document.getElementById('rotation-mode').value=state.backgroundRotation||'off';
}
document.addEventListener('change',ev=>{if(ev.target.id==='background-experience')backgroundDialog(ev.target.value,false)});
function runtimeDialog(){dialog('Configuración de Java',
  '<label>Distribución de Java<select id="java-mode"><option value="managed" '+(state.javaMode!=='custom'?'selected':'')+'>Automática · Eternal Craft</option><option value="custom" '+(state.javaMode==='custom'?'selected':'')+'>Ejecutable personalizado</option></select></label>'+
  '<p class="hint">El modo automático descarga la versión requerida por Minecraft.</p>'+
  field('Ejecutable personalizado','java-path',state.javaPath||'java','text','Se utiliza cuando eliges el modo personalizado.')+btn('Buscar ejecutable','pick-java')+field('Memoria máxima en MB','memory',state.memory||4096,'number'),btn('Guardar','save-runtime',true))}
function feedsDialog(){dialog('Fuentes de modpacks',experiences.map(e=>field(e.name+' · URL del manifiesto','feed-'+e.id,state.feeds[e.id]||'','url')).join('')+
  field('Rutas personales que se conservan','preserve',state.preserve.join(', '),'text','Separa archivos o carpetas con comas.'),btn('Guardar','save-feeds',true))}
function updateDialog(){dialog('Actualizaciones del launcher',field('URL del servidor de actualizaciones','update-url',state.updateUrl,'url','Servidor de publicación compatible con electron-builder y latest.yml.'),btn('Guardar y comprobar','check-update',true))}
document.addEventListener('click',async ev=>{
  const b=ev.target.closest('button');if(!b)return;
  try{
    if(b.dataset.page){page=b.dataset.page;closeDialog();render();if(page==='shots')await loadShots();return}
    const a=b.dataset.action,id=b.dataset.id;
    if(a==='close'){closeDialog();return}
    if(a==='collapse'){state.compact=!state.compact;await save();render();return}
    if(a==='select'){selected=id;state.selected=id;await save();render();return}
    if(a==='account'){accountDialog();return}
    if(a==='save-account'){state.username=value('username');await save();closeDialog();render();toast('Perfil guardado');return}
    if(a==='go-settings'){page='settings';render();return}
    if(a==='go-admin'){page='admin';render();return}
    if(a==='runtime-settings'){runtimeDialog();return}
    if(a==='pick-java'){let p=await call('pick','executable');if(p)document.getElementById('java-path').value=p;return}
    if(a==='save-runtime'){let memory=Number(value('memory'));if(!Number.isSafeInteger(memory)||memory<1024){toast('La memoria mínima es 1024 MB.');return}state.javaMode=value('java-mode')==='custom'?'custom':'managed';state.javaPath=value('java-path')||'java';state.memory=memory;await save();closeDialog();toast('Java configurado');return}
    if(a==='root'){let p=await call('pick','folder');if(p){state.root=p;await save();toast('Carpeta de instancias guardada')}return}
    if(a==='feeds'){feedsDialog();return}
    if(a==='root'){let p=await call('pick','folder');if(p){state.root=p;await save();toast('Carpeta de instancias guardada')}return}
    if(a==='save-feeds'){for(const e of experiences)state.feeds[e.id]=value('feed-'+e.id);state.preserve=value('preserve').split(',').map(x=>x.trim()).filter(Boolean);await save();closeDialog();toast('Fuentes guardadas');return}
    if(a==='instance'){dialog('Configurar instancia',field('Carpeta de instancia','instance-name',state.instances[id]||id)+field('Servidor de Minecraft','server',state.servers[id]||'','text','Dirección y puerto opcional para conectar al jugar.'),btn('Modificar versión','edit-version',false,`data-id="${id}"`)+btn('Guardar','save-instance',true,`data-id="${id}"`));return}
    if(a==='new-instance'){versionForm(id);return}
    if(a==='edit-version'){const config=await call('readInstance',id);versionForm(id,config);return}
    if(a==='save-version'){
      b.disabled=true;
      try{
        await call('updateInstance',id,{minecraft:value('mc-version'),loader:value('loader'),loaderVersion:value('loader-version')});
        closeDialog();render();toast('Versión guardada');
      }finally{b.disabled=false}
      return
    }
    if(a==='confirm-instance'){let name=value('new-name');b.disabled=true;try{await call('createInstance',{id,name,minecraft:value('mc-version'),loader:value('loader'),loaderVersion:value('loader-version')});state.instances[id]=name;await save();closeDialog();render();toast('Instalación creada')}finally{b.disabled=false}return}
    if(a==='save-instance'){state.instances[id]=value('instance-name');state.servers[id]=value('server');await save();closeDialog();render();return}
    if(a==='scene-settings'){backgroundDialog('siege');return}
    if(a==='open-background'){backgroundDialog(id);return}
    if(a==='pick-background'){
      const experience=document.getElementById('background-experience').value;
      window.pendingBackgrounds[experience]=id;
      document.querySelectorAll('[data-action="pick-background"]').forEach(el=>el.setAttribute('aria-pressed',String(el.dataset.id===id)));return
    }
    if(a==='toggle-favorite'){
      const experience=document.getElementById('background-experience').value;
      const favorites=window.pendingFavorites;
      const favorite=!favorites.includes(id);
      window.pendingFavorites=favorite?[...favorites,id]:favorites.filter(x=>x!==id);
      if(window.backgroundFavoritesOnly)backgroundDialog(experience,false);
      else{b.textContent=favorite?'★':'☆';b.setAttribute('aria-pressed',String(favorite));b.setAttribute('aria-label',favorite?'Quitar de favoritos':'Añadir a favoritos')}
      return
    }
    if(a==='filter-favorites'){
      const experience=document.getElementById('background-experience').value;
      window.backgroundFavoritesOnly=!window.backgroundFavoritesOnly;backgroundDialog(experience,false);return
    }
    if(a==='save-background'){
      state.backgrounds={...window.pendingBackgrounds};state.backgroundFavorites=[...window.pendingFavorites];
      await save();closeDialog();render();return
    }
    if(a==='rotation-settings'){rotationDialog();return}
    if(a==='save-rotation'){
      const mode=value('rotation-mode');state.backgroundRotation=['all','favorites'].includes(mode)?mode:'off';
      await save();closeDialog();render();toast('Rotación guardada');return
    }
    if(a==='cycle-background'){
      const list=backgroundsFor(id);if(list.length<2)return;
      const index=list.findIndex(x=>x.id===currentBackground(id)?.id),step=Number(b.dataset.step)||1;
      state.backgrounds={...state.backgrounds,[id]:list[(index+step+list.length)%list.length].id};
      await save();render();return
    }
    if(a==='motion'){state.motion=state.motion===false;await save();render();return}
    if(a==='theme'){dialog('Color de acento',`<label class="field">Paleta<select id="theme"><option value="glacier">Azul glaciar</option><option value="sapphire">Azul zafiro</option><option value="indigo">Azul índigo</option></select></label>`,btn('Guardar','save-theme',true));document.getElementById('theme').value=state.theme;return}
    if(a==='save-theme'){state.theme=value('theme');await save();closeDialog();render();return}
    if(a==='refresh-shots'){await loadShots();return}
    if(a==='shot'){await call('openShot',Number(b.dataset.index));return}
    if(a==='update-settings'){updateDialog();return}
    if(a==='check-update'){state.updateUrl=value('update-url');await save();let r=await call('checkUpdate');closeDialog();if(r.available)dialog('Actualización disponible',`<p>Versión publicada ${esc(r.version)}.</p>`,btn('Más tarde','close')+btn('Descargar e instalar','install-update',true));else toast('El launcher está actualizado');return}
    if(a==='install-update'){b.disabled=true;b.textContent='Descargando…';try{await call('installUpdate')}finally{b.disabled=false}return}
    if(a==='pick-source'||a==='pick-destination'){let p=await call('pick','folder');if(p)document.getElementById(a==='pick-source'?'source':'destination').value=p;return}
    if(a==='import-file'){if(!value('source')){toast('Selecciona primero la carpeta de origen.');return}
      dialog('Añadir archivo',field('Ruta relativa de destino','relative','','text','Por ejemplo mods/archivo.jar.'),btn('Elegir archivo','confirm-import',true));return}
    if(a==='confirm-import'){let relative=value('relative');if(!relative){toast('Indica la ruta de destino.');return}let file=await call('pick','file');if(file){await call('importFile',{source:value('source'),relative,file});closeDialog();toast('Archivo incorporado')}return}
    if(a==='publish'){if(!value('source')||!value('destination')||!value('pack-version')){toast('Completa las carpetas y la versión.');return}
      b.disabled=true;try{let r=await call('publish',{source:value('source'),destination:value('destination'),version:value('pack-version'),id:value('admin-id')});toast(`Publicación preparada: ${r.count} archivos`)}finally{b.disabled=false}return}
    if(a==='play'){
      if(busy)return;
      if(!state.username){accountDialog();return}
      if(!state.instances[id]){dialog('Configurar experiencia','<p>Crea la instalación de esta experiencia antes de jugar.</p>',btn('Ir a instalaciones','go-install',true));return}
      busy=true;
      try{
        b.disabled=true;
        const plan=await call('plan',id);window.pendingPlay=id;window.pendingPlan=plan;
        if(!plan.game.ready||plan.files.length){
          const gameText=plan.game.ready?'':'<p>Se instalará Minecraft '+esc(plan.game.minecraft)+' con '+esc(plan.game.loader)+'. También se preparará Java si hace falta.</p>';
          const packText=plan.files.length?'<p>Modpack · '+plan.files.length+' archivos, '+(plan.bytes/1048576).toFixed(1)+' MB.</p>':'';
          dialog('Preparar experiencia',gameText+packText,btn('Cancelar','close')+btn('Descargar y jugar','confirm-play',true));
        }else await launch(id);
      }finally{busy=false;b.disabled=false}return
    }
    if(a==='go-install'){page='installs';closeDialog();render();return}
    if(a==='confirm-play'){
      if(busy)return;busy=true;b.disabled=true;
      const id=window.pendingPlay,plan=window.pendingPlan;
      dialog('Preparando experiencia','<p id="game-progress">Preparando archivos…</p><div class="progress"><i style="width:35%"></i></div>','');
      try{
        if(!plan.game.ready)await call('prepareGame',id);
        if(plan.files.length){const label=document.getElementById('game-progress');if(label)label.textContent='Actualizando modpack…';await call('sync',id)}
        closeDialog();await launch(id);
      }catch(e){closeDialog();throw e}finally{busy=false}
      return
    }
  }catch(err){toast(err.message||'No se pudo completar la acción.')}
});
async function launch(id){await call('launch',id);toast('Minecraft iniciado')}
if(desktop?.onProgress)desktop.onProgress(message=>{const el=document.getElementById('game-progress');if(el)el.textContent=message});
document.addEventListener('keydown',e=>{if(e.key==='Escape'&&!busy)closeDialog()});
(async()=>{
  try{state={...defaults,...await call('load')};selected=experiences.some(e=>e.id===state.selected)?state.selected:'siege'}catch{}
  if(state.backgroundRotation&&state.backgroundRotation!=='off'&&window.ecBackgroundPreferences){
    const next=window.ecBackgroundPreferences.rotate(window.EC_BACKGROUNDS||[],state.backgrounds,state.backgroundFavorites,state.backgroundRotation);
    if(JSON.stringify(next)!==JSON.stringify(state.backgrounds)){state.backgrounds=next;try{await save()}catch{}}
  }
  render();
  if(desktop&&state.updateUrl){
    try{const r=await call('checkUpdate');if(r.available)dialog('Actualización disponible',`<p>Versión publicada ${esc(r.version)}.</p>`,btn('Más tarde','close')+btn('Descargar e instalar','install-update',true))}catch{}
  }
})();

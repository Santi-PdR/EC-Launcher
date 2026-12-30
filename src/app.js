const icons = {
  bell:'<path d="M18 8a6 6 0 0 0-12 0c0 7-3 8-3 9h18c0-1-3-2-3-9M10 20h4"/>',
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
function brandLogo(){return `<img class="brand-mark" src="../assets/eternal-icon${['winter','christmas','yearend'].includes(seasonNow())?'-winter':''}.png" alt="">`}
const experiences=[
  {id:'siege',name:'SIEGE',sub:'Asedio táctico',tag:'Combate por equipos',quote:'Nothing to say, after all this time?',desc:'Dummies vs Noobs'},
  {id:'ghouls',name:'GHOULS',sub:'Supervivencia cooperativa',tag:'Supervivencia',quote:'Hold steady!',desc:'Supervivencia cooperativa'},
  {id:'eternal',name:'ETERNAL · SEASON 3',sub:'Mundo de temporada',tag:'Aventura',quote:'And the universe said I love you.',desc:'Mundo de temporada'},
  {id:'jobs',name:'JOBS',sub:'Ascenso dimensional',tag:'Objetivos por dimensión',quote:'Find your way back to the Overworld.',desc:'Fuiste secuestrado y llevado a otra dimensión. Cumple objetivos para ascender hasta regresar al Overworld.'}
];
const serverStatuses={},packTasks=new Map(),taskProgress=new Map(),seenPacks=new Set(),packQueue=[];let packChecking=false;
function openSkinEditor(){
 dialog('Editor de skin','<div class="skin-editor"></div>',btn('Exportar PNG','editor-export')+btn('Guardar skin','editor-save',true));
 window.activeEditor=window.ECSkinEditor.mount(document.querySelector('.skin-editor'),skinPreview||defaultSkin,state.skinModel==='slim');
}
function compareSkins(){
 window.compareSkin=skinPreview||defaultSkin;
 dialog('Comparar skins','<div class="skin-compare"><section><h3>Actual</h3><div class="skin-view compare-left" tabindex="0"></div></section><section><h3>Alternativa</h3><div class="skin-view compare-right" tabindex="0"></div></section></div>',
 btn('Elegir PNG','compare-pick')+btn('Usar alternativa','compare-save',true));
 window.ECSkinView.mount(document.querySelector('.compare-left'),skinPreview||defaultSkin,state.skinModel==='slim');
 window.ECSkinView.mount(document.querySelector('.compare-right'),window.compareSkin,state.skinModel==='slim');
}
let communityView='channels',calendarDay=0,calendarMonth=new Date(new Date().getFullYear(),new Date().getMonth(),1),ownerRemoteConfig={},ownerExperience='siege',ownerPackStatus=null,ownerAnnouncements=[];
const navItems=[['home','Portada','home'],['installs','Instalaciones','layers'],['shots','Galería','image'],['community','Comunidad','globe'],['settings','Ajustes','settings']];
const backgroundsFor=id=>(window.EC_COVERS||[]).filter(x=>x.experience===id);
function currentBackground(id){
  const list=backgroundsFor(id);
  return list.find(x=>x.id===state.backgrounds?.[id])||list[0];
}
const art=id=>'../assets/covers/'+(currentBackground(id)?.file||id+'.jpg');
const ambient=id=>art(id);
const defaultSkin='../assets/steve.png';
let headPreview='';
async function updateHead(){try{headPreview=await window.ECSkinView.head(skinPreview||defaultSkin)}catch{headPreview=''}}
const esc=v=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const defaults={compact:false,motion:true,backgrounds:{},backgroundFavorites:[],backgroundRotation:'all',rotationSeconds:15,rotationVersion:1,theme:'glacier',season:'auto',performance:{},skinModel:'classic',communityFeed:'',communityUrl:'',username:'',selected:'siege',javaMode:'managed',javaPath:'java',memory:4096,root:'',updateUrl:'',instances:{},servers:{},feeds:{},preserve:['saves','screenshots','options.txt','resourcepacks','shaderpacks']};
const desktop=window.ecDesktop;
let downloadStarted=0, lastSceneChange=Date.now(), sceneBusy=false;
const sceneQuoteIndex={};
const quoteFor=id=>window.ecScenes.quote(id,sceneQuoteIndex[id]||0);
let state={...defaults}, page='home', selected='siege', shots=[], busy=false, toastTimer, skinPreview='', playStats={}, overview={}, shotFilter='all', communityData={channels:[]}, communityChannel='', settingsSection='appearance';
function previewLoad(){try{return JSON.parse(localStorage.getItem('ec-state')||'{}')}catch{return {}}}
async function call(method,...args){
  if(desktop)return desktop[method](...args);
  if(method==='load')return previewLoad();
  if(method==='save'){localStorage.setItem('ec-state',JSON.stringify(args[0]));return true}
  if(method==='shots')return [];
  if(method==='community')return {channels:[]};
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
  lastSceneChange=Date.now();
  document.body.dataset.theme=state.theme;
  document.body.dataset.season=seasonNow();
  document.body.dataset.motion=state.motion===false?'off':'on';
  document.body.dataset.performance=state.launcherPerformance||'balanced';
  let current=navItems.find(n=>n[0]===page)?.[1]||({account:'Cuenta',community:'Comunidad',admin:'Administración'}[page]||'Eternal Craft');
  document.querySelector('#app').innerHTML=`<div class="shell ${state.compact?'compact':''}"><aside class="sidebar"><div class="brand">${brandLogo()}<div class="brand-copy"><div class="brand-name">Eternal Craft</div><div class="brand-sub">LAUNCHER</div></div></div>
  <div class="nav-caption">NAVEGACIÓN</div><nav class="nav" aria-label="Navegación principal">${navItems.map(([id,label,ic])=>`<button data-page="${id}" title="${label}" class="${page===id?'active':''}" ${page===id?'aria-current="page"':''}>${icon(ic)}<span class="nav-label">${label}</span></button>`).join('')}</nav>
  <div class="sidebar-bottom"><div class="sidebar-version">Eternal Craft &nbsp;·&nbsp; v0.2.0</div><button class="collapse" data-action="collapse" title="Plegar o desplegar navegación">${icon('collapse')}<span>Minimizar menú</span></button></div></aside>
  <div class="workspace" data-page="${page}" style="--ambient-art:url('${ambient(selected)}')"><header class="topbar"><div class="breadcrumb"><span>Eternal Craft</span>${icon('right',14)}<strong>${current}</strong></div><div class="top-actions"><button class="notice-button" data-action="notifications" aria-label="Notificaciones">${icon('bell',20)}<span class="notice-count" hidden></span></button><button class="account" data-action="account-page"><span class="avatar">${headPreview?`<img src="${headPreview}" alt="">`:icon('user',21)}</span><span><div class="account-name">${esc(state.username||'Invitado')}</div><div class="account-meta">${state.username?'Perfil local':'Cuenta Minecraft'}</div></span><span class="chevron">${icon('down',16)}</span></button></div></header>
  <main class="content">${page==='home'?home():page==='installs'?installs():page==='shots'?captures():page==='settings'?settings():page==='account'?accountPage():page==='community'?communityPage():admin()}</main></div></div>`;
  updateNoticeBadge();
  if(page==='account')window.ECSkinView?.mount(document.querySelector('.skin-view'),skinPreview||defaultSkin,!!skinPreview&&state.skinModel==='slim');
  if(page==='admin')syncOwnerProvider();
}
function home(){
  const e=experiences.find(x=>x.id===selected)||experiences[0], index=experiences.indexOf(e)+1;
  return heading('Portada','Elige una experiencia y entra al mundo de Eternal Craft.')+
  `<section class="hero" data-experience="${e.id}" data-background="${esc(currentBackground(e.id)?.id||'')}" aria-label="Experiencia seleccionada"><div class="hero-art" style="background-image:url('${art(e.id)}')"></div><div class="hero-shade"></div><div class="season-trim" aria-hidden="true"></div>
  <div class="scene-particles" aria-hidden="true">${Array.from({length:12},(_,i)=>'<i style="--n:'+i+'"></i>').join('')}</div>
  <div class="hero-content"><div class="hero-tag">${icon('cube',15)} ${e.tag}</div><h2>${e.name}</h2><p class="hero-description">“${esc(quoteFor(e.id))}”</p>${e.id==='jobs'?`<p class="hero-lore">${esc(e.desc)}</p>`:''}
  <div class="hero-meta"><span class="server-status" data-id="${e.id}">${icon('globe',16)} ${esc(statusText(e.id))}</span><span>${icon('layers',16)} Modpack oficial</span></div>
  <button class="primary play" data-action="play" data-id="${e.id}">${icon('play',19)} JUGAR</button></div><div class="hero-index">${String(index).padStart(2,'0')} / 04</div>${backgroundsFor(e.id).length>1?`<div class="scene-controls"><button data-action="cycle-background" data-id="${e.id}" data-step="-1" aria-label="Portada anterior">${icon('right',16)}</button><span>Portada ${backgroundsFor(e.id).findIndex(x=>x.id===currentBackground(e.id)?.id)+1} / ${backgroundsFor(e.id).length}</span><button data-action="cycle-background" data-id="${e.id}" data-step="1" aria-label="Portada siguiente">${icon('right',16)}</button><button data-action="open-background" data-id="${e.id}" aria-label="Abrir galería de fondos" title="Galería de fondos">${icon('grid',16)}</button></div>`:''}</section>
  <div class="section-head"><h2>Experiencias</h2><span>4 disponibles</span></div>
  <div class="experience-grid">${experiences.map(e=>`<button data-action="select" data-id="${e.id}" data-cover="${esc(currentBackground(e.id)?.id||'')}" aria-pressed="${e.id===selected}" class="experience ${e.id===selected?'selected':''}"><div class="card-art" style="background-image:url('${art(e.id)}')"><div class="cover-title"><div class="card-title">${e.name}</div><div class="card-sub">“${esc(quoteFor(e.id))}”</div></div></div></button>`).join('')}</div>`;
}
function seasonNow(){return window.ecSeasons.current(state.season)}
function installs(){
  return heading('Instalaciones','Gestiona cada instancia, sus versiones y sus opciones de rendimiento.')+
  '<section class="panel">'+experiences.map(e=>{
    const o=overview[e.id],configured=!!state.instances[e.id];
    const status=!configured?'Sin configurar':o?.error?o.error:o?.ready?'Lista para jugar':o?'Preparación pendiente':'Comprobando instalación…';
    return '<div class="install-row"><div class="mini-art" style="background-image:url('+art(e.id)+')"></div><div class="grow"><h3>'+e.name+'</h3><div class="hint">'+esc(state.instances[e.id]||'Instancia sin configurar')+' · '+esc(status)+'</div></div>'+
      (configured?'<button class="secondary" data-action="performance" data-id="'+e.id+'">Rendimiento</button><button class="secondary" data-action="personal-mods" data-id="'+e.id+'">Mods personales</button><button class="secondary" data-action="restore-pack" data-id="'+e.id+'">Restaurar</button><button class="secondary" data-action="diagnostics" data-id="'+e.id+'">Diagnóstico</button><button class="secondary" data-action="instance" data-id="'+e.id+'">Configurar</button>':'<button class="secondary" data-action="new-instance" data-id="'+e.id+'">Crear</button>')+'</div>';
  }).join('')+'</section><button class="secondary" data-action="go-settings">'+icon('settings',16)+' Ajustes de instalaciones</button>';
}
function captures(){
  const filtered=shots.map((s,i)=>({...s,index:i})).filter(s=>shotFilter==='all'||s.experience===shotFilter);
  return heading('Galería','Capturas de Minecraft, imágenes del portapapeles y vídeos que añadas a cada instancia.')+
  '<div class="row gallery-tools"><label class="field">Instancia<select id="shot-filter"><option value="all">Todas</option>'+experiences.map(e=>'<option value="'+e.id+'" '+(shotFilter===e.id?'selected':'')+'>'+e.name+'</option>').join('')+'</select></label>'+
  btn('Añadir archivos','add-media')+btn('Pegar captura','paste-media')+btn('Carpetas vinculadas','media-folders')+btn('Actualizar','refresh-shots')+'</div>'+
  (filtered.length?'<div class="shots media-grid">'+filtered.map(s=>'<button data-action="shot" data-index="'+s.index+'" aria-label="Abrir '+esc(s.name)+'">'+
    (s.kind==='video'?'<video src="'+esc(s.url)+'" preload="metadata" muted></video><span class="video-badge">▶ Vídeo</span>':'<img src="'+esc(s.url)+'" alt="'+esc(s.name)+'">')+
    '<span class="media-caption">'+esc(experiences.find(e=>e.id===s.experience)?.name||s.experience)+'</span></button>').join('')+'</div>':
  '<section class="panel empty"><div>'+icon('image',34)+'<h2>No hay archivos en esta vista</h2><p>Las capturas F2 aparecen desde la carpeta de la instancia. Añade imágenes o vídeos de Medal, o pega una captura de Windows.</p></div></section>');
}
function accountPage(){
 const rows=experiences.map(e=>({e,...(playStats[e.id]||{})}));
 const total=rows.reduce((n,r)=>n+(r.milliseconds||0),0),sessions=rows.reduce((n,r)=>n+(r.sessions||0),0);
 const top=[...rows].sort((a,b)=>(b.milliseconds||0)-(a.milliseconds||0))[0];
 const last=rows.filter(r=>r.lastPlayed).sort((a,b)=>Date.parse(b.lastPlayed)-Date.parse(a.lastPlayed))[0];
 const date=last?new Date(last.lastPlayed).toLocaleDateString('es',{day:'numeric',month:'short',year:'numeric'}):'Sin registro';
 return heading('Cuenta','Tu perfil, skin y actividad de juego.')+
 `<section class="account-banner"><div class="account-avatar">${headPreview?`<img src="${esc(headPreview)}" alt="">`:icon('user',30)}</div>
 <div class="grow"><div class="eyebrow">PERFIL DE MINECRAFT</div><h2>${esc(state.username||'Invitado')}</h2><span class="profile-badge">Perfil offline</span></div>
 ${btn('Editar perfil','account')}</section>
 <div class="account-layout account-detail"><section class="panel skin-panel"><div class="account-panel-head"><h2>Tu skin</h2><span>${state.skinModel==='slim'?'Modelo slim':'Modelo clásico'}</span></div>
 <div class="skin-view" tabindex="0" aria-label="Modelo 3D de skin. Usa las flechas para girar."></div>
 <p class="skin-hint">Arrastra el modelo o usa las flechas para girarlo.</p>
 <div class="row">${btn('Elegir skin PNG','choose-skin')}${btn('Cambiar modelo','skin-model')+btn('Editar skin','edit-skin')+btn('Comparar','compare-skin')}</div></section>
 <section class="panel activity-panel"><div class="account-panel-head"><h2>Actividad</h2><span>En este equipo</span></div>
 <div class="activity-summary"><div><small>Tiempo total</small><strong>${hours(total)}</strong></div><div><small>Sesiones</small><strong>${sessions}</strong></div></div>
 <div class="activity-highlight"><span>Más jugada</span><strong>${total?esc(top.e.name):'Sin sesiones'}</strong></div>
 <div class="activity-highlight"><span>Última sesión</span><strong>${esc(date)}</strong></div>
 <h3 class="stats-title">Por experiencia</h3>
 ${rows.map(r=>`<div class="activity-row"><div><strong>${esc(r.e.name)}</strong><small>${r.sessions||0} sesiones · ${hours(r.milliseconds||0)}</small></div>
 <div class="activity-bar"><i style="width:${total?Math.min(100,100*(r.milliseconds||0)/total):0}%"></i></div>
 <button class="setting-action" data-action="account-gallery" data-id="${r.e.id}" aria-label="Galería de ${esc(r.e.name)}">${icon('image',17)}</button></div>`).join('')}
 </section></div>`;
}
function hours(ms){return (ms/3600000).toFixed(1)+' h'}
function downloadRate(m){const elapsed=(Date.now()-downloadStarted)/1000;if(!downloadStarted||elapsed<1||!m.done||!m.total)return '';const speed=m.done/elapsed;return ' · '+(speed/1048576).toFixed(1)+' MB/s · '+Math.ceil((m.total-m.done)/speed)+' s restantes'}
function communityChannelsPage(){
 const channels=communityData.channels||[],channel=channels.find(c=>c.id===communityChannel)||channels[0];
 return `<div class="community-layout"><nav class="community-nav" aria-label="Canales de comunidad"><div class="eyebrow">CANALES</div>
 ${channels.map(c=>`<button data-action="community-channel" data-id="${c.id}" class="${channel?.id===c.id?'active':''}" ${channel?.id===c.id?'aria-current="page"':''}><span>#</span>${esc(c.name)}</button>`).join('')}
 </nav><section class="community-content"><header class="community-head"><div><h2>${channel?'# '+esc(channel.name):'Noticias'}</h2><p>${esc(channel?.description||'Publicaciones de la comunidad')}</p></div>
 <div class="row">${btn('Actualizar','refresh-community')}${channel?.url?`<button class="secondary" data-action="open-channel" data-url="${esc(channel.url)}">Abrir en Discord</button>`:''}</div></header>
 ${channel?.messages?.length?[...channel.messages].sort((a,b)=>Number(b.pinned)-Number(a.pinned)).map(m=>`<article class="news-card ${m.pinned?'pinned':''}">${m.pinned?'<span class="pin-label">Fijado</span>':''}${m.title?`<h3>${esc(m.title)}</h3>`:''}<p>${esc(m.text)}</p><footer><span>${esc(m.author)}</span><time>${esc(m.date)}</time></footer></article>`).join(''):
 `<div class="empty-community">${icon('globe',28)}<h3>Sin publicaciones</h3><p>${channel?'Este canal todavía no tiene anuncios.':'Cuando el propietario publique un canal, aparecerá aquí.'}</p>
 ${state.communityUrl?btn('Abrir Discord','open-community'):''}</div>`}
 </section></div>`;
}
function calendarPage(){
 const y=calendarMonth.getFullYear(),m=calendarMonth.getMonth(),offset=(new Date(y,m,1).getDay()+6)%7,days=new Date(y,m+1,0).getDate();
 const events=(communityData.events||[]).filter(e=>{const d=new Date(e.startsAt);return d.getFullYear()===y&&d.getMonth()===m}).sort((a,b)=>Date.parse(a.startsAt)-Date.parse(b.startsAt));
 const dayOf=e=>new Date(e.startsAt).getDate(),shown=calendarDay?events.filter(e=>dayOf(e)===calendarDay):events;
 return `<section class="calendar-panel"><header class="community-head"><h2>${calendarMonth.toLocaleDateString('es',{month:'long',year:'numeric'})}</h2>
 <div class="row">${btn('Anterior','calendar-prev')}${btn('Hoy','calendar-today')}${btn('Siguiente','calendar-next')}</div></header>
 <div class="calendar-grid">${['Lun','Mar','Mié','Jue','Vie','Sáb','Dom'].map(d=>`<span class="calendar-label">${d}</span>`).join('')}
 ${Array.from({length:offset},()=>'<span></span>').join('')}
 ${Array.from({length:days},(_,i)=>`<button class="calendar-day ${calendarDay===i+1?'active':''}" data-action="calendar-day" data-id="${i+1}" aria-label="Día ${i+1}">${i+1}${events.some(e=>dayOf(e)===i+1)?'<i></i>':''}</button>`).join('')}</div>
 <h3>${calendarDay?'Eventos del día '+calendarDay:'Eventos del mes'}</h3>
 ${shown.length?shown.map(e=>`<article class="news-card"><h3>${esc(e.title)}</h3><p>${esc(e.description)}</p><footer>${new Date(e.startsAt).toLocaleString('es')}</footer></article>`).join(''):'<p class="hint">No hay eventos publicados para este período.</p>'}
 ${calendarDay?btn('Ver todo el mes','calendar-clear'):''}</section>`;
}
function notificationCenter(){
 const list=state.notifications||[];state.notifications=list.map(n=>({...n,read:true}));save().catch(()=>{});updateNoticeBadge();
 dialog('Notificaciones',list.length?`<div class="notice-list">${list.map(n=>`<article class="news-card"><h3>${esc(n.title)}</h3><p>${esc(n.text)}</p><footer>${esc(new Date(n.date).toLocaleString('es'))}</footer>
 ${n.kind==='pack'?btn('Revisar modpack','review-pack',false,`data-id="${esc(n.id)}"`):n.kind==='launcher'?btn('Consultar versión','notice-launcher'):''}</article>`).join('')}</div>`:'<p>No hay notificaciones todavía.</p>',btn('Cerrar','close'));
}
function updateNoticeBadge(){
 const el=document.querySelector('.notice-count');if(el){const n=(state.notifications||[]).filter(x=>!x.read).length;el.textContent=n?String(n):'';el.hidden=!n}
}
function recordNotice(n){
 const list=state.notifications||[];if(list.some(x=>x.key===n.key))return;
 state.notifications=[{...n,date:new Date().toISOString(),read:false},...list].slice(0,50);
 save().catch(()=>{});updateNoticeBadge();
}
async function loadServerStatus(id){
 if(!desktop)return;
 try{serverStatuses[id]=await call('serverStatus',id)}catch{serverStatuses[id]=null}
 const el=document.querySelector('.server-status[data-id="'+id+'"]');
 if(el)el.innerHTML=icon('globe',16)+' '+esc(statusText(id));
}
function statusText(id){
 const s=serverStatuses[id];if(!s)return 'Estado sin publicar';
 if(!s.online)return 'Servidor desconectado';
 return s.maxPlayers?`En línea · ${s.players??0}/${s.maxPlayers}`:'Servidor en línea';
}
function communityPage(){
 return heading('Comunidad','Noticias y eventos de Eternal Craft.')+
 `<div class="community-tabs">${[['channels','Canales'],['calendar','Calendario']].map(([id,l])=>`<button class="secondary ${communityView===id?'active':''}" data-action="community-view" data-id="${id}">${l}</button>`).join('')}</div>`+
 (communityView==='calendar'?calendarPage():communityChannelsPage());
}
function settingRow(ic,title,desc,action,value,kind='button'){
 const toggle=kind==='toggle', on=value===true;
 const control=toggle?`<button class="settings-switch ${on?'on':''}" role="switch" aria-checked="${on}" aria-label="${esc(title)}" data-action="${action}"><span></span></button>`:
 `<button class="setting-action" data-action="${action}"><span>${esc(value||'Configurar')}</span>${icon('right',16)}</button>`;
 return `<div class="setting-row"><div class="setting-icon">${icon(ic,21)}</div><div class="setting-copy"><h3>${esc(title)}</h3><p>${esc(desc)}</p></div>${control}</div>`;
}
function settings(){
 const sections=[['appearance','Apariencia','image'],['account','Cuenta','user'],['game','Juego e instalaciones','layers'],['community','Comunidad','globe'],['advanced','Avanzado','settings']];
 const season={auto:'Automática',normal:'Normal',winter:'WINTERS',yearend:'Fin de año',christmas:'Navidad',halloween:'Halloween',easter:'Pascua'}[state.season||'auto'];
 const theme={glacier:'Azul glaciar',sapphire:'Azul zafiro',indigo:'Azul índigo'}[state.theme]||'Azul glaciar';
 const rotation=state.backgroundRotation==='off'?'Desactivada':(state.rotationSeconds||15)+' s';
 const rows={
  appearance:()=>settingRow('image','Temporada','Decoración y detalles visuales del launcher.','season-settings',season)+
    settingRow('grid','Portadas','Elige imágenes y guarda tus favoritas por experiencia.','scene-settings','Elegir')+
    settingRow('refresh','Rotación de portadas','Alterna fondos y frases mientras visitas la portada.','rotation-settings',rotation)+
    settingRow('settings','Color de acento','Color de botones y elementos seleccionados.','theme',theme)+
    settingRow('tool','Rendimiento del launcher','Ajusta los efectos visuales de la aplicación.','launcher-performance',({low:'Ligero',balanced:'Equilibrado',high:'Completo'}[state.launcherPerformance]||'Equilibrado'))+
    settingRow('layers','Animaciones','Transiciones y efectos decorativos.','motion',state.motion!==false,'toggle')+
    settingRow('collapse','Menú lateral compacto','Reduce la navegación a sus iconos.','collapse',!!state.compact,'toggle'),
  account:()=>settingRow('user','Perfil de Minecraft','Nombre y tipo de perfil utilizado para iniciar el juego.','account-page',state.username||'Abrir cuenta')+
    settingRow('image','Skin y estadísticas','Consulta tu modelo 3D y el tiempo registrado por instancia.','account-page','Ver cuenta'),
  game:()=>settingRow('tool','Java y memoria','Selecciona Java automático o personalizado y la memoria máxima.','runtime-settings','Configurar')+
    settingRow('folder','Carpeta de instancias','Ubicación de las instalaciones y sus archivos.','root','Elegir carpeta'),
  community:()=>settingRow('globe','Noticias y canales','Consulta las publicaciones de los canales disponibles.','community-page','Abrir comunidad'),
  advanced:()=>settingRow('folder','Herramientas del propietario','Prepara publicaciones y configura las fuentes de distribución.','go-admin','Abrir herramientas')+
    settingRow('refresh','Actualizaciones del launcher','Configura la dirección de distribución y comprueba nuevas versiones.','update-settings','Configurar')
 };
 const title=sections.find(x=>x[0]===settingsSection)||sections[0];
 return heading('Ajustes','Personaliza el launcher y configura tus instalaciones.')+
 `<div class="settings-layout"><nav class="settings-nav" aria-label="Secciones de ajustes">${sections.map(([id,label,ic])=>`<button data-action="settings-section" data-id="${id}" class="${title[0]===id?'active':''}" ${title[0]===id?'aria-current="page"':''}>${icon(ic,19)}<span>${label}</span></button>`).join('')}</nav>
 <section class="settings-content"><header><div class="settings-heading-icon">${icon(title[2],23)}</div><div><h2>${title[1]}</h2><p>Opciones de ${title[1].toLowerCase()}.</p></div></header>
 <div class="settings-rows">${rows[title[0]]()}</div></section></div>`;
}
function packSize(bytes){return bytes>=1073741824?(bytes/1073741824).toFixed(2)+' GB':(bytes/1048576).toFixed(1)+' MB'}
function admin(){
 const pack=ownerPackStatus?.id===ownerExperience?ownerPackStatus:null;
 return heading('Herramientas del propietario','Modpacks y anuncios de Eternal Craft.')+
 `<section class="panel"><div class="owner-panel-head"><div><span class="eyebrow">PUBLICACIÓN DE MODPACKS</span><h2>Editar y publicar</h2><p>Prepara una copia de trabajo, revisa los mods y publica cuando esté lista.</p></div><button class="secondary" data-action="owner-lock">Bloquear</button></div>
 <div class="admin-columns"><div>
 <label class="field">Experiencia<select id="admin-id">${experiences.map(e=>`<option value="${e.id}" ${e.id===ownerExperience?'selected':''}>${e.name}</option>`).join('')}</select></label>
 <div class="owner-workspace"><strong>Copia de trabajo</strong><p id="owner-pack-summary">${pack?.ready?`${pack.mods.length} mods · ${packSize(pack.totalBytes)} · ${pack.files} archivos`:'Carga una carpeta de modpack para empezar.'}</p>
 <div class="row"><button class="secondary" data-action="stage-source">${pack?.ready?'Reemplazar carpeta base':'Cargar carpeta base'}</button><button class="secondary" data-action="owner-pack-mods" ${pack?.ready?'':'disabled'}>Administrar mods</button></div>
 <small>Los cambios se hacen en una copia privada del launcher. La carpeta original de Alex no se toca.</small></div>
 <label class="field">Versión<input id="pack-version" value="1.0.0"></label>
 <label class="field">Notas de versión<textarea id="pack-notes" maxlength="4000" placeholder="Resume los cambios que verán los jugadores"></textarea></label>
 <div class="row"><button class="primary" data-action="remote-publish" ${pack?.ready?'':'disabled'}>Publicar modpack</button></div>
 <div id="owner-publish-status" class="hint" aria-live="polite"></div></div>
 <div><h3>Destino de publicación</h3>
 <label class="field">Proveedor<select id="remote-provider"><option value="webdav" ${(ownerRemoteConfig.provider||'webdav')==='webdav'?'selected':''}>WebDAV HTTPS</option><option value="s3" ${ownerRemoteConfig.provider==='s3'?'selected':''}>S3 compatible · R2 / B2</option></select></label>
 <label class="field">Endpoint HTTPS<input id="dav-endpoint" type="url" value="${esc(ownerRemoteConfig.endpoint||'')}" placeholder="${ownerRemoteConfig.provider==='s3'?'https://<cuenta>.r2.cloudflarestorage.com':'https://servidor.example/dav/packs/'}"></label>
 <label class="field">URL pública base<input id="dav-public" type="url" value="${esc(ownerRemoteConfig.publicBase||'')}" placeholder="https://archivos.example/modpacks/"></label>
 <div id="webdav-fields" ${(ownerRemoteConfig.provider||'webdav')==='webdav'?'':'hidden'}><label class="field">Usuario WebDAV<input id="dav-user" value="${esc(ownerRemoteConfig.username||'')}"></label></div>
 <div id="s3-fields" ${ownerRemoteConfig.provider==='s3'?'':'hidden'}><label class="field">Bucket<input id="s3-bucket" value="${esc(ownerRemoteConfig.bucket||'')}" placeholder="eternal-modpacks"></label><label class="field">Región S3<input id="s3-region" value="${esc(ownerRemoteConfig.region||'auto')}" placeholder="auto"></label><label class="field">Access Key ID<input id="s3-access-key" value="${esc(ownerRemoteConfig.accessKeyId||'')}"></label></div>
 <label class="field">Clave secreta<input id="dav-password" type="password" autocomplete="new-password" placeholder="${ownerRemoteConfig.configured?'Guardada cifrada. Vacío conserva la actual.':'Se cifra en este dispositivo.'}"></label>
 <button class="secondary" data-action="owner-save-remote">Guardar destino</button></div></div></section>
 <section class="panel"><div class="owner-panel-head"><div><span class="eyebrow">COMUNIDAD</span><h2>Anuncios del launcher</h2><p>Redacta novedades, fíjalas y publícalas para la sección Comunidad.</p></div></div>
 <div class="row"><button class="primary" data-action="owner-news-compose">Redactar anuncio</button><button class="secondary" data-action="owner-news-manage">Ver anuncios · ${ownerAnnouncements.length}</button><button class="secondary" data-action="owner-news-publish" ${ownerRemoteConfig.configured?'':'disabled'}>Publicar anuncios</button><button class="secondary" data-action="community-settings">Enlace de Discord</button></div>
 <p class="hint">El feed público se guarda como JSON en el alojamiento. Para una primera URL, expórtala en la configuración de distribución y genera una build para los jugadores.</p></section>
 <section class="panel"><h2>Configuración de distribución</h2><p>Los ajustes administrativos solo se incorporan al launcher del jugador al exportar y compilar la distribución.</p><div class="row"><button class="secondary" data-action="feeds">Fuentes de modpacks</button><button class="secondary" data-action="status-settings">Estado de servidores</button><button class="secondary" data-action="update-settings">Actualizaciones del launcher</button><button class="secondary" data-action="export-distribution">Exportar configuración</button></div></section>`;
}
async function stageOwnerFolder(replace){
 const source=await call('pick','folder');if(!source)return;
 ownerPackStatus={...await call('ownerPackStage',{id:ownerExperience,source,replace}),id:ownerExperience};
 closeDialog();render();toast('Copia de trabajo lista. Puedes revisar los mods.');
}
function ownerModsDialog(){
 const p=ownerPackStatus;
 const rows=(p?.mods||[]).map(m=>`<div class="owner-mod-row"><div><strong>${esc(m.path.slice(5))}</strong><small>${packSize(m.size)}</small></div><button class="secondary" data-action="owner-pack-remove" data-id="${ownerExperience}" data-path="${esc(m.path)}">Quitar</button></div>`).join('');
 dialog('Mods oficiales · '+(experiences.find(e=>e.id===ownerExperience)?.name||ownerExperience),
  `<p>${p?.mods?.length||0} mods · ${packSize(p?.totalBytes||0)} en la copia de trabajo.</p><div class="owner-mod-list">${rows||'<p class="hint">No hay mods en la carpeta mods.</p>'}</div><p class="hint">Quitar un mod aquí solo lo excluye de futuras publicaciones. La carpeta original no cambia.</p>`,
  btn('Cancelar','close')+btn('Añadir archivo .jar','owner-pack-add',true,'data-id="${ownerExperience}"'));
}
function ownerAnnouncementDialog(){
 dialog('Redactar anuncio',
  field('Título','owner-news-title','','text')+
  '<label class="field">Mensaje<textarea id="owner-news-text" maxlength="2000" rows="5"></textarea></label>'+
  field('Autor','owner-news-author','Alex')+
  '<label class="check-field"><input id="owner-news-pinned" type="checkbox"> Fijar en Comunidad</label>',
  btn('Cancelar','close')+btn('Guardar borrador','owner-news-save',true));
}
function ownerAnnouncementsDialog(){
 const rows=ownerAnnouncements.map((m,i)=>`<div class="owner-news-row"><div><strong>${esc(m.title)}</strong>${m.pinned?'<span class="eyebrow">FIJADO</span>':''}<p>${esc(m.text)}</p><small>${esc(m.author)} · ${esc(m.date)}</small></div><button class="secondary" data-action="owner-news-remove" data-index="${i}">Quitar</button></div>`).join('');
 dialog('Anuncios preparados',rows||'<p class="hint">Todavía no hay anuncios. Redacta uno para empezar.</p>',btn('Cerrar','close')+btn('Redactar','owner-news-compose',true));
}

function ownerAccessDialog(configured){
 const title=configured?'Acceso del propietario':'Crear acceso del propietario';
 const body=configured?field('Frase de acceso','owner-password','','password','La clave permanece en este equipo.')+
 '<p class="hint">Usa una frase larga que no reutilices en otros servicios.</p>':
 field('Nueva frase de acceso','owner-password','','password','Mínimo 12 caracteres. Se protege con el almacén de credenciales de Windows.')+
 field('Repetir frase de acceso','owner-confirm','','password');
 dialog(title,body,btn('Cancelar','close')+btn(configured?'Desbloquear':'Crear acceso','owner-authenticate',true));
 document.getElementById('owner-password')?.focus();
}
async function enterOwner(){
 const status=await call('ownerStatus');
 if(!status.encryption){toast('El almacén protegido de Windows no está disponible.');return}
 window.ownerSetupMode=!status.configured;
 ownerAccessDialog(status.configured);
}
async function unlockOwner(){
 const password=value('owner-password');
 if(window.ownerSetupMode){
  if(password!==value('owner-confirm'))throw new Error('Las frases de acceso no coinciden.');
  await call('ownerSetup',password);
 }else await call('ownerLogin',password);
 ownerRemoteConfig=await call('ownerRemote');
 ownerExperience=selected;ownerPackStatus=await call('ownerPackStatus',ownerExperience);ownerPackStatus.id=ownerExperience;ownerAnnouncements=await call('ownerAnnouncements');
 page='admin';closeDialog();render();
}
function syncOwnerProvider(){const p=document.getElementById('remote-provider')?.value||'webdav';const d=document.getElementById('webdav-fields'),s=document.getElementById('s3-fields');if(d)d.hidden=p!=='webdav';if(s)s.hidden=p!=='s3'}
async function save(){await call('save',state)}
async function loadShots(){try{shots=await call('shots')}catch(err){toast(err.message)}if(page==='shots')render()}
async function loadOverview(){try{overview=await call('overview')}catch{}if(page==='installs')render()}
async function loadAccount(){try{[playStats,skinPreview]=await Promise.all([call('stats'),call('skin')]);await updateHead()}catch(err){toast(err.message)}if(page==='account')render()}
async function loadCommunity(){try{communityData=await call('community')}catch(err){toast(err.message)}if(page==='community')render()}
function field(label,id,value='',type='text',hint=''){return `<label class="field">${label}<input id="${id}" type="${type}" value="${esc(value)}">${hint?`<small>${hint}</small>`:''}</label>`}
function value(id){return document.getElementById(id)?.value.trim()||''}
function performanceDialog(id){
  const p=state.performance?.[id]||{},memory=p.memory||state.memory||4096,width=p.width||1280,height=p.height||720;
  dialog('Rendimiento · '+experiences.find(e=>e.id===id).name,
    '<label class="field">Perfil<select id="perf-preset">'+[['custom','Personalizado'],['light','Ligero'],['balanced','Equilibrado'],['quality','Alta resolución']].map(([v,l])=>'<option value="'+v+'" '+((p.preset||'custom')===v?'selected':'')+'>'+l+'</option>').join('')+'</select></label>'+
    field('Memoria máxima (MB)','perf-memory',memory,'number')+field('Ancho de ventana','perf-width',width,'number')+field('Alto de ventana','perf-height',height,'number')+
    '<p class="hint">Se aplica únicamente a esta instancia en el próximo inicio.</p>',btn('Guardar','save-performance',true,'data-id="'+id+'"'));
}
function applyPreset(p){
  const values={light:[2048,960,540],balanced:[4096,1280,720],quality:[6144,1920,1080]}[p];
  if(values)['perf-memory','perf-width','perf-height'].forEach((id,i)=>document.getElementById(id).value=values[i]);
}
function seasonDialog(){
  const choices=[['auto','Automática'],['normal','Normal'],['winter','WINTERS'],['christmas','Navidad'],['yearend','Fin de año'],['halloween','Halloween'],['easter','Pascua']];
  dialog('Apariencia de temporada','<label class="field">Tema<select id="season-mode">'+choices.map(([v,l])=>'<option value="'+v+'" '+((state.season||'auto')===v?'selected':'')+'>'+l+'</option>').join('')+'</select></label>'+
  '<p class="hint">Automática activa Halloween del 24 de octubre al 2 de noviembre, Navidad del 15 al 25 de diciembre, fin de año hasta el 7 de enero y Pascua alrededor del domingo correspondiente. WINTERS cubre el resto de diciembre a febrero.</p>',btn('Guardar','save-season',true));
}
function communityDialog(){
  dialog('Fuente de comunidad',field('URL del feed JSON publicado por el propietario','community-feed',state.communityFeed,'url')+
  field('Enlace del canal de Discord','community-url',state.communityUrl,'url')+
  '<p class="hint">El propietario publica un feed JSON con canales y mensajes. Puede incluir un enlace de Discord por canal. Consulta docs/community-feed.md para ver el formato.</p>',btn('Guardar','save-community',true));
}
function folderDialog(id){
  const available=experiences.filter(e=>state.instances[e.id]);
  if(!available.length){toast('No hay instalaciones disponibles.');return}
  id=available.some(e=>e.id===id)?id:available[0].id;
  const folders=state.mediaFolders?.[id]||[];
  dialog('Carpetas de galería','<label class="field">Instancia<select id="folder-instance">'+available.map(e=>'<option value="'+e.id+'" '+(e.id===id?'selected':'')+'>'+e.name+'</option>').join('')+'</select></label>'+
    (folders.length?folders.map((f,i)=>'<div class="stat-row"><span>'+esc(f)+'</span>'+btn('Quitar','unlink-folder',false,'data-id="'+id+'" data-index="'+i+'"')+'</div>').join(''):'<p class="hint">No hay carpetas vinculadas.</p>')+
    '<p class="hint">Vincula carpetas de Windows o Medal a esta instancia. Los archivos originales permanecen en su ubicación.</p>',
    btn('Añadir carpeta','link-folder',true,'data-id="'+id+'"')+btn('Cerrar','close'));
}
function mediaDialog(mode){
  const available=experiences.filter(e=>state.instances[e.id]);
  if(!available.length){toast('No hay instalaciones disponibles.');return}
  dialog(mode==='paste'?'Pegar captura':'Añadir archivos','<label class="field">Instancia<select id="media-instance">'+available.map(e=>'<option value="'+e.id+'" '+(shotFilter===e.id?'selected':'')+'>'+e.name+'</option>').join('')+'</select></label>'+
  '<p class="hint">'+(mode==='paste'?'Copia primero la imagen al portapapeles.':'Selecciona imágenes o vídeos de tu equipo. Los originales se conservan.')+'</p>',
  btn(mode==='paste'?'Pegar':'Seleccionar archivos',mode==='paste'?'confirm-paste':'confirm-media',true));
}
function accountDialog(){dialog('Cuenta de Minecraft',`<p>Configura tu perfil local para servidores que admitan modo offline.</p>${field('Nombre del perfil offline','username',state.username,'text','Entre 3 y 16 letras, números o guiones bajos.')}<p class="hint">Perfil offline</p>`,btn('Guardar perfil','save-account',true))}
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
    return '<div class="background-option"><button class="background-tile" data-action="pick-background" data-id="'+esc(x.id)+'" aria-pressed="'+(x.id===selected)+'"><img src="../assets/covers/'+esc(x.file)+'" alt=""><span>'+esc(x.label)+'</span><small>'+esc(x.credit)+'</small></button>'+
      '<button class="favorite-background" data-action="toggle-favorite" data-id="'+esc(x.id)+'" aria-label="'+(favorite?'Quitar de favoritos':'Añadir a favoritos')+'" aria-pressed="'+favorite+'">'+(favorite?'★':'☆')+'</button></div>';
  }).join('');
  const filter='<button class="secondary favorite-filter" data-action="filter-favorites" aria-pressed="'+window.backgroundFavoritesOnly+'">★ Solo favoritos</button>';
  dialog('Portadas de experiencias','<label class="field">Experiencia<select id="background-experience">'+options+'</select></label>'+filter+
    '<div class="background-picker">'+(tiles||'<p class="hint">Todavía no hay favoritos para esta experiencia.</p>')+'</div>',btn('Cancelar','close')+btn('Guardar','save-background',true));
}
function rotationDialog(){
  dialog('Rotación de portadas','<label class="field">Rotación automática<select id="rotation-mode"><option value="off">Desactivada</option><option value="all">Todas las portadas</option><option value="favorites">Solo favoritos</option></select></label>'+
    '<label class="field">Cambiar cada<select id="rotation-seconds">'+[8,15,30,60].map(n=>'<option value="'+n+'">'+n+' segundos</option>').join('')+'</select></label>'+
    '<p class="hint">La rotación se pausa al salir de Portada o abrir una ventana. Con menos de dos favoritos se mantiene el fondo actual.</p>',
    btn('Cancelar','close')+btn('Guardar','save-rotation',true));
  document.getElementById('rotation-mode').value=state.backgroundRotation||'all';
  document.getElementById('rotation-seconds').value=String(window.ecScenes.seconds(state.rotationSeconds));
}
async function advanceScene(){
  if(sceneBusy||page!=='home'||document.hidden||document.querySelector('.dialog'))return;
  const id=selected,hero=document.querySelector('.hero');
  if(!hero)return;
  const current=currentBackground(id)?.id;
  const next=window.ecScenes.nextCover(window.EC_COVERS||[],id,current,state.backgroundFavorites,state.backgroundRotation);
  const cover=backgroundsFor(id).find(x=>x.id===next);
  if(!cover)return;
  sceneBusy=true;
  try{
    if(next!==current){
      const img=new Image();img.src='../assets/covers/'+cover.file;
      await img.decode();
    }
    if(!hero.isConnected||selected!==id||document.querySelector('.dialog'))return;
    sceneQuoteIndex[id]=(sceneQuoteIndex[id]||0)+1;
    if(next!==current){
      state.backgrounds={...state.backgrounds,[id]:next};
      const old=hero.querySelector('.hero-art');
      const layer=document.createElement('div');
      layer.className='hero-art scene-next';
      layer.style.backgroundImage="url('../assets/covers/"+cover.file+"')";
      old.after(layer);
      requestAnimationFrame(()=>requestAnimationFrame(()=>layer.classList.add('visible')));
      setTimeout(()=>{old.remove();layer.classList.add('scene-still');layer.classList.remove('scene-next','visible')},850);
      hero.dataset.background=next;
      const card=document.querySelector('.experience[data-id="'+id+'"]');
      if(card){card.dataset.cover=next;card.querySelector('.card-art').style.backgroundImage="url('../assets/covers/"+cover.file+"')"}
      const workspace=document.querySelector('.workspace');
      if(workspace)workspace.style.setProperty('--ambient-art',"url('../assets/covers/"+cover.file+"')");
      const controls=hero.querySelector('.scene-controls span');
      if(controls)controls.textContent='Portada '+(backgroundsFor(id).findIndex(x=>x.id===next)+1)+' / '+backgroundsFor(id).length;
    }
    const quote='“'+quoteFor(id)+'”';
    const description=hero.querySelector('.hero-description');
    if(description){description.textContent=quote;description.classList.remove('quote-change');void description.offsetWidth;description.classList.add('quote-change')}
    const sub=document.querySelector('.experience[data-id="'+id+'"] .card-sub');
    if(sub)sub.textContent=quote;
  }catch{}finally{sceneBusy=false;lastSceneChange=Date.now()}
}
setInterval(()=>{
  if(state.backgroundRotation==='off'||page!=='home'||document.hidden||document.querySelector('.dialog')){lastSceneChange=Date.now();return}
  if(Date.now()-lastSceneChange>=window.ecScenes.seconds(state.rotationSeconds)*1000)advanceScene();
},1000);
document.addEventListener('change',async ev=>{if(ev.target.id==='admin-id'){ownerExperience=ev.target.value;ownerPackStatus=await call('ownerPackStatus',ownerExperience);ownerPackStatus.id=ownerExperience;render();return}if(ev.target.id==='remote-provider')syncOwnerProvider();if(ev.target.id==='background-experience')backgroundDialog(ev.target.value,false);if(ev.target.id==='shot-filter'){shotFilter=ev.target.value;render()}if(ev.target.id==='perf-preset')applyPreset(ev.target.value);if(ev.target.id==='folder-instance')folderDialog(ev.target.value)});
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
    if(b.dataset.page){page=b.dataset.page;closeDialog();render();if(page==='shots')await loadShots();if(page==='installs')await loadOverview();if(page==='community')await loadCommunity();return}
    const a=b.dataset.action,id=b.dataset.id;
    if(a==='notifications'){notificationCenter();return}
    if(a==='community-view'){communityView=id;render();return}
    if(a==='calendar-prev'||a==='calendar-next'){calendarMonth=new Date(calendarMonth.getFullYear(),calendarMonth.getMonth()+(a==='calendar-next'?1:-1),1);calendarDay=0;render();return}
    if(a==='calendar-today'){calendarMonth=new Date(new Date().getFullYear(),new Date().getMonth(),1);calendarDay=0;render();return}
    if(a==='calendar-day'){calendarDay=calendarDay===Number(id)?0:Number(id);render();return}
    if(a==='calendar-clear'){calendarDay=0;render();return}
    if(a==='review-pack'){await reviewPack(id);return}
    if(a==='background-pack'){await backgroundPack(window.packReview.id);return}
    if(a==='personal-mods'){await personalMods(id);return}
    if(a==='add-personal'){const file=await call('pick','file');if(file){await call('addPersonal',id,file);await personalMods(id)}return}
    if(a==='export-distribution'){if(await call('exportDistribution'))toast('Configuración exportada');return}
    if(a==='save-personal'){
      const paths=[...document.querySelectorAll('[data-mod]:checked:not(:disabled)')].map(x=>x.dataset.mod);
      await call('setPersonal',id,paths);closeDialog();toast('Selección guardada');return
    }
    if(a==='diagnostics'){dialog('Exportar diagnóstico','<p>El archivo incluirá registros recientes de Minecraft y de la sesión. Pueden contener nombres de jugadores o mensajes. Revísalo antes de compartirlo.</p>',btn('Cancelar','close')+btn('Exportar TXT','export-diagnostics',true,'data-id="'+id+'"'));return}
    if(a==='export-diagnostics'){if(await call('exportDiagnostics',id)){closeDialog();toast('Diagnóstico exportado')}return}
    if(a==='restore-pack'){dialog('Restaurar modpack','<p>Se recuperará la última copia de archivos oficiales. Los mods personales se conservarán.</p>',btn('Cancelar','close')+btn('Restaurar','confirm-restore',true,'data-id="'+id+'"'));return}
    if(a==='confirm-restore'){await call('restorePack',id);closeDialog();seenPacks.clear();toast('Copia restaurada');return}
    if(a==='check-packs'){await checkPackNotices(true);return}
    if(a==='launcher-performance'){dialog('Rendimiento del launcher','<label class="field">Perfil visual<select id="launcher-perf">'+[['low','Ligero'],['balanced','Equilibrado'],['high','Completo']].map(([v,l])=>'<option value="'+v+'" '+((state.launcherPerformance||'balanced')===v?'selected':'')+'>'+l+'</option>').join('')+'</select></label><p class="hint">Ligero reduce partículas y transiciones. Los perfiles de Minecraft se configuran por instancia.</p>',btn('Guardar','save-launcher-performance',true));return}
    if(a==='save-launcher-performance'){state.launcherPerformance=value('launcher-perf');await save();closeDialog();render();return}
    if(a==='notice-launcher'){const r=await call('checkUpdate');if(r.available)dialog('Actualización del launcher','<p>Versión '+esc(r.version)+'</p>',btn('Más tarde','close')+btn('Descargar e instalar','install-update',true));else{closeDialog();toast('No hay actualizaciones disponibles')}return}
    if(a==='settings-section'){settingsSection=id;render();return}
    if(a==='community-channel'){communityChannel=id;render();return}
    if(a==='open-channel'){await call('openCommunity',b.dataset.url);return}
    if(a==='account-gallery'){shotFilter=id;page='shots';render();await loadShots();return}
    if(a==='close'){closeDialog();setTimeout(showPackNotice,300);return}
    if(a==='collapse'){state.compact=!state.compact;await save();render();return}
    if(a==='select'){selected=id;state.selected=id;await save();render();loadServerStatus(id);return}
    if(a==='account-page'){page='account';render();await loadAccount();return}
    if(a==='community-page'){page='community';render();await loadCommunity();return}
    if(a==='performance'){performanceDialog(id);return}
    if(a==='save-performance'){
      const memory=Number(value('perf-memory')),width=Number(value('perf-width')),height=Number(value('perf-height'));
      if(!Number.isSafeInteger(memory)||memory<1024||memory>65536||!Number.isSafeInteger(width)||width<640||width>7680||!Number.isSafeInteger(height)||height<480||height>4320){toast('Revisa la memoria y las dimensiones.');return}
      state.performance={...state.performance,[id]:{preset:value('perf-preset'),memory,width,height}};await save();closeDialog();toast('Rendimiento guardado');return
    }
    if(a==='season-settings'){seasonDialog();return}
    if(a==='save-season'){state.season=value('season-mode');await save();closeDialog();render();toast('Temporada guardada');return}
    if(a==='status-settings'){
      dialog('Estado de servidores',experiences.map(e=>field(e.name+' · Fuente JSON','status-'+e.id,state.statusFeeds?.[e.id]||'','url')).join('')+'<p class="hint">Cada fuente publica online, players, maxPlayers y updatedAt.</p>',btn('Guardar','save-status',true));return
    }
    if(a==='save-status'){state.statusFeeds=Object.fromEntries(experiences.map(e=>[e.id,value('status-'+e.id)]));await save();closeDialog();toast('Fuentes guardadas');return}
    if(a==='community-settings'){communityDialog();return}
    if(a==='save-community'){state.communityFeed=value('community-feed');state.communityUrl=value('community-url');await save();closeDialog();await loadCommunity();return}
    if(a==='refresh-community'){await loadCommunity();return}
    if(a==='open-community'){await call('openCommunity');return}
    if(a==='edit-skin'){openSkinEditor();return}
    if(a==='editor-export'){if(await call('exportSkin',window.activeEditor.data()))toast('PNG exportado');return}
    if(a==='editor-save'){skinPreview=await call('saveEditedSkin',window.activeEditor.data());await updateHead();closeDialog();render();toast('Skin local guardada');return}
    if(a==='compare-skin'){compareSkins();return}
    if(a==='compare-pick'){const src=await call('pickSkinPreview');if(src){window.compareSkin=src;window.ECSkinView.mount(document.querySelector('.compare-right'),src,state.skinModel==='slim')}return}
    if(a==='compare-save'){if(!window.compareSkin?.startsWith('data:')){toast('Elige una skin PNG primero.');return}skinPreview=await call('saveEditedSkin',window.compareSkin);await updateHead();closeDialog();render();toast('Skin local guardada');return}
    if(a==='choose-skin'){const src=await call('chooseSkin');if(src){skinPreview=src;await updateHead();render()}return}
    if(a==='skin-model'){state.skinModel=state.skinModel==='slim'?'classic':'slim';await save();render();return}
    if(a==='media-folders'){folderDialog(shotFilter);return}
    if(a==='link-folder'){
      const folder=await call('pick','folder');if(!folder)return;
      const list=state.mediaFolders?.[id]||[];
      state.mediaFolders={...state.mediaFolders,[id]:[...new Set([...list,folder])]};await save();folderDialog(id);return
    }
    if(a==='unlink-folder'){
      state.mediaFolders={...state.mediaFolders,[id]:(state.mediaFolders?.[id]||[]).filter((_,i)=>i!==Number(b.dataset.index))};
      await save();folderDialog(id);return
    }
    if(a==='add-media'||a==='paste-media'){mediaDialog(a==='paste-media'?'paste':'file');return}
    if(a==='confirm-media'||a==='confirm-paste'){
      b.disabled=true;
      try{const count=await call(a==='confirm-media'?'importMedia':'importClipboard',value('media-instance'));closeDialog();await loadShots();if(count)toast('Galería actualizada')}finally{b.disabled=false}return
    }
    if(a==='account'){accountDialog();return}
    if(a==='save-account'){if(!/^[A-Za-z0-9_]{3,16}$/.test(value('username'))){toast('Usa un nombre de 3 a 16 caracteres válidos.');return}state.username=value('username');await save();closeDialog();render();toast('Perfil guardado');return}
    if(a==='go-settings'){page='settings';render();return}
    if(a==='go-admin'){await enterOwner();return}
    if(a==='owner-authenticate'){await unlockOwner();return}
    if(a==='owner-lock'){await call('ownerLogout');page='settings';render();toast('Panel bloqueado');return}
    if(a==='owner-save-remote'){
      ownerRemoteConfig=await call('ownerSaveRemote',{provider:value('remote-provider'),endpoint:value('dav-endpoint'),publicBase:value('dav-public'),username:value('dav-user'),bucket:value('s3-bucket'),region:value('s3-region')||'auto',accessKeyId:value('s3-access-key'),password:value('dav-password')});
      const password=document.getElementById('dav-password');if(password)password.value='';render();toast('Destino de publicación guardado');return
    }
    if(a==='stage-source'){if(ownerPackStatus?.ready){dialog('Reemplazar copia de trabajo','<p>Se reemplazará la copia del launcher con una carpeta nueva. La carpeta original no se modifica.</p>',btn('Cancelar','close')+btn('Elegir carpeta','confirm-stage-source',true));return}await stageOwnerFolder(false);return}
    if(a==='confirm-stage-source'){await stageOwnerFolder(true);return}
    if(a==='owner-pack-mods'){ownerModsDialog();return}
    if(a==='owner-pack-add'){const result=await call('ownerPackAdd',id||ownerExperience);if(result){ownerPackStatus={...result,id:ownerExperience};ownerModsDialog()}return}
    if(a==='owner-pack-remove'){ownerPackStatus={...await call('ownerPackRemove',id, b.dataset.path),id};ownerModsDialog();return}
    if(a==='owner-news-compose'){ownerAnnouncementDialog();return}
    if(a==='owner-news-save'){
      ownerAnnouncements=await call('ownerAnnouncementAdd',{title:value('owner-news-title'),text:value('owner-news-text'),author:value('owner-news-author'),pinned:!!document.getElementById('owner-news-pinned')?.checked});
      ownerAnnouncementsDialog();return
    }
    if(a==='owner-news-manage'){ownerAnnouncements=await call('ownerAnnouncements');ownerAnnouncementsDialog();return}
    if(a==='owner-news-remove'){ownerAnnouncements=await call('ownerAnnouncementRemove',Number(b.dataset.index));ownerAnnouncementsDialog();return}
    if(a==='owner-news-publish'){
      if(!ownerRemoteConfig.configured){toast('Guarda primero el destino de publicación.');return}
      b.disabled=true;try{const result=await call('ownerNewsPublish');state.communityFeed=result.url;toast('Anuncios publicados en el feed de Comunidad.')}finally{b.disabled=false}return
    }
    if(a==='remote-publish'){
      const id=ownerExperience,version=value('pack-version');if(!ownerPackStatus?.ready||!version){toast('Carga una carpeta de modpack y escribe la versión.');return}
      if(!ownerRemoteConfig.configured){toast('Guarda primero el destino de publicación.');return}
      b.disabled=true;const status=document.getElementById('owner-publish-status');if(status)status.textContent='Subiendo archivos oficiales…';
      try{const result=await call('ownerPublish',{id,version,notes:value('pack-notes')});state.feeds={...state.feeds,[id]:result.manifestUrl};await save();toast('Modpack publicado. El manifiesto ya está disponible.')}
      finally{b.disabled=false}return
    }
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
      const mode=value('rotation-mode');state.backgroundRotation=['all','favorites'].includes(mode)?mode:'off';state.rotationSeconds=window.ecScenes.seconds(value('rotation-seconds'));
      await save();closeDialog();render();toast('Rotación guardada');return
    }
    if(a==='cycle-background'){
      const list=backgroundsFor(id);if(list.length<2)return;
      const index=list.findIndex(x=>x.id===currentBackground(id)?.id),step=Number(b.dataset.step)||1;
      state.backgrounds={...state.backgrounds,[id]:list[(index+step+list.length)%list.length].id};
      sceneQuoteIndex[id]=(sceneQuoteIndex[id]||0)+1;
      await save();render();return
    }
    if(a==='motion'){state.motion=state.motion===false;await save();render();return}
    if(a==='theme'){dialog('Color de acento',`<label class="field">Paleta<select id="theme"><option value="glacier">Azul glaciar</option><option value="sapphire">Azul zafiro</option><option value="indigo">Azul índigo</option></select></label>`,btn('Guardar','save-theme',true));document.getElementById('theme').value=state.theme;return}
    if(a==='save-theme'){state.theme=value('theme');await save();closeDialog();render();return}
    if(a==='refresh-shots'){await loadShots();return}
    if(a==='shot'){const i=Number(b.dataset.index),s=shots[i];if(!s)return;dialog(s.name,s.kind==='video'?'<video class="media-player" controls src="'+esc(s.url)+'"></video>':'<img class="media-player" src="'+esc(s.url)+'" alt="Captura">',btn('Abrir externamente','open-shot',false,'data-index="'+i+'"'));return}
    if(a==='open-shot'){await call('openShot',Number(b.dataset.index));return}
    if(a==='update-settings'){updateDialog();return}
    if(a==='check-update'){state.updateUrl=value('update-url');await save();let r=await call('checkUpdate');closeDialog();if(r.available){recordNotice({key:'launcher:'+r.version,kind:'launcher',title:'Actualización del launcher',text:'Versión '+r.version+' disponible.'});dialog('Actualización disponible',`<p>Versión publicada ${esc(r.version)}.</p>`,btn('Más tarde','close')+btn('Descargar e instalar','install-update',true))}else toast('El launcher está actualizado');return}
    if(a==='install-update'){b.disabled=true;b.textContent='Descargando…';try{await call('installUpdate')}finally{b.disabled=false}return}
    if(a==='pick-source'||a==='pick-destination'){let p=await call('pick','folder');if(p)document.getElementById(a==='pick-source'?'source':'destination').value=p;return}
    if(a==='import-file'){if(!value('source')){toast('Selecciona primero la carpeta de origen.');return}
      dialog('Añadir archivo',field('Ruta relativa de destino','relative','','text','Por ejemplo mods/archivo.jar.'),btn('Elegir archivo','confirm-import',true));return}
    if(a==='confirm-import'){let relative=value('relative');if(!relative){toast('Indica la ruta de destino.');return}let file=await call('pick','file');if(file){await call('importFile',{source:value('source'),relative,file});closeDialog();toast('Archivo incorporado')}return}
    if(a==='publish'){if(!value('source')||!value('destination')||!value('pack-version')){toast('Completa las carpetas y la versión.');return}
      b.disabled=true;try{let r=await call('publish',{source:value('source'),destination:value('destination'),version:value('pack-version'),notes:value('pack-notes'),id:value('admin-id')});toast(`Publicación preparada: ${r.count} archivos`)}finally{b.disabled=false}return}
    if(a==='play'){
      if(busy)return;
      if(!state.username){accountDialog();return}
      if(!state.instances[id]){dialog('Configurar experiencia','<p>Esta experiencia todavía no está instalada.</p>',btn('Ir a instalaciones','go-install',true));return}
      busy=true;b.disabled=true;
      try{
        if(packTasks.has(id))await packTasks.get(id);
        const plan=await call('plan',id);window.pendingPlay=id;window.pendingPlan=plan;
        if(plan.conflicts?.length){
          dialog('Mods personales en conflicto',packDetails(plan),btn('Cancelar','close')+btn('Gestionar mods','personal-mods',true,'data-id="'+id+'"'));return
        }
        if(!plan.game.ready||plan.files.length||plan.removals?.length||plan.needsRecord||plan.adopt?.length){
          const gameText=plan.game.ready?'':'<p>Se preparará Minecraft '+esc(plan.game.minecraft)+' con '+esc(plan.game.loader)+'.</p>';
          dialog('Preparar experiencia',gameText+packDetails(plan),btn('Cancelar','close')+btn('Confirmar y jugar','confirm-play',true));
        }else await launch(id);
      }finally{busy=false;b.disabled=false}return
    }
    if(a==='go-install'){page='installs';closeDialog();render();await loadOverview();return}
    if(a==='confirm-play'){
      if(busy)return;busy=true;b.disabled=true;
      const id=window.pendingPlay,plan=window.pendingPlan;
      dialog('Preparando experiencia','<p id="game-progress">Preparando archivos…</p><div class="progress"><i style="width:35%"></i></div>','');
      try{
        if(!plan.game.ready)await call('prepareGame',id);
        if(plan.configured&&(plan.files.length||plan.removals?.length||plan.needsRecord||plan.adopt?.length)){
          downloadStarted=Date.now();await call('sync',id,{});
        }
        closeDialog();await launch(id);
      }catch(e){closeDialog();throw e}finally{busy=false}return
    }
  }catch(err){toast(err.message||'No se pudo completar la acción.')}
});
async function launch(id){await call('launch',id);toast('Minecraft iniciado')}
if(desktop?.onProgress)desktop.onProgress(message=>{if(message?.instance&&packTasks.has(message.instance)){taskProgress.set(message.instance,message);drawTasks()}if(message?.phase==='remote-publish'){const status=document.getElementById('owner-publish-status');if(status)status.textContent=message.total?`Subiendo ${message.file} · ${Math.floor(100*message.done/message.total)}%`:`Subiendo ${message.file}…`}const el=document.getElementById('game-progress');if(el)el.textContent=typeof message==='string'?message:message.file+' · '+(message.done/1048576).toFixed(1)+' / '+(message.total/1048576).toFixed(1)+' MB'+downloadRate(message);const bar=document.querySelector('.progress i');if(bar&&message?.total)bar.style.width=Math.min(100,100*message.done/message.total)+'%'});
document.addEventListener('keydown',e=>{if(e.key==='Escape'&&!busy)closeDialog()});
function packDetails(plan){
 return `<div class="pack-summary"><strong>Versión ${esc(plan.version||'publicada')}</strong><span>${(plan.bytes/1048576).toFixed(1)} MB</span></div>
 ${plan.notes?`<p>${esc(plan.notes)}</p>`:''}
 <p>Se añadirán o actualizarán ${plan.files.length} archivos y se retirarán ${plan.removals?.length||0} mods oficiales. Tus mods personales se conservan.</p>
 <details><summary>Ver cambios</summary><ul class="change-list">${plan.files.map(f=>`<li>+ ${esc(f.path)}</li>`).join('')}${(plan.removals||[]).map(f=>`<li>− ${esc(f.path)}</li>`).join('')}</ul></details>
 ${plan.conflicts?.length?`<p class="warning">Hay mods personales con el mismo nombre que archivos oficiales. Renómbralos o muévelos antes de actualizar.</p><ul>${plan.conflicts.map(c=>`<li>${esc(c.path)}</li>`).join('')}</ul>`:''}`;
}
async function checkPackNotices(manual=false){
 if(!desktop||packChecking)return;
 packChecking=true;
 try{
  const updates=await call('packUpdates');
  for(const u of updates){
    recordNotice({key:'pack:'+u.id+':'+u.fingerprint,kind:'pack',id:u.id,title:'Actualización de '+(experiences.find(e=>e.id===u.id)?.name||u.id),text:u.notes||'Nueva publicación del modpack.'});
    if(!seenPacks.has(u.fingerprint)&&!packQueue.some(x=>x.fingerprint===u.fingerprint))packQueue.push(u);
  }
  if(manual&&!updates.length)toast('No hay publicaciones nuevas disponibles.');
 }catch(e){if(manual)toast(e.message)}finally{packChecking=false}
 showPackNotice();
}
function showPackNotice(){
 if(busy||document.querySelector('.dialog')||!packQueue.length)return;
 const u=packQueue.shift();seenPacks.add(u.fingerprint);
 const name=experiences.find(e=>e.id===u.id)?.name||u.id;
 dialog('Se ha actualizado el modpack de '+name,
 `<p>Hay una nueva publicación${u.version?' · '+esc(u.version):''}.</p>${u.notes?`<p>${esc(u.notes)}</p>`:''}<p>Los mods personales se conservarán. ¿Quieres revisar y actualizar los archivos oficiales?</p>`,
 btn('Ahora no','close')+btn('Revisar actualización','review-pack',true,`data-id="${u.id}"`));
}
async function reviewPack(id){
 const plan=await call('plan',id);window.packReview={id,plan};
 dialog('Actualizar '+experiences.find(e=>e.id===id).name,packDetails(plan),
 btn('Cancelar','close')+(plan.conflicts?.length?btn('Gestionar mods','personal-mods',true,`data-id="${id}"`):btn('Actualizar en segundo plano','background-pack',true)));
}
async function backgroundPack(id){
 if(packTasks.has(id))return;
 closeDialog();
 const job=call('sync',id,{});packTasks.set(id,job);drawTasks();
 try{await job;toast('Modpack de '+experiences.find(e=>e.id===id).name+' actualizado.')}
 catch(e){toast(e.message||'No se pudo actualizar el modpack.')}
 finally{packTasks.delete(id);taskProgress.delete(id);drawTasks();showPackNotice()}
}
function drawTasks(){
 const el=document.getElementById('taskbar');if(!el)return;
 el.innerHTML=[...packTasks.keys()].map(id=>{
  const p=taskProgress.get(id),name=experiences.find(e=>e.id===id)?.name||id;
  const pct=p?.total?Math.min(100,100*p.done/p.total):0;
  return `<div class="task-item"><strong>Actualizando ${esc(name)}</strong><span>${p?esc(p.file||''):'Preparando…'}</span><div class="progress"><i style="width:${pct}%"></i></div></div>`;
 }).join('');
}
async function personalMods(id){
 const mods=await call('listMods',id);
 dialog('Mods de '+experiences.find(e=>e.id===id).name,
 `<p>Marca los mods que quieres conservar como personales. Los archivos ajenos al modpack se conservan automáticamente.</p>
 <div class="mod-list">${mods.length?mods.map(m=>`<label class="mod-option"><input type="checkbox" data-mod="${esc(m.path)}" ${!m.official||m.marked?'checked':''} ${!m.managed&&!m.marked?'disabled':''}><span>${esc(m.path)}</span><small>${m.official?'Oficial':'Personal'}</small></label>`).join(''):'<p>No hay mods instalados.</p>'}</div>`,
 btn('Añadir JAR','add-personal',false,`data-id="${id}"`)+btn('Guardar selección','save-personal',true,`data-id="${id}"`));
}
setInterval(()=>{checkPackNotices();showPackNotice()},300000);
setInterval(showPackNotice,12000);
setTimeout(()=>checkPackNotices(),6000);
setTimeout(()=>loadServerStatus(selected),2500);
setInterval(()=>loadServerStatus(selected),60000);
(async()=>{
  try{const saved=await call('load');state={...defaults,...saved};if(!saved?.rotationVersion){state.backgroundRotation='all';state.rotationVersion=1;try{await save()}catch{}}selected=experiences.some(e=>e.id===state.selected)?state.selected:'siege'}catch{}
  if(state.backgroundRotation&&state.backgroundRotation!=='off'&&window.ecBackgroundPreferences){
    const next=window.ecBackgroundPreferences.rotate(window.EC_COVERS||[],state.backgrounds,state.backgroundFavorites,state.backgroundRotation);
    if(JSON.stringify(next)!==JSON.stringify(state.backgrounds)){state.backgrounds=next;try{await save()}catch{}}
  }
  if(desktop){try{skinPreview=await call('skin')}catch{}}
  await updateHead();render();
  if(desktop&&state.updateUrl){
    try{const r=await call('checkUpdate');if(r.available)dialog('Actualización disponible',`<p>Versión publicada ${esc(r.version)}.</p>`,btn('Más tarde','close')+btn('Descargar e instalar','install-update',true))}catch{}
  }
})();

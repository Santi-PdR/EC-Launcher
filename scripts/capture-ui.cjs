// Run with: npm exec -- electron scripts/capture-ui.cjs
const {app,BrowserWindow}=require('electron');
const fs=require('node:fs');
const fsp=require('node:fs/promises');
const os=require('node:os');
const path=require('node:path');
const profile=fs.mkdtempSync(path.join(os.tmpdir(),'eternal-ui-'));
app.setPath('userData',profile);
fs.writeFileSync(path.join(profile,'settings.json'),JSON.stringify({
  root:path.join(profile,'instances'),selected:'siege',theme:'glacier',compact:false,
  backgroundRotation:'off',rotationVersion:1,username:'CraftPlayer',javaMode:'managed',memory:4096,
  instances:{siege:'Siege',ghouls:'Ghouls',eternal:'Eternal Season 3',jobs:'Jobs'},
  servers:{},feeds:{},preserve:['saves','screenshots','options.txt','resourcepacks','shaderpacks']
}));
fs.writeFileSync(path.join(profile,'play-stats.json'),JSON.stringify({profiles:{craftplayer:{
 siege:{milliseconds:86400000,sessions:12,lastPlayed:'2026-12-28T18:00:00.000Z'},
 ghouls:{milliseconds:14400000,sessions:4,lastPlayed:'2026-12-23T18:00:00.000Z'},
 jobs:{milliseconds:7200000,sessions:2,lastPlayed:'2026-12-20T18:00:00.000Z'}
}}}));
require('../src/main.cjs');

const sleep=ms=>new Promise(resolve=>setTimeout(resolve,ms));
async function waitFor(check,label){
  for(let i=0;i<120;i++){
    try{const result=await check();if(result)return result}catch{}
    await sleep(250);
  }
  throw new Error('Timeout: '+label);
}
app.whenReady().then(async()=>{
  const win=await waitFor(()=>BrowserWindow.getAllWindows()[0],'ventana');
  win.setContentSize(1360,850);
  const wc=win.webContents;
  const evaluate=code=>wc.executeJavaScript(code);
  await waitFor(()=>evaluate("!!document.querySelector('.hero h2')"),'portada');
  await evaluate("Promise.all(window.EC_COVERS.map(bg=>new Promise((resolve,reject)=>{const img=new Image();img.onload=()=>img.naturalWidth?resolve(true):reject(new Error(bg.id));img.onerror=()=>reject(new Error('Imagen no disponible: '+bg.id));img.src=new URL('../assets/covers/'+bg.file,document.baseURI).href})))");
  const folder=path.join(__dirname,'..','artifacts','screenshots');
  await fsp.mkdir(folder,{recursive:true});
  async function click(selector){
    const ok=await evaluate("(()=>{const el=document.querySelector("+JSON.stringify(selector)+");if(!el)return false;el.click();return true})()");
    if(!ok)throw new Error('Elemento no encontrado: '+selector);
  }
  async function capture(name){
    await sleep(800);
    const image=await wc.capturePage();
    if(image.isEmpty())throw new Error('Captura vacía: '+name);
    await fsp.writeFile(path.join(folder,name+'.png'),image.toPNG());
    console.log('Captura guardada: '+name);
  }
  for(const [id,title] of [['siege','SIEGE'],['ghouls','GHOULS'],['eternal','ETERNAL · SEASON 3'],['jobs','JOBS']]){
    await click('[data-action="select"][data-id="'+id+'"]');
    await waitFor(()=>evaluate("document.querySelector('.hero h2')?.textContent === "+JSON.stringify(title)),'experiencia '+id);
    await capture('portada-'+id);
  }
  for(const [page,title] of [['installs','Instalaciones'],['shots','Galería'],['settings','Ajustes']]){
    await click('[data-page="'+page+'"]');
    await waitFor(()=>evaluate("document.querySelector('main h1')?.textContent === "+JSON.stringify(title)),'sección '+page);
    await capture(page);
  }
  for(const section of ['game','community','advanced','account','appearance']){
    await click('[data-action="settings-section"][data-id="'+section+'"]');
    await waitFor(()=>evaluate("document.querySelector('.settings-nav .active')?.dataset.id === "+JSON.stringify(section)),'ajustes '+section);
    await capture('ajustes-'+section);
  }
  await click('[data-page="community"]');
  await waitFor(()=>evaluate("!!document.querySelector('.empty-community')"),'comunidad vacía');
  await evaluate("communityData={channels:[{id:'channel-0',name:'Anuncios',description:'Noticias del servidor',url:'https://discord.gg/example',messages:[{title:'Ejemplo de anuncio',text:'Publicación de muestra para la galería.',author:'Eternal Craft',date:'28 dic 2026'}]},{id:'channel-1',name:'Eventos',description:'Eventos de la comunidad',url:'',messages:[]}]};communityChannel='channel-0';render()");
  await capture('comunidad-ejemplo');
  await evaluate("communityData.events=[{title:'Evento de ejemplo',description:'Actividad de muestra',startsAt:new Date().toISOString()}]");
  await click('[data-action="community-view"][data-id="calendar"]');
  await waitFor(()=>evaluate("!!document.querySelector('.calendar-grid')"),'calendario');
  await capture('calendario-ejemplo');
  await click('[data-action="community-view"][data-id="channels"]');
  await click('[data-action="community-channel"][data-id="channel-1"]');
  await waitFor(()=>evaluate("!!document.querySelector('.empty-community')"),'canal vacío');
  await click('[data-page="settings"]');
  await click('[data-action="motion"]');
  await waitFor(()=>evaluate("document.body.dataset.motion === 'off'"),'movimiento desactivado');
  await click('[data-action="motion"]');
  await waitFor(()=>evaluate("document.body.dataset.motion === 'on'"),'movimiento activado');
  await click('[data-action="scene-settings"]');
  await waitFor(()=>evaluate("!!document.querySelector('.background-tile')"),'selector de fondos');
  await capture('selector-siege');
  await evaluate("(()=>{const s=document.getElementById('background-experience');s.value='jobs';s.dispatchEvent(new Event('change',{bubbles:true}))})()");
  await waitFor(()=>evaluate("document.getElementById('background-experience')?.value === 'jobs'"),'selector JOBS');
  await capture('selector-jobs');
  await evaluate("(()=>{const s=document.getElementById('background-experience');s.value='siege';s.dispatchEvent(new Event('change',{bubbles:true}))})()");
  await click('[data-action="toggle-favorite"]');
  await waitFor(()=>evaluate("document.querySelector('[data-action=toggle-favorite][aria-pressed=true]')!==null"),'favorito');
  await click('[data-action="filter-favorites"]');
  await waitFor(()=>evaluate("document.querySelectorAll('.background-tile').length===1"),'filtro de favoritos');
  await capture('selector-favoritos');
  await click('[data-action="close"]');
  await click('[data-action="rotation-settings"]');
  await waitFor(()=>evaluate("!!document.getElementById('rotation-mode')"),'rotación');
  await capture('ajustes-rotacion');
  await evaluate("document.getElementById('rotation-mode').value='all';document.getElementById('rotation-seconds').value='8'");
  await click('[data-action="save-rotation"]');
  await waitFor(()=>evaluate("!document.querySelector('.dialog')"),'rotación guardada');
  await click('[data-page="home"]');
  await click('[data-action="select"][data-id="siege"]');
  const firstScene=await evaluate("document.querySelector('.hero').dataset.background");
  const firstQuote=await evaluate("document.querySelector('.hero-description').textContent");
  await waitFor(()=>evaluate("document.querySelector('.hero')?.dataset.background !== "+JSON.stringify(firstScene)),'rotación temporizada');
  const nextQuote=await evaluate("document.querySelector('.hero-description').textContent");
  if(firstQuote===nextQuote)throw new Error('La frase no rotó');
  await click('[data-page="settings"]');
  await click('[data-action="rotation-settings"]');
  await evaluate("document.getElementById('rotation-mode').value='off'");
  await click('[data-action="save-rotation"]');
  await waitFor(()=>evaluate("!document.querySelector('.dialog')"),'rotación desactivada');
  await click('[data-page="home"]');
  for(const id of ['siege','ghouls','eternal','jobs']){
    await click('[data-action="select"][data-id="'+id+'"]');
    await waitFor(()=>evaluate("document.querySelector('.hero')?.dataset.experience === "+JSON.stringify(id)),'experiencia '+id);
    const list=await evaluate("window.EC_COVERS.filter(x=>x.experience === "+JSON.stringify(id)+").map(x=>x.id)");
    for(let i=1;i<Math.min(list.length,3);i++){
      const current=await evaluate("document.querySelector('.hero').dataset.background");
      const next=list[(list.indexOf(current)+1)%list.length];
      await click('[data-action="cycle-background"][data-step="1"]');
      await waitFor(()=>evaluate("document.querySelector('.hero')?.dataset.background === "+JSON.stringify(next)),'fondo '+next);
      await capture(id+'-fondo-'+i);
    }
  }
  await click('[data-action="account-page"]');
  await waitFor(()=>evaluate("!!document.querySelector('.skin-stage')"),'modelo 3D');
  await capture('cuenta');
  await click('[data-action="edit-skin"]');
  await waitFor(()=>evaluate("document.querySelector('[data-status]')?.textContent.includes('Alt')"),'editor de skin');
  await capture('editor-skin');
  await click('[data-action="close"]');
  await click('[data-page="home"]');
  await click('[data-action="select"][data-id="siege"]');
  await click('[data-page="settings"]');
  await click('[data-action="settings-section"][data-id="advanced"]');
  await click('[data-action="go-admin"]');
  await waitFor(()=>evaluate("!!document.getElementById('owner-confirm')"),'alta del propietario');
  await evaluate("document.getElementById('owner-password').value='capture owner phrase';document.getElementById('owner-confirm').value='capture owner phrase'");
  await click('[data-action="owner-authenticate"]');
  await waitFor(()=>evaluate("document.querySelector('.workspace')?.dataset.page==='admin'&&document.querySelector('main h1')?.textContent==='Herramientas del propietario'"),'panel del propietario');
  await capture('herramientas-propietario');
  await click('[data-action="owner-news-compose"]');
  await waitFor(()=>evaluate("document.querySelector('.dialog h2')?.textContent==='Redactar anuncio'"),'editor de anuncios');
  await capture('redactar-anuncio');
  await click('[data-action="close"]');
  await click('[data-action="owner-lock"]');
  await waitFor(()=>evaluate("document.querySelector('main h1')?.textContent==='Ajustes'"),'panel bloqueado');
  await click('[data-page="settings"]');
  await click('[data-action="settings-section"][data-id="appearance"]');
  await click('[data-action="season-settings"]');
  for(const season of ['normal','winter','yearend']){
    await evaluate("document.getElementById('season-mode').value="+JSON.stringify(season));
    await click('[data-action="save-season"]');
    await waitFor(()=>evaluate("document.body.dataset.season === "+JSON.stringify(season)),'temporada '+season);
    await click('[data-page="home"]');
    await sleep(4200);
    await capture('temporada-'+season);
    if(season!=='yearend'){await click('[data-page="settings"]');await click('[data-action="settings-section"][data-id="appearance"]');await click('[data-action="season-settings"]')}
  }
  await click('[data-action="collapse"]');
  await waitFor(()=>evaluate("!!document.querySelector('.shell.compact')"),'menú minimizado');
  await capture('menu-minimizado');
  app.exit(0);
}).catch(error=>{console.error(error);app.exit(1)});
setTimeout(()=>{console.error('Tiempo de captura agotado');app.exit(1)},180000).unref();

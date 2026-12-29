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
  username:'CraftPlayer',javaMode:'managed',memory:4096,
  instances:{siege:'Siege',ghouls:'Ghouls',eternal:'Eternal Season 3',jobs:'Jobs'},
  servers:{},feeds:{},preserve:['saves','screenshots','options.txt','resourcepacks','shaderpacks']
}));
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
  await evaluate("Promise.all(['siege.webp','siege-alternate.webp','ghouls.webp','eternal.jpg','jobs.jpg'].map(name=>new Promise((resolve,reject)=>{const img=new Image();img.onload=()=>img.naturalWidth?resolve(true):reject(new Error(name));img.onerror=()=>reject(new Error('Imagen no disponible: '+name));img.src=new URL('../assets/backgrounds/'+name,document.baseURI).href})))");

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
  for(const [page,title] of [['installs','Instalaciones'],['shots','Capturas'],['settings','Ajustes']]){
    await click('[data-page="'+page+'"]');
    await waitFor(()=>evaluate("document.querySelector('main h1')?.textContent === "+JSON.stringify(title)),'sección '+page);
    await capture(page);
  }
  await click('[data-action="motion"]');
  await waitFor(()=>evaluate("document.body.dataset.motion === 'off'"),'movimiento desactivado');
  await click('[data-action="motion"]');
  await waitFor(()=>evaluate("document.body.dataset.motion === 'on'"),'movimiento activado');
  await click('[data-action="scene-settings"]');
  await waitFor(()=>evaluate("!!document.getElementById('scene-background')"),'ajustes de fondo');
  await evaluate("document.getElementById('scene-background').value='alternate'");
  await click('[data-action="save-scene"]');
  await waitFor(()=>evaluate("!document.querySelector('.dialog')"),'fondo alternativo guardado');
  await click('[data-page="home"]');
  await waitFor(()=>evaluate("!!document.querySelector('.hero h2')"),'portada alternativa');
  await click('[data-action="select"][data-id="siege"]');
  await waitFor(()=>evaluate("document.querySelector('.hero-art')?.style.backgroundImage.includes('siege-alternate.webp')"),'SIEGE alternativo');
  await capture('siege-alternativo');
  await waitFor(()=>evaluate("!!document.querySelector('.hero h2')"),'portada');
  await click('[data-action="collapse"]');
  await waitFor(()=>evaluate("!!document.querySelector('.shell.compact')"),'menú minimizado');
  await capture('menu-minimizado');
  app.exit(0);
}).catch(error=>{console.error(error);app.exit(1)});
setTimeout(()=>{console.error('Tiempo de captura agotado');app.exit(1)},180000).unref();

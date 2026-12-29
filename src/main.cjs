const {app,BrowserWindow,ipcMain,dialog,shell,clipboard}=require('electron');
const fs=require('node:fs/promises');
const path=require('node:path');
const game=require('./game.cjs');
const {pathToFileURL}=require('node:url');
const packs=require('./packs.cjs');
const library=require('./library.cjs');
const seasons=require('./seasons.js');
let stats;
let win,settingsFile,settings,updater,updateReady=false;
async function readSettings(){
  const root=path.join(app.getPath('userData'),'instances');
  let stored={};
  try{stored=JSON.parse(await fs.readFile(settingsFile,'utf8'))}catch(e){if(e.code!=='ENOENT')console.warn('No se pudieron leer los ajustes',e.message)}
  return {root,...stored};
}
async function writeSettings(s){
  settings=s;
  applyIcon();
  await fs.mkdir(path.dirname(settingsFile),{recursive:true});
  await fs.writeFile(settingsFile,JSON.stringify(s,null,2));
  return true;
}
function getUpdater(){
  if(!app.isPackaged)throw new Error('Las actualizaciones se comprueban en la versión instalada.');
  if(!settings.updateUrl)throw new Error('Configura el servidor de actualizaciones.');
  if(!updater){updater=require('electron-updater').autoUpdater;updater.autoDownload=false;updater.autoInstallOnAppQuit=false;updater.on('error',e=>console.warn(e.message))}
  updater.setFeedURL({provider:'generic',url:settings.updateUrl});
  return updater;
}
function handle(name,fn){ipcMain.handle('ec:'+name,async(_event,...args)=>fn(...args))}
function register(){
  handle('load',()=>settings);
  handle('save',s=>writeSettings(s));
  handle('pick',async kind=>{
    const options=kind==='folder'?{properties:['openDirectory','createDirectory']}:{properties:['openFile'],...(kind==='executable'?{filters:[{name:'Aplicaciones',extensions:['exe']}]}:{})};
    const r=await dialog.showOpenDialog(win,options);return r.canceled?'':r.filePaths[0];
  });
  handle('plan',async id=>({...await packs.plan(settings,id),game:await game.installationStatus(settings,id)}));
  handle('prepareGame',id=>game.prepare(settings,id,message=>win?.webContents.send('ec:progress',message)));
  handle('sync',(id,approved)=>packs.sync(settings,id,approved,message=>win?.webContents.send('ec:progress',message)));
  handle('launch',async id=>{const proc=await game.launchGame(settings,id);stats.track(id,proc,settings.username);return true});
  handle('shots',()=>library.listMedia(settings));
  handle('openShot',async index=>{const list=await library.listMedia(settings);if(!list[index])throw new Error('Archivo no encontrado.');const error=await shell.openPath(list[index].file);if(error)throw new Error(error);return true});
  handle('importMedia',async id=>{
    const r=await dialog.showOpenDialog(win,{properties:['openFile','multiSelections'],filters:[{name:'Imágenes y vídeos',extensions:['png','jpg','jpeg','webp','mp4','webm','mov']}]});
    return r.canceled?0:library.importMedia(settings,id,r.filePaths);
  });
  handle('importClipboard',async id=>{
    const image=clipboard.readImage();if(image.isEmpty())throw new Error('El portapapeles no contiene una imagen.');
    return library.clipboardImage(settings,id,image.toPNG());
  });
  handle('skin',()=>library.readSkin(app.getPath('userData')));
  handle('chooseSkin',async()=>{
    const r=await dialog.showOpenDialog(win,{properties:['openFile'],filters:[{name:'Skin PNG',extensions:['png']}]});
    return r.canceled?'':library.saveSkin(app.getPath('userData'),r.filePaths[0]);
  });
  handle('stats',()=>stats.read(settings.username));
  handle('overview',async()=>{
    const rows={};
    for(const id of packs.ids){
      if(!settings.instances?.[id])continue;
      try{rows[id]=await game.installationStatus(settings,id)}catch(e){rows[id]={error:e.message}}
    }
    return rows;
  });
  handle('community',async()=>{
    if(!settings.communityFeed)return [];
    const url=new URL(settings.communityFeed);
    if(!['http:','https:'].includes(url.protocol))throw new Error('Fuente no válida.');
    const r=await fetch(url,{signal:AbortSignal.timeout(12000)});
    if(!r.ok)throw new Error('No se pudo consultar la comunidad.');
    const data=await r.json();if(!Array.isArray(data))throw new Error('Formato de comunidad no válido.');
    return data.slice(0,30).filter(x=>x&&typeof x.text==='string').map(x=>({text:x.text.slice(0,2000),author:String(x.author||'Comunidad').slice(0,80),date:String(x.date||'').slice(0,40)}));
  });
  handle('openCommunity',async()=>{
    const url=new URL(settings.communityUrl);
    if(url.protocol!=='https:'||!['discord.com','discord.gg'].includes(url.hostname))throw new Error('Configura un enlace de Discord válido.');
    await shell.openExternal(url.href);
  });
  handle('publish',options=>packs.publish(options));
  handle('importFile',options=>packs.importFile(options));
  handle('createInstance',options=>packs.createInstance(settings,options));
  handle('catalog',()=>game.catalog());
  handle('readInstance',id=>game.readConfig(settings,id));
  handle('updateInstance',(id,options)=>game.updateConfig(settings,id,options));
  handle('checkUpdate',async()=>{
    const r=await getUpdater().checkForUpdates();
    return {available:!!r&&r.isUpdateAvailable,version:r?.updateInfo?.version};
  });
  handle('installUpdate',async()=>{
    const u=getUpdater();await u.downloadUpdate();updateReady=true;
    setTimeout(()=>{if(updateReady)u.quitAndInstall()},500);return true;
  });
}
function applyIcon(){
  if(!win||win.isDestroyed())return;
  const seasonal=seasons.current(settings?.season)!=='normal';
  win.setIcon(path.join(__dirname,seasonal?'../assets/eternal-winter.png':'../assets/icon.ico'));
}
function createWindow(){
  win=new BrowserWindow({width:1360,height:850,minWidth:720,minHeight:520,backgroundColor:'#0b111c',title:'Eternal Craft Launcher',icon:path.join(__dirname,'../assets/icon.ico'),webPreferences:{preload:path.join(__dirname,'preload.cjs'),contextIsolation:true,nodeIntegration:false}});
  applyIcon();
  win.removeMenu();
  win.loadFile(path.join(__dirname,'index.html'));
}
app.whenReady().then(async()=>{
  settingsFile=path.join(app.getPath('userData'),'settings.json');
  stats=library.createStats(path.join(app.getPath('userData'),'play-stats.json'));
  settings=await readSettings();register();createWindow();
  app.on('activate',()=>{if(BrowserWindow.getAllWindows().length===0)createWindow()});
});
app.on('window-all-closed',()=>{if(process.platform!=='darwin')app.quit()});

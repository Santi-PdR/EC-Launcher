const {app,BrowserWindow,ipcMain,dialog,shell,clipboard,safeStorage}=require('electron');
const fs=require('node:fs/promises');
const path=require('node:path');
const game=require('./game.cjs');
const {pathToFileURL}=require('node:url');
const packs=require('./packs.cjs');
const library=require('./library.cjs');
const {normalizeFeed}=require('./community-feed.js');
const seasons=require('./seasons.js');
const {OwnerVault}=require('./owner-vault.cjs');
const {publishRemote,publishJsonRemote}=require('./remote-publisher.cjs');
const {publishS3,publishJsonS3}=require('./s3-publisher.cjs');
const ownerContent=require('./owner-content.cjs');
let stats;
let win,settingsFile,settings,updater,updateReady=false,ownerVault;
async function readSettings(){
  const root=path.join(app.getPath('userData'),'instances');
  let stored={};
  try{stored=JSON.parse(await fs.readFile(settingsFile,'utf8'))}catch(e){if(e.code!=='ENOENT')console.warn('No se pudieron leer los ajustes',e.message)}
  let distribution={};
  try{distribution=JSON.parse(await fs.readFile(path.join(__dirname,'distribution.json'),'utf8'))}catch(e){if(e.code!=='ENOENT')throw e}
  return {root,...stored,feeds:{...stored.feeds,...distribution.feeds},preserve:distribution.preserve||stored.preserve||['saves','screenshots','options.txt','resourcepacks','shaderpacks'],
    communityFeed:distribution.communityFeed||stored.communityFeed,communityUrl:distribution.communityUrl||stored.communityUrl,
    updateUrl:distribution.updateUrl||stored.updateUrl,statusFeeds:{...stored.statusFeeds,...distribution.statusFeeds}};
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
  handle('save',async s=>{
    if(!ownerVault?.authenticated()){
      for(const key of ['feeds','preserve','communityFeed','communityUrl','updateUrl','statusFeeds','ownerAnnouncements'])s[key]=settings[key];
    }
    return writeSettings(s);
  });
  handle('ownerStatus',()=>({configured:ownerVault.ready(),unlocked:ownerVault.authenticated(),encryption:safeStorage.isEncryptionAvailable()}));
  handle('ownerSetup',password=>ownerVault.setup(password));
  handle('ownerLogin',password=>ownerVault.login(password));
  handle('ownerLogout',()=>{ownerVault.logout();return true});
  handle('ownerRemote',()=>ownerVault.remote());
  handle('ownerSaveRemote',config=>ownerVault.saveRemote(config));
  handle('ownerPublish',async options=>{
    ownerVault.require();
    if(!packs.ids.includes(options.id))throw new Error('Experiencia desconocida.');
    const config=ownerVault.remoteCredentials();
    const publisher=config.provider==='s3'?publishS3:publishRemote;
    const source=ownerContent.stagePath(app.getPath('userData'),options.id);
    const staged=await ownerContent.inspectPack(app.getPath('userData'),options.id);if(!staged.ready)throw new Error('Carga primero una carpeta de modpack en la copia de trabajo.');
    const result=await publisher({...options,source,...config,progress:message=>win?.webContents.send('ec:progress',{...message,instance:options.id})});
    settings.feeds={...settings.feeds,[options.id]:result.manifestUrl};
    await writeSettings(settings);
    return result;
  });
  handle('ownerPackStatus',id=>{ownerVault.require();return ownerContent.inspectPack(app.getPath('userData'),id)});
  handle('ownerPackStage',options=>{ownerVault.require();return ownerContent.stagePack({root:app.getPath('userData'),...options})});
  handle('ownerPackAdd',async id=>{
    ownerVault.require();if(!packs.ids.includes(id))throw new Error('Experiencia desconocida.');
    const r=await dialog.showOpenDialog(win,{properties:['openFile'],filters:[{name:'Mods de Minecraft',extensions:['jar']}]});
    return r.canceled?null:ownerContent.addMod({root:app.getPath('userData'),id,file:r.filePaths[0]});
  });
  handle('ownerPackRemove',(id,relative)=>{ownerVault.require();return ownerContent.removeMod({root:app.getPath('userData'),id,relative})});
  handle('ownerAnnouncements',()=>{ownerVault.require();return settings.ownerAnnouncements||[]});
  handle('ownerAnnouncementAdd',async announcement=>{
    ownerVault.require();settings.ownerAnnouncements=ownerContent.addAnnouncement(settings.ownerAnnouncements,announcement);await writeSettings(settings);return settings.ownerAnnouncements;
  });
  handle('ownerAnnouncementRemove',async index=>{
    ownerVault.require();if(!Number.isInteger(index)||index<0||index>=(settings.ownerAnnouncements||[]).length)throw new Error('Anuncio no encontrado.');
    settings.ownerAnnouncements.splice(index,1);await writeSettings(settings);return settings.ownerAnnouncements;
  });
  handle('ownerNewsPublish',async()=>{
    ownerVault.require();const config=ownerVault.remoteCredentials();
    const data=normalizeFeed({channels:[{name:'Anuncios',description:'Novedades oficiales de Eternal Craft',url:settings.communityUrl||'',messages:settings.ownerAnnouncements||[]}],events:[]});
    const publisher=config.provider==='s3'?publishJsonS3:publishJsonRemote;
    const result=await publisher({...config,data,filename:'community-feed.json'});
    settings.communityFeed=result.url;await writeSettings(settings);return result;
  });
  handle('pick',async kind=>{
    const options=kind==='folder'?{properties:['openDirectory','createDirectory']}:{properties:['openFile'],...(kind==='executable'?{filters:[{name:'Aplicaciones',extensions:['exe']}]}:{})};
    const r=await dialog.showOpenDialog(win,options);return r.canceled?'':r.filePaths[0];
  });
  handle('plan',async id=>({...await packs.plan(settings,id),game:await game.installationStatus(settings,id)}));
  handle('prepareGame',id=>game.prepare(settings,id,message=>win?.webContents.send('ec:progress',message)));
  handle('sync',(id,approved)=>packs.sync(settings,id,approved,message=>win?.webContents.send('ec:progress',{...message,instance:id})));
  handle('serverStatus',async id=>{
    if(!packs.ids.includes(id)||!settings.statusFeeds?.[id])return null;
    const response=await fetch(settings.statusFeeds[id],{signal:AbortSignal.timeout(10000)});
    if(!response.ok)return null;
    const s=await response.json();if(typeof s.online!=='boolean')return null;
    const time=Date.parse(s.updatedAt);if(!Number.isFinite(time)||Math.abs(Date.now()-time)>300000)return null;
    return {online:s.online,players:Number.isSafeInteger(s.players)?s.players:null,maxPlayers:Number.isSafeInteger(s.maxPlayers)?s.maxPlayers:null};
  });
  handle('packUpdates',()=>packs.checkUpdates(settings));
  handle('listMods',id=>packs.listMods(settings,id));
  handle('setPersonal',(id,paths)=>packs.setPersonal(settings,id,paths));
  handle('addPersonal',(id,file)=>packs.addPersonal(settings,id,file));
  handle('restorePack',id=>packs.restoreLatest(settings,id));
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
  function skinBytes(data){
    if(typeof data!=='string'||!data.startsWith('data:image/png;base64,')||data.length>1500000)throw new Error('Skin no válida.');
    return library.validateSkin(Buffer.from(data.slice(22),'base64'));
  }
  handle('saveEditedSkin',async data=>{
    const bytes=skinBytes(data),dir=app.getPath('userData');await fs.mkdir(dir,{recursive:true});
    await fs.writeFile(path.join(dir,'preview-skin.png'),bytes);return library.readSkin(dir);
  });
  handle('exportSkin',async data=>{
    const bytes=skinBytes(data),r=await dialog.showSaveDialog(win,{defaultPath:'eternal-skin.png',filters:[{name:'Skin PNG',extensions:['png']}]});
    if(r.canceled)return false;await fs.writeFile(r.filePath,bytes);return true;
  });
  handle('pickSkinPreview',async()=>{
    const r=await dialog.showOpenDialog(win,{properties:['openFile'],filters:[{name:'Skin PNG',extensions:['png']}]});
    if(r.canceled)return '';return 'data:image/png;base64,'+library.validateSkin(await fs.readFile(r.filePaths[0])).toString('base64');
  });
  handle('exportDiagnostics',async id=>{
    const content=await require('./diagnostics.cjs').collect(settings,id,app.getVersion());
    const r=await dialog.showSaveDialog(win,{defaultPath:'eternal-diagnostico-'+id+'.txt',filters:[{name:'Registro de texto',extensions:['txt']}]});
    if(r.canceled)return false;await fs.writeFile(r.filePath,content);return true;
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
    if(!settings.communityFeed)return {channels:[]};
    const url=new URL(settings.communityFeed);
    if(!['http:','https:'].includes(url.protocol))throw new Error('Fuente no válida.');
    const r=await fetch(url,{signal:AbortSignal.timeout(12000)});
    if(!r.ok)throw new Error('No se pudo consultar la comunidad.');
    return normalizeFeed(await r.json());
  });
  handle('openCommunity',async channelUrl=>{
    const url=new URL(channelUrl||settings.communityUrl);
    if(url.protocol!=='https:'||!['discord.com','discord.gg'].includes(url.hostname))throw new Error('Configura un enlace de Discord válido.');
    await shell.openExternal(url.href);
  });
  handle('exportDistribution',async()=>{
    ownerVault.require();
    const r=await dialog.showSaveDialog(win,{defaultPath:'distribution.json',filters:[{name:'Configuración JSON',extensions:['json']}]});
    if(r.canceled)return false;
    const {feeds,preserve,communityFeed,communityUrl,updateUrl,statusFeeds}=settings;
    await fs.writeFile(r.filePath,JSON.stringify({feeds,preserve,communityFeed,communityUrl,updateUrl,statusFeeds},null,2));return true;
  });
  handle('publish',options=>{ownerVault.require();return packs.publish(options)});
  handle('importFile',options=>{ownerVault.require();return packs.importFile(options)});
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
  const seasonal=['winter','christmas','yearend'].includes(seasons.current(settings?.season));
  win.setIcon(path.join(__dirname,seasonal?'../assets/icon-winter.ico':'../assets/icon.ico'));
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
  ownerVault=new OwnerVault({file:path.join(app.getPath('userData'),'owner-vault.json'),safeStorage});await ownerVault.init();
  settings=await readSettings();register();createWindow();
  app.on('activate',()=>{if(BrowserWindow.getAllWindows().length===0)createWindow()});
});
app.on('window-all-closed',()=>{if(process.platform!=='darwin')app.quit()});

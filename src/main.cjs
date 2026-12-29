const {app,BrowserWindow,ipcMain,dialog,shell}=require('electron');
const fs=require('node:fs/promises');
const path=require('node:path');
const game=require('./game.cjs');
const {pathToFileURL}=require('node:url');
const packs=require('./packs.cjs');
let win,settingsFile,settings,updater,updateReady=false;
async function readSettings(){
  const root=path.join(app.getPath('userData'),'instances');
  let stored={};
  try{stored=JSON.parse(await fs.readFile(settingsFile,'utf8'))}catch(e){if(e.code!=='ENOENT')console.warn('No se pudieron leer los ajustes',e.message)}
  return {root,...stored};
}
async function writeSettings(s){
  settings=s;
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
  handle('sync',id=>packs.sync(settings,id));
  handle('launch',id=>game.launchGame(settings,id));
  async function shots(){
    const result=[];
    for(const id of packs.ids){
      if(!settings.instances?.[id])continue;
      const folder=path.join(packs.instanceDir(settings,id),'screenshots');
      let entries=[];try{entries=await fs.readdir(folder,{withFileTypes:true})}catch(e){if(e.code!=='ENOENT')throw e}
      for(const entry of entries)if(entry.isFile()&&/\.(png|jpe?g|webp)$/i.test(entry.name)){
        const file=path.join(folder,entry.name);result.push({file,url:pathToFileURL(file).href,experience:id});
      }
    }
    return result;
  }
  handle('shots',shots);
  handle('openShot',async index=>{const list=await shots();if(!list[index])throw new Error('Captura no encontrada.');const error=await shell.openPath(list[index].file);if(error)throw new Error(error);return true});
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
function createWindow(){
  win=new BrowserWindow({width:1360,height:850,minWidth:720,minHeight:520,backgroundColor:'#0b111c',title:'Eternal Craft Launcher',icon:path.join(__dirname,'../assets/icon.ico'),webPreferences:{preload:path.join(__dirname,'preload.cjs'),contextIsolation:true,nodeIntegration:false}});
  win.removeMenu();
  win.loadFile(path.join(__dirname,'index.html'));
}
app.whenReady().then(async()=>{
  settingsFile=path.join(app.getPath('userData'),'settings.json');
  settings=await readSettings();register();createWindow();
  app.on('activate',()=>{if(BrowserWindow.getAllWindows().length===0)createWindow()});
});
app.on('window-all-closed',()=>{if(process.platform!=='darwin')app.quit()});

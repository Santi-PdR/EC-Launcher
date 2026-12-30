const {contextBridge,ipcRenderer}=require('electron');
const methods=['load','save','importMedia','importClipboard','skin','chooseSkin','stats','overview','community','openCommunity','pick','plan','sync','launch','prepareGame','shots','openShot','publish','importFile','createInstance','catalog','readInstance','updateInstance','checkUpdate','installUpdate','packUpdates','listMods','setPersonal','restorePack','addPersonal','exportDistribution','saveEditedSkin','exportSkin','pickSkinPreview','serverStatus','exportDiagnostics','ownerStatus','ownerSetup','ownerLogin','ownerLogout','ownerRemote','ownerSaveRemote','ownerPublish'];
const api=Object.fromEntries(methods.map(name=>[name,(...args)=>ipcRenderer.invoke('ec:'+name,...args)]));
api.onProgress=callback=>{const listener=(_event,message)=>callback(message);ipcRenderer.on('ec:progress',listener);return ()=>ipcRenderer.removeListener('ec:progress',listener)};
contextBridge.exposeInMainWorld('ecDesktop',api);

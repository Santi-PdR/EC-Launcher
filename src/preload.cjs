const {contextBridge,ipcRenderer}=require('electron');
const methods=['load','save','pick','plan','sync','launch','openLauncher','shots','openShot','publish','importFile','createInstance','checkUpdate','installUpdate'];
contextBridge.exposeInMainWorld('ecDesktop',Object.fromEntries(methods.map(name=>[name,(...args)=>ipcRenderer.invoke('ec:'+name,...args)])));

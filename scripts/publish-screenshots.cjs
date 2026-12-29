// Publish the screenshots captured by the Windows workflow into the repository gallery.
const fs=require('node:fs/promises');
const path=require('node:path');
const root=path.resolve(__dirname,'..');
const input=path.join(root,'artifacts','screenshots');
const output=path.join(root,'docs','screenshots');
(async()=>{
  const names=(await fs.readdir(input)).filter(n=>/^[a-z0-9-]+\.png$/.test(n)).sort();
  if(!names.length)throw new Error('No hay capturas para publicar.');
  await fs.mkdir(output,{recursive:true});
  for(const name of names)await fs.copyFile(path.join(input,name),path.join(output,name));
  const groups=[
    ['Portadas',n=>n.startsWith('portada-')],
    ['Fondos de experiencias',n=>/^(siege|ghouls|eternal|jobs)-fondo-/.test(n)],
    ['SIEGE',n=>n.startsWith('siege-')&&!n.includes('-fondo-')],
    ['JOBS',n=>n.startsWith('jobs-')&&!n.includes('-fondo-')],
    ['Selector y ajustes',n=>n.startsWith('selector-')||n.startsWith('ajustes-')||n==='settings.png'],
    ['Otras pantallas',n=>!n.startsWith('portada-')&&!n.startsWith('siege-')&&!n.startsWith('jobs-')&&!n.startsWith('selector-')&&!n.startsWith('ajustes-')&&n!=='settings.png']
  ];
  let md='# Galería del launcher\n\nCapturas de la aplicación Electron ejecutada en Windows con un perfil de ejemplo. Selecciona una imagen para verla a tamaño completo.\n';
  for(const [title,match] of groups){
    const files=names.filter(match);if(!files.length)continue;
    md+='\n## '+title+'\n\n';
    for(const file of files){
      const label=file.replace('.png','').replaceAll('-',' ');
      md+='[!['+label+'](screenshots/'+file+')](screenshots/'+file+')\n\n';
    }
  }
  await fs.writeFile(path.join(root,'docs','gallery.md'),md);
  console.log('Galería preparada con '+names.length+' capturas.');
})().catch(e=>{console.error(e);process.exitCode=1});

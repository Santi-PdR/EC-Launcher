# Eternal Craft Launcher

Aplicación de escritorio para Windows basada en Electron. La portada incluye cuatro escenas voxel originales generadas por código, navegación plegable y secciones independientes para instalaciones, capturas y ajustes.

## Ejecutar

Instala Node.js 22 o posterior y ejecuta desde esta carpeta

```powershell
npm install
npm start
```

Para ver solo la interfaz en el navegador sin instalar Electron, ejecuta `npm run preview` y abre http://127.0.0.1:4173. Las funciones de archivos y lanzamiento requieren la aplicación de escritorio.

Las ilustraciones se regeneran con `npm run art`. Las pruebas del sistema de modpacks se ejecutan con `npm test`. El instalador de Windows se genera con `npm run build` y se guarda en `dist`.

## Configurar el juego

1. Instala Prism Launcher. En Instalaciones, usa Crear para definir la versión de Minecraft y el cargador de cada experiencia, o configura una instancia existente.
2. En Ajustes, selecciona el ejecutable de Prism y la carpeta de instancias de Prism. Esta carpeta contiene los directorios de instancia y cada uno contiene `.minecraft`.
3. En Instalaciones, escribe el identificador de cada instancia existente y, si corresponde, la dirección del servidor. El identificador debe coincidir con su carpeta en Prism.
4. Inicia sesión con Microsoft o configura una cuenta offline desde Prism. Para usar un perfil offline concreto, escribe su nombre en Cuenta de Minecraft. Si lo dejas vacío, se utiliza la cuenta activa de Prism.
5. En Ajustes, configura la URL del manifiesto de cada modpack. Al pulsar JUGAR se comparan los archivos y se solicita confirmación antes de descargar cambios.

El adaptador de lanzamiento utiliza de forma predeterminada `["--launch","{instance}"]`. Si se configura un servidor o un perfil offline, añade las opciones de Prism correspondientes. Se puede ajustar para otros ejecutables mediante los argumentos JSON de Ajustes. Los marcadores disponibles son `{instance}`, `{username}`, `{root}` y `{server}`. El ejecutable externo debe admitir esos argumentos.

## Publicar un modpack

En Ajustes → Administración local, el propietario selecciona una carpeta de origen con el contenido de `.minecraft` y una carpeta de publicación fuera del origen. También puede incorporar archivos individuales mediante su ruta relativa. Al generar la publicación se crean `<experiencia>/manifest.json` y `<experiencia>/files/`.

Publica ese directorio en un alojamiento HTTP o HTTPS y configura la URL del manifiesto en Ajustes. El launcher descarga únicamente los archivos ausentes o modificados. Las rutas personales configuradas se conservan si ya existen. Los archivos locales que no figuran en el manifiesto se mantienen. La publicación se realiza localmente y no requiere GitHub.

La administración es una herramienta local. El alojamiento y los permisos de publicación deben gestionarse en el servicio elegido. El launcher todavía no incluye un servicio remoto de administración.

## Actualizaciones de la aplicación

Para distribuir actualizaciones con electron-updater, configura el proveedor genérico de electron-builder con la URL real de publicación al generar el instalador. Publica el instalador y los metadatos generados, incluido `latest.yml`, en ese servidor. En la aplicación instalada, introduce la URL en Ajustes → Actualizaciones. El usuario puede descargar e instalar la versión disponible desde el diálogo.

## Alcance

Esta base utiliza un lanzador externo para instalar Minecraft y gestionar las cuentas. No incluye autenticación Microsoft integrada ni un servicio remoto de administración. Las escenas son interpretaciones voxel originales y pueden sustituirse por arte oficial autorizado. Antes de distribuir, configura los modpacks reales y prueba el lanzamiento con las instancias y cuentas de la comunidad.

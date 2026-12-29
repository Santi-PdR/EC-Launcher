# Eternal Craft Launcher

Launcher de escritorio para Windows con motor de instalación y lanzamiento integrado. No requiere Prism ni otro launcher de Minecraft.

## Desarrollo

Se necesita Node.js 22 o posterior.

```powershell
npm install
npm test
npm start
```

`npm run build` genera el instalador de Windows. GitHub Actions también ejecuta las pruebas y compila el instalador en Windows. El artefacto se encuentra en la ejecución del flujo **Windows launcher**.

## Minecraft

Eternal Craft descarga automáticamente la distribución de Java indicada por Minecraft y la comparte entre instancias. En Ajustes puedes configurar la memoria o elegir un ejecutable Java personalizado compatible.

En Instalaciones, crea una instancia por experiencia con Minecraft Vanilla, Fabric o Forge. Selecciona una versión publicada de Minecraft e introduce la versión del cargador cuando corresponda. Desde Configurar puedes modificar la versión de una instancia existente. Al jugar se solicitará confirmación para descargar los archivos necesarios. Los recursos de Minecraft se comparten entre instancias y cada experiencia conserva su propia carpeta de juego.

El perfil offline funciona en servidores que admitan ese modo. El inicio de sesión Microsoft sigue pendiente y no se simula una sesión válida. Los cargadores NeoForge y Quilt también están pendientes.

## Modpacks

En Ajustes configura la URL del manifiesto de cada experiencia. Antes de jugar, el launcher compara los archivos locales y solicita confirmación para descargar los cambios. Las rutas personales configuradas se conservan si ya existen. Los archivos locales ajenos al manifiesto se mantienen.

Administración local permite seleccionar una carpeta de origen, añadir archivos individuales y generar una publicación con `<experiencia>/manifest.json` y `<experiencia>/files/`. Publica esa carpeta en un alojamiento HTTP o HTTPS y configura la URL del manifiesto. La administración remota todavía no está implementada.

## Actualizaciones

La versión instalada puede consultar un servidor compatible con electron-updater desde Ajustes. Para publicar versiones, configura el proveedor genérico de electron-builder con la URL real y distribuye los metadatos y el instalador generados.

## Componentes

El motor integrado utiliza las bibliotecas Node de [XMCL](https://xmcl.app/en/core/) para instalar y ejecutar Minecraft. Las portadas acreditadas se incluyen en el repositorio y en el instalador. `npm run art` prepara los iconos a partir de las imágenes originales.

## Capturas

Consulta [las capturas de la interfaz](docs/screenshots.md) en los artefactos de GitHub Actions.

## Apariencia

Cada experiencia utiliza imágenes externas acreditadas y acentos propios. En Ajustes puedes elegir fondos por experiencia y desactivar las animaciones. SIEGE ofrece portadas de DvN, GHOULS de Guts & Blackpowder y Left 4 Dead 2, y JOBS utiliza referencias de dimensiones y laberintos. El launcher también respeta la preferencia de movimiento reducido de Windows.

Consulta [las fuentes de los fondos](docs/backgrounds.md).

## Galería

Consulta las [capturas en GitHub](docs/gallery.md). En Ajustes puedes marcar fondos del catálogo como favoritos y activar la rotación al abrir el launcher.


## Cuenta, galería y rendimiento

La cuenta muestra el perfil offline y el tiempo registrado por los procesos iniciados desde el launcher. El visor 3D permite cargar una skin PNG de 64 × 64 o 64 × 32 y girarla. La vista previa es local y no cambia la skin de una cuenta Microsoft. El inicio de sesión Microsoft y la edición de la skin oficial siguen pendientes.

La galería detecta capturas F2 en cada instancia. Puedes pegar una imagen del portapapeles, importar imágenes y vídeos de Medal o vincular carpetas por instancia. Los archivos vinculados permanecen en su ubicación original. Windows y Medal no identifican automáticamente la instancia, por lo que debes elegir la carpeta o instancia correspondiente.

En Instalaciones puedes guardar memoria y resolución por instancia, con perfiles predefinidos o valores propios. El tiempo mostrado corresponde a procesos observados mientras el launcher está abierto.

## Mods personales

El launcher registra los mods oficiales instalados. Al actualizar, retira un mod antiguo únicamente si su contenido coincide con el registro oficial. Los mods desconocidos se conservan. Si un mod existente entra en conflicto con un archivo oficial, la preparación solicita confirmación antes de reemplazarlo. Las instalaciones anteriores sin registro conservan sus mods desconocidos.

## Temporadas

Las imágenes oficiales se encuentran en `assets/eternal-server.png` y `assets/eternal-winter.png`. El icono de Windows se genera a partir de la imagen oficial. La apariencia WINTERS utiliza el icono original editado y luces estacionales. Fin de año añade acentos dorados. En Ajustes puedes elegir la temporada manualmente o usar el calendario automático. La animación respeta la preferencia de movimiento reducido.

## Comunidad

La sección Comunidad admite un enlace al canal de Discord y un feed JSON publicado por el propietario. Cada entrada del feed contiene `author`, `text` y `date`. Para mostrar mensajes reales de Discord hace falta que el propietario publique ese feed mediante una integración autorizada. El launcher no lee canales privados directamente.

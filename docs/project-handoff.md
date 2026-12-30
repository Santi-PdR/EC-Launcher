# Continuidad del proyecto

## Contexto

Eternal Craft Launcher es una aplicación independiente de Minecraft para Windows. El trabajo se realiza en [Santi-PdR/EC-Launcher](https://github.com/Santi-PdR/EC-Launcher), rama `work/eternal-desktop-launcher`. El usuario pidió trabajar solo mediante GitHub, sin crear el proyecto localmente.

Mantener la identidad azul oscura, navegación lateral y una experiencia central por portada. SIEGE toma referencias de Dummies vs Noobs, GHOULS de Guts & Blackpowder y Left 4 Dead 2, JOBS cuenta el regreso desde dimensiones hasta el Overworld y ETERNAL representa el mundo de temporada. Usar fondos de internet acreditados. Alex confirmó que se aceptan fondos y GIF para el launcher de jugadores. Evitar imágenes creadas con IA. Conservar el icono original del servidor.

## Estado funcional

- Electron y XMCL integran instalación, Java y lanzamiento de Minecraft. Las instancias admiten Vanilla, Fabric y Forge.
- Modpacks con manifiestos, avisos de versión, vista previa, progreso, conservación de archivos personales y restauración.
- Panel local del propietario con bloqueo por frase de acceso, publicado en esta etapa. Credenciales WebDAV protegidas por el almacén de Windows.
- Panel del propietario con editor de mods por copia de trabajo y anuncios publicables para Comunidad. Publica por WebDAV o S3 compatible. Los archivos se suben antes del manifiesto.
- Cuenta offline, modelo 3D de skin, editor PNG local y comparación de skins.
- Galería de capturas, comunidad, calendario, noticias fijadas, estado opcional de servidores y notificaciones.
- Ajustes por categorías, temporadas, perfiles de rendimiento y rotación automática de portadas.
- Diagnóstico exportable de las sesiones.

## Alcance del panel del propietario

El bloqueo protege el panel y las credenciales de esta instalación de Windows. Se configura una frase de 12 caracteres como mínimo. Windows cifra el secreto en el perfil local. Esto no identifica al propietario en la red ni protege una cuenta Windows compartida.

El panel permite configurar WebDAV y una URL pública, preparar publicaciones y exportar la configuración de distribución. Alex debe usar una cuenta Windows personal y protegerla con su propia seguridad.

## Publicación de modpacks

1. Configurar un endpoint WebDAV con HTTPS, usuario y clave o token.
2. Configurar una URL pública de lectura HTTPS que apunte al mismo árbol de archivos.
3. Seleccionar la carpeta completa del modpack, experiencia y versión. Añadir notas.
4. Publicar. Se crean `<experiencia>/files/` y `<experiencia>/manifest.json`. El manifiesto se sube al final.
5. Exportar la configuración de distribución y colocarla en `src/distribution.json` antes de compilar el instalador para jugadores.

El servidor debe permitir PUT y GET. La URL pública debe servir `<base>/<experiencia>/manifest.json` y sus archivos. Para futuros lanzamientos, conservar una URL estable por experiencia. Un mod personal desconocido no se elimina. Si hay un conflicto, el jugador debe resolverlo antes de sincronizar.

## Pendientes y límites

1. Configurar en el PC de Alex el bucket DBByte y su clave de publicación limitada; luego subir un pack real, validar límite de 100 MB por objeto, URL CDN pública y distribución exportada. Aún no hay modpacks reales en el bucket.
2. El panel usa una frase local de Windows. Todavía no hay identidad de propietario ni inicio de sesión remoto.
3. El inicio de sesión Microsoft y la skin oficial están pendientes. La skin editada es local.
4. Las noticias de Discord y el estado de servidor dependen de feeds publicados.
5. Las imágenes y GIF se aceptan como contenido para jugadores, pero la publicación remota dinámica de un catálogo de fondos aún requiere implementación. Las imágenes actuales siguen acreditadas en `docs/cover-art.md`.
6. NeoForge y Quilt están pendientes.
7. Probar el instalador con las cuentas, servidores y modpacks reales antes de distribuirlo. Confirmar licencias de imágenes externas.

## Verificación

La rama se verifica mediante GitHub Actions. El flujo Windows launcher ejecuta pruebas, compilación y capturas. La galería está en [docs/gallery.md](gallery.md). Tras cada cambio de interfaz, comprueba la captura del panel del propietario además de los ajustes.

## Decisiones de producto

Revisar [25-launcher-ideas.md](25-launcher-ideas.md) para las propuestas aprobadas por el usuario. Mantener las funciones descartadas fuera del alcance.


## Opciones de alojamiento gratuitas (revisadas 2026-12-30)

Consulta [docs/hosting-options.md](hosting-options.md). Recomendación inicial: Cloudflare R2, con Backblaze B2 como alternativa. El panel admite WebDAV y S3 compatible. La integración R2/B2 está cubierta por tests de publicación y orden de manifiesto, pero no se ha conectado a credenciales de Alex. Evitar Koofr Free para mods porque bloquea compartir públicamente JAR/ZIP. R2 tiene 10 GB-mes gratuitos y egreso directo sin coste dentro de la cuota, pero habilitar R2 usa un flujo de suscripción y el endpoint `r2.dev` se limita a desarrollo. Verificar los límites y el método de pago de la cuenta antes de configurarla.


## Editor de Alex

La copia de trabajo por experiencia se guarda en el perfil Windows del propietario. Quitar o añadir mods solo cambia esa copia; al publicar, el manifest oficial y la distribución del jugador quedan actualizados. Los mods personales instalados en los jugadores se conservan por la lógica del updater.

El panel permite crear anuncios con título, mensaje, autor y pin, y publicar `community-feed.json` junto al alojamiento. Para que la comunidad reciba la URL por primera vez, se exporta una build con esa fuente. La actualización del contenido queda disponible de inmediato cuando la URL pública ya estaba en la distribución.

La sincronización con Discord no se implementa en esta etapa. El editor crea anuncios en el feed del launcher.

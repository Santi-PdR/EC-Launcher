# Herramientas del propietario

## Bloqueo local

La primera vez que se abre Herramientas del propietario, se crea una frase de acceso de al menos 12 caracteres. El cifrado depende de Windows `safeStorage` y protege la frase y las credenciales dentro del perfil del usuario de Windows. La sesión dura 15 minutos. El botón Bloquear la cierra.

Este bloqueo es local para una instalación y una cuenta Windows. No autentica a Alex por internet. En equipos compartidos, cada administrador debe usar un perfil Windows propio. Si se reinstala Windows o se pierde el almacén de credenciales, habrá que configurar de nuevo el acceso y las credenciales.

## Destino WebDAV

Configura la URL WebDAV HTTPS con permiso PUT, la URL pública HTTPS de lectura y el usuario con su clave o token. La clave se cifra con Windows y el panel no la vuelve a mostrar. Se puede dejar vacío el campo de clave para conservar la guardada.

## Destino S3 compatible

Elige S3 compatible y completa:

- Endpoint HTTPS del servicio.
- URL pública base para descargar el manifiesto y los archivos.
- Bucket, región, ID de la clave y clave secreta.

El publicador es compatible con DBByte, Cloudflare R2 y Backblaze B2. Para DBByte usa `https://s3.dbbyte.com`, el bucket `eternal-craft-packs`, región `us-east-1` (como indica el ejemplo del panel S3), el ID `dbs_...` y la API key completa como secreto. Para R2 usa `https://<ACCOUNT_ID>.r2.cloudflarestorage.com` y región `auto`; para B2 usa su endpoint S3 regional.

La clave secreta se cifra con Windows. El acceso S3 no se guarda en la configuración de distribución ni se envía a los jugadores. Configura una clave con acceso solo al bucket de modpacks. La lectura pública se habilita por separado en el bucket y se usa como URL pública base. No actives acceso público a la escritura. En DBByte, el bucket `eternal-craft-packs` ya es público; la base sigue el formato `https://cdn.dbbyte.com/{public-token}/eternal-craft-packs/`. Obtén el token desde la URL CDN de un objeto público después de la primera publicación. El bucket está sin caché CDN para validar los primeros cambios.

## Editor de mods

Alex puede cargar una carpeta base por experiencia. El launcher crea una copia de trabajo privada dentro del perfil de Windows. Añadir o quitar mods cambia solo esa copia, nunca la carpeta original. La lista muestra los JAR de la carpeta `mods`, sus tamaños y el tamaño total preparado. Para sumar un mod, se selecciona su archivo JAR. Eliminarlo de la copia significa excluirlo de la siguiente publicación.

El publicador usa esa copia de trabajo, no una ruta enviada libremente desde el renderer. Alex puede reemplazar la copia base cuando quiera refrescarla desde su carpeta oficial.

## Publicar un modpack

Elige experiencia, una copia preparada, versión y notas. El launcher calcula hashes, sube los archivos oficiales y publica `manifest.json` al final. Ese último paso evita avisar a los jugadores mientras aún falten archivos. Si una transferencia falla, el manifiesto nuevo no se publica y se puede reintentar.

Los jugadores reciben un aviso cuando detectan una nueva versión y pueden revisar los cambios antes de aceptar. La sincronización conserva archivos fuera de la lista oficial. Los mods personales no se eliminan al actualizar.

Tras la primera publicación, el launcher guarda la URL pública del manifiesto para esa experiencia. Exporta la configuración y coloca el JSON en `src/distribution.json` antes de compilar y distribuir el launcher. Mantén estables las URLs públicas de las publicaciones futuras.

## Anuncios del launcher

Alex puede redactar anuncios con título, mensaje, autor y opción de fijarlos. Publicar genera `community-feed.json` en el mismo alojamiento y configura la URL pública en la distribución. Cuando los jugadores ya tienen esa URL incorporada, sus lanzadores leen las novedades desde ahí. Para incorporar una URL por primera vez, exporta la configuración y publica una build con esa URL.

El editor actual publica anuncios y permite administrarlos. No publica mensajes directamente en Discord; el enlace al canal se conserva como destino para abrir Discord.

## Alojamiento gratuito

Consulta [Opciones de alojamiento](hosting-options.md) para límites y recomendación. R2 es la primera opción para probar distribución, con 10 GB-mes, operaciones incluidas y egreso directo sin coste dentro de las condiciones publicadas por Cloudflare. El endpoint público `r2.dev` tiene límites de uso y es para desarrollo. B2 es una alternativa con 10 GB y egreso gratuito hasta tres veces el promedio almacenado. Cualquier servicio puede cobrar al superar sus cuotas.

## Limitaciones

- Las publicaciones WebDAV y S3 se verifican con pruebas automatizadas. DBByte tiene el bucket y una clave dedicados, pero falta configurar la clave en el PC de Alex y probar una publicación con sus archivos reales. DBByte documenta un límite de 100 MB por objeto; validar que todos los archivos oficiales entren en ese límite.
- El panel usa una frase local. Un panel remoto con cuentas del propietario necesita identidad y backend.
- Para distribuir URLs públicas en los jugadores, se exporta la configuración y se crea una nueva build.

# Alojamiento gratuito de modpacks

El launcher necesita un destino privado para publicar objetos y una URL HTTPS pública para que los jugadores descarguen manifiestos y archivos. El publicador sube primero los archivos oficiales y el manifiesto al final. Los mods personales de los jugadores quedan fuera del proceso.

## Servicio elegido: DBByte

Se creó el bucket público `eternal-craft-packs` y una clave API dedicada con acceso de lectura, escritura y borrado limitado a ese bucket. La clave está pensada para guardarse cifrada en el panel local del propietario; no se incluye en el repositorio, `src/distribution.json` ni en builds para jugadores.

Parámetros para el panel de Alex:

- Proveedor: S3 compatible.
- Endpoint: `https://s3.dbbyte.com`.
- Bucket: `eternal-craft-packs`.
- Región: `us-east-1` (valor de ejemplo que entrega el panel S3 de DBByte).
- ID de acceso: el valor `dbs_...` que muestra la pestaña S3 client de la clave.
- Clave secreta: la API key completa de DBByte. Se introduce directamente en el panel local de Alex y se guarda cifrada por Windows.
- URL pública base: `https://cdn.dbbyte.com/{public-token}/eternal-craft-packs/`. Alex debe reemplazar `{public-token}` con el token que muestre DBByte para un archivo público del bucket. La clave de escritura no se usa en la URL pública.

La visibilidad pública permite descargar cualquier objeto del bucket por su URL. El bucket se dejó con caché CDN apagada durante la primera validación. No se han subido packs ni se ha obtenido el prefijo público; por eso `src/distribution.json` sigue vacío hasta que se publique un pack oficial y se exporte la distribución.

El plan Free mostrado por DBByte tiene 5 GB de almacenamiento, 100 GB de ancho de banda y 10.000 solicitudes por mes; no pide tarjeta y rechaza solicitudes nuevas al alcanzar límites. Cada objeto tiene un máximo documentado de 100 MB. DBByte documenta tipos de archivos admitidos, así que el publicador marca los JAR/ZIP como `application/zip` y JSON/configuración como tipos compatibles. La aceptación de todos los archivos reales de los packs aún debe validarse con los archivos de Alex.

## Otras opciones

| Servicio | Cuota gratuita anunciada | Ventaja | Límite práctico |
| --- | --- | --- | --- |
| Cloudflare R2 | 10 GB-mes, operaciones incluidas y egreso directo gratis dentro de la cuota | S3 compatible, buena opción si DBByte no funciona con los archivos reales | El flujo de activación puede pedir datos de pago; hay que revisar la cuenta y los límites |
| Backblaze B2 | 10 GB y egreso gratuito hasta tres veces el promedio almacenado | S3 compatible y portable | El egreso adicional se cobra y hay que revisar el uso mensual |
| Supabase Storage | 1 GB de archivos y 5 GB de egreso en el plan Free | API HTTP clara | Se queda pequeño para varios modpacks |
| Koofr | 10 GB y WebDAV | Habla WebDAV | Las cuentas gratuitas no permiten compartir públicamente JAR/ZIP |

Consulta las condiciones actuales en las páginas oficiales: [DBByte Docs](https://dbbyte.com/docs), [S3 compatible de DBByte](https://dbbyte.com/guides/s3-compatible-object-storage-with-cdn), [precios de Cloudflare R2](https://developers.cloudflare.com/r2/pricing/), [precios de Backblaze B2](https://www.backblaze.com/cloud-storage/transaction-pricing) y [precios de Supabase](https://supabase.com/pricing/).

## Límites y seguridad

El publicador existente admite S3 compatible y pone el manifiesto al final. La clave de escritura permanece solo en el perfil Windows del propietario, cifrada por el almacén del sistema. Nunca se incorpora al repositorio ni al launcher de los jugadores.

DBByte no ofrece acceso privado a los jugadores en esta configuración: los packs se sirven desde un bucket público. Mantener nombres estables/versionados y no subir datos privados. Antes de distribuir una build, Alex debe publicar y probar una experiencia real, confirmar que cada objeto no supera 100 MB, abrir el manifiesto desde su URL CDN y exportar `src/distribution.json`.

## Estado

El bucket y la clave ya están creados. El publicador S3 ahora asigna tipos MIME de archivo compatibles para JAR, ZIP y archivos de configuración. Falta configurar el panel en el equipo de Alex, subir los archivos oficiales, verificar la URL de lectura pública y compilar una build con las URLs resultantes.
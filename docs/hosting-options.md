# Alojamiento gratuito de modpacks

El launcher necesita guardar objetos y exponer una URL HTTPS de lectura. Al publicar, sube todos los archivos oficiales y escribe el manifiesto al final. El manifiesto es el aviso de que la publicación está lista. Los mods personales quedan fuera del proceso.

## Opciones

| Servicio | Cuota gratuita anunciada | Ventaja | Límite práctico |
| --- | --- | --- | --- |
| Cloudflare R2 | 10 GB-mes, 1 millón de operaciones A, 10 millones B y egreso directo gratuito cada mes | Mejor equilibrio para distribución de modpacks. Tiene API S3 compatible y permite acotar la clave de escritura al bucket | R2 se habilita con su flujo de suscripción y puede generar cargos si se supera la cuota. El dominio r2.dev está limitado y es para desarrollo. Un dominio propio puede costar dinero |
| Backblaze B2 | 10 GB de almacenamiento y hasta 3 veces el promedio guardado en egreso gratuito | API S3 compatible, alternativa portable | El egreso adicional se cobra. Hay que revisar el consumo mensual y el endpoint de la región |
| Supabase Storage | 1 GB de archivos y 5 GB de egreso en el plan Free | API HTTP clara para pruebas y panel conocido | Se queda pequeño para varios modpacks. Los proyectos Free pueden pausarse tras una semana inactivos |
| Koofr | 10 GB y acceso WebDAV | Ya habla WebDAV | Sus cuentas gratis no permiten compartir públicamente archivos ejecutables ni paquetes como JAR/ZIP. No sirve como distribución de modpacks pública |

Las cuotas y condiciones pueden cambiar. Revisa las páginas oficiales antes de activar un servicio:

- [Precios de Cloudflare R2](https://developers.cloudflare.com/r2/pricing/)
- [Buckets públicos de R2](https://developers.cloudflare.com/r2/buckets/public-buckets/)
- [API S3 y endpoint de R2](https://developers.cloudflare.com/r2/api/s3/api/)
- [Precios de Backblaze B2](https://www.backblaze.com/cloud-storage/transaction-pricing)
- [Precios de Supabase](https://supabase.com/pricing)
- [Restricciones de archivos compartidos de Koofr Free](https://koofr.eu/help/share-files-and-folders/i-have-a-free-account-and-cannot-share-certain-files-why/)

## Recomendación para Eternal Craft

Preparar Cloudflare R2 como primera opción y mantener Backblaze B2 como alternativa. Ambos hablan S3, así que el launcher puede usar el mismo publicador cambiando endpoint, bucket y región. Para R2, el endpoint S3 tiene la forma `https://<ACCOUNT_ID>.r2.cloudflarestorage.com` y la región es `auto`. Para lectura pública, se configura la URL de bucket y se guarda su prefijo como URL pública base. El `r2.dev` sirve para validar el flujo, pero Cloudflare lo limita y lo marca como endpoint de desarrollo.

No se asume que el alojamiento sea gratis para siempre. El panel no debe poner claves de API en `src/distribution.json` ni en builds de jugadores. Solo se incluye la URL pública de manifiestos. La clave S3 de escritura se cifra en el perfil Windows del propietario y se restringe al bucket de modpacks.

## Estado del launcher

El panel del propietario admite WebDAV y S3 compatible. El adaptador S3 publica archivos con endpoint, bucket, región y clave configurables. La prueba automatizada confirma el orden de subida y la URL de manifiesto, pero aún no se ha conectado a una cuenta R2 o B2 de Alex.

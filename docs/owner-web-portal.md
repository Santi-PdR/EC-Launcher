# Panel web privado de Alex

El panel está separado del launcher de jugadores. Se sirve como Cloudflare Worker con una página web estática y endpoints autenticados. La contraseña habilita una sesión firmada de 15 minutos. La API key de DBByte queda en los secretos del Worker; nunca se envía al navegador.

## Qué puede hacer Alex

- Cambiar entre SIEGE, GHOULS, ETERNAL · Season 3 y JOBS.
- Revisar los archivos oficiales publicados.
- Añadir carpetas completas o archivos sueltos al borrador.
- Quitar archivos de la siguiente publicación.
- Definir versión y notas, revisar el resumen y publicar.
- Crear, fijar y eliminar anuncios de Comunidad.
- Consultar el JSON de distribución para la siguiente build de jugadores.

Los cambios de archivo se guardan debajo de `drafts/<experiencia>/` en el bucket. Al publicar, el Worker prepara el manifiesto y lo escribe al final, de modo que los jugadores no reciben el aviso antes de que termine la carga. Los mods personales de cada jugador no se administran desde este panel y se conservan con la lógica del launcher.

## Alojamiento

El proyecto usa Cloudflare Workers Free para la página y el backend, en el dominio `*.workers.dev`. El plan gratuito de Workers se puede iniciar sin tarjeta; tiene cuotas diarias, por lo que el servicio debe detenerse con errores visibles al alcanzar sus límites. El bucket y los archivos siguen alojados en DBByte.

La configuración está en [wrangler.jsonc](../wrangler.jsonc). En Cloudflare, crea un Worker conectado a este repositorio y usa la rama `work/eternal-desktop-launcher`. El Worker debe tener estas variables:

- `DBBYTE_ACCESS_KEY_ID`: el ID S3 `dbs_...` de la clave limitada al bucket.
- `DBBYTE_PUBLIC_BASE`: `https://cdn.dbbyte.com/<public-token>/eternal-craft-packs/`.
- `DBBYTE_API_KEY`: secreto, cargado como Secret.
- `OWNER_PASSWORD`: secreto de al menos 24 caracteres, elegido por Alex y cargado como Secret.

No guardes los dos valores Secret en GitHub ni en el repositorio. El panel se habilita únicamente cuando la contraseña cumple el mínimo. Para el token público, copia una URL CDN de un objeto público del bucket y conserva la parte hasta `eternal-craft-packs/`.

## Flujo de uso

1. Alex abre la URL `workers.dev` y entra con su contraseña.
2. Añade archivos o una carpeta. Los cambios quedan como borrador.
3. Escribe la versión y las notas, luego pulsa **Publicar versión** y confirma.
4. El Worker sube archivos, calcula la URL CDN y publica el manifiesto al final.
5. Alex abre **Ver configuración**, copia el JSON a `src/distribution.json` en la rama de trabajo y genera una build para jugadores.
6. Los anuncios publicados actualizan `community-feed.json`; si esa URL aún no está incluida en una build, la distribución debe exportarse y compilarse otra vez.

## Protección

Las rutas de escritura requieren contraseña y cookie firmada HttpOnly/Secure/SameSite Strict. Las mutaciones comprueban el origen de la página. La API key de DBByte se mantiene solo en el entorno del Worker. El bucket es público para descargas de Minecraft, así que los objetos que Alex publica son accesibles por CDN. El panel no debe recibir datos privados.

## Pendiente de despliegue

El Worker y la UI están en el repositorio. Falta conectarlos al proyecto Cloudflare, guardar los dos Secret en su panel, añadir el token público de DBByte y probar un modpack oficial real. Los mods reales no se han proporcionado todavía; el bucket sigue vacío.

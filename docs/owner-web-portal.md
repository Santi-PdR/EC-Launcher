# Panel web privado de Alex

El panel vive separado del launcher de jugadores en un Cloudflare Worker. Los modpacks y anuncios se guardan en DBByte; el navegador nunca recibe la clave de almacenamiento. El Worker ya está desplegado desde la rama `work/eternal-desktop-launcher` y muestra el login, pero el acceso aún no está activo.

## Configuración que falta

Cloudflare tiene `OWNER_PASSWORD` y `DBBYTE_API_KEY` bajo **Builds → Variables and secrets**. Esas claves solo están disponibles para la compilación y el comando de despliegue. La tabla **Runtime variables and secrets** está vacía, así que el Worker no puede comprobar la contraseña y responde “El acceso del propietario aún no está configurado”.

En **Workers & Pages → eternal-craft-owner → Settings → Variables and secrets** (entorno Production), agrega:

| Nombre | Tipo | Contenido |
|---|---|---|
| `OWNER_PASSWORD` | Secret | La contraseña de Alex, de 24 caracteres o más |
| `DBBYTE_API_KEY` | Secret | La clave secreta DBByte |
| `DBBYTE_ACCESS_KEY_ID` | Variable | ID de acceso DBByte limitado al bucket `eternal-craft-packs` |
| `DBBYTE_PUBLIC_BASE` | Variable | Base CDN pública del bucket, con barra final |

No pongas los valores secretos en GitHub, `wrangler.jsonc` ni en el chat. Al guardar, Cloudflare publica una nueva versión con esas variables de runtime.

## Verificar el acceso y la distribución

1. Abre el dominio `.workers.dev` del Worker y prueba el acceso de Alex.
2. Publica un anuncio temporal desde **Anuncios**.
3. En DBByte copia la URL CDN pública de `community-feed.json`. Para una URL con forma `https://cdn.dbbyte.com/TOKEN/eternal-craft-packs/community-feed.json`, configura `https://cdn.dbbyte.com/TOKEN/eternal-craft-packs/` como `DBBYTE_PUBLIC_BASE`.
4. Espera el siguiente despliegue, vuelve al portal y confirma que puede leer anuncios y modpacks.
5. Elimina el anuncio temporal.

La primera publicación de modpack debe hacerse con una experiencia de prueba. Después, copia el JSON de **Ver configuración** al archivo `src/distribution.json` mediante GitHub y genera una build del launcher. Las versiones posteriores se detectan desde el manifiesto remoto.

## Publicar desde el portal

Alex elige una experiencia, sube una carpeta o archivos, revisa el borrador y confirma versión y notas. El Worker sube los archivos y publica el manifiesto al final. El updater del launcher conserva los mods personales de los jugadores.

## Límites y verificación

Las pruebas del portal están en `scripts/owner-web.test.cjs`. Cada archivo puede tener hasta 95 MiB desde el portal. Todavía falta probar la primera publicación con los modpacks reales de Alex.
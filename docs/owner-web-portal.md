# Panel web privado de Alex

El panel es una web separada del launcher de jugadores, desplegada como Cloudflare Worker. Los modpacks se guardan en DBByte. La contraseña crea una sesión de 15 minutos y la clave DBByte se mantiene en Secrets de Cloudflare.

## Crear el Worker

No actives R2 ni completes su checkout de facturación: este panel usa Workers y el bucket DBByte existente.

1. Entra a [Cloudflare Dashboard](https://dash.cloudflare.com/) y abre **Workers & Pages**.
2. Pulsa **Create application → GitHub**. Autoriza Cloudflare con GitHub y, si aparece la opción, concede acceso solo a `Santi-PdR/EC-Launcher`.
3. Importa el repo, elige `work/eternal-desktop-launcher` y pon de nombre exacto `eternal-craft-owner`.
4. Deja el directorio raíz en `/`. El repositorio ya contiene `wrangler.jsonc`; el comando de despliegue predeterminado es `npx wrangler deploy`.
5. Pulsa **Save and Deploy**. Copia la dirección `.workers.dev` que muestra Cloudflare.

El nombre tiene que coincidir con `name` en `wrangler.jsonc`; Cloudflare documenta este requisito para Workers conectados a GitHub. La rama elegida será la rama de producción del Worker.

### Si el Worker ya se creó con la rama incorrecta

Entra en **Settings → Builds → Production branch**, selecciona `work/eternal-desktop-launcher` y guarda. El botón **Retry build** vuelve a intentar el commit antiguo y puede seguir mostrando la rama anterior. Para desplegar la rama elegida, Cloudflare debe iniciar un build nuevo a partir de un push en esa rama.

## Agregar variables sin publicar credenciales

En el Worker abre **Settings → Variables and Secrets → Add**:

| Nombre | Tipo | Valor |
|---|---|---|
| `DBBYTE_ACCESS_KEY_ID` | Variable | ID de clave DBByte limitada al bucket `eternal-craft-packs`. |
| `DBBYTE_API_KEY` | Secret | Clave DBByte completa. |
| `OWNER_PASSWORD` | Secret | Una contraseña nueva de Alex de 24 caracteres o más. Guárdala en su gestor de contraseñas. |

Introduce ambos Secrets directamente en Cloudflare. No los envíes por chat ni los guardes en GitHub. Guarda y vuelve a desplegar.

### Obtener la base CDN

El bucket aún no tiene objetos; DBByte muestra el token CDN dentro de la URL de cada objeto público.

1. Abre la URL `.workers.dev`, inicia sesión y entra en **Anuncios**.
2. Publica un anuncio temporal.
3. En DBByte abre el bucket y copia la URL CDN de `community-feed.json`.
4. De una URL como `https://cdn.dbbyte.com/TOKEN/eternal-craft-packs/community-feed.json`, guarda hasta la barra tras `eternal-craft-packs/`: `https://cdn.dbbyte.com/TOKEN/eternal-craft-packs/`.
5. Añade esa dirección como variable `DBBYTE_PUBLIC_BASE` en **Settings → Variables and Secrets** y vuelve a desplegar.
6. Regresa al portal y elimina el anuncio temporal.

El bucket es público para las descargas de Minecraft. Los archivos publicados ahí no deben contener datos privados.

## Publicar desde el portal

Alex inicia sesión, elige una experiencia, sube una carpeta o archivos y revisa el borrador. Después indica la versión y notas, pulsa **Publicar versión** y confirma. El Worker publica el manifiesto después de los archivos. Los mods personales de los jugadores no se administran aquí y se conservan al sincronizar.

Para la primera build de jugadores, copia el JSON de **Ver configuración** a `src/distribution.json` en GitHub y genera una build. El feed de Comunidad debe quedar incluido en esa distribución. Las publicaciones de mods siguientes se detectan con la URL estable del manifiesto.

## Estado y límites

Las pruebas del portal están en `scripts/owner-web.test.cjs`. La [acción de Windows](https://github.com/Santi-PdR/EC-Launcher/actions/workflows/windows.yml) verifica tests, build y capturas del launcher.

El código está listo en la rama de trabajo, pero el Worker todavía no está desplegado ni probado con los modpacks reales de Alex. Cada archivo puede tener hasta 95 MiB desde el portal.

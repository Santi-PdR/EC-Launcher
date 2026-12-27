# Owner Panel — arquitectura propuesta sin coste mensual

## Objetivo

Permitir que el owner publique y mantenga los modpacks desde una página web, sin necesitar acceso a GitHub y sin contratar almacenamiento de pago.

## Arquitectura elegida para desarrollar

- **Panel web:** página estática servida por Cloudflare Workers/Pages, usando el dominio gratuito workers.dev.
- **API:** Cloudflare Worker Free.
- **Archivos de modpack:** GitHub Release assets del repositorio público Santi-PdR/EC-Launcher.
- **Índice de publicaciones:** Cloudflare Workers KV Free, guardando únicamente el release activo de cada servidor y metadatos pequeños.
- **Acceso owner:** contraseña protegida por hash y sesiones firmadas; secretos solo en Cloudflare Worker Secrets.
- **Permisos GitHub:** GitHub App instalada únicamente en este repositorio, con permisos mínimos de Contents/Release. El Worker genera tokens de instalación de corta duración. El owner del servidor no recibe ni necesita una cuenta GitHub.

## Por qué esta opción

- Cloudflare anuncia Workers Free a USD 0, con 100.000 solicitudes diarias y 10 ms de CPU por solicitud. La página de Workers anuncia registro gratuito sin tarjeta:
  - https://www.cloudflare.com/products/workers/
  - https://developers.cloudflare.com/workers/platform/pricing/
- GitHub Releases permite distribuir binarios. GitHub documenta que no limita el tamaño total ni el ancho de banda total de los assets de una release; cada archivo individual sigue sujeto al límite del plan:
  - https://docs.github.com/en/enterprise-cloud@latest/repositories/working-with-files/managing-large-files/about-large-files-on-github
  - https://docs.github.com/en/rest/releases/assets
- No se usa R2 en esta propuesta. Aunque tiene cuota gratuita, se evita cualquier flujo que obligue a activar un producto con facturación para conservar el requisito de no usar tarjeta.
- Los assets de releases son públicos. Eso es coherente con un modpack que los jugadores deben descargar; no sirve si el owner necesita mantener los binarios privados.

## Flujo de publicación

1. El owner inicia sesión en el panel.
2. Selecciona Siege, Ghouls o Jobs y una versión de modpack.
3. Puede seleccionar una carpeta completa (incluidas subcarpetas) o subir/reemplazar archivos individualmente.
4. El navegador calcula SHA-256 y compara cada ruta con el manifiesto activo.
5. El panel muestra archivos nuevos, modificados, eliminados y sin cambios.
6. El owner revisa y confirma.
7. Se crea una GitHub Release en borrador. Los archivos sin cambios conservan sus URLs anteriores; solo se suben los nuevos o modificados.
8. Se genera el manifiesto completo de esa versión. Los archivos eliminados no aparecen en él.
9. El panel publica la release y actualiza el índice del servidor.
10. El launcher consulta una URL HTTPS estable del Worker y sigue usando su planificador diferencial y sus puntos de rollback locales.

Cada versión publicada queda conservada como release independiente, permitiendo volver a una versión anterior sin reconstruir los archivos.

## API prevista

- POST /api/login — autenticar al owner.
- GET /api/servers — servidores administrables y versión activa.
- GET /api/manifest/{serverId} — manifiesto activo para el launcher.
- POST /api/publish/start — crear borrador de una versión.
- POST /api/publish/asset-token — emitir token GitHub de corta duración para subir assets desde el navegador.
- POST /api/publish/complete — validar la lista de archivos, subir el manifiesto, publicar release y actualizar el índice.
- GET /api/publish/{id} — consultar el estado de una publicación en borrador.
- DELETE /api/publish/{id}/asset/{assetId} — retirar un archivo del borrador.

## Secretos y permisos requeridos

Los siguientes valores se configuran como secretos del Worker; nunca se guardan en Git:
- OWNER_PASSWORD_HASH
- SESSION_SECRET
- GITHUB_APP_ID
- GITHUB_INSTALLATION_ID
- GITHUB_APP_PRIVATE_KEY
- GITHUB_REPOSITORY

La GitHub App solo tendrá acceso al repositorio del launcher. No se debe pedir al owner del servidor un token ni una cuenta GitHub.

## Límites y riesgos que se deben respetar

- El repositorio y sus release assets son públicos; todos los jugadores podrán descargar los archivos.
- Los archivos grandes se suben individualmente para no convertir la carpeta completa en un ZIP monolítico.
- Se debe comprobar el límite de tamaño por archivo del plan GitHub antes de publicar.
- Workers Free tiene límites diarios y de CPU; el navegador calcula hashes y el Worker solo valida metadatos, autentica y coordina.
- El índice KV solo contiene punteros; los manifiestos completos viven como assets versionados.
- Las versiones anteriores no se borran automáticamente: son la base de rollback y auditoría.

## Estado

**Diseño recomendado, todavía no desplegado.** No se ha creado una cuenta Cloudflare, Worker, KV namespace ni GitHub App. No se ha guardado ningún secreto y no se ha desplegado infraestructura. Hace falta autorización explícita antes de crear estos recursos o conectar credenciales.

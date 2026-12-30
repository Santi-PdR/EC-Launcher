# Publicación de mods y anuncios

La administración del propietario está separada del launcher de jugadores. El flujo vigente es el [portal web privado de Alex](owner-web-portal.md), servido por Cloudflare Worker y conectado al bucket DBByte.

Alex puede preparar cambios por experiencia, subir una carpeta o archivos, quitar archivos oficiales del siguiente modpack, publicar versión y notas, y redactar anuncios. Los cambios se publican desde el portal después de confirmarlos. El updater del launcher conserva los mods personales de cada jugador.

El antiguo panel local de Windows ya no forma parte del launcher público. No pongas secretos de DBByte, contraseña del propietario ni credenciales de almacenamiento en `src/distribution.json`, `wrangler.jsonc` o GitHub.

El portal está implementado en la rama de trabajo, pero el despliegue y la publicación con packs reales todavía están pendientes. Revisa [la guía del portal](owner-web-portal.md) para sus secretos, variables, pasos de despliegue y límites.

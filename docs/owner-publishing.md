# Publicación de mods y anuncios

La administración del propietario está separada del launcher de jugadores. El flujo vigente es el [portal web privado de Alex](owner-web-portal.md), servido por Cloudflare Worker y conectado al bucket DBByte.

Alex puede preparar cambios por experiencia, subir una carpeta o archivos, quitar archivos oficiales del siguiente modpack, publicar versión y notas, y redactar anuncios. Los cambios se publican desde el portal después de confirmarlos. El updater del launcher conserva los mods personales de cada jugador.

El antiguo panel local de Windows ya no forma parte del launcher público. No pongas secretos de DBByte, contraseña del propietario ni credenciales de almacenamiento en `src/distribution.json`, `wrangler.jsonc` o GitHub.

El Worker ya está desplegado, pero el acceso todavía no funciona porque las variables y secretos se añadieron solo a **Builds**, no a **Runtime variables and secrets**. Revisa [la guía del portal](owner-web-portal.md) para cargarlos en runtime y completar la publicación de prueba.

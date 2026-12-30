# Publicación de mods y anuncios

La administración del propietario está separada del launcher de jugadores. El flujo vigente es el [portal web privado de Alex](owner-web-portal.md), servido por Cloudflare Worker y conectado al bucket DBByte.

Alex puede preparar cambios por experiencia, subir una carpeta o archivos, quitar archivos oficiales del siguiente modpack, publicar versión y notas, y redactar anuncios. Los cambios se publican desde el portal después de confirmarlos. El updater del launcher conserva los mods personales de cada jugador.

El antiguo panel local de Windows ya no forma parte del launcher público. No pongas secretos de DBByte, contraseña del propietario ni credenciales de almacenamiento en `src/distribution.json`, `wrangler.jsonc` o GitHub.

Las cuatro variables requeridas ya están configuradas en Cloudflare **Runtime → Production** y el despliegue reciente figura como **Ready**. El Worker requiere una contraseña de propietario de al menos 16 caracteres. Queda validar el login y la primera publicación de prueba; consulta [la guía del portal](owner-web-portal.md).

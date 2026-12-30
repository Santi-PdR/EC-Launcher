# Herramientas del propietario

## Bloqueo local

La primera vez que se abre Herramientas del propietario, se crea una frase de acceso de al menos 12 caracteres. El cifrado depende de Windows `safeStorage` y protege la frase y las credenciales WebDAV dentro del perfil del usuario de Windows. La sesión del panel dura 15 minutos. El botón Bloquear la cierra.

Es un bloqueo local para una instalación y una cuenta Windows. No autentica a Alex por internet. En equipos compartidos, cada administrador debe tener un perfil Windows propio. Si se reinstala Windows o se pierde el almacén de credenciales, volver a configurar el panel y las credenciales.

## WebDAV

Configura estos tres valores en el panel:

- URL WebDAV HTTPS con permiso PUT.
- URL pública HTTPS de solo lectura que sirva el mismo árbol.
- Usuario y clave o token de WebDAV.

La clave se cifra con Windows. El panel no la muestra al volver a abrir la página. Puedes dejar el campo vacío para conservar la clave guardada.

Selecciona una experiencia, una carpeta de archivos, versión y notas. Publicar en WebDAV calcula los hashes, sube los archivos y al final escribe el manifiesto. Si falla un archivo, no publica el manifiesto nuevo. Los archivos parciales pueden quedar en el servidor y se reemplazarán al reintentar.

Por ejemplo, al configurar `https://dav.example/packs/` como endpoint y `https://cdn.example/packs/` como URL pública, la publicación de SIEGE deja:

```text
https://dav.example/packs/siege/files/...
https://dav.example/packs/siege/manifest.json
https://cdn.example/packs/siege/manifest.json
```

El servidor debe servir desde la URL pública tanto el manifiesto como cada ruta relativa `files/...`.

Tras la primera publicación, el launcher guarda la URL pública del manifiesto para esa experiencia. Exporta la configuración y coloca el JSON en `src/distribution.json` antes de compilar y distribuir el launcher. Mantén estables las URLs públicas en las publicaciones futuras.

## Cambios y mods personales

Las notas se incluyen en el manifiesto y se muestran al jugador. Los jugadores reciben un aviso al detectar una versión nueva y pueden revisar los archivos antes de aceptar. La sincronización conserva archivos ajenos al registro oficial. Los mods personales se gestionan desde Instalaciones.

## Limitaciones

- Se requiere un servidor WebDAV HTTPS externo. Aún no hay servidor o credenciales de Eternal Craft configurados.
- WebDAV se prueba con la compilación automatizada, pero se debe validar contra el servicio real de Alex.
- El panel usa un bloqueo local. Un panel remoto con cuentas de propietario requiere servicio de identidad y backend.
- Para cambiar el endpoint público incluido en una build de jugadores, exporta la configuración y prepara una nueva build.

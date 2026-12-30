# Continuidad del proyecto

## Repositorio y flujo

El proyecto se mantiene en [Santi-PdR/EC-Launcher](https://github.com/Santi-PdR/EC-Launcher), rama `work/eternal-desktop-launcher`. El usuario pidió trabajar exclusivamente mediante GitHub y no crear ni clonar el proyecto localmente.

Launcher independiente de Minecraft para Windows con Electron y XMCL. Conservar su identidad azul oscura, la navegación lateral y una portada central por experiencia. SIEGE toma inspiración visual de Dummies vs Noobs; GHOULS de Guts & Blackpowder y Left 4 Dead 2; JOBS narra el regreso desde dimensiones al Overworld. Usar fondos web acreditados, no imágenes generadas por IA. El icono debe conservar el original del servidor.

## Estado del launcher

- Instalaciones separadas para SIEGE, GHOULS, ETERNAL y JOBS; instalación de Minecraft, Java gestionado y lanzamiento mediante XMCL.
- Modpacks con confirmación, vista previa, progreso, descargas en segundo plano, restauración y conservación de mods personales.
- Cuenta offline, modelo 3D de skin, editor local, galería, comunidad, calendario, notificaciones, temporadas, rendimiento y diagnóstico.
- Microsoft login y skin oficial pendientes. News de Discord y estado real del servidor dependen de fuentes disponibles.
- Mantener fuera del build de jugadores todo el acceso de propietario y cualquier clave de almacenamiento.

## Portal privado de Alex

El panel propietario vive separado del launcher, en `admin/`, como Cloudflare Worker. Ofrece borradores de modpack, subida de carpeta/archivos, quitar mods oficiales, publicación de manifiesto y anuncios. La contraseña y la clave DBByte deben configurarse como secretos del Worker. El portal está implementado en el repositorio, pero todavía no desplegado ni validado con los archivos reales.

Pasos pendientes de despliegue:
1. Conectar `wrangler.jsonc` al Worker `eternal-craft-owner` en la rama de trabajo.
2. Configurar `OWNER_PASSWORD` (mínimo 24 caracteres) y `DBBYTE_API_KEY` como Secrets. Alex debe introducir ambos directamente en Cloudflare; no pegarlos en el chat ni guardarlos en GitHub.
3. Definir `DBBYTE_ACCESS_KEY_ID` y `DBBYTE_PUBLIC_BASE` como variables. La base requiere el token CDN público del bucket DBByte.
4. Abrir el Worker, comprobar login, subir un pack de prueba, publicar manifiesto y anuncio. No hay todavía packs reales en el bucket.
5. Copiar la configuración generada al build de jugadores y validar actualización manteniendo mods personales.

El bucket DBByte `eternal-craft-packs` es público para descargas; sus objetos no contienen datos privados. La API key es de acceso limitado al bucket. El Worker tiene tope de carga de 95 MiB por archivo, inferior al límite reportado de 100 MB por objeto de DBByte.

## Verificación y documentación

El flujo [Windows launcher](https://github.com/Santi-PdR/EC-Launcher/actions/workflows/windows.yml) ejecuta `npm test`, comprobaciones de Minecraft, build de Windows y capturas. La galería está en [docs/gallery.md](gallery.md). Revisar el último workflow después de cada etapa y actualizar capturas si cambia la interfaz. La guía del portal está en [owner-web-portal.md](owner-web-portal.md); la guía del launcher y decisiones aprobadas se mantienen en sus documentos existentes.

No presentar funciones que dependan de credenciales, fuentes o packs reales como terminadas.

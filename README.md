# Eternal Craft Launcher

Launcher independiente de Minecraft Java para Windows con motor integrado.

## Funciones

- SIEGE, GHOULS, ETERNAL y JOBS con instalaciones independientes.
- Portadas externas acreditadas, temporadas y fondos rotatorios.
- Modpacks con confirmación, vista previa, notificaciones, descarga en segundo plano, mods personales y restauración.
- Cuenta offline, modelo de skin 3D, editor de píxeles y exportación PNG.
- Galería, calendario, comunidad, perfiles de rendimiento y diagnóstico exportable.
- Panel web del propietario separado del launcher de jugadores; el Worker ya está desplegado y su pantalla de acceso carga, pero falta configurar el acceso y validar la publicación.

El panel local de propietario ya no se incluye en el launcher de jugadores. El Worker privado ya está desplegado y su pantalla de login carga, pero el acceso aún no funciona.

`OWNER_PASSWORD` y `DBBYTE_API_KEY` están guardadas en Cloudflare bajo **Builds → Variables and secrets**. El runtime del Worker no tiene variables; hay que añadir también `OWNER_PASSWORD` y `DBBYTE_API_KEY` allí como Secrets, `DBBYTE_ACCESS_KEY_ID` como Variable y `DBBYTE_PUBLIC_BASE` como Variable. No copies valores secretos a GitHub ni al launcher. Aún falta probar login, primera publicación y actualización con modpacks reales. `src/distribution.json` sigue sin URLs públicas. Microsoft login e integración directa con Discord siguen pendientes.

Alex confirmó que los fondos y GIF son aceptables en el launcher de los jugadores. La publicación dinámica de catálogos de fondos y GIF está pendiente. Las imágenes actuales se documentan en [cover-art.md](docs/cover-art.md).

## Desarrollo

Node.js 22 o posterior.

```powershell
npm install
npm test
npm start
```

`npm run build` genera el instalador de Windows. [GitHub Actions](https://github.com/Santi-PdR/EC-Launcher/actions/workflows/windows.yml) ejecuta pruebas, compilación y capturas.

## Documentación

- [Estado y continuidad](docs/project-handoff.md)
- [Publicación WebDAV y configuración](docs/owner-publishing.md)
- [Funciones del launcher](docs/launcher-features.md)
- [Canales de noticias](docs/community-feed.md)
- [Portadas y fuentes](docs/cover-art.md)
- [Galería](docs/gallery.md)
- [Ideas aceptadas](docs/25-launcher-ideas.md)

El juego y la instalación se integran con [XMCL](https://xmcl.app/en/core/).


## Alojamiento de modpacks

El portal de Alex usa Cloudflare Workers para la interfaz y DBByte para los archivos de modpacks. [Opciones gratuitas y límites](docs/hosting-options.md). Consulta [la guía del portal privado](docs/owner-web-portal.md).

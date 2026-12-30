# Eternal Craft Launcher

Launcher independiente de Minecraft Java para Windows con motor integrado.

## Funciones

- SIEGE, GHOULS, ETERNAL y JOBS con instalaciones independientes.
- Portadas externas acreditadas, temporadas y fondos rotatorios.
- Modpacks con confirmación, vista previa, notificaciones, descarga en segundo plano, mods personales y restauración.
- Cuenta offline, modelo de skin 3D, editor de píxeles y exportación PNG.
- Galería, calendario, comunidad, perfiles de rendimiento y diagnóstico exportable.
- Herramientas del propietario con frase de acceso local y publicación WebDAV o S3 compatible (DBByte).

Las credenciales WebDAV se cifran con el almacén de Windows y quedan en el perfil local. El bloqueo del panel protege esa instalación. Los jugadores requieren builds cuya configuración pública de manifiestos esté en `src/distribution.json`.

DBByte está configurado con el bucket público `eternal-craft-packs` y clave restringida para el publicador. Alex debe guardarla en el panel local y validar la publicación con sus packs oficiales; todavía no se han subido archivos y `src/distribution.json` no contiene URLs públicas. Microsoft login, integración directa con Discord y panel de propietario remoto permanecen pendientes.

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

El panel del propietario admite WebDAV y S3 compatible. [Opciones gratuitas y límites](docs/hosting-options.md). R2 es la primera opción recomendada para validar la publicación y Backblaze B2 es una alternativa. DBByte tiene bucket y clave creados; falta una publicación real para generar las URLs de distribución.

El panel privado incluye copia de trabajo por experiencia para añadir o quitar mods oficiales, además de redacción y publicación de anuncios para Comunidad. Consulta [la guía del propietario](docs/owner-publishing.md).

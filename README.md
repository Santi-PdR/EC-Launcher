# Eternal Craft Launcher

Launcher de escritorio para Windows de Eternal Craft. Integra la instalación y el lanzamiento de Minecraft Java sin depender de otro launcher.

## Estado actual

- Experiencias SIEGE, GHOULS, ETERNAL y JOBS con instancias independientes.
- Portadas externas acreditadas, rotación automática y temporadas.
- Modpacks oficiales con confirmación de cambios, descargas en segundo plano, conservación de mods personales y restauración.
- Perfil offline, visor y editor de skins locales, galería y estadísticas de sesiones.
- Comunidad con canales, noticias fijadas y calendario mediante un feed publicado.
- Notificaciones de modpacks y del launcher, perfiles de rendimiento y exportación de diagnósticos.

El inicio de sesión Microsoft, la publicación remota del propietario y el acceso privado al panel siguen pendientes. El estado de servidores y las noticias requieren fuentes configuradas. La skin local no cambia una cuenta Microsoft.

## Desarrollo

Node.js 22 o posterior.

```powershell
npm install
npm test
npm start
```

`npm run build` genera el instalador. El flujo [Windows launcher](https://github.com/Santi-PdR/EC-Launcher/actions/workflows/windows.yml) ejecuta pruebas, compila en Windows y publica capturas e instalador.

## Uso y distribución

En Instalaciones se crea una instancia por experiencia, con Minecraft Vanilla, Fabric o Forge. Java se administra automáticamente o se configura manualmente. El perfil offline requiere un servidor que lo admita.

Las fuentes del propietario se preparan desde Ajustes → Avanzado → Herramientas del propietario. La exportación de distribución se incorpora como `src/distribution.json` al preparar el instalador. Las herramientas todavía carecen de acceso privado.

## Documentación

- [Estado del proyecto y continuidad](docs/project-handoff.md)
- [Funciones y distribución](docs/launcher-features.md)
- [Noticias y calendario](docs/community-feed.md)
- [Portadas y créditos](docs/cover-art.md)
- [Galería de capturas](docs/gallery.md)
- [Decisiones sobre las 25 propuestas](docs/25-launcher-ideas.md)

El motor usa las bibliotecas [XMCL](https://xmcl.app/en/core/). Las portadas externas pueden requerir permisos de redistribución.

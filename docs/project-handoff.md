# Continuidad del proyecto

## Contexto

Eternal Craft Launcher es una aplicación Windows independiente para la comunidad Minecraft Eternal Craft. El repositorio es [Santi-PdR/EC-Launcher](https://github.com/Santi-PdR/EC-Launcher), rama de trabajo `work/eternal-desktop-launcher`.

El usuario pidió trabajar exclusivamente en GitHub, sin crear proyectos o archivos locales. Mantener la identidad oscura azul, navegación lateral y una portada central por experiencia. Las instalaciones viven en su sección. Usar imágenes de internet acreditadas, sin fondos generados por IA. Conservar el icono original del servidor y sus variantes estacionales.

SIEGE toma referencias de Dummies vs Noobs. GHOULS utiliza Guts & Blackpowder y Left 4 Dead 2. JOBS trata de una persona secuestrada que completa objetivos en distintas dimensiones para volver al Overworld. ETERNAL representa el mundo de temporada.

## Estado funcional

- Electron con interfaz HTML, CSS y JavaScript en `src/`.
- Minecraft integrado mediante XMCL, Java administrado, instancias Vanilla/Fabric/Forge y perfil offline.
- Modpacks con manifiestos, comprobación periódica, confirmación, detalle de cambios, progreso en segundo plano, copias de restauración y selección de mods personales.
- Los mods sin registro se conservan. Los conflictos con archivos personales detienen la actualización.
- Cuenta con skin 3D, editor de píxeles, comparación y exportación PNG. La skin guardada es local.
- Galería de capturas F2, importación de imágenes y vídeos, portapapeles y carpetas vinculadas.
- Ajustes por categorías, perfiles de rendimiento para Minecraft y launcher, portadas rotatorias activadas por defecto.
- Temporadas automáticas WINTERS, Navidad, fin de año, Halloween y Pascua. Selección manual disponible.
- Comunidad con canales, noticias fijadas y calendario desde JSON. Estado de servidor por experiencia desde una fuente publicada reciente.
- Notificaciones de modpacks y launcher. Diagnóstico exportable de registros recientes de Minecraft y de la sesión.

## Configuración del propietario

Alex prepara la publicación desde Herramientas del propietario. El manifiesto se escribe al terminar la preparación. Al alojar una versión, publicar primero `files/` y después `manifest.json`. El launcher detecta el cambio del manifiesto y pregunta al jugador.

Exportar la configuración de distribución e incorporarla a `src/distribution.json` antes de compilar. El repositorio contiene una configuración vacía hasta que se indiquen las fuentes reales. Consultar [funciones y distribución](launcher-features.md) y [feed de comunidad](community-feed.md).

## Pendientes y limitaciones

1. Acceso Microsoft y cambio de skin de la cuenta oficial pendientes. El perfil actual es offline y la skin se guarda como vista local.
2. El panel del propietario sigue accesible desde Avanzado. El acceso privado solicitado aún no está implementado.
3. Falta configurar alojamiento remoto y publicación desde el panel para Alex. La herramienta actual prepara una carpeta local y exporta configuración.
4. Discord requiere que un servicio del propietario publique el feed. Los estados de servidores también requieren fuentes recientes. Sin ellas se muestra el estado sin publicar.
5. NeoForge y Quilt no están disponibles. Evaluar su incorporación si la comunidad los necesita.
6. Validar con los modpacks y servidores reales de Eternal Craft antes de distribuir a jugadores. Los archivos externos de portadas pueden requerir permiso de redistribución.

## Verificación

La última compilación conocida terminó correctamente en [Windows launcher](https://github.com/Santi-PdR/EC-Launcher/actions/runs/52643791535). Las capturas se publican en [gallery.md](gallery.md). El flujo ejecuta pruebas Node, comprobaciones de instalación y capturas de Electron en Windows.

## Decisiones de producto

Las propuestas aceptadas y descartadas están registradas en [25-launcher-ideas.md](25-launcher-ideas.md). Evitar añadir las descartadas sin una nueva petición. Priorizar los pendientes anteriores cuando el usuario retome el trabajo.

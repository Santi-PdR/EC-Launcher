# Eternal Craft Launcher

Aplicación de prueba para Windows x64 del launcher de Eternal Craft.

> **Estado:** versión de prueba, no es una versión final. El botón **Jugar** permanece deshabilitado porque todavía faltan la validación del inicio de sesión Microsoft real, el arranque real de Minecraft y los perfiles confirmados de los servidores.

## Cómo probar esta versión

1. Descarga el artefacto `EternalCraftLauncher-test-win-x64` desde la ejecución más reciente de **Windows test package** en la pestaña Actions del repositorio.
2. Extrae el ZIP completo en una carpeta.
3. Abre `ECLauncher.exe`.
4. Prueba la ventana principal, el modo offline local, la selección de servidores y la ventana **Instalaciones**.
5. En Instalaciones puedes crear una carpeta separada, añadir una carpeta Minecraft existente, consultar versiones e instalar Vanilla, Forge, Fabric o NeoForge. También puedes detectar o seleccionar un Java externo y comprobar su versión.
6. Si quieres probar el acceso Microsoft, necesitas Microsoft Edge WebView2 Runtime. Si falta, el launcher muestra un botón que abre la página oficial de Microsoft.

No ejecutes el archivo directamente dentro del ZIP: extrae primero todos los archivos.

## Qué está incluido

- Aplicación WPF para Windows x64 publicada con .NET 10 incluido; no hace falta instalar .NET por separado.
- Catálogo de Siege, Ghouls, Jobs y una tarjeta misteriosa que no revela el servidor secreto.
- Siege usa la dirección confirmada. Las direcciones de Ghouls y Jobs todavía no están configuradas.
- Detección y selección de instalaciones Minecraft.
- Instalación de Minecraft Vanilla, Forge, Fabric y NeoForge.
- Modo offline local y flujo de conexión Microsoft.
- Detección, selección y validación de Java externo.
- Preferencias locales para instalaciones, servidor seleccionado y Java.

## Límites importantes

- **Jugar no funciona todavía y está deshabilitado.** No se puede entrar a los servidores desde esta versión.
- Los perfiles reales de Siege, Ghouls y Jobs todavía no están configurados.
- El inicio de sesión Microsoft real todavía necesita una prueba en un PC de escritorio.
- La prueba automática de Windows instancia la interfaz, pero no reemplaza la prueba visual y manual.
- La instalación de loaders se ha probado en CI; no significa que el juego se haya iniciado.
- WebView2 Runtime es un componente de Microsoft separado. Si no está instalado, el login Microsoft no estará disponible hasta instalarlo.
- Esta versión es para probar y reportar errores; no contiene un actualizador automático ni el panel de administración.

## Datos locales

Las preferencias se guardan en `%LOCALAPPDATA%\EternalCraft\launcher-settings.json`. Las cuentas Microsoft se almacenan por separado, protegidas para el usuario actual de Windows. No compartas esos archivos ni capturas que muestren datos de cuenta.

## Desarrollo

- Aplicación: `src/ECLauncher`
- Tecnología: .NET 10 + WPF
- Compilación: `dotnet build src/ECLauncher/ECLauncher.csproj --configuration Release`
- Rama de trabajo: `work/launcher-foundation`
- `main` se mantiene sin cambios durante esta etapa.

# Eternal Craft Launcher

Aplicación de prueba para Windows x64 del launcher de Eternal Craft.

> **Estado:** versión de prueba, no es una versión final. El botón **Jugar** permanece deshabilitado porque todavía faltan la validación del inicio de sesión Microsoft real, el arranque real de Minecraft y los perfiles confirmados de los servidores.

## Cómo probar esta versión

1. Descarga el artefacto `EternalCraftLauncher-test-win-x64` desde la ejecución más reciente de **Windows test package** en la pestaña Actions del repositorio.
2. Extrae el ZIP completo en una carpeta.
3. Abre `ECLauncher.exe`.
4. Prueba la ventana principal, el modo offline local, la selección de servidores y la ventana **Instalaciones**.
5. Abre **Ejecución** para comprobar la memoria predeterminada de 6,5 GB y la opción de minimizar el launcher al iniciar Minecraft.
6. En Instalaciones puedes crear una carpeta separada, añadir una carpeta Minecraft existente, consultar versiones e instalar Vanilla, Forge, Fabric o NeoForge. También puedes detectar o seleccionar un Java externo y comprobar su versión.
7. La opción **Recuperar modpack** permite consultar y restaurar copias de seguridad de actualizaciones que se hayan aplicado previamente.
8. Para conectar una cuenta Microsoft, el launcher abre el navegador predeterminado de Windows. Al terminar, la autenticación continúa en el launcher.

No ejecutes el archivo directamente dentro del ZIP: extrae primero todos los archivos.

## Lista de prueba manual (Windows)

Haz estas comprobaciones en este orden. La versión es de pruebas y todavía no permite entrar a los servidores.

### Antes de abrir
- Extrae el ZIP completo en una carpeta normal; no ejecutes `ECLauncher.exe` desde dentro del ZIP.
- No hace falta instalar .NET 10: viene incluido en el paquete.
- Para probar instalaciones, usa primero una carpeta nueva creada por el launcher. No elijas tu `.minecraft` habitual si no quieres que se añadan archivos allí.

### Pruebas de interfaz
- [ ] La portada abre en una ventana amplia (1280×820), con navegación lateral compacta de iconos, sin comprimir el contenido principal.
- [ ] El botón JUGAR aparece en la franja inferior, claramente más grande y dominante que RAM y Abrir carpeta; permanece deshabilitado mientras falten las validaciones reales.
- [ ] Expandir y contraer el rail lateral no oculta el avatar ni corta los elementos del contenido principal.
- [ ] El launcher abre y muestra Siege, Ghouls, Jobs y la tarjeta misteriosa sin revelar su identidad.
- [ ] Seleccionar cada servidor actualiza la cabecera. Siege debe mostrar un fondo real de Dummies vs Noobs y permitir elegir entre sus fondos incluidos.
- [ ] Cambiar entre tema claro y oscuro, colores de acento y temporadas automáticas/manuales.
- [ ] En «Personalizar», probar temporada automática y seleccionar manualmente primavera, verano, otoño, invierno, Navidad, Halloween y fin de año; cerrar y abrir para verificar que se conserve.
- [ ] Abrir «Personalizar», cambiar varias opciones y pulsar «Cancelar»: no debe guardar los cambios.
- [ ] Repetir los cambios y pulsar «Guardar»: deben aplicarse y mantenerse al cerrar y volver a abrir.
- [ ] En Siege, comprobar que el fondo ocupa la portada y que el título de la experiencia aparece directamente sobre la imagen, sin una insignia con inicial.
- [ ] En la portada, comprobar «Abrir carpeta» y verificar que abre la carpeta de la instalación seleccionada.
- [ ] Comprobar que el acceso rápido de RAM muestra el valor guardado, abre «Ejecución» y actualiza la cifra después de guardar.
- [ ] Verificar que ya no aparecen «Escenarios de Siege», «Cambiar experiencia» ni mensajes de preparación en la portada.
- [ ] En «Personalizar», probar los fondos incluidos y un fondo propio; si el archivo se mueve o elimina, debe volver al fondo DvN predeterminado sin cerrarse.
- [ ] Abrir «Ejecución»: debe mostrar 6,5 GB como valor inicial y permitir cambiar la RAM y el comportamiento de minimización.
- [ ] Cerrar y abrir el launcher: servidor, instalación, Java, RAM, minimización y apariencia deben conservarse.

### Pruebas de instalaciones
- [ ] Abrir «Instalaciones» y crear una carpeta nueva llamada, por ejemplo, `EC-Prueba`.
- [ ] Seleccionar la carpeta y actualizar la lista de versiones oficiales.
- [ ] Instalar Vanilla en esa carpeta nueva y esperar a que indique que terminó.
- [ ] Si quieres probar loaders, hacerlo después y de uno en uno: Forge, Fabric y NeoForge. No hace falta instalar los tres para validar la ventana.
- [ ] Usar «Detectar» para localizar Java o «Examinar» para seleccionar un `java.exe`; «Comprobar y usar» debe indicar la versión si es ejecutable.
- [ ] Cerrar y volver a abrir «Instalaciones»: la selección de carpeta y Java debe mantenerse.

### Recuperación y modpacks
- [ ] Abrir «Recuperar modpack» con una instalación seleccionada. Si todavía no se aplicó ninguna actualización, debe indicar que no hay copias disponibles.
- La ventana «Revisar modpack» ya permite consultar, revisar y aplicar una publicación HTTPS, pero solo aparece cuando el owner configure la URL del manifiesto. Ningún servidor del catálogo tiene todavía una publicación conectada.
- Las actualizaciones conservan cambios personales cuando la política del owner lo permite, verifican tamaño/hash, y guardan una copia para rollback. Los archivos marcados como obligatorios pueden reemplazarse después de mostrar el aviso.

### Cuenta y límites actuales
- [ ] Probar el modo offline con un nombre de 3 a 16 caracteres: debe aparecer como «Offline (local)». Pulsar «Salir» debe cerrar esa sesión local.
- [ ] El modo offline no debe habilitar el acceso a servidores con autenticación oficial.
- [ ] Si pruebas Microsoft, se abrirá el navegador predeterminado de Windows. Necesita que la aplicación de Microsoft esté configurada con el identificador público y la URI de retorno correctos; todavía no hay una prueba real aprobada de esa autenticación.
- El botón «Jugar» permanece deshabilitado. No es un error de la prueba: falta validar una cuenta real y el arranque de Minecraft en un escritorio Windows.
- Las direcciones y perfiles de Ghouls y Jobs no están confirmados. No se debe intentar conectarse a ellos todavía.

### Si encuentras un problema
Anota qué botón pulsaste, qué esperabas y qué ocurrió. Si envías capturas, oculta correo, gamertag, nombres de cuenta y cualquier dato privado. Nunca compartas `accounts.bin` ni `launcher-settings.json`.

## Qué está incluido

- Aplicación WPF para Windows x64 publicada con .NET 10 incluido; no hace falta instalar .NET por separado.
- Catálogo de Siege, Ghouls, Jobs y una tarjeta misteriosa que no revela el servidor secreto.
- Siege usa la dirección confirmada. Las direcciones de Ghouls y Jobs todavía no están configuradas.
- Detección y selección de instalaciones Minecraft.
- Instalación de Minecraft Vanilla, Forge, Fabric y NeoForge.
- Modo offline local y flujo de conexión Microsoft.
- Detección, selección y validación de Java externo.
- Preferencias locales para instalaciones, servidor seleccionado, Java, RAM y minimización.
- Personalización estacional automática para Uruguay o selección manual de primavera, verano, otoño, invierno, Navidad/WINTERS, Halloween y fin de año, con vista previa, colores propios y opción para reducir animaciones.
- Ventana de recuperación para copias de actualizaciones de modpacks.
- Ventana de revisión/aplicación de modpacks preparada para endpoints HTTPS configurados por el owner.
- Comprobador silencioso al iniciar y consulta manual de publicaciones estables de GitHub Releases.
- Descarga de ZIP oficial, validación SHA-256, extracción segura y aplicación diferida al cerrar con copia de recuperación.

## Límites importantes

- **Jugar no funciona todavía y está deshabilitado.** No se puede entrar a los servidores desde esta versión.
- Los perfiles reales de Siege, Ghouls y Jobs todavía no están configurados.
- El inicio de sesión Microsoft mediante navegador externo está integrado, pero todavía necesita una prueba real con una cuenta que tenga Minecraft Java.
- La prueba automática de Windows instancia la interfaz, pero no reemplaza la prueba visual y manual.
- La instalación de loaders se ha probado en CI; no significa que el juego se haya iniciado.
- El comprobador consulta releases estables, descarga el ZIP oficial, verifica su SHA-256 y prepara la actualización. Al confirmar «Instalar y reiniciar», se cierra el launcher, se guarda una copia de la carpeta actual y se copian los archivos nuevos. Si la copia falla, el script intenta restaurar la copia anterior. La actualización aún requiere una release real para probar el flujo completo de punta a punta.
- Esta versión de pruebas todavía no contiene el panel de administración.


## Capturas de la interfaz

Las capturas más recientes muestran el escritorio completo de Windows, con el marco real de la ventana y la barra de tareas. Se publican como imágenes normales en esta rama para poder verlas directamente en GitHub, sin descargar un ZIP.

![Portada principal](docs/screenshots/launcher-main.png)

![Selector de experiencias](docs/screenshots/experience-picker.png)

![Personalización y temporadas](docs/screenshots/appearance-settings.png)

![Ajustes de ejecución](docs/screenshots/execution-settings.png)

## Datos locales

Las preferencias se guardan en `%LOCALAPPDATA%\EternalCraft\launcher-settings.json`. Las cuentas Microsoft se almacenan por separado, protegidas para el usuario actual de Windows. No compartas esos archivos ni capturas que muestren datos de cuenta.

## Publicaciones y versiones

- Versión inicial de desarrollo: `0.1.0`.
- Las versiones estables se publican con etiquetas `vX.Y.Z` mediante `.github/workflows/release.yml`.
- El comprobador ignora borradores y versiones preliminares y solo acepta enlaces HTTPS del repositorio oficial.
- El workflow solo publica cuando se crea una etiqueta; los pushes normales a la rama de trabajo no generan releases.

## Desarrollo

- Aplicación: `src/ECLauncher`
- Tecnología: .NET 10 + WPF
- Compilación: `dotnet build src/ECLauncher/ECLauncher.csproj --configuration Release`
- Rama de trabajo: `work/launcher-foundation`
- `main` se mantiene sin cambios durante esta etapa.

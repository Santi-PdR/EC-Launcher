# EC-Launcher — Documento de continuidad y estado del proyecto

> **Documento vivo.** Es la fuente principal para continuar el desarrollo entre conversaciones. Debe actualizarse en cada modificación real del código, configuración, arquitectura, pruebas o decisiones.

Última actualización: 26 de diciembre de 2026  
Repositorio: https://github.com/Santi-PdR/EC-Launcher  
Rama activa: `work/launcher-foundation`  
Rama principal: `main` (no modificar directamente)

## 1. Instrucción obligatoria para continuar

Antes de realizar cualquier trabajo:
1. Leer este documento completo y revisar el estado actual de la rama.
2. Revisar los commits recientes, archivos modificados y resultados de CI.
3. No asumir que el estado descrito aquí sigue siendo el más reciente: comprobarlo en GitHub.
4. Continuar desde el trabajo existente. No reiniciar el proyecto, reemplazarlo por otra arquitectura ni pedir al usuario que repita requisitos ya documentados.
5. No modificar `main`; trabajar en `work/launcher-foundation` hasta que el usuario autorice otra cosa.
6. Después de **cada modificación real**, actualizar este documento con qué cambió, por qué, archivos afectados, pruebas ejecutadas y resultado. Actualizar también el historial de cambios.
7. Nunca declarar compilado, probado, publicado o funcional algo que no tenga evidencia.
8. No agregar funciones no solicitadas. Si una decisión importante no está definida, elegir la alternativa más sencilla y gratuita cuando sea razonable; preguntar al usuario si afecta seguridad, compatibilidad, costes o comportamiento visible.
9. Mantener las explicaciones en español sencillo.

## 2. Objetivo

Crear EC-Launcher, un launcher propio de Eternal Craft para Windows, que permita descubrir y ejecutar diferentes servidores de Minecraft Java, mantener sus instalaciones y modpacks actualizados, y permitir que los owners publiquen cambios desde un panel web sin necesitar acceso al GitHub del launcher.

El desarrollo debe priorizar estabilidad, facilidad de uso, buen diseño y servicios gratuitos. No hay presupuesto autorizado para servicios de pago.

## 3. Requisitos confirmados por el usuario

### Plataforma y cuentas
- Windows.
- Minecraft Java.
- Soportar diferentes versiones de Minecraft y loaders; confirmar la combinación necesaria por servidor antes de fijarla.
- Inicio de sesión Microsoft y modo offline.
- Permitir cambiar de cuenta.
- Recordar sesión.
- Permitir más de una instalación y elegir entre instalaciones existentes o crear una nueva.
- El modo offline no debe presentarse como una forma de entrar en servidores que exigen autenticación oficial.

### Servidores
- Siege.
- Ghouls.
- Jobs.
- Un cuarto servidor secreto: mantenerlo oculto/incógnito hasta que el owner decida anunciarlo. No filtrar nombre ni temática en archivos públicos, interfaz o metadatos.
- Las tarjetas deben mostrar pequeña descripción, estado y cantidad de jugadores cuando exista información disponible.
- Siege: `SiegeTercero.exaroton.me:18736`.
- No asumir IP, versión, loader o modpack de Ghouls y Jobs hasta recibir sus datos.

### Actualizaciones de modpacks
- Al seleccionar/iniciar un servidor, comprobar si hay una actualización.
- Preguntar al jugador antes de descargar/aplicar cambios.
- Descargar solo archivos nuevos o modificados; eliminar archivos que el manifiesto marque como retirados.
- Cubrir mods, configuraciones, recursos, shaders, scripts y demás archivos que el owner publique.
- Preservar cambios personales del jugador cuando el owner no haya definido una configuración obligatoria.
- Si el owner marca un archivo/configuración como obligatorio, informar claramente de que se reemplazará.
- Mostrar resumen de cambios y notas de versión.
- Mantener versiones anteriores y permitir recuperación/rollback.
- Una actualización del modpack no debe requerir reiniciar el launcher. Actualizar la versión mostrada con una animación discreta.
- El owner debe poder publicar los cambios con facilidad.

### Panel privado del owner
- El owner no debe necesitar entrar al GitHub del launcher.
- Dos métodos obligatorios:
  1. Subir una carpeta completa; comparar y detectar altas, cambios y eliminaciones.
  2. Administrar archivos individuales desde el navegador: subir, reemplazar y eliminar.
- Mostrar diferencias antes de publicar.
- Publicación explícita: subir archivos no publica automáticamente.
- Notas de actualización, publicación programada/manual y rollback.
- Permisos por owner/servidor; cada owner administra únicamente los servidores autorizados.
- Panel web privado, sencillo y usable desde navegador.
- La publicación debe generar un manifiesto versionado con hashes y metadatos para que el launcher sincronice de forma incremental.

### Actualizador del launcher
- Actualizaciones propias en segundo plano.
- Avisar y aplicar la actualización del launcher al reiniciar/cerrar cuando corresponda.
- Mostrar changelog.
- Rollback si una actualización falla.
- Una actualización del propio launcher sí puede requerir reinicio.

### Diseño
- Nombre: Eternal Craft Launcher.
- Interfaz limpia, moderna, en español, con personalización sin saturación.
- Modo claro y oscuro.
- Colores y fondos personalizables dentro de los recursos incluidos por el launcher.
- Fondos/identidad por servidor.
- Siege inspirado en Dummies vs Noobs y en los recursos reales del proyecto Siege; no copiar literalmente otros launchers.
- Eternal Craft debe aparecer actualmente como **Eternal Craft WINTERS**, con estética navideña. Después: edición de fin de año para 29/30–31 de diciembre y luego diseño normal. Debe ser configurable por fechas.
- El cuarto servidor no debe revelar su identidad.
- Animaciones discretas, sin molestar ni afectar fluidez.

### Instalación y ejecución
- Detectar una carpeta `.minecraft` existente.
- Permitir elegir una carpeta de juego distinta o crear una nueva instalación.
- RAM inicial: 6,5 GB, modificable por el usuario.
- Launcher minimizado al iniciar Minecraft.
- Instalar/gestionar Java cuando haga falta; detectar instalaciones disponibles.
- Opciones de reparación de instalaciones.
- Evitar sobrescribir datos personales sin autorización/regla explícita.

### Distribución y administración
- GitHub Free está disponible; repositorio público por decisión del usuario.
- No subir secretos, credenciales, tokens ni datos privados a GitHub.
- El owner no debe tener que modificar el repositorio del launcher.
- Landing page sencilla para compartir el launcher; Discord como canal de comunidad.
- Los anuncios/noticias solo aparecen si el administrador los activa.
- Sin costes: preferir GitHub Pages/Actions y servicios gratuitos. Verificar límites y riesgos antes de adoptar servicios externos. No habilitar servicios con facturación ni asumir que una capa gratuita es ilimitada.

## 4. Referencias técnicas iniciales

- Prism Launcher: referencia para instalaciones independientes, cuentas y gestión de instancias.
- Modrinth App: referencia de experiencia sencilla para modpacks.
- ATLauncher: referencia de administración de instancias.
- AutoModpack: referencia para sincronización de archivos.
- Tecnología inicial elegida para investigar/usar: C# + .NET 10 + WPF para aplicación Windows.
- Evaluar CmlLib.Core para Minecraft Java, autenticación y loaders; validar compatibilidad y licencia antes de integrarlo.
- Posible infraestructura inicial: Cloudflare Pages/Workers/R2 para panel/API/archivos. Es una propuesta, no una integración hecha. Verificar límites gratuitos y condiciones actuales antes de desplegar.
- No almacenar credenciales de Microsoft ni secretos en el repositorio.

## 5. Estado real del repositorio al 26-12-2026

### Rama y seguridad
- Repo: `Santi-PdR/EC-Launcher` (público).
- Rama principal: `main`; no tocar.
- Rama de trabajo: `work/launcher-foundation`.
- Último commit comprobado antes de esta etapa: `c97fdc7362628c8f6353d3455504a3675b1ea622`.
- No hay instalador publicado ni release.
- No hay despliegue de panel ni backend.

### Archivos existentes
- `.gitignore`
- `README.md`
- `.github/workflows/build.yml`
- `src/ECLauncher/ECLauncher.csproj`
- `src/ECLauncher/app.manifest`
- `src/ECLauncher/App.xaml`
- `src/ECLauncher/App.xaml.cs`
- `src/ECLauncher/MainWindow.xaml`
- `src/ECLauncher/MainWindow.xaml.cs`
- `src/ECLauncher/Models/ServerInfo.cs`
- `src/ECLauncher/Models/MinecraftInstallation.cs`
- `src/ECLauncher/Services/InstallationDiscoveryService.cs`
- `src/ECLauncher/Services/ServerCatalog.cs`
- `src/ECLauncher/Services/MinecraftStatusService.cs`

### Implementado parcialmente
- Esqueleto WPF para Windows.
- Catálogo centralizado de cuatro tarjetas: Siege, Ghouls, Jobs y tarjeta misteriosa. Solo Siege contiene host/puerto; los demás servidores no tienen datos de conexión inventados.
- Tarjetas generadas desde los datos del catálogo mediante binding WPF, evitando mantener sus textos duplicados en XAML y code-behind.
- Consulta de estado Minecraft Java para Siege por TCP usando el protocolo de estado.
- Flujo de GitHub Actions para compilar en Windows.
- La tarjeta Jugar está deshabilitada: todavía no hay instalación/ejecución real.
- Detección inicial de `.minecraft` predeterminada y selección de una carpeta existente con validación básica.
- No hay creación de nuevas instancias, persistencia de la selección, login, selector de cuentas, instalador de Java, gestor completo de instancias, sincronizador de modpacks, panel owner, API, landing ni updater.

### Compilación y errores conocidos
- Dos ejecuciones iniciales de GitHub Actions fallaron.
- El log de la ejecución 2 (`52006685842`) confirmó que .NET 10 SDK se instala y el proyecto restaura, pero la compilación falla porque faltaba `using System.IO;` en `MinecraftStatusService.cs` (tipos `Stream` no encontrados).
- `using System.IO;` ya está presente, pero no resolvió todos los errores.
- La ejecución 3 (`52007212166`, commit `c022fc9`) falló en `MinecraftStatusService.cs` con dos errores `CS1579`: `JsonElement` no admite `foreach` directo. El log confirmó que el SDK 10.0.405 restaura correctamente el proyecto y falla únicamente al compilar esos dos recorridos de arrays JSON.
- Corrección aplicada: recorrer ambos arrays `JsonElement` mediante `EnumerateArray()`.
- La ejecución 4 (`52007364113`, commit `391b768`) terminó correctamente: job `build` en `windows-latest`, resultado `success`. Esto confirma que la solución compila en CI. Todavía no confirma pruebas de ejecución del launcher ni la consulta de Siege en un equipo real.

## 6. Plan de trabajo por etapas

1. Estabilizar el proyecto WPF y dejar CI verde.
2. Refinar la interfaz con datos configurables de servidores y estado real.
3. Crear modelo de perfiles/instalaciones independientes y selector de directorio.
4. Integrar instalación y ejecución de Minecraft Java, loaders y Java runtime.
5. Implementar cuentas Microsoft con flujo oficial; modo offline claramente limitado.
6. Definir formato de manifiestos, hash, reglas de archivos personales/obligatorios y sincronización incremental.
7. Implementar actualizador del launcher, recuperación y changelog.
8. Implementar panel owner y API segura: autenticación, roles, asignación de servidores, subida por carpeta, gestión individual, comparación, publicación y rollback.
9. Configurar almacenamiento/hosting gratuito y límites.
10. Diseñar WINTERS, fin de año y tema normal; incorporar recursos visuales confirmados.
11. Crear landing page y flujo de releases.
12. Probar en Windows limpio: primera instalación, actualización, archivos personales, rollback, cuentas, ejecución y fallos de red.

No saltar directamente a despliegue/instalador si la base no compila.

## 7. Registro de cambios

### 2026-12-26 — Base inicial
- Se creó la rama `work/launcher-foundation` desde `main`.
- Se añadió el proyecto WPF .NET 10.
- Se añadió una primera interfaz de servidores.
- Se añadió consulta del protocolo de estado de Siege.
- Se añadió workflow de compilación de Windows.
- CI falló por falta de `System.IO` en el servicio de estado. Corregir y volver a comprobar.

### 2026-12-26 — Continuidad y corrección CI (en progreso)
- Se añade este documento de continuidad.
- Se añade un texto de instrucciones para futuras conversaciones.
- Se agrega `using System.IO;` en `MinecraftStatusService.cs`.
- CI de commit `c022fc9` falló: `CS1579` en dos `foreach` sobre `JsonElement`.

### 2026-12-26 — Corrección de recorrido JSON
- Motivo: la ejecución 3 de GitHub Actions mostró que `JsonElement` debe recorrerse con `EnumerateArray()` y no con `foreach` directo.
- Archivo modificado: `src/ECLauncher/Services/MinecraftStatusService.cs`.
- Cambio: ambos recorridos de arrays (`extra` y `element`) usan `EnumerateArray()`.
- Documento actualizado en el mismo commit.
- Commit: `391b768d77f70a177a673b293bf1988d40f60086`.
- Pruebas: se obtuvo el error exacto del log de CI anterior y se corrigieron ambos recorridos. GitHub Actions run `52007364113` compiló correctamente (`success`). No se han realizado pruebas manuales de interfaz ni de conexión a Siege.

## 8. Reglas de publicación y calidad
- Cada cambio se hace en commits pequeños y descriptivos.
- Tras cada cambio: revisar diff, compilar/testear cuando sea posible, comprobar CI y actualizar este documento.
- No usar `main` como rama de trabajo.
- No subir builds generadas, datos de usuario, tokens ni archivos privados al repositorio.
- Las funciones de seguridad (login, subida de archivos, permisos, updater) requieren validación específica y pruebas; no implementar atajos inseguros.
- No considerar una simple tarjeta visual como función terminada.
- Registrar claramente qué está implementado, parcial, pendiente o bloqueado.


### 2026-12-26 — Verificación de compilación
- Se consultó el resultado de GitHub Actions de la corrección JSON.
- Resultado confirmado: `52007364113` finalizó con `success`; el paso `Build` y el job `build` terminaron correctamente.
- Alcance de la prueba: compilación Release de `src/ECLauncher/ECLauncher.csproj` en Windows Server 2025 con .NET SDK 10.0.405.
- No probado todavía: abrir la aplicación, consultar Siege desde una PC, instalación de Minecraft, login, updater ni panel owner.
- Siguiente paso: comenzar la siguiente etapa funcional sobre la base que ya compila; primero organizar catálogo y datos de servidores para no mantener la información visual duplicada en XAML y code-behind.


### 2026-12-26 — Catálogo centralizado de servidores
- Motivo: seguir el próximo paso documentado y evitar que la información de cada servidor quede duplicada en XAML y code-behind.
- Archivos modificados:
  - `src/ECLauncher/Models/ServerInfo.cs`: modelo observable para mostrar estado, jugadores y selección.
  - `src/ECLauncher/Services/ServerCatalog.cs`: catálogo centralizado con Siege, Ghouls, Jobs y tarjeta incógnita.
  - `src/ECLauncher/MainWindow.xaml`: tarjetas creadas mediante ItemsControl y binding.
  - `src/ECLauncher/MainWindow.xaml.cs`: carga catálogo, consulta Siege y selecciona tarjetas desde el modelo.
  - `docs/CONTINUITY.md`: registro de esta etapa.
- Decisión de seguridad/privacidad: la entrada incógnita no contiene nombre, dirección, puerto ni detalles identificativos. Ghouls y Jobs tampoco reciben direcciones inventadas.
- Comportamiento: Siege conserva la consulta de estado y jugadores; Ghouls y Jobs indican que falta configuración. La tarjeta incógnita no se puede seleccionar.
- Pruebas: revisión estática del XAML, bindings y código. GitHub Actions run `52008189822` terminó con `success` para el commit `457eb98`; la compilación Release de Windows confirmó que el proyecto compila con el catálogo y las tarjetas enlazadas. No se han realizado pruebas manuales de interfaz ni conexión real desde un PC.
- Siguiente paso: verificar CI y, si compila, continuar con el modelo de instalaciones/perfiles y selección de directorio.


### 2026-12-26 — CI del catálogo centralizado
- Ejecución GitHub Actions: `52008189822`.
- Commit compilado: `457eb98b3ed516bc009fa3cf9cdae65a2224691f`.
- Resultado: job `build` completado con `success` en Windows.
- Alcance: compilación Release; no es una prueba manual de la interfaz ni del protocolo de Siege.
- Siguiente paso: modelar instalaciones independientes de Minecraft y preparar detección/selección de carpetas sin modificar archivos del usuario.


### 2026-12-26 — Detección y selección inicial de instalación
- Motivo: comenzar la etapa de instalaciones independientes, empezando por reconocer la carpeta estándar y permitir elegir una carpeta existente sin modificar su contenido.
- Archivos modificados:
  - `src/ECLauncher/Models/MinecraftInstallation.cs`: modelo de instalación detectada/seleccionada.
  - `src/ECLauncher/Services/InstallationDiscoveryService.cs`: detecta `%APPDATA%\\.minecraft` y valida carpetas por la presencia de `versions`, `libraries` o `assets`.
  - `src/ECLauncher/MainWindow.xaml`: botón Instalaciones conectado y etiqueta de ruta seleccionada.
  - `src/ECLauncher/MainWindow.xaml.cs`: detección al iniciar y selector de carpeta existente mediante `OpenFolderDialog`.
  - `docs/CONTINUITY.md`: actualización del estado y registro.
- Seguridad: la detección/selección no copia, elimina ni modifica archivos de Minecraft. La validación es preliminar y no garantiza que la instalación pueda iniciar un juego.
- Limitación: aún no crea una instancia nueva ni guarda la elección después de cerrar el launcher.
- Primera CI (`52008368949`) falló por referencias no resueltas a `Directory`, `Path` e `InvalidDataException` en el nuevo servicio y code-behind. El diagnóstico está confirmado en los logs.
- Corrección aplicada: importar explícitamente `System.IO` en ambos archivos.
- CI run `52008488446`, para el commit `b959ad5`, terminó con `success` en Windows. La compilación confirma que el servicio de detección y el selector de carpeta compilan.
- Siguiente paso: compilar en Windows; luego agregar creación de una carpeta de juego aislada y persistencia de instalaciones.


### 2026-12-26 — Corrección de referencias IO en detección de instalaciones
- Motivo: CI run `52008368949` reveló que los implicit usings del proyecto WPF no incluyen `System.IO` para estos archivos.
- Archivos modificados: `src/ECLauncher/Services/InstallationDiscoveryService.cs` y `src/ECLauncher/MainWindow.xaml.cs`.
- Cambio: agregar `using System.IO;` explícito en ambos.
- Documento actualizado en el mismo commit.
- Pruebas: error anterior confirmado en el log. La nueva CI `52008488446` terminó con `success`; compilación Release correcta. No se ha probado todavía la detección con carpetas reales ni el diálogo en escritorio.


### 2026-12-26 — CI correcta para selección de instalación
- GitHub Actions run: `52008488446`.
- Commit: `b959ad5bf54c7a158e915e4ae76c63a720fb4377`.
- Resultado: `success` en Windows.
- Alcance: compilación Release. No equivale a prueba manual del selector ni de la validez de una instalación real.
- Siguiente paso: persistir instalaciones seleccionadas y permitir crear una carpeta de juego separada sin tocar `.minecraft` original.

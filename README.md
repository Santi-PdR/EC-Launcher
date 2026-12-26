# EC-Launcher

Launcher de Eternal Craft para Windows.

## Estado
Primera base de trabajo. Esta rama contiene el esqueleto inicial de la aplicación WPF y una consulta real de estado Minecraft para Siege. Todavía no es un instalador ni un launcher listo para distribuir.

## Objetivos acordados
- Windows y Minecraft Java.
- Inicio de sesión Microsoft y modo offline (el acceso a servidores premium seguirá dependiendo de la autenticación exigida por cada servidor).
- Servidores: Siege, Ghouls, Jobs y un cuarto servidor oculto hasta su anuncio.
- Eternal Craft WINTERS con cambio visual estacional configurable.
- Instalaciones independientes, detección/selección/creación de carpetas de juego.
- 6,5 GB de RAM iniciales, modificables.
- Actualizaciones incrementales de archivos con confirmación, preservación de cambios personales y reglas explícitas del owner.
- Panel web privado para owners: subir una carpeta completa o gestionar archivos individuales, revisar diferencias, publicar y recuperar versiones.
- El owner no necesita acceso al repositorio GitHub del launcher.
- Launcher minimizado al iniciar Minecraft.
- Sin servicios de pago como requisito.

## Estructura prevista
- `src/ECLauncher`: aplicación Windows.
- `src/ECLauncher.Core`: lógica compartida de perfiles, manifiestos, comparación y actualización.
- `admin/`: panel de owners y API de publicación.
- `infra/`: despliegue gratuito y configuración.
- `.github/workflows`: compilación y pruebas automáticas.

## Tecnología inicial
- .NET 10 + WPF para la aplicación Windows.
- CmlLib.Core se evaluará e integrará detrás de una capa propia para Minecraft, después de validar las APIs actuales.
- Cloudflare Pages/Workers/R2 es la opción inicial para panel, API y distribución, sujeta a verificar límites y configuración de cuenta antes de publicar.

## Desarrollo
Abrir `src/ECLauncher/ECLauncher.csproj` con Visual Studio 2026 o compilar con .NET 10 SDK en Windows:

```powershell
dotnet build src/ECLauncher/ECLauncher.csproj -c Release
```

La compilación de GitHub Actions usa `windows-latest`.

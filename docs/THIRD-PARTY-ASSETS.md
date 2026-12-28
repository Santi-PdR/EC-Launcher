# Recursos visuales de Siege

La portada de Siege rota entre diez escenas. Las cuatro primeras son recursos locales que ya estaban en el repositorio; las seis restantes se descargan bajo demanda y se guardan en la caché del usuario.

## Recursos locales existentes

- `src/ECLauncher/Resources/ServerBackgrounds/Dvn/night_operation.png`
- `src/ECLauncher/Resources/ServerBackgrounds/Dvn/last_stand.png`
- `src/ECLauncher/Resources/ServerBackgrounds/Dvn/dummies_assault.png`
- `src/ECLauncher/Resources/ServerBackgrounds/Dvn/canyon_engagement.png`

Estos cuatro archivos se conservan sin modificación.

## Seis imágenes remotas verificadas

1. **Miniatura oficial de Dummies vs Noobs**, obtenida de la respuesta pública de Roblox Thumbnails API:
   https://tr.rbxcdn.com/180DAY-6a17ee5959013e267311573792301e04/768/432/Image/Png/noFilter
2. **Arte promocional de Dummies vs Noobs**, Roblox CDN:
   https://tr.rbxcdn.com/180DAY-436fbbe5a341fdb4293653da659ebe0a/768/432/Image/Webp/noFilter
3. **Imagen de defensa de Dummies vs Noobs**, Roblox CDN:
   https://tr.rbxcdn.com/180DAY-7dfaac86ba73f94ba298a0bb6000f2e8/768/432/Image/Webp/noFilter
4. **Dune · Siege**, miniatura del video de Commando:
   https://www.youtube.com/watch?v=O7wMQSagXws
5. **The Siege**, miniatura del video de Jon07:
   https://www.youtube.com/watch?v=Wevv6M-CJR0
6. **Mapas de Siege**, miniatura del video de Leonite:
   https://www.youtube.com/watch?v=WT5X134EBGY

Las tres últimas imágenes son miniaturas creadas por sus respectivos autores, no material oficial de Eternal Craft. Se muestran con atribución a sus publicaciones originales y se descargan solo para la caché local del usuario; no se incorporan como archivos binarios al repositorio. Si el launcher se distribuye comercialmente o se necesita una licencia de redistribución, deben sustituirse por capturas propias o imágenes con permiso explícito.

## Fuentes y comprobación

- Juego oficial: https://www.roblox.com/games/8657806289/Dummies-vs-Noobs
- Modo Siege y mapas: https://www.speedrun.com/dvn
- Referencias de mapas Siege: https://namu.moe/w/Dummies%20vs%20Noobs/%EB%A7%B5

Se probaron seis imágenes de Namu Wiki, pero su CDN devolvió `503 text/html` incluso con cabeceras de navegador y Referer. No se utilizan en la versión final. Las seis fuentes elegidas se comprobaron desde Windows CI: se descargaron, decodificaron como `BitmapImage` de WPF y superaron el mínimo de 320×180 píxeles. Se usan variantes PNG/JPEG, no WebP, para mantener compatibilidad con el decodificador incluido en Windows.

## Comportamiento de descarga

- Los fondos externos no se descargan todos al iniciar el launcher: se descargan cuando la rotación llega a cada escena.
- Se almacenan en `%LOCALAPPDATA%\EternalCraft\LauncherCache\SiegeBackgrounds`.
- Si una descarga falla, la galería avanza a la siguiente escena disponible.
- Los cuatro fondos locales siguen funcionando sin conexión.

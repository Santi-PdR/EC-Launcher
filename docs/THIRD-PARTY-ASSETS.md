# Recursos visuales de Siege

La galería de Siege contiene diez escenas. Las cuatro primeras son recursos locales que ya estaban en el repositorio; las seis restantes se descargan desde las fuentes originales cuando se recorren por primera vez y se guardan en la caché del usuario.

## Recursos locales existentes

- `src/ECLauncher/Resources/ServerBackgrounds/Dvn/night_operation.png`
- `src/ECLauncher/Resources/ServerBackgrounds/Dvn/last_stand.png`
- `src/ECLauncher/Resources/ServerBackgrounds/Dvn/dummies_assault.png`
- `src/ECLauncher/Resources/ServerBackgrounds/Dvn/canyon_engagement.png`

Estos cuatro archivos se conservan sin modificación.

## Capturas de mapas Siege

Las seis imágenes remotas corresponden a capturas de mapas del modo Siege documentadas en la página comunitaria de mapas de Dummies vs Noobs:

- Dune: https://file.namu.moe/file/6a3e497af0a792355e7a2fce58dc95b9812916a1f67287ffd2c978d8d6ac1616
- Hydro: https://file.namu.moe/file/0e6976d82c3953807dd095d9bf4b333070d92b507cbc4caf448966afa890f3f5
- Swamp: https://file.namu.moe/file/10973d0599e982b40fc0484a3020387a7389f8f924ff43e22adb59607cfbb46b
- Urban: https://file.namu.moe/file/6a3e497af0a792355e7a2fce58dc95b9af798d10e81955f7c6416161183503ac
- Archipelago: https://file.namu.moe/file/4eb103f904b0454d2032040bb560fe638d6b14c6a71b6fa09c6221890aa12f15
- Mansion: https://file.namu.moe/file/8106580eda1e6fcecff0347a7501a8cd5443794872014e5c9f89a7e85dcb71b38790c12c9a3a957cd0d8375288443ab6

Página de referencia y atribución: https://namu.moe/w/Dummies%20vs%20Noobs/%EB%A7%B5

La página indica licencia Creative Commons Attribution-NonCommercial-ShareAlike 2.0 Korea (CC BY-NC-SA 2.0 KR): https://creativecommons.org/licenses/by-nc-sa/2.0/kr/deed.en. Las capturas se atribuyen a los colaboradores de la página de mapas de Dummies vs Noobs. Si la distribución del launcher cambia a un uso comercial, estas capturas deben retirarse o sustituirse por material con permiso comercial explícito.

## Comportamiento de descarga

- Los fondos externos no se descargan todos al iniciar el launcher: se descargan cuando la rotación llega a cada escena.
- Se almacenan en `%LOCALAPPDATA%\EternalCraft\LauncherCache\SiegeBackgrounds`.
- Si la descarga falla, la galería avanza a la siguiente escena disponible. Los cuatro fondos locales siguen funcionando sin conexión.
- No se generan fondos artificiales ni se presenta una imagen ajena a Dummies vs Noobs como si fuera una captura del juego.

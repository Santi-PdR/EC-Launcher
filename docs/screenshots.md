# Capturas de la interfaz

El flujo **Windows launcher** ejecuta la aplicación Electron real en un entorno aislado de GitHub Actions. Utiliza un perfil de ejemplo para mostrar las cuatro experiencias, Instalaciones, Capturas, Ajustes y la navegación minimizada.

Descarga el artefacto **eternal-craft-screenshots** desde la ejecución del flujo. Contiene archivos PNG de la interfaz sin la barra de título de Windows. Los datos del perfil son ficticios y la galería se muestra vacía.

Para repetir la captura en el entorno de desarrollo después de generar los recursos con `npm run art`, ejecuta `npm exec -- electron scripts/capture-ui.cjs`.

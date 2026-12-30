# Funciones y distribución

## Modpacks

El launcher comprueba los manifiestos al abrir y periódicamente. Cuando hay una publicación nueva, pide confirmación, muestra notas y archivos, y permite descargar mientras el jugador continúa navegando. La confirmación precede a la descarga. Se conserva el historial de avisos.

Se registran los mods oficiales instalados. Los mods desconocidos y marcados como personales no se quitan al actualizar. Si un archivo oficial cambió localmente, el launcher presenta el conflicto y detiene la sincronización. Restaurar recupera la última copia disponible de archivos oficiales.

## Publicación del propietario

El panel local se desbloquea con una frase de acceso y prepara publicaciones WebDAV. Consulta [owner-publishing.md](owner-publishing.md) para endpoints, directorios y exportación de la configuración.

El launcher jugador usa la URL pública del manifiesto empaquetada en `src/distribution.json`. El despliegue real depende del alojamiento externo. No hay servicio de publicación remota de Eternal Craft configurado todavía.

## Comunidad y eventos

La sección Comunidad lee canales, publicaciones fijadas y eventos desde un feed JSON. El dueño publica el feed desde un alojamiento accesible. La sincronización automática con Discord requiere un servicio propio.

## Estado de servidores

Cada experiencia puede tener una fuente JSON independiente. El jugador ve el estado de la experiencia seleccionada. Se ignoran datos con más de cinco minutos.

## Cuenta y skins

La cuenta actual es offline. El editor guarda skin PNG en el equipo, permite editar píxeles y verla en 3D. Microsoft login, cambio de skin oficial y despliegue de skin en servidores siguen pendientes.

## Portadas

La rotación puede alternar imágenes y frases. Alex confirmó que se permiten fondos y GIF para jugadores. El catálogo dinámico de fondos y GIF sigue pendiente, así que las fuentes actuales permanecen empaquetadas y acreditadas.

- Panel del propietario: copia de trabajo de modpacks con altas y bajas de mods oficiales, y editor/publicación de anuncios para Comunidad.

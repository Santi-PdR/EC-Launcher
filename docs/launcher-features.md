# Funciones de la comunidad y publicaciones

## Actualizaciones

El launcher consulta las publicaciones configuradas al iniciar y cada cinco minutos. Cuando detecta un manifiesto distinto, muestra una confirmación con la versión y las notas. El jugador puede revisar la lista de archivos y autorizar una descarga en segundo plano.

El propietario prepara la publicación desde Herramientas del propietario. El manifiesto se escribe al terminar la preparación. Al alojar los archivos, publica primero la carpeta `files` y al final `manifest.json`. Así los jugadores reciben el aviso cuando la publicación está disponible.

Los mods desconocidos se conservan. Los mods oficiales se identifican por el registro de archivos y su contenido. Un archivo personal en conflicto detiene la actualización hasta que el jugador lo mueva o renombre. La sección Mods personales permite añadir JAR y marcar archivos. Restaurar recupera la última copia de archivos oficiales disponible.

## Distribución

En Herramientas del propietario configura las fuentes y utiliza Exportar distribución. El propietario incorpora el archivo exportado como `src/distribution.json` al preparar el instalador. Las fuentes de distribución no aparecen en los ajustes normales del jugador.

Las herramientas actuales son una sección de trabajo local. No incluyen un sistema de acceso privado mediante contraseña.

## Noticias y calendario

El feed de comunidad admite mensajes con `pinned: true` y una lista opcional de eventos.

```json
{
  "channels": [{
    "name": "Anuncios",
    "messages": [{"title": "Temporada", "text": "Nueva temporada", "author": "Eternal Craft", "date": "2027-01-01", "pinned": true}]
  }],
  "events": [{"title": "Evento de comunidad", "description": "Actividad del servidor", "startsAt": "2027-01-02T20:00:00Z"}]
}
```

El calendario muestra las fechas en la zona horaria del jugador. La publicación automática desde Discord requiere un servicio del propietario.

## Estado de servidores

Configura una fuente JSON por experiencia desde las herramientas del propietario. El launcher muestra el estado de la experiencia seleccionada. La fuente debe actualizar `updatedAt` al menos cada cinco minutos.

```json
{"online":true,"players":12,"maxPlayers":40,"updatedAt":"2027-01-01T12:00:00Z"}
```

Sin una fuente reciente se muestra Estado sin publicar.

## Temporadas automáticas

Halloween se activa del 24 de octubre al 2 de noviembre. Navidad va del 15 al 25 de diciembre y fin de año del 26 de diciembre al 7 de enero. Pascua se calcula cada año y se activa durante los tres días anteriores y posteriores al domingo de Pascua. WINTERS cubre el resto de diciembre a febrero. El jugador puede elegir una temporada manualmente.

## Skins

El editor permite pintar caras de las partes del modelo, alternar capas, borrar, tomar colores, deshacer y exportar PNG de 64 × 64. La comparación muestra dos modelos 3D. La skin guardada se utiliza como vista local del perfil; su aparición dentro del juego depende de la integración de skins del servidor.

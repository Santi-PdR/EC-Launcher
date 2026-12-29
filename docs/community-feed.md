# Canales de noticias

El launcher muestra publicaciones desde un feed JSON que el propietario aloja en una dirección accesible. En Ajustes → Comunidad → Fuente de publicaciones se introduce la URL y el enlace general de Discord.

## Formato

```json
{
  "channels": [
    {
      "name": "Anuncios",
      "description": "Noticias del servidor",
      "url": "https://discord.gg/tu-comunidad",
      "messages": [
        {
          "title": "Nueva temporada",
          "text": "La temporada empieza este viernes.",
          "author": "Eternal Craft",
          "date": "2026-12-28"
        }
      ]
    },
    {
      "name": "Eventos",
      "description": "Actividades de la comunidad",
      "url": "https://discord.gg/tu-comunidad",
      "messages": []
    }
  ]
}
```

Los enlaces pueden apuntar al canal de Discord correspondiente. El botón Actualizar vuelve a consultar el feed. También se admite la lista anterior de mensajes con text, author y date.

## Publicación

El propietario puede mantener el JSON manualmente o publicarlo desde un servicio que reciba anuncios de Discord. La conexión automática con Discord requiere configurar ese servicio por separado. El launcher consume únicamente los mensajes que el propietario decida publicar en el feed.

Las herramientas de publicación de modpacks se encuentran en Ajustes → Avanzado → Herramientas del propietario. Preparan archivos en una carpeta de este equipo. El propietario debe alojar después la publicación en la dirección configurada para los jugadores.

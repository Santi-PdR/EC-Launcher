# Canales de noticias y eventos

La configuración de fuentes se encuentra en Herramientas del propietario, desde Ajustes → Avanzado. El jugador consulta canales y calendario en Comunidad. El propietario exporta la distribución e incorpora el JSON a `src/distribution.json` al preparar el instalador.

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
          "date": "2026-12-28",
          "pinned": true
        }
      ]
    }
  ],
  "events": [
    {
      "title": "Evento de comunidad",
      "description": "Actividad del servidor",
      "startsAt": "2027-01-02T20:00:00Z"
    }
  ]
}
```

El calendario muestra fechas en la zona horaria del jugador. También se admite la lista antigua de mensajes con `text`, `author` y `date`. La sincronización automática con Discord requiere un servicio del propietario que publique el feed. El launcher no lee canales privados directamente.


## Publicación desde el panel del propietario

Alex puede crear anuncios en Herramientas del propietario y publicar el feed al alojamiento. La salida usa este mismo formato, con un canal Anuncios. Los jugadores consultan la URL pública que se incluye en la distribución. El enlace a Discord sirve para abrir el canal, pero el launcher no lee ni publica mensajes dentro de Discord.

# Knight Platform — Actividad Práctica 5: Escenografía

Videojuego de plataformas 2D desarrollado en Unity 6 y C# para la asignatura Programación de Videojuegos de la Universidad UFHEC.

En esta práctica se amplió la escenografía del videojuego, se incorporaron fondos con efecto Parallax, seguimiento de cámara y nuevos enemigos. También se completó la integración del segundo nivel.

## Funcionalidades implementadas

- Importación y uso de Tilemap para el diseño del terreno.
- Diseño de escenarios con plataformas, ruinas y elementos decorativos.
- Seguimiento suave de la cámara al jugador mediante `CameraFollow.cs`.
- Efecto Parallax mediante `ParallaxLayer.cs` y tres capas de fondo en ambos niveles.
- Incorporación de enemigos adicionales y ajustes de dificultad.
- Coleccionables de oro, rubí, poción, esmeralda y cristal en el primer nivel.
- Reinicio del nivel al caer fuera del escenario o recibir daño de los enemigos.
- Transición entre niveles y pantalla de finalización con opción de volver a jugar.

## Niveles

- **Level01:** escenario de ruinas medievales con plataformas, coleccionables, goblins, esqueletos y caballeros oscuros.
- **Level02:** escenario del castillo con un dragón que detecta, persigue y realiza ataques de fuego. El jugador debe esquivarlo y alcanzar la meta.

## Controles

| Acción | Teclas |
| --- | --- |
| Moverse | A / D o flechas izquierda y derecha |
| Saltar | Espacio |

## Ejecutar el proyecto

1. Abrir el proyecto con Unity 6.
2. Abrir la escena `Assets/Scenes/Level01.unity`.
3. Presionar **Play** para comenzar.

## Tecnologías utilizadas

- Unity 6
- C#
- Tilemap y Tile Palette
- Rigidbody 2D y Box Collider 2D
- Animator
- TextMeshPro
- Git y GitHub

## Información académica

- **Asignatura:** INF-4317 — Programación de Videojuegos.
- **Actividad:** 5 — Escenografía.
- **Estudiante:** Junior Alexis Valera Rijo.
- **Matrícula:** MT-2023-00518.
- **Docente:** Luis Javiel Fortuna Uribe.
- **Rama:** `5-actividad-practica-escenografia`.

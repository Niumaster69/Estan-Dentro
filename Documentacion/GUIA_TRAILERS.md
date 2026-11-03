# Están Dentro: guía para los dos tráilers de Steam (03-nov-2026)

Henry pidió dos videos:
1. Un **tráiler de presentación**, el primero de la página de Steam.
2. Un **tráiler de juego**, sin spoilers.

Aquí están las reglas reunidas de las fuentes del final y el guion de cada video.

## 1. Reglas que no se rompen

- **Steam reproduce el primer video solo y sin sonido.** Los primeros 5 segundos tienen que enganchar sin audio. Nada de logos, fundidos lentos desde negro ni voz al inicio.
- **El primer video debe mostrar sobre todo jugabilidad.** Es la recomendación oficial de Valve, y el tráiler de presentación también la cumple.
- **Duración:**
  - tráiler principal: 60 a 90 s;
  - teaser: 30 a 45 s;
  - video de profundidad: 2 a 3 min, y nunca como primer video.
- **El gancho va en los primeros 10 a 15 s.** El orden es género, gancho y contenido.
- **El micro-tráiler de 6 s lo arma Steam solo**, con seis clips de 1 s del primer video. Todo el video tiene que verse bien en cualquier segundo, no solo el principio.
- **Planos de 2 a 4 s**, con el ritmo variando y subiendo hacia el clímax.
- **Texto:** pocas tarjetas cortas, encima del juego, y que se entiendan sin audio.
- **Final:** clímax, título, fecha o "Próximamente" y luego "Añádelo a tu lista de deseos en Steam". El logo del estudio dura 3 s como máximo.
- **Gameplay real.** Si el juego no está terminado, se pone "En desarrollo".
- **Terror sin mostrar de más:**
  - mostrar rastros de la amenaza, no al monstruo completo;
  - incluir un momento tranquilo para que el susto pegue más;
  - nada de "el juego más aterrador jamás hecho".
- **Música con licencia libre** o hecha para el juego. Usar también sonidos del propio juego, sin voz en off.
- **Formato técnico de Valve:**
  - 1920×1080, a 30 o 60 fps;
  - H.264 con audio AAC estéreo a 48 kHz, en .mp4;
  - 5.000 kbps o más.
- Steam muestra **dos tráileres antes de las capturas**. Los nuestros van en este orden: presentación primero y juego segundo.

## 2. Gancho de Están Dentro (en una línea)

> *"Te quedaste dormido en clase. Despiertas de noche, el colegio está vacío… y algo te mira cuando respiras mal."*

Lo que solo tiene este juego, y que debe verse en los dos videos:
1. **El colegio se rompe.** La transición Normal → Pesadilla con garabatos de lápiz, al estilo de Jinx en *Arcane*, es la imagen más fuerte.
2. **Respirar es la mecánica.** El ritmo 4-4-6 de Pa (Q) y aguantar el aire escondido.
3. **El Observador**, siempre de lejos, en el borde del cuadro, y nunca de cerca.
4. **Un colegio colombiano real:** ladrillo, ajedrez, pupitres de tubo y jacarandá.

## 3. Tráiler 1: presentación (≈75 s, primer video de Steam)

| Tiempo | Plano | Texto en pantalla |
|---|---|---|
| 0–3 s | Pasillo del piso 3 de noche, cámara caminando; el colegio se rompe en un golpe (garabatos, contorno) | — |
| 3–6 s | Mateo levanta la cabeza en el pupitre del 4°B, salón vacío | "Te quedaste dormido en clase." |
| 6–12 s | Linterna por el pasillo, casilleros, pizarra con la fecha | "Ahora el colegio está vacío." |
| 12–18 s | Al fondo del pasillo, el Observador quieto en el borde del cuadro (2 s, lejos) | — |
| 18–30 s | Puzzles rápidos: candado de clave, cajón, mochila y cuaderno, rejilla del ducto, gatear | "Busca. Recuerda. Sal." |
| 30–40 s | Respirar con Q: guía 4-4-6 en pantalla, el rojo baja, el mundo vuelve | "Si pierdes la calma…" |
| 40–55 s | Escalada: Pesadilla teal → Alterado rojo, el Observador gira la cabeza, corte a negro, golpe de sonido | "…ellos te encuentran." |
| 55–62 s | Momento tranquilo: el jacarandá, la luna entrando por la ventana (un respiro) | — |
| 62–70 s | 3 cortes muy rápidos (pasillo en bucle, puerta, garabato "NO") | — |
| 70–75 s | Título ESTÁN DENTRO + "Próximamente en Steam · Añádelo a tu lista de deseos" | — |

**No mostrar:**
- el final del hospital;
- a Pa de cerca;
- el giro del accidente y del coma;
- al Observador de cerca o atrapando a Mateo.

## 4. Tráiler 2: juego (≈2 min, sin spoilers)

Es el video de profundidad. Muestra cómo se juega, con la interfaz visible y en orden de partida, sin cortar demasiado.

1. **0–10 s:** gancho (el colegio rompiéndose) y título pequeño.
2. **10–35 s:** explorar el 4°B: interactuar con E, cuaderno y mochila, nota del cajón, candado 142.
3. **35–60 s:** el apagón y la linterna. Primer recuerdo de respirar (sin mostrar la cara de Pa).
4. **60–85 s:** ductos, gatear, la rectoría, el mapa estilo RE (M).
5. **85–105 s:** Pesadilla, esconderse en un casillero y aguantar el aire mientras el Observador ronda.
6. **105–120 s:** cierre con lista de deseos.

Texto mínimo, como etiquetas: "Explora", "Resuelve", "Respira", "Escóndete".

## 5. Cómo se van a grabar

- **Cámara guionizada dentro del juego.** Se hace igual que la prueba automática (`-autoprueba`) y las fotos de la mente (`-fotosmente`): un modo `-grabar <plano>` que mueve la cámara por un recorrido fijo. Así cada plano sale idéntico y se puede repetir.
- **Calidad al máximo para grabar:** calidad Alta, luz horneada y 1920×1080 a 60 fps. Los cuadros se guardan como imágenes y luego se unen, así el video sale fluido aunque la laptop no llegue a 60 fps en vivo.
- **Montaje con ffmpeg:** cortes, fundidos de 2 a 4 cuadros y texto encima. Opcional: el skill oficial de **Remotion** para Claude Code para títulos animados. Hay que instalarlo, así que primero se le pregunta a Henry.
- **Sonido:** sonidos del juego (golpes, susurro, latido, tinnitus) y música libre de derechos o hecha con Eleven Music. La música de Eleven Music cuesta créditos; lo decide Henry.

## Fuentes
- Steamworks, recomendaciones de tráiler: https://partner.steamgames.com/doc/store/trailer
- Steam Page Analyzer, buenas prácticas: https://www.steampageanalyzer.com/blog/steam-trailer-best-practices
- Steam Page Analyzer, páginas de terror: https://www.steampageanalyzer.com/optimize/horror
- GameDiscoverCo, gancho rápido: https://newsletter.gamediscover.co/p/how-to-get-to-your-games-hook-quick
- Errores comunes (Derek Lieu y otros): https://gameworldobserver.com/2022/09/22/common-game-trailer-mistkaes-indie-developers-steam
- presskit.gg, guía de tráilers: https://presskit.gg/field-guides/game-trailers-screenshots-guide
- Skill de Remotion para Claude Code: https://remotion.dev/docs/ai/claude-code-plugin

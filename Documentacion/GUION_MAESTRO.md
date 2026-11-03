# Están Dentro: guion maestro del capítulo 1 (03-nov-2026)

> **Única fuente de verdad.** Si algo del juego contradice este documento, se cambia el juego, no el documento.
> Las ideas nuevas se anotan al final («Ideas para después») y solo entran cuando Henry las aprueba.
> Base: `GUION_Y_CURVA_DE_TENSION.md` (investigación y fallas encontradas).

## 1. Historia y línea de tiempo (lo que pasó de verdad)

| Fecha | Hecho |
|---|---|
| 17-may-2007 | Nace Mateo. |
| 2014 | Mateo tiene 7 años. En una tormenta le da pánico y **Pa le enseña a respirar**: toma aire, aguanta y suelta despacio. |
| 17-may-2016 | 9 años, salón **4°B**. «Día de la familia» en el **aula de música**: Pa toca guitarra prestada y cantan juntos. Es el recuerdo más feliz. |
| 17-may-2023 | Cumple **16**. Pa lo recoge en el carro bajo la lluvia (prólogo). **Un camión los choca.** |
| Después | Mateo está en **coma**. Su mente se refugia en el colegio de cuando tenía 9 años, el lugar donde fue feliz con Pa. |

- **El colegio del juego es la mente de Mateo:** su colegio de primaria, de noche y vacío.
- **Lo que lo amenaza es su propio trauma.** El Observador es el miedo a recordar el choque.
- **Respirar es lo único que Pa le dejó** para no ahogarse en el pánico.
- **El giro final:** el aula de música se vuelve el cuarto del hospital. Pa está ahí, vivo y esperando. Despertar es aceptar el choque.

**Reglas para todos los textos:**
- Mateo no sabe que está en coma. Nunca menciona el choque antes de la rectoría.
- Pa no dice números de técnica («4-4-6»); dice «toma aire… aguanta… suéltalo despacio».
- La cara de Pa no se ve hasta el final.

## 2. El recorrido (qué hace el jugador y por qué tiene sentido)

| # | Zona | Qué pasa | Tensión |
|---|---|---|---|
| 0 | Prólogo, el carro | Lluvia, radio, conversación con Pa, el choque. Música: tema de Pa (Heartbreaking). | calma → pico |
| 1 | 4°B, despertar | «¿Me quedé dormido…? ¿Este es mi salón de cuarto? Pero yo ya no estudio aquí.» Puerta: «Cerrada con llave. La llave la tiene el profe.» Solo ambiente, sin música. | baja, rara |
| 2 | 4°B, explorar | Cuaderno de cuarto («pág. 142», 17-may-2016) y pizarra dan el **casillero 142**. Adentro, la carta de Pa («0-4-6, tu ruta») y el destornillador. La **mochila** es necesaria para cargar: «Sin la mochila no me cabe nada más». | sube poco |
| 3 | Apagón | La **lonchera 046** da la linterna y se va la luz. El estrés sube solo, la pantalla se cierra y el jugador **no puede hacer nada**: desesperación. El recuerdo de Pa enseña a respirar (Q); al lograrlo vuelve el control. **Primer punto de control.** | **pico 1** → alivio |
| 4 | 4°B, la salida | Escritos con la linterna: «Sigue el aire». Arrastrar el pupitre, trepar, quitar la rejilla con el destornillador. | media |
| 5 | Ducto | Gatear. Golpes lejos: el Observador **se oye**. | sube |
| 6 | Rectoría | Mateo cae adentro (**punto de control**). En el escritorio está la foto de Pa: es el primer recuerdo del choque y empieza la **Pesadilla**. El Observador **se ve lejos** y **te mira**. La **llave del 4°B** está en el piso. Al tomarla vuelve la normalidad. La rejilla de regreso solo se puede subir **con la llave**: «Primero la llave. Sin ella no salgo del 4°B». | **pico 2** |
| 7 | Vuelta al 4°B | El cuarto seguro ya está **contaminado**: la puerta entreabierta del armario, la pizarra medio borrada. Al usar la llave en la puerta, el colegio se rompe **dentro del salón**. La pizarra cambia frente a los ojos del jugador: «hab. 306». | sube |
| 8 | Pasillo del piso 3 | Pesadilla. El pasillo se repite (bucle) hasta **respirar bien**. El Observador **caza**: hay que esconderse y aguantar el aire. **Punto de control** en el pasillo. | **pico 3** |
| 9 | Aula de música | El candado 306 abre. La Pesadilla se deshace: «…Aquí no entra». Recuerdo de Pa cantando. El aula se vuelve el hospital. | pico emocional → alivio final |

**Lo que se quita por no tener lógica:**
- el candado 1705 y la hoja de «dieciséis»;
- la pata de cabra;
- las salas y el spawn del final viejo («salas_finales»).

Los sustos y recuerdos que hoy están en pisos cerrados pasan a la ruta, según la sección 3.

## 3. Ritmo de sustos (guionado, no al azar)

- **4°B:** ninguno antes del apagón; solo el reloj parado y lluvia.
- **Después del apagón:** un casillero del 4°B da el susto «cae», algo rueda (se calma solo).
- **Ducto:** golpes lejanos (`DuctThumps`).
- **Rectoría:** antes de la foto, «celular»: vibra un celular, «Pa: ¿Dónde estás, mijo?». Es la entrada al recuerdo.
- **Pasillo:** «susurro» antes del bucle y «portazo» cuando aparece el Observador.
- Entre dos sustos pasan **al menos 2 minutos**.

## 4. Música (capas que siguen la curva)

| Capa | Cuándo | Pista (Kevin MacLeod, CC-BY) |
|---|---|---|
| Tema de Pa | Menú, prólogo, recuerdos, final | Heartbreaking (menú y recuerdos), Lightless Dawn (final) |
| Ambiente | Explorar tranquilo | Sin música: lluvia y zumbido |
| Inquietud | Estrés ≥ 40 % o después del apagón con el estrés alto | Ossuary 6 - Air, muy bajo |
| Pesadilla | Estado Pesadilla | Gathering Darkness |
| Persecución | Estado Alterado | Unseen Horrors |
| Golpe | Entrada a una Pesadilla | Darkness Speaks, solo el inicio |

- Entre capas siempre hay fundido de 2 a 4 s, nunca un corte.
- Créditos obligatorios en el final del juego y en la descripción de los tráilers.

## 5. Puntos de control

- Hay 4: después del apagón, la rectoría, la vuelta al 4°B y el pasillo del piso 3.
- Si el Observador atrapa a Mateo, se vuelve al último punto de control, no al inicio del capítulo.

## Ideas para después (no entran sin aprobación)
- Pisos 1 y 2 abiertos (capítulo 2).
- Golosa, jacarandá y el viento que trae un recuerdo.

## 6. Arquitectura: Unreal para las escenas con personas, Unity para el colegio (03-nov-2026, decisión de Henry)

- **El prólogo y el final corren en Unreal, en tiempo real,** con MetaHumans (Mateo, de la plantilla "Mateo"; Pa, de la plantilla "Jorge"). El carro y el hospital son hiperrealistas, con Megascans o Fab y Blender.
- **El colegio sigue en Unity.** Ningún personaje humano aparece ahí.
- **El paso de uno a otro:**
  1. «Con el prólogo» en el menú de Unity abre el prólogo de Unreal.
  2. Al terminar el choque, el prólogo vuelve a abrir Unity directo al despertar en el 4°B.
  3. Al entrar al aula de música, Unity abre el final de Unreal.
  4. El final termina en los créditos y vuelve al menú de Unity.
- **Respirar en Unreal es la misma mecánica que en Unity:** mantener Q, el círculo que crece y se encoge, y la voz de Pa.
- **Proyecto:** C++ `Documents\EstanDentroUE` (sin espacios en la ruta), igual que el de Filoxenia (`Documents\FiloxeniaMH`). Los personajes se crean en FiloxeniaMH, en `/Game/EstanDentro/`, y se migran.
- **Poses con Control Rig:** las manos van por objetivo (al volante o a la cama). Nada de girar huesos a mano.
- **Videos** (solo para los tráilers): 1440p.
- **Final nuevo:**
  1. El aula de música (Pa cantando) termina en blanco.
  2. Mateo despierta en el hospital real: luz de día y la imagen desenfocada.
  3. Hace ruido, Pa se despierta en la silla, lo ve y se levanta.
  4. Respiran juntos con Q. Créditos.

## 7. Final del capítulo 1 y paso al capítulo 2 (03-nov-2026, aprobado por Henry: «me encanta»)

1. **Aula de música (Unity):** Pa canta y el aula **se deshace de arriba hacia abajo**: el techo, las paredes, el tablero, los pupitres y el piso se quiebran en pedazos que caen y se vuelven polvo y luz. El borde de la línea brilla como papel que se quema. **Nunca un fundido blanco.** Detrás de los pedazos se asoma el hospital, borroso y con luz de día.
2. **Hospital (Unreal):** la primera imagen es la misma que la última de Unity. Los últimos pedazos terminan de caer y se enfoca la vista de Mateo: el monitor y Pa dormido en la silla.
3. Mateo, débil: «¿…Pa?». Pa se despierta, lo ve, se levanta feliz y le toma la mano: «Respira conmigo, mijo». Respiran juntos con Q.
4. **Casi despertar:** el monitor se acelera, el hospital se agrieta con los garabatos de la Pesadilla y Mateo es arrastrado de vuelta al colegio.
5. «Algo no quiere que despiertes». **Capítulo 2.**

El capítulo 2 arranca desde ahí: Mateo sabe que Pa está vivo y esperándolo.
- **Paso 4 con efecto de "agujero negro" (Henry 03-nov):** la imagen se **estira hacia el centro**, como la espaguetización de un agujero negro; no es un zoom.
  - La visión de Mateo se cierra en túnel, los colores se apagan y se separan, y todo tiembla con el latido.
  - Pa se estira y se aleja: «¡Mateo, quédate!».
  - En el centro crece un punto oscuro con los garabatos de la Pesadilla girando, hasta que se lo traga todo. Negro, pitido largo y «Capítulo 2».
  - En Unreal es un material de posproceso (distorsión radial, túnel, aberración y núcleo oscuro) con una sola curva en la secuencia.

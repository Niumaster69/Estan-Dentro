# Están Dentro: arranque de la próxima sesión (escrito el 03-nov-2026, antes de apagar)

> **Leer SOLO esto al empezar.** No releer HECHO.md ni el código completo. Las decisiones están en `GUION_MAESTRO.md`
> (la única fuente de verdad; leer solo la sección que se necesite).

## Dónde quedó todo

| Qué | Dónde | Estado |
|---|---|---|
| Juego (colegio) | `03_Juego_Unity\EstanDentro`, rama `mejoras/remaster-capitulo1`, commit `ab4195f` | Todo guardado. Autoprueba: 0 fallas |
| Ejecutable | `06_Builds\Remaster\EstanDentro.exe` | Compilado con la lógica nueva |
| Unreal (personajes) | `C:\Users\henry\Documents\EstanDentroUE` (proyecto APARTE de Filoxenia) | Mateo2 y Pa armados (MetaHuman) |
| Música libre | `04_Audio\musica_libre` (+ `CREDITOS.txt`) y `Assets\Resources\Musica` | En uso |
| Guion y decisiones | `01_Documentacion\GUION_MAESTRO.md` §1–§7 | Aprobado por Henry |

## Pendiente, en orden

1. **Pa más delgado:** en Unreal, abrir `EstanDentro/Pa/MHC_Pa`, pulsar **"Eliminar rig"**, Ctrl+S (lo hace Henry en 10 s).
   Después correr `Scripts/ajustes2.py` (pone 1,70 m, cintura 86 cm, grasa 0,12 y vuelve a armar).
   Con esqueleto puesto, Unreal ignora el cambio de cuerpo, y no hay función de Python para quitar el esqueleto.
2. **Revisar las fotos** en `EstanDentroUE\Saved\Screenshots\WindowsEditor\` (Mateo2_* y Pa_*). Henry dijo «dejémoslo así» con
   la cara de Mateo2: no ajustar más la cara.
3. **Efecto «deshacerse» en Unity** (aula de música, GUION_MAESTRO §7.1): pase de pantalla completa nuevo. Una línea baja por
   la imagen y lo de arriba se parte en fragmentos que caen y se vuelven polvo y luz; detrás se ve el hospital borroso.
   Nada de fundido blanco.
4. **Escena del hospital en Unreal** (§7.2–7.5): cuarto realista, luz de día, cámara en los ojos de Mateo con desenfoque.
   Pa dormido → despierta → se levanta (Control Rig, manos por IK). Respirar con Q encima.
   Al final, el efecto **agujero negro** (posproceso: estirar hacia el centro, túnel, aberración y núcleo con garabatos).
5. **Escena del carro en Unreal** (prólogo jugable): Pa con las manos en el volante (IK), lluvia y choque.
6. **Integración:** «Con el prólogo» en Unity abre Unreal; al chocar, Unreal vuelve a abrir Unity en el 4°B; el aula de
   música abre el final de Unreal; el final vuelve al menú.
7. **Tráilers de Steam** (`GUIA_TRAILERS.md`), después de las escenas. Videos en 1440p. El plugin de Remotion ya está instalado.

## Trucos que funcionan (no volver a descubrirlos)

- **Unreal abierto + scripts por control remoto** (sin reabrir):
  `"C:/Program Files/Epic Games/UE_5.7/Engine/Binaries/ThirdParty/Python3/Win64/python.exe" C:/Users/henry/Documents/EstanDentroUE/Scripts/ue.py archivo.py`
  (puerto 6767). Para lanzar con script: `UnrealEditor.exe <uproject> -ExecCmds="py <ruta sin espacios>" -unattended`.
- **APIs de MetaHuman ya encontradas:**
  - Cara: `get_face_landmarks` / `translate_face_landmarks` + `commit_face_state`; 85 puntos (mentón 8 y 12; mandíbula 46, 68, 81 y 82).
  - Piel: `skin_settings.skin` (u, v, `face_texture_index`).
  - Pelo: `internal_collection.try_add_item_from_wardrobe_item("Hair", WI)` + `default_instance.set_single_slot_selection`.
    Peinados en `/MetaHumanCharacter/Optional/Grooms/Bindings/Hair/WI_Hair_S_*`.
- **Unity por línea de comandos:**
  - compilar: `-executeMethod EstanDentro.EditorColegio.CompilarColegio.CompilarBatch -salida <exe>`;
  - prueba de toda la ruta: `<exe> -autoprueba <carpeta>`;
  - luz horneada: `EstanDentro.EditorColegio.LuzHorneada.Batch`;
  - hospital y limpieza: `EstanDentro.EditorMejoras.HospitalReal.Batch`.
- **Memoria:** el archivo de paginación es de solo 2 GB. Si Unreal se corta, subirlo a 16–32 GB (lo hace Henry).
- Para revisar imágenes, **juntarlas en una sola hoja con ffmpeg** (`xstack`) antes de leerlas: 1 imagen en vez de 10.

## Cómo ahorrar tokens (lecciones de esta sesión)

1. **Empezar leyendo solo este archivo**, no `HECHO.md` ni el código entero.
2. **Una tarea por sesión** (por ejemplo, «escena del hospital en Unreal»), y hacer `/compact` al cambiar de tema.
3. **No pedir capturas de pantalla seguidas.** Usar `autoprueba` o `fotos_personajes.py`, que guardan imágenes, y verlas juntas en una hoja.
4. **Para buscar en mucho código, un agente Explore** con una pregunta precisa; el resultado vuelve resumido.
5. **Compilar y probar en segundo plano** (son minutos) y no revisar mientras corre.
6. **No investigar en la web lo que ya está en `Documentacion/`** (curva de tensión, tráilers, MetaHuman de Filoxenia).
7. Las tareas largas de Unreal o Unity, de una vez con un script que termine solo y deje un `.txt` con el resultado.
8. **Modelo (consultado a KeR, 03-nov):** KeR trabaja con **Sonnet** por defecto (`"model": "sonnet"` en su `settings.json`); TAMAL
   tiene **Opus**. Para el trabajo de todos los días usar `/model sonnet`, y Opus solo para decisiones difíciles (guion,
   arquitectura, errores raros). Henry decide si se cambia el modelo por defecto de TAMAL.

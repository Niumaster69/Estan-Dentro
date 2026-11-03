using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using EstanDentro.Breathing;
using EstanDentro.Network;

namespace EstanDentro.UI
{
    public partial class SettingsOverlay
    {
        // ====================================================
        // PERFIL TAB — Cuenta + Estadisticas + Historial
        // (logica similar a ProfileOverlay pero embebida en el panel)
        // ====================================================

        private void BuildPerfilContent()
        {
            // Container que se activa/desactiva con SwitchTab(Perfil).
            var contGo = new GameObject("PerfilContent", typeof(RectTransform));
            perfilContent = contGo;
            var contRT = contGo.GetComponent<RectTransform>();
            contRT.SetParent(panel, false);
            contRT.anchorMin = Vector2.zero;
            contRT.anchorMax = Vector2.one;
            contRT.offsetMin = Vector2.zero;
            contRT.offsetMax = Vector2.zero;
            contGo.SetActive(false);

            Color accent = sliderFillColor;
            Color labelC = labelColor;
            Color textC = textColor;

            // Margen izquierdo unificado: TODOS los elementos left-aligned tienen su LEFT EDGE en este X.
            // anchoredPos.x del rect = LEFT_MARGIN + sizeDelta.x / 2 (porque pivot 0.5 centra).
            const float LEFT_MARGIN = -460f;
            const float CONTENT_WIDTH = 920f;

            // ----- TU CUENTA -----
            var secCuenta = MakeText(contRT, "Sec_Cuenta", "TU CUENTA", 22, FontStyle.Bold, accent,
                new Vector2(LEFT_MARGIN + 180f, 170f), new Vector2(360f, 30f));
            secCuenta.alignment = TextAnchor.MiddleLeft;

            var lblNombre = MakeText(contRT, "LblNombre", "Nombre:", 18, FontStyle.Normal, labelC,
                new Vector2(LEFT_MARGIN + 50f, 120f), new Vector2(100f, 30f));
            lblNombre.alignment = TextAnchor.MiddleLeft;

            // InputField del nombre — left edge justo despues de "Nombre:" + 20px de gap.
            // "Nombre:" ocupa LEFT_MARGIN..LEFT_MARGIN+100 = -460..-360. Input desde -340.
            var inputGo = new GameObject("NombresInput", typeof(RectTransform));
            var inputRT = inputGo.GetComponent<RectTransform>();
            inputRT.SetParent(contRT, false);
            inputRT.anchorMin = inputRT.anchorMax = new Vector2(0.5f, 0.5f);
            inputRT.pivot = new Vector2(0.5f, 0.5f);
            inputRT.sizeDelta = new Vector2(380f, 38f);
            inputRT.anchoredPosition = new Vector2(-150f, 120f); // left edge en -340
            var inputBg = inputGo.AddComponent<Image>();
            inputBg.color = new Color(0.12f, 0.10f, 0.10f, 0.9f);
            ApplyRounded(inputBg);

            var textChildGo = new GameObject("Text", typeof(RectTransform));
            var textChildRT = textChildGo.GetComponent<RectTransform>();
            textChildRT.SetParent(inputRT, false);
            textChildRT.anchorMin = Vector2.zero; textChildRT.anchorMax = Vector2.one;
            textChildRT.offsetMin = new Vector2(10f, 4f); textChildRT.offsetMax = new Vector2(-10f, -4f);
            var textChild = textChildGo.AddComponent<Text>();
            textChild.font = GetDefaultFont();
            textChild.fontSize = 18;
            textChild.color = textC;
            textChild.alignment = TextAnchor.MiddleLeft;
            textChild.supportRichText = false;

            var phGo = new GameObject("Placeholder", typeof(RectTransform));
            var phRT = phGo.GetComponent<RectTransform>();
            phRT.SetParent(inputRT, false);
            phRT.anchorMin = Vector2.zero; phRT.anchorMax = Vector2.one;
            phRT.offsetMin = new Vector2(10f, 4f); phRT.offsetMax = new Vector2(-10f, -4f);
            var ph = phGo.AddComponent<Text>();
            ph.font = GetDefaultFont();
            ph.fontSize = 18;
            ph.color = new Color(textC.r, textC.g, textC.b, 0.4f);
            ph.alignment = TextAnchor.MiddleLeft;
            ph.text = "tu nombre";

            perfilNombresInput = inputGo.AddComponent<InputField>();
            perfilNombresInput.targetGraphic = inputBg;
            perfilNombresInput.textComponent = textChild;
            perfilNombresInput.placeholder = ph;
            perfilNombresInput.characterLimit = 50;
            perfilNombresInput.lineType = InputField.LineType.SingleLine;
            perfilNombresInput.interactable = false;

            // Boton Editar / Guardar — left edge justo despues del input + 20px gap.
            // Input ocupa -340..+40. Boton desde +60. Boton 140 wide -> center +130.
            perfilEditButton = MakePerfilButton(contRT, "BtnEdit", "Editar",
                new Vector2(130f, 120f), new Vector2(140f, 40f), OnPerfilEditClicked, out perfilEditButtonLabel);

            // ----- ESTADISTICAS -----
            var secStats = MakeText(contRT, "Sec_Stats", "ESTADISTICAS", 22, FontStyle.Bold, accent,
                new Vector2(LEFT_MARGIN + 180f, 70f), new Vector2(360f, 30f));
            secStats.alignment = TextAnchor.MiddleLeft;

            // Stats text con left edge alineado al margen izquierdo.
            perfilStatsText = MakeText(contRT, "StatsText", "", 18, FontStyle.Normal, textC,
                new Vector2(LEFT_MARGIN + CONTENT_WIDTH * 0.5f, 15f), new Vector2(CONTENT_WIDTH, 80f));
            perfilStatsText.alignment = TextAnchor.UpperLeft;
            perfilStatsText.supportRichText = true;

            // ----- HISTORIAL DE PARTIDAS -----
            var secHist = MakeText(contRT, "Sec_Hist", "HISTORIAL DE PARTIDAS", 22, FontStyle.Bold, accent,
                new Vector2(LEFT_MARGIN + 250f, -90f), new Vector2(500f, 30f));
            secHist.alignment = TextAnchor.MiddleLeft;

            // Header de columnas alineado al margen izquierdo, mismo ancho que la scroll.
            var headerCols = MakeText(contRT, "HistHeader",
                "<b>#</b>      <b>Fecha</b>                  <b>Estado</b>           <b>Tiempo</b>     <b>Logros</b>",
                13, FontStyle.Normal, labelC,
                new Vector2(LEFT_MARGIN + CONTENT_WIDTH * 0.5f, -125f), new Vector2(CONTENT_WIDTH, 22f));
            headerCols.alignment = TextAnchor.MiddleLeft;
            headerCols.supportRichText = true;

            // ScrollRect del historial — mismo ancho que el header, alineado al margen.
            var scrollGo = new GameObject("HistoryScroll", typeof(RectTransform));
            var scrollRT = scrollGo.GetComponent<RectTransform>();
            scrollRT.SetParent(contRT, false);
            scrollRT.anchorMin = scrollRT.anchorMax = new Vector2(0.5f, 0.5f);
            scrollRT.pivot = new Vector2(0.5f, 0.5f);
            scrollRT.sizeDelta = new Vector2(CONTENT_WIDTH, 110f);
            scrollRT.anchoredPosition = new Vector2(LEFT_MARGIN + CONTENT_WIDTH * 0.5f, -195f);
            var scrollImg = scrollGo.AddComponent<Image>();
            scrollImg.color = new Color(0f, 0f, 0f, 0.25f);
            ApplyRounded(scrollImg);

            var scroll = scrollGo.AddComponent<ScrollRect>();
            scroll.horizontal = false;

            var viewportGo = new GameObject("Viewport", typeof(RectTransform));
            var viewportRT = viewportGo.GetComponent<RectTransform>();
            viewportRT.SetParent(scrollRT, false);
            viewportRT.anchorMin = Vector2.zero; viewportRT.anchorMax = Vector2.one;
            viewportRT.offsetMin = Vector2.zero; viewportRT.offsetMax = Vector2.zero;
            var vpImg = viewportGo.AddComponent<Image>();
            vpImg.color = new Color(0, 0, 0, 0);
            var mask = viewportGo.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            var cGo = new GameObject("Content", typeof(RectTransform));
            perfilHistoryContent = cGo.GetComponent<RectTransform>();
            perfilHistoryContent.SetParent(viewportRT, false);
            perfilHistoryContent.anchorMin = new Vector2(0f, 1f);
            perfilHistoryContent.anchorMax = new Vector2(1f, 1f);
            perfilHistoryContent.pivot = new Vector2(0.5f, 1f);
            perfilHistoryContent.sizeDelta = Vector2.zero;
            perfilHistoryContent.anchoredPosition = Vector2.zero;
            var vlg = cGo.AddComponent<VerticalLayoutGroup>();
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.spacing = 0f;
            vlg.padding = new RectOffset(8, 8, 4, 4);
            var fitter = cGo.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewportRT;
            scroll.content = perfilHistoryContent;

            perfilHistoryEmptyText = MakeText(scrollRT, "Empty", "", 16, FontStyle.Italic,
                new Color(textC.r, textC.g, textC.b, 0.6f),
                new Vector2(0f, 0f), new Vector2(CONTENT_WIDTH - 40f, 28f));

            // ----- Status text (debajo del scroll, alineado al margen) -----
            perfilStatusText = MakeText(contRT, "Status", "", 14, FontStyle.Italic,
                new Color(accent.r, accent.g, accent.b, 0.85f),
                new Vector2(LEFT_MARGIN + CONTENT_WIDTH * 0.5f, -265f), new Vector2(CONTENT_WIDTH, 22f));
            perfilStatusText.alignment = TextAnchor.MiddleLeft;
        }

        private Button MakePerfilButton(Transform parent, string name, string label, Vector2 pos, Vector2 size,
            Action onClick, out Text labelTextOut)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            var img = go.AddComponent<Image>();
            img.color = buttonNormalColor;
            ApplyRounded(img);
            var btn = go.AddComponent<Button>();
            var c = btn.colors;
            c.normalColor = buttonNormalColor;
            c.highlightedColor = buttonHoverColor;
            c.pressedColor = buttonPressedColor;
            c.selectedColor = buttonHoverColor;
            c.fadeDuration = 0.1f;
            btn.colors = c;
            btn.onClick.AddListener(() => onClick?.Invoke());

            var lblGo = new GameObject("Lbl", typeof(RectTransform));
            var lblRT = lblGo.GetComponent<RectTransform>();
            lblRT.SetParent(go.transform, false);
            lblRT.anchorMin = Vector2.zero; lblRT.anchorMax = Vector2.one;
            lblRT.offsetMin = Vector2.zero; lblRT.offsetMax = Vector2.zero;
            labelTextOut = lblGo.AddComponent<Text>();
            labelTextOut.font = GetDefaultFont();
            labelTextOut.text = label;
            labelTextOut.alignment = TextAnchor.MiddleCenter;
            labelTextOut.fontSize = 16;
            labelTextOut.fontStyle = FontStyle.Bold;
            labelTextOut.color = textColor;
            labelTextOut.raycastTarget = false;
            return btn;
        }

        private void ResetPerfilUiState()
        {
            perfilEditing = false;
            EndPerfilEditMode();
            if (perfilStatsText != null) perfilStatsText.text = "";
            if (perfilHistoryEmptyText != null) {
                perfilHistoryEmptyText.gameObject.SetActive(true);
                perfilHistoryEmptyText.text = "Cargando...";
            }
            ClearPerfilHistoryRows();
            SetPerfilStatus("");
            perfilCurrentJugador = null;
            perfilCurrentPartidas = null;
            perfilCurrentLogroXPartida = null;
            perfilHadAnyError = false;
            perfilPendingApiCalls = 0;
        }

        private void LoadPerfilDataFromApi()
        {
            if (!GameSession.IsOnline)
            {
                SetPerfilStatus("Modo offline. No hay conexion a la API.");
                if (perfilHistoryEmptyText != null) perfilHistoryEmptyText.text = "Sin datos.";
                if (perfilNombresInput != null) {
                    perfilNombresInput.text = GameSession.CurrentNombres;
                    perfilNombresInput.interactable = false;
                }
                if (perfilEditButton != null) perfilEditButton.interactable = false;
                return;
            }

            if (perfilNombresInput != null) perfilNombresInput.interactable = false;
            if (perfilEditButton != null) perfilEditButton.interactable = true;

            perfilPendingApiCalls = 3;

            ApiClient.Instance.GetJugador(GameSession.CurrentJugadorId,
                j => { perfilCurrentJugador = j; OnPerfilApiCallDone(); },
                err => { perfilHadAnyError = true; Debug.LogWarning($"[Perfil] GetJugador err: {err}"); OnPerfilApiCallDone(); });

            ApiClient.Instance.GetAllPartidas(
                arr => { perfilCurrentPartidas = arr; OnPerfilApiCallDone(); },
                err => { perfilHadAnyError = true; Debug.LogWarning($"[Perfil] GetAllPartidas err: {err}"); OnPerfilApiCallDone(); });

            ApiClient.Instance.GetAllLogroXPartida(
                arr => { perfilCurrentLogroXPartida = arr; OnPerfilApiCallDone(); },
                err => { perfilHadAnyError = true; Debug.LogWarning($"[Perfil] GetAllLogroXPartida err: {err}"); OnPerfilApiCallDone(); });
        }

        private void OnPerfilApiCallDone()
        {
            perfilPendingApiCalls--;
            if (perfilPendingApiCalls > 0) return;

            if (perfilHadAnyError && perfilCurrentJugador == null)
            {
                SetPerfilStatus("No se pudo cargar el perfil. Reintenta mas tarde.");
                if (perfilHistoryEmptyText != null) perfilHistoryEmptyText.text = "Sin datos.";
                if (perfilEditButton != null) perfilEditButton.interactable = false;
                return;
            }

            string nombres = perfilCurrentJugador != null ? perfilCurrentJugador.nombres : GameSession.CurrentNombres;
            if (perfilNombresInput != null) {
                perfilNombresInput.text = nombres ?? "";
                perfilNombresOriginal = perfilNombresInput.text;
            }

            var misPartidas = PerfilFilterPartidasMias();
            var misLogroXPartida = PerfilFilterLogroXPartidaMios(misPartidas);

            int jugadas = misPartidas.Count;
            int completadas = PerfilCountCompletadas(misPartidas);
            var distinctLogros = new HashSet<int>();
            foreach (var lp in misLogroXPartida) distinctLogros.Add(lp.idLogro);
            int totalCatalogo = GameSession.LogroIdByCodigo.Count;
            int puntosTotales = PerfilSumarPuntos(distinctLogros);

            if (perfilStatsText != null)
                perfilStatsText.text =
                    $"<b>Partidas jugadas:</b> {jugadas}      " +
                    $"<b>Completadas:</b> {completadas}\n" +
                    $"<b>Logros:</b> {distinctLogros.Count} / {totalCatalogo}      " +
                    $"<b>Puntos:</b> {puntosTotales}";

            ClearPerfilHistoryRows();
            if (misPartidas.Count == 0)
            {
                if (perfilHistoryEmptyText != null) {
                    perfilHistoryEmptyText.gameObject.SetActive(true);
                    perfilHistoryEmptyText.text = "Aun no jugaste ninguna partida.";
                }
            }
            else
            {
                if (perfilHistoryEmptyText != null) perfilHistoryEmptyText.gameObject.SetActive(false);
                misPartidas.Sort((a, b) => string.Compare(b.fechaInicio, a.fechaInicio, StringComparison.Ordinal));
                int limit = Mathf.Min(misPartidas.Count, 20);
                for (int i = 0; i < limit; i++)
                {
                    var p = misPartidas[i];
                    int logrosDePartida = PerfilCountLogrosDeUnaPartida(p.idPartida, misLogroXPartida);
                    BuildPerfilHistoryRow(i, p, logrosDePartida);
                }
            }

            SetPerfilStatus(perfilHadAnyError ? "Algunos datos no cargaron. Resultados parciales." : "");
        }

        private List<PartidaDto> PerfilFilterPartidasMias()
        {
            var list = new List<PartidaDto>();
            if (perfilCurrentPartidas == null) return list;
            int mio = GameSession.CurrentJugadorId;
            foreach (var p in perfilCurrentPartidas)
                if (p.idJugador == mio) list.Add(p);
            return list;
        }

        private List<LogroXPartidaDto> PerfilFilterLogroXPartidaMios(List<PartidaDto> misPartidas)
        {
            var ids = new HashSet<int>();
            foreach (var p in misPartidas) ids.Add(p.idPartida);
            var list = new List<LogroXPartidaDto>();
            if (perfilCurrentLogroXPartida == null) return list;
            foreach (var lp in perfilCurrentLogroXPartida)
                if (ids.Contains(lp.idPartida)) list.Add(lp);
            return list;
        }

        private static int PerfilCountCompletadas(List<PartidaDto> partidas)
        {
            int n = 0;
            foreach (var p in partidas) if (p.estado == 1) n++;
            return n;
        }

        private static int PerfilCountLogrosDeUnaPartida(int idPartida, List<LogroXPartidaDto> logroxpartida)
        {
            int n = 0;
            foreach (var lp in logroxpartida) if (lp.idPartida == idPartida) n++;
            return n;
        }

        private static int PerfilSumarPuntos(HashSet<int> idsLogros)
        {
            int total = 0;
            foreach (var id in idsLogros)
                if (GameSession.LogroByIdCache.TryGetValue(id, out var l)) total += l.puntos;
            return total;
        }

        private void OnPerfilEditClicked()
        {
            if (!perfilEditing) BeginPerfilEditMode();
            else SavePerfilEdit();
        }

        private void BeginPerfilEditMode()
        {
            if (perfilCurrentJugador == null) return;
            perfilEditing = true;
            perfilNombresOriginal = perfilNombresInput.text;
            perfilNombresInput.interactable = true;
            EventSystem.current?.SetSelectedGameObject(perfilNombresInput.gameObject);
            if (perfilEditButtonLabel != null) perfilEditButtonLabel.text = "Guardar";
        }

        private void EndPerfilEditMode()
        {
            perfilEditing = false;
            if (perfilNombresInput != null) perfilNombresInput.interactable = false;
            if (perfilEditButtonLabel != null) perfilEditButtonLabel.text = "Editar";
        }

        private void SavePerfilEdit()
        {
            if (perfilCurrentJugador == null) { EndPerfilEditMode(); return; }
            string nuevo = (perfilNombresInput.text ?? "").Trim();
            if (string.IsNullOrEmpty(nuevo)) { SetPerfilStatus("El nombre no puede estar vacio."); perfilNombresInput.text = perfilNombresOriginal; return; }
            if (nuevo.Length > 50) nuevo = nuevo.Substring(0, 50);
            if (nuevo == perfilNombresOriginal) { EndPerfilEditMode(); return; }

            perfilCurrentJugador.nombres = nuevo;
            perfilEditButton.interactable = false;
            SetPerfilStatus("Guardando...");

            ApiClient.Instance.UpdateJugador(perfilCurrentJugador,
                () =>
                {
                    GameSession.UpdateNombres(nuevo);
                    perfilNombresOriginal = nuevo;
                    EndPerfilEditMode();
                    perfilEditButton.interactable = true;
                    SetPerfilStatus("Guardado.");
                },
                err =>
                {
                    Debug.LogWarning($"[Perfil] UpdateJugador err: {err}");
                    perfilNombresInput.text = perfilNombresOriginal;
                    EndPerfilEditMode();
                    perfilEditButton.interactable = true;
                    SetPerfilStatus("No se pudo guardar el cambio.");
                });
        }

        private void SetPerfilStatus(string msg)
        {
            if (perfilStatusText != null) perfilStatusText.text = msg ?? "";
        }

        private void ClearPerfilHistoryRows()
        {
            if (perfilHistoryContent == null) return;
            for (int i = perfilHistoryContent.childCount - 1; i >= 0; i--)
                Destroy(perfilHistoryContent.GetChild(i).gameObject);
        }

        private void BuildPerfilHistoryRow(int index, PartidaDto p, int logrosCount)
        {
            if (p == null) { Debug.LogWarning($"[Perfil] BuildPerfilHistoryRow: PartidaDto null en index {index}, skip."); return; }
            if (perfilHistoryContent == null) { Debug.LogWarning("[Perfil] BuildPerfilHistoryRow: perfilHistoryContent null."); return; }

            var rowGo = new GameObject("Row_" + index, typeof(RectTransform));
            var rt = rowGo.GetComponent<RectTransform>();
            rt.SetParent(perfilHistoryContent, false);
            var le = rowGo.AddComponent<LayoutElement>();
            le.preferredHeight = 26f;
            var bg = rowGo.AddComponent<Image>();
            bg.color = (index % 2 == 0) ? PERFIL_ROW_EVEN : PERFIL_ROW_ODD;
            bg.raycastTarget = false;

            string fecha = PerfilFormatFecha(p.fechaInicio);
            string estado = PerfilEstadoLabel(p.estado);
            string tiempo = PerfilFormatTiempo(p.tiempoSegundos);
            Color estadoCol = PerfilEstadoColor(p.estado);
            string line = $"<b>#{p.idPartida:D3}</b>   {fecha}   <color=#{ColorUtility.ToHtmlStringRGB(estadoCol)}>{estado,-12}</color>   {tiempo}   {logrosCount} logros";

            var t = rowGo.AddComponent<Text>();
            if (t == null) { Debug.LogWarning("[Perfil] BuildPerfilHistoryRow: AddComponent<Text> retorno null."); Destroy(rowGo); return; }
            var font = GetDefaultFont();
            if (font != null) t.font = font;
            t.fontSize = 14;
            t.color = textColor;
            t.alignment = TextAnchor.MiddleLeft;
            t.supportRichText = true;
            t.raycastTarget = false;
            t.text = line;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
        }

        private static string PerfilFormatFecha(string iso)
        {
            if (string.IsNullOrEmpty(iso)) return "—";
            if (DateTime.TryParse(iso, null, System.Globalization.DateTimeStyles.RoundtripKind, out var dt))
                return dt.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
            return iso;
        }

        private static string PerfilEstadoLabel(byte estado)
            => estado switch { 1 => "Completada", 2 => "Abandonada", _ => "EnCurso" };

        private static Color PerfilEstadoColor(byte estado)
            => estado switch { 1 => PERFIL_COMPLETADA, 2 => PERFIL_ABANDONADA, _ => PERFIL_ENCURSO };

        private static string PerfilFormatTiempo(int segundos)
        {
            int h = segundos / 3600;
            int m = (segundos % 3600) / 60;
            int s = segundos % 60;
            return h > 0 ? $"{h}:{m:D2}:{s:D2}" : $"{m:D2}:{s:D2}";
        }
    }
}

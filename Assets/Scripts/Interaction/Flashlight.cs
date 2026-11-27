using UnityEngine;
using UnityEngine.InputSystem;

namespace EstanDentro.Interaction
{
    [RequireComponent(typeof(Light))]
    public class Flashlight : MonoBehaviour
    {
        [Header("Estado")]
        [SerializeField] private bool startEnabled = false;
        [SerializeField, Tooltip("Si false, la tecla F / Square no hace nada. Por default la linterna esta bloqueada hasta que el jugador la recoge (la lonchera del Acto 1).")]
        private bool unlocked = false;
        [SerializeField, Tooltip("Si esta seteado, la linterna se desbloquea automaticamente cuando este item este en Inventory. Vacio = ignorar (solo desbloquea con Unlock()).")]
        private string requireInventoryItem = "linterna";

        [Header("Visibilidad del modelo")]
        [SerializeField, Tooltip("Si true, esconde los meshes hijos mientras unlocked=false (la linterna aparece en la mano del player solo al recogerla). Asignar manualmente en hideWhileLocked si los meshes no son hijos directos.")]
        private bool hideMeshWhileLocked = true;
        [SerializeField, Tooltip("MeshRenderers a ocultar mientras la linterna no este desbloqueada. Si esta vacio, se buscan automaticamente en hijos.")]
        private Renderer[] hideWhileLocked;

        [Header("Audio")]
        [SerializeField, Tooltip("Click mecanico al prender/apagar. Se reproduce por AudioManager si esta disponible, si no por AudioSource.PlayClipAtPoint.")]
        private AudioClip toggleClip;
        [SerializeField, Range(0f, 1f)] private float toggleVolume = 0.85f;

        [Header("Apariencia (se aplica al Light al iniciar)")]
        [SerializeField] private bool applyDefaultLook = true;
        [SerializeField, Tooltip("HDRP usa lumenes. 1500-3500 es razonable para una linterna.")]
        private float intensityLumens = 2000f;
        [SerializeField, Tooltip("Distancia maxima en metros.")]
        private float range = 10f;
        [SerializeField, Tooltip("Apertura del cono en grados. 35-50 para horror.")]
        private float spotAngle = 50f;
        [SerializeField, Tooltip("Tinte calido. Blanco puro = (1,1,1). Calido linterna = (1, 0.92, 0.78).")]
        private Color tint = new Color(1f, 0.92f, 0.78f);
        [SerializeField] private bool softShadows = true;

        private Light spotLight;
        private bool wasUnlocked;

        [Header("Pilas")]
        [SerializeField, Tooltip("Segundos encendida con un juego de pilas nuevo.")]
        private float duracionPilas = 240f;
        private static float carga = 1f;          // una sola pila: la linterna del colegio y la del ducto son la misma
        public static void PilasNuevas() => carga = 1f;
        private float intensidadBase;
        /// <summary>0..1 cuánto le queda a las pilas.</summary>
        public float Carga => carga;
        public bool Desbloqueada => unlocked;
        public bool Encendida => spotLight != null && spotLight.enabled;

        /// <summary>La linterna que lleva Mateo. Si la escena trae otras (copias viejas), esas no hacen nada:
        /// antes cada una tenía su pila y la barra de la mano mostraba una llena mientras la que alumbra estaba vacía.</summary>
        public static Flashlight Principal { get; private set; }
        public static Flashlight Buscar() => Principal ? Principal : FindAnyObjectByType<Flashlight>();

        private void OnDestroy() { if (Principal == this) Principal = null; }

        // al volver del ducto, la linterna del Mateo del colegio vuelve a ser la que manda
        private void OnEnable()
        {
            if ((!Principal || !Principal.isActiveAndEnabled) && GetComponentInParent<EstanDentro.Player.PlayerController>(true) != null) Principal = this;
        }

        private void Awake()
        {
            if (GetComponentInParent<EstanDentro.Player.PlayerController>(true) != null) Principal = this;
            spotLight = GetComponent<Light>();
            if (applyDefaultLook) ApplyLook();
            intensidadBase = spotLight.intensity;
            spotLight.enabled = startEnabled;

            if (hideMeshWhileLocked && (hideWhileLocked == null || hideWhileLocked.Length == 0))
                hideWhileLocked = GetComponentsInChildren<Renderer>(true);

            ApplyMeshVisibility();
            wasUnlocked = unlocked;
        }

        private void ApplyMeshVisibility()
        {
            if (!hideMeshWhileLocked || hideWhileLocked == null) return;
            foreach (var r in hideWhileLocked)
                if (r != null) r.enabled = unlocked;
        }

        private void ApplyLook()
        {
            spotLight.type = LightType.Spot;
            spotLight.intensity = intensityLumens;
            spotLight.range = range;
            spotLight.spotAngle = spotAngle;
            spotLight.color = tint;
            spotLight.shadows = softShadows ? LightShadows.Soft : LightShadows.Hard;
        }

        private void Update()
        {
            if (Principal != null && Principal != this && Principal.isActiveAndEnabled) { if (spotLight.enabled) spotLight.enabled = false; return; }
            // Auto-unlock cuando el item este en Inventory (no requiere llamada manual a Unlock()).
            if (!unlocked
                && !string.IsNullOrEmpty(requireInventoryItem)
                && Inventory.Inventory.Instance != null
                && Inventory.Inventory.Instance.HasItem(requireInventoryItem))
            {
                unlocked = true;
            }
            // sin la linterna en el inventario (la soltó, o un evento la "desbloqueó" sin tenerla): ni luz ni modelo en la mano
            if (unlocked && !string.IsNullOrEmpty(requireInventoryItem) && Inventory.Inventory.Instance != null
                && !Inventory.Inventory.Instance.HasItem(requireInventoryItem))
            {
                Lock();
                return;
            }

            if (unlocked != wasUnlocked)
            {
                ApplyMeshVisibility();
                wasUnlocked = unlocked;
            }

            if (!unlocked) return;
            GastarPilas();
            // si la guardaron en la mochila mientras alumbraba, se apaga
            var invL = Inventory.Inventory.Instance;
            if (spotLight.enabled && invL != null && invL.HasItem("linterna") && !invL.EstaEnMano("linterna")) SetEnabled(false);
            var kb = Keyboard.current;
            var gp = Gamepad.current;
            bool toggle = (kb != null && kb.fKey.wasPressedThisFrame)
                       || (gp != null && gp.buttonWest.wasPressedThisFrame);
            if (toggle) { EstanDentro.UI.GuiaTeclas.Usada("F"); Toggle(); }
        }

        // Se gastan mientras alumbra; al final titila. Si se acaban y hay pilas en el inventario, Mateo las cambia solo.
        private void GastarPilas()
        {
            NervioPorPilas();
            if (!spotLight.enabled) return;
            carga -= Time.deltaTime / Mathf.Max(1f, duracionPilas);
            if (carga > 0.15f) { spotLight.intensity = intensidadBase; return; }
            if (carga > 0f)
            {
                float t = Time.time * 13f;
                spotLight.intensity = intensidadBase * (0.35f + 0.65f * carga / 0.15f) * (Mathf.PerlinNoise(t, 0.3f) > 0.18f ? 1f : 0.15f);
                return;
            }
            if (!CambiarPilas())
            {
                carga = 0f;
                spotLight.enabled = false; PlayToggleClip();
                EstanDentro.UI.ObjectiveHUD.Notify("Se acabaron las pilas. Necesito otras.", 3f);
            }
        }

        // con poca pila el miedo sube (Henry: "si no tiene mucha batería, la barra de estrés sube"); sin pilas, más.
        // Nunca pasa del 60 %: la pila sola no mata.
        private void NervioPorPilas()
        {
            var st = EstanDentro.Stress.StressSystem.Instance;
            if (!unlocked || st == null || st.Normalized >= 0.6f) return;
            var inv = Inventory.Inventory.Instance;
            bool hayRepuesto = inv != null && inv.HasItem("baterias");
            float ritmo = carga <= 0f && !hayRepuesto ? 0.6f : (spotLight.enabled && carga < 0.25f ? 0.35f : 0f);
            if (ritmo > 0f) st.AddSilencioso(ritmo * Time.deltaTime);
        }

        private bool CambiarPilas()
        {
            var inv = Inventory.Inventory.Instance;
            if (inv == null || !inv.HasItem("baterias")) return false;
            inv.RemoveItem("baterias");
            carga = 1f; spotLight.intensity = intensidadBase;
            var it = inv.Buscar("baterias");
            EstanDentro.UI.ObjectiveHUD.Notify("Cambio las pilas.", 3f);
            return true;
        }

        public void Toggle()
        {
            if (!spotLight.enabled && carga <= 0f && !CambiarPilas())
            {
                EstanDentro.UI.ObjectiveHUD.Notify("No tiene pilas.", 2f);
                return;
            }
            // para prender la linterna tiene que estar en la mano: si está en la mochila, Mateo la saca sola
            var inv = Inventory.Inventory.Instance;
            if (!spotLight.enabled && inv != null && inv.HasItem("linterna") && !inv.Usar("linterna")) return;
            spotLight.enabled = !spotLight.enabled;
            PlayToggleClip();
        }
        public void SetEnabled(bool e)
        {
            if (spotLight.enabled != e) { spotLight.enabled = e; PlayToggleClip(); }
            else spotLight.enabled = e;
        }
        public void Unlock() { unlocked = true; ApplyMeshVisibility(); wasUnlocked = true; }
        public void Lock() { unlocked = false; if (spotLight.enabled) { spotLight.enabled = false; PlayToggleClip(); } ApplyMeshVisibility(); wasUnlocked = false; }

        private void PlayToggleClip()
        {
            if (toggleClip == null) return;
            var am = EstanDentro.Audio.AudioManager.Instance;
            if (am != null) am.PlaySFX(toggleClip, toggleVolume);
            else AudioSource.PlayClipAtPoint(toggleClip, transform.position, toggleVolume);
        }

        public bool IsUnlocked => unlocked;
        public bool IsOn => spotLight.enabled;
    }
}

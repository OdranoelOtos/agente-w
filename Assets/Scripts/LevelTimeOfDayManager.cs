using UnityEngine;

/// <summary>
/// Gestiona la ambientación urbana y la transición entre Día, Tarde y Noche según el nivel.
/// Proporciona efecto de paralaje (parallax) sincronizado con la cámara.
/// </summary>
public class LevelTimeOfDayManager : MonoBehaviour {
    public enum TimeOfDay {
        Day,
        Sunset,
        Night
    }

    [Header("Configuración del Nivel")]
    public TimeOfDay currentTimeOfDay = TimeOfDay.Day;

    [Header("Texturas de Ciudad")]
    [SerializeField] private SpriteRenderer backgroundRenderer;
    [SerializeField] private Sprite dayBackground;
    [SerializeField] private Sprite sunsetBackground;
    [SerializeField] private Sprite nightBackground;

    [Header("Paralaje (Parallax)")]
    [SerializeField] private Transform cameraTransform;
    [Range(0f, 1f)]
    [SerializeField] private float parallaxFactor = 0.35f;

    private Vector3 lastCameraPosition;

    void Start() {
        if (cameraTransform == null && Camera.main != null) {
            cameraTransform = Camera.main.transform;
        }
        if (cameraTransform != null) {
            lastCameraPosition = cameraTransform.position;
        }
        ApplyTimeOfDay(currentTimeOfDay);
    }

    void LateUpdate() {
        if (cameraTransform == null) return;

        // Movimiento de paralaje horizontal
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxFactor, 0, 0);
        lastCameraPosition = cameraTransform.position;
    }

    /// <summary>
    /// Cambia el ambiente de la ciudad según el nivel o tiempo indicado.
    /// </summary>
    public void ApplyTimeOfDay(TimeOfDay time) {
        currentTimeOfDay = time;
        if (backgroundRenderer == null) return;

        switch (time) {
            case TimeOfDay.Day:
                if (dayBackground != null) backgroundRenderer.sprite = dayBackground;
                break;
            case TimeOfDay.Sunset:
                if (sunsetBackground != null) backgroundRenderer.sprite = sunsetBackground;
                break;
            case TimeOfDay.Night:
                if (nightBackground != null) backgroundRenderer.sprite = nightBackground;
                break;
        }
    }

    /// <summary>
    /// Método rápido para cambiar por número de nivel (1: Día, 2: Tarde, 3: Noche)
    /// </summary>
    public void SetByLevelNumber(int level) {
        if (level == 1) ApplyTimeOfDay(TimeOfDay.Day);
        else if (level == 2) ApplyTimeOfDay(TimeOfDay.Sunset);
        else if (level >= 3) ApplyTimeOfDay(TimeOfDay.Night);
    }
}

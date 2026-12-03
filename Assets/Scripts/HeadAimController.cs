using UnityEngine;

/// <summary>
/// Controla la rotación procedural de la cabeza y las expresiones faciales del Agente W.
/// Cumple con el requisito de orientar la cabeza hacia la dirección del golpe y alternar expresiones.
/// </summary>
public class HeadAimController : MonoBehaviour {
    [Header("Referencias de Huesos")]
    [SerializeField] private Transform headBone;
    [SerializeField] private SpriteRenderer faceRenderer;

    [Header("Expresiones Faciales")]
    [SerializeField] private Sprite exprNeutral;
    [SerializeField] private Sprite exprAttack;
    [SerializeField] private Sprite exprHurt;
    [SerializeField] private Sprite exprWin;

    [Header("Configuración de Rotación")]
    [SerializeField] private float maxRotationAngle = 35f;
    [SerializeField] private float rotationSpeed = 12f;

    private float targetAngle = 0f;
    private float currentAngle = 0f;

    public enum Expression {
        Neutral,
        Attack,
        Hurt,
        Win
    }

    void Update() {
        // Suavizado del ángulo de la cabeza
        currentAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * rotationSpeed);
        if (headBone != null) {
            headBone.localRotation = Quaternion.Euler(0, 0, currentAngle);
        }
    }

    /// <summary>
    /// Orienta la cabeza hacia una dirección específica (por ejemplo al atacar hacia adelante/arriba/abajo).
    /// </summary>
    public void AimHeadTowards(Vector2 direction) {
        float angle = Mathf.Atan2(direction.y, Mathf.Abs(direction.x)) * Mathf.Rad2Deg;
        targetAngle = Mathf.Clamp(angle, -maxRotationAngle, maxRotationAngle);
    }

    /// <summary>
    /// Vuelve la cabeza a la posición neutra.
    /// </summary>
    public void ResetHead() {
        targetAngle = 0f;
    }

    /// <summary>
    /// Cambia la expresión facial dinámica.
    /// </summary>
    public void SetExpression(Expression expr) {
        if (faceRenderer == null) return;

        switch (expr) {
            case Expression.Attack:
                if (exprAttack != null) faceRenderer.sprite = exprAttack;
                break;
            case Expression.Hurt:
                if (exprHurt != null) faceRenderer.sprite = exprHurt;
                break;
            case Expression.Win:
                if (exprWin != null) faceRenderer.sprite = exprWin;
                break;
            case Expression.Neutral:
            default:
                if (exprNeutral != null) faceRenderer.sprite = exprNeutral;
                break;
        }
    }
}

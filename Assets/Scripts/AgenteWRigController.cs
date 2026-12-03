using UnityEngine;

/// <summary>
/// Controlador de animación esqueletal 2D procedural para el Agente W.
/// Administra brazos/piernas articulados, flexión de abdomen y oblicuos,
/// e integración con el giro de cabeza y expresiones faciales.
/// </summary>
public class AgenteWRigController : MonoBehaviour {
    [Header("Eje Central (Torso y Cabeza)")]
    public Transform pelvis;
    public Transform abdomen;
    public Transform chest;
    public Transform head;

    [Header("Brazo Derecho (Delantero)")]
    public Transform rightUpperArm;
    public Transform rightForearm;
    public Transform rightHand;

    [Header("Brazo Izquierdo (Trasero)")]
    public Transform leftUpperArm;
    public Transform leftForearm;
    public Transform leftHand;

    [Header("Pierna Derecha")]
    public Transform rightThigh;
    public Transform rightShin;
    public Transform rightFoot;

    [Header("Pierna Izquierda")]
    public Transform leftThigh;
    public Transform leftShin;
    public Transform leftFoot;

    [Header("Controlador de Cabeza y Expresiones")]
    public HeadAimController headAim;

    [Header("Parámetros de Animación")]
    public float runCycleSpeed = 10f;
    public float punchSpeed = 18f;

    private float runTimer = 0f;
    private bool isAttacking = false;
    private float attackProgress = 0f;

    public enum State {
        Idle,
        Running,
        Jumping,
        Attacking,
        Crouching
    }

    public State currentState = State.Idle;

    void Update() {
        if (isAttacking) {
            AnimateAttack();
        } else {
            switch (currentState) {
                case State.Running:
                    AnimateRun();
                    break;
                case State.Jumping:
                    AnimateJump();
                    break;
                case State.Crouching:
                    AnimateCrouch();
                    break;
                case State.Idle:
                default:
                    AnimateIdle();
                    break;
            }
        }
    }

    /// <summary>
    /// Animación de reposo con respiración y torsión sutil en abdomen y oblicuos.
    /// </summary>
    void AnimateIdle() {
        float breathe = Mathf.Sin(Time.time * 2.5f);
        
        // Movimiento abdominal y oblicuo sutil al respirar
        if (abdomen != null) {
            abdomen.localRotation = Quaternion.Euler(0, 0, breathe * 2f);
            abdomen.localScale = new Vector3(1f + breathe * 0.02f, 1f - breathe * 0.01f, 1f);
        }
        if (chest != null) {
            chest.localRotation = Quaternion.Euler(0, 0, -breathe * 1.5f);
        }

        // Brazos relajados oscilando levemente
        if (rightUpperArm != null) rightUpperArm.localRotation = Quaternion.Euler(0, 0, 5f + breathe * 3f);
        if (rightForearm != null) rightForearm.localRotation = Quaternion.Euler(0, 0, 10f + breathe * 2f);
        if (leftUpperArm != null) leftUpperArm.localRotation = Quaternion.Euler(0, 0, -5f - breathe * 3f);
        if (leftForearm != null) leftForearm.localRotation = Quaternion.Euler(0, 0, 10f);

        // Piernas en pose firme
        ResetLegsToNeutral();
    }

    /// <summary>
    /// Ciclo de carrera con zancada articulada y torsión de tronco.
    /// </summary>
    void AnimateRun() {
        runTimer += Time.deltaTime * runCycleSpeed;
        float stride = Mathf.Sin(runTimer);
        float strideCos = Mathf.Cos(runTimer);

        // Inclinación hacia adelante del torso y torsión abdominal
        if (abdomen != null) {
            abdomen.localRotation = Quaternion.Euler(0, 0, -8f + stride * 4f);
        }
        if (chest != null) {
            chest.localRotation = Quaternion.Euler(0, 0, -5f - stride * 3f);
        }

        // Pelvis rebote vertical
        if (pelvis != null) {
            pelvis.localPosition = new Vector3(0, Mathf.Abs(stride) * 0.08f, 0);
        }

        // Piernas: oscilación opuesta con flexión de rodilla
        if (rightThigh != null) {
            rightThigh.localRotation = Quaternion.Euler(0, 0, stride * 40f);
            if (rightShin != null) {
                // Se flexiona la rodilla cuando la pierna va hacia atrás
                float knee = stride < 0 ? Mathf.Abs(stride) * 60f : 10f;
                rightShin.localRotation = Quaternion.Euler(0, 0, knee);
            }
        }

        if (leftThigh != null) {
            leftThigh.localRotation = Quaternion.Euler(0, 0, -stride * 40f);
            if (leftShin != null) {
                float knee = stride > 0 ? stride * 60f : 10f;
                leftShin.localRotation = Quaternion.Euler(0, 0, knee);
            }
        }

        // Brazos: balanceo cruzado natural en oposición a las piernas
        if (rightUpperArm != null) rightUpperArm.localRotation = Quaternion.Euler(0, 0, -stride * 35f);
        if (rightForearm != null) rightForearm.localRotation = Quaternion.Euler(0, 0, 25f + Mathf.Abs(stride) * 20f);
        if (leftUpperArm != null) leftUpperArm.localRotation = Quaternion.Euler(0, 0, stride * 35f);
        if (leftForearm != null) leftForearm.localRotation = Quaternion.Euler(0, 0, 25f + Mathf.Abs(stride) * 20f);
    }

    /// <summary>
    /// Animación aérea de salto: piernas flexionadas y brazos equilibrando.
    /// </summary>
    void AnimateJump() {
        if (abdomen != null) abdomen.localRotation = Quaternion.Euler(0, 0, -12f);
        if (chest != null) chest.localRotation = Quaternion.Euler(0, 0, 5f);

        // Piernas recogidas
        if (rightThigh != null) rightThigh.localRotation = Quaternion.Euler(0, 0, 35f);
        if (rightShin != null) rightShin.localRotation = Quaternion.Euler(0, 0, 45f);
        if (leftThigh != null) leftThigh.localRotation = Quaternion.Euler(0, 0, -20f);
        if (leftShin != null) leftShin.localRotation = Quaternion.Euler(0, 0, 50f);

        // Brazos abiertos
        if (rightUpperArm != null) rightUpperArm.localRotation = Quaternion.Euler(0, 0, -40f);
        if (leftUpperArm != null) leftUpperArm.localRotation = Quaternion.Euler(0, 0, 40f);
    }

    /// <summary>
    /// Aterrizaje o agachado en 3 puntos.
    /// </summary>
    void AnimateCrouch() {
        if (pelvis != null) pelvis.localPosition = new Vector3(0, -0.3f, 0);
        if (abdomen != null) abdomen.localRotation = Quaternion.Euler(0, 0, -25f);
        if (chest != null) chest.localRotation = Quaternion.Euler(0, 0, -20f);

        if (rightThigh != null) rightThigh.localRotation = Quaternion.Euler(0, 0, 60f);
        if (rightShin != null) rightShin.localRotation = Quaternion.Euler(0, 0, 80f);
        if (leftThigh != null) leftThigh.localRotation = Quaternion.Euler(0, 0, -30f);
        if (leftShin != null) leftShin.localRotation = Quaternion.Euler(0, 0, 90f);
    }

    /// <summary>
    /// Ejecuta el ataque con torsión violenta del abdomen y extensión de puño.
    /// </summary>
    public void TriggerAttack(Vector2 direction) {
        isAttacking = true;
        attackProgress = 0f;
        if (headAim != null) {
            headAim.AimHeadTowards(direction);
            headAim.SetExpression(HeadAimController.Expression.Attack);
        }
    }

    void AnimateAttack() {
        attackProgress += Time.deltaTime * punchSpeed;

        if (attackProgress < 0.4f) {
            // Fase 1: Carga hacia atrás (torsión de abdomen y oblicuos)
            float t = attackProgress / 0.4f;
            if (abdomen != null) abdomen.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(0, -18f, t));
            if (rightUpperArm != null) rightUpperArm.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(10f, 45f, t));
            if (rightForearm != null) rightForearm.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(20f, 85f, t));
        } else if (attackProgress < 0.75f) {
            // Fase 2: Impacto explosivo (giro hacia adelante y extensión total de brazo)
            float t = (attackProgress - 0.4f) / 0.35f;
            if (abdomen != null) abdomen.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-18f, 25f, t));
            if (chest != null) chest.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(0, 15f, t));
            if (rightUpperArm != null) rightUpperArm.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(45f, -85f, t));
            if (rightForearm != null) rightForearm.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(85f, 5f, t));
        } else if (attackProgress < 1.0f) {
            // Fase 3: Recuperación
            float t = (attackProgress - 0.75f) / 0.25f;
            if (abdomen != null) abdomen.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(25f, 0, t));
            if (chest != null) chest.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(15f, 0, t));
            if (rightUpperArm != null) rightUpperArm.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-85f, 0, t));
            if (rightForearm != null) rightForearm.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(5f, 15f, t));
        } else {
            isAttacking = false;
            if (headAim != null) {
                headAim.ResetHead();
                headAim.SetExpression(HeadAimController.Expression.Neutral);
            }
        }
    }

    void ResetLegsToNeutral() {
        if (pelvis != null) pelvis.localPosition = Vector3.zero;
        if (rightThigh != null) rightThigh.localRotation = Quaternion.identity;
        if (rightShin != null) rightShin.localRotation = Quaternion.identity;
        if (leftThigh != null) leftThigh.localRotation = Quaternion.identity;
        if (leftShin != null) leftShin.localRotation = Quaternion.identity;
    }
}

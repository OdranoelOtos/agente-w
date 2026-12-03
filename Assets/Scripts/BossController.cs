using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Sistema base para los Jefes Finales (Bosses) de cada nivel en Wonder Boy W.
/// Administra fases de combate, barra de vida de jefe, técnicas shinobi y transición de victoria.
/// </summary>
public class BossController : MonoBehaviour {
    [Header("Identidad del Jefe")]
    public string bossName = "Shinobi Master";
    public int levelNumber = 1;

    [Header("Salud y Fases")]
    public float maxHealth = 100f;
    public float currentHealth;
    [SerializeField] private Slider bossHealthBar;
    [SerializeField] private Text bossNameText;

    [Header("Comportamiento y Fases")]
    public enum BossPhase {
        Fase1_CombateSuelo,
        Fase2_EmboscadaHumo,
        Fase3_FuriaFinal
    }
    public BossPhase currentPhase = BossPhase.Fase1_CombateSuelo;

    [Header("Referencias de Combate")]
    [SerializeField] private GameObject smokeBombPrefab;
    [SerializeField] private GameObject shurikenProjectilePrefab;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private AudioSource bossAudio;
    [SerializeField] private AudioClip smokeSfx;
    [SerializeField] private AudioClip strikeSfx;
    [SerializeField] private AudioClip defeatSfx;

    private Transform player;
    private Rigidbody2D rb2d;
    private bool isDefeated = false;
    private float stateTimer = 0f;

    void Start() {
        currentHealth = maxHealth;
        rb2d = GetComponent<Rigidbody2D>();
        GameObject pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj != null) player = pObj.transform;

        if (bossHealthBar != null) {
            bossHealthBar.maxValue = maxHealth;
            bossHealthBar.value = currentHealth;
            bossHealthBar.gameObject.SetActive(true);
        }
        if (bossNameText != null) {
            bossNameText.text = bossName;
        }
    }

    void Update() {
        if (isDefeated || player == null) return;

        stateTimer += Time.deltaTime;

        // Orientar hacia el jugador
        float dir = player.position.x - transform.position.x;
        if (dir > 0.1f) transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        else if (dir < -0.1f) transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);

        switch (currentPhase) {
            case BossPhase.Fase1_CombateSuelo:
                UpdatePhase1();
                break;
            case BossPhase.Fase2_EmboscadaHumo:
                UpdatePhase2();
                break;
            case BossPhase.Fase3_FuriaFinal:
                UpdatePhase3();
                break;
        }
    }

    void UpdatePhase1() {
        // Avance constante hacia el jugador con ataques intermitentes
        if (stateTimer > 2.5f) {
            ExecuteMeleeStrike();
            stateTimer = 0f;
        }
    }

    void UpdatePhase2() {
        // Desaparición y emboscada aérea
        if (stateTimer > 3.0f) {
            TeleportAmbush();
            stateTimer = 0f;
        }
    }

    void UpdatePhase3() {
        // Lanzamiento en abanico de proyectiles y mayor velocidad
        if (stateTimer > 1.8f) {
            LaunchShurikenBarrage();
            stateTimer = 0f;
        }
    }

    public void TakeDamage(float damage) {
        if (isDefeated) return;

        currentHealth -= damage;
        if (bossHealthBar != null) {
            bossHealthBar.value = currentHealth;
        }

        // Transición de fases según el daño
        if (currentHealth <= maxHealth * 0.65f && currentPhase == BossPhase.Fase1_CombateSuelo) {
            currentPhase = BossPhase.Fase2_EmboscadaHumo;
            TriggerSmokeEffect();
        } else if (currentHealth <= maxHealth * 0.30f && currentPhase == BossPhase.Fase2_EmboscadaHumo) {
            currentPhase = BossPhase.Fase3_FuriaFinal;
            TriggerSmokeEffect();
        }

        if (currentHealth <= 0) {
            DefeatBoss();
        }
    }

    void ExecuteMeleeStrike() {
        if (bossAudio != null && strikeSfx != null) bossAudio.PlayOneShot(strikeSfx);
        if (rb2d != null) {
            float dashDir = transform.localScale.x > 0 ? 4f : -4f;
            rb2d.velocity = new Vector2(dashDir, rb2d.velocity.y);
        }
    }

    void TeleportAmbush() {
        TriggerSmokeEffect();
        if (player != null) {
            // Reaparece sobre el jugador
            transform.position = new Vector3(player.position.x - 2f * Mathf.Sign(transform.localScale.x), player.position.y + 2f, 0);
        }
    }

    void LaunchShurikenBarrage() {
        if (shurikenProjectilePrefab != null && attackPoint != null) {
            Instantiate(shurikenProjectilePrefab, attackPoint.position, Quaternion.identity);
        }
    }

    void TriggerSmokeEffect() {
        if (bossAudio != null && smokeSfx != null) bossAudio.PlayOneShot(smokeSfx);
        if (smokeBombPrefab != null) {
            Instantiate(smokeBombPrefab, transform.position, Quaternion.identity);
        }
    }

    void DefeatBoss() {
        isDefeated = true;
        if (bossAudio != null && defeatSfx != null) bossAudio.PlayOneShot(defeatSfx);
        if (bossHealthBar != null) bossHealthBar.gameObject.SetActive(false);

        // Notificar al juego que el nivel fue completado
        GameObject goalObj = GameObject.FindGameObjectWithTag("goal");
        if (goalObj != null) {
            goalObj.SendMessage("OnBossClear", SendMessageOptions.DontRequireReceiver);
        }

        Destroy(gameObject, 2f);
    }

    void OnTriggerEnter2D(Collider2D outro) {
        if (outro.gameObject.tag.Equals("arma")) {
            TakeDamage(15f);
        }
    }
}

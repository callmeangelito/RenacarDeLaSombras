using UnityEngine;
using System.Collections;

public class BolaMagica : MonoBehaviour
{
    public float velocidad = 6f;
    public float vidaMaxima = 3f;   // segundos antes de autodestruirse
    public int daño = 1;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, vidaMaxima); // autodestruye después del tiempo
    }

    void Update()
    {
        rb.linearVelocity = transform.right * velocidad;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Impacta a enemigos
        if (other.CompareTag("Enemigo"))
        {
            Debug.Log("🔥 Bola mágica impactó al enemigo");

            // Si es un EnemigoPortador
            EnemigoPortador enemigo = other.GetComponent<EnemigoPortador>();
            if (enemigo != null)
                enemigo.RecibirDaño(daño);

            // Si es un BossTitan
            BossTitan boss = other.GetComponent<BossTitan>();
            if (boss != null)
                boss.RecibirDaño(daño);

            // Si es un BossIra
            BossIra bossIra = other.GetComponent<BossIra>();
            if (bossIra != null)
                bossIra.RecibirDaño(daño);

            // 🆕 Si es un BossMiedo
            BossMiedo bossMiedo = other.GetComponent<BossMiedo>();
            if (bossMiedo != null)
                bossMiedo.RecibirDaño(daño);

            Desintegrar();
        }

        // Colisión con suelo o límites
        if (other.CompareTag("Suelo") || other.CompareTag("Limite"))
        {
            Desintegrar();
        }
    }

    private void Desintegrar()
    {
        StartCoroutine(Desvanecer());
    }

    private IEnumerator Desvanecer()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color c = sr.color;

        for (float t = 0; t < 1; t += Time.deltaTime * 5f)
        {
            c.a = Mathf.Lerp(1f, 0f, t);
            sr.color = c;
            yield return null;
        }

        Destroy(gameObject);
    }
}

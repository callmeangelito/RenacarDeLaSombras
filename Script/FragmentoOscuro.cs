using UnityEngine;

public class FragmentoOscuro : MonoBehaviour
{
    public float velocidad = 9f;
    public int daño = 1;
    public float tiempoVida = 2.5f;
    public GameObject efectoImpacto;

    void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemigo"))
        {
            col.GetComponent<EnemigoPortador>()?.RecibirDaño(daño);
            Impacto();
        }
        else if (col.CompareTag("OrbeSangre"))
        {
            Impacto();
        }
    }

    void Impacto()
    {
        if (efectoImpacto)
            Instantiate(efectoImpacto, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}

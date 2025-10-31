using UnityEngine;

public class ProyectilBoss : MonoBehaviour
{
    public float velocidad = 5f;
    public int daño = 1;
    public float tiempoVida = 3f;
    private Vector2 direccion;

    void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        transform.Translate(direccion * velocidad * Time.deltaTime);
    }

    public void SetDireccion(Vector2 dir)
    {
        direccion = dir.normalized;
    }

    private void OnTriggerEnter2D(Collider2D collision)
{
    Debug.Log("OrbeTitan impactó con: " + collision.name);

    // Daño a Avian (Player)
    if (collision.CompareTag("Player"))
    {
        ControlVidas vidas = ControlVidas.instancia; // ✅ Busca la instancia global del HUD

        if (vidas != null)
        {
            Debug.Log("💥 Daño recibido por Avian");
            vidas.RestarVida(); // ✅ Ahora sí restará vida
        }
        else
        {
            Debug.LogWarning("⚠️ No se encontró ControlVidas en la escena");
        }

        Destroy(gameObject);
    }

    // Destruir al tocar suelo o pared
    if (collision.CompareTag("Suelo") || collision.CompareTag("Pared"))
    {
        Destroy(gameObject);
    }
}

}

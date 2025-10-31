using UnityEngine;

public class ZonaMuerte : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (ControlVidas.instancia != null)
            {
                ControlVidas.instancia.RestarVida(); // 👈 CAMBIADO
            }

            // Opcional: reposicionar al jugador al inicio
            other.transform.position = new Vector3(0, 0, 0);
        }
    }
}


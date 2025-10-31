using UnityEngine;

public class RecuperarVida : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (ControlVidas.instancia != null && !ControlVidas.instancia.TieneVidasCompletas())
            {
                ControlVidas.instancia.SumarVida();
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Vida completa, no se puede recoger la poción.");
            }
        }
    }
}

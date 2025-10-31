using UnityEngine;
using TMPro;

public class ControlVidas : MonoBehaviour
{
    public static ControlVidas instancia;
    public TextMeshProUGUI textoVidas;
    private int vidas = 3;
    private int vidasMaximas = 3;
    private bool invulnerable = false;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        ActualizarTexto();
    }

    public bool TieneVidasCompletas()
    {
        return vidas >= vidasMaximas;
    }

    public void RestarVida()
    {
        if (!invulnerable)
        {
            vidas--;
            ActualizarTexto();

            if (vidas <= 0)
                GameOver(); // 💀 cuando no quedan vidas
            else
                ActivarInvulnerabilidad(); // evita daño repetido inmediato
        }
    }

    public void SumarVida()
    {
        if (vidas < vidasMaximas)
        {
            vidas++;
            ActualizarTexto();
        }
        else
        {
            Debug.Log(" Vida completa, no puedes recoger más.");
        }
    }

    private void ActualizarTexto()
    {
        if (textoVidas != null)
            textoVidas.text = "" + vidas;
    }

    // 🚀 NUEVA LÓGICA DE GAME OVER
    private void GameOver()
    {
        Debug.Log("💀 GAME OVER — Sin vidas restantes");

        // ✅ Reinicia el contador visual
        vidas = vidasMaximas;
        ActualizarTexto();

        // ✅ Llama al sistema global de niveles para manejar checkpoint
        if (ControlNiveles.instancia != null)
        {
            ControlNiveles.instancia.ReiniciarDesdeCheckpoint();
        }
        else
        {
            // Si no existe el sistema global, recarga la escena actual como respaldo
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }

    private void ActivarInvulnerabilidad()
    {
        invulnerable = true;
        Debug.Log("Invulnerable 1.5s");
        Invoke("DesactivarInvulnerabilidad", 1.5f);
    }

    private void DesactivarInvulnerabilidad()
    {
        invulnerable = false;
        Debug.Log(" Vulnerable nuevamente");
    }
}

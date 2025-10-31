using UnityEngine;

public class MensajeTutorial : MonoBehaviour
{
    [TextArea]
    public string mensaje; // texto que se mostrará
    private TutorialManager tutorialManager;
    private bool mostrado = false; // ✅ evita que se repita

    void Start()
    {
        // Busca el TutorialManager en la escena
        tutorialManager = FindObjectOfType<TutorialManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Solo mostrar una vez cuando entra el Player
        if (!mostrado && other.CompareTag("Player") && tutorialManager != null)
        {
            mostrado = true; // ✅ marca que ya se mostró
            tutorialManager.MostrarMensaje(mensaje);
        }
    }
}

using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections; // ✅ necesario para IEnumerator

public class ControlTiempo : MonoBehaviour
{
    public static ControlTiempo instancia;

    [Header("Configuración de Tiempo")]
    public float tiempoRestante = 120f;
    public TextMeshProUGUI textoTiempo;

    private bool nivelTerminado = false;
    private string nombreNivelActual;

    void Awake()
    {
        instancia = this;
        nombreNivelActual = SceneManager.GetActiveScene().name;
    }

    void Update()
    {
        if (nivelTerminado) return;

        // 🔹 Actualizar tiempo
        tiempoRestante -= Time.deltaTime;
        textoTiempo.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante);

        // 🔻 Si se acaba el tiempo
        if (tiempoRestante <= 0)
        {
            tiempoRestante = 0;
            nivelTerminado = true;
            StartCoroutine(FinPorTiempo());
        }

        // 🔹 Si se recolectaron todos los fragmentos
        if (ControlFragmentos.instancia != null && ControlFragmentos.instancia.todosRecolectados)
        {
            nivelTerminado = true;
            StartCoroutine(PasarSiguienteNivel());
        }
    }

    // 💀 Cuando se acaba el tiempo
    private IEnumerator FinPorTiempo()
    {
        textoTiempo.text = "El vacío te consume...";
        yield return new WaitForSeconds(2.5f);

        // 🔁 Quita una vida y reinicia según checkpoint
        if (ControlNiveles.instancia != null)
        {
            ControlNiveles.instancia.QuitarVida();
        }
        else
        {
            // Si no hay sistema global, simplemente reinicia el nivel
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    // 🌸 Cuando se recolectan todos los fragmentos
    private IEnumerator PasarSiguienteNivel()
    {
        textoTiempo.text = "Has recordado una parte de tu alma...";
        yield return new WaitForSeconds(3f);

        if (ControlNiveles.instancia != null)
        {
            // 🚀 Usa tu sistema global de niveles
            ControlNiveles.instancia.CompletarNivel(nombreNivelActual);
        }
        else
        {
            // ⚠️ Por seguridad, fallback si no existe ControlNiveles
            int indiceActual = SceneManager.GetActiveScene().buildIndex;
            int siguienteIndice = indiceActual + 1;

            if (siguienteIndice < SceneManager.sceneCountInBuildSettings)
                SceneManager.LoadScene(siguienteIndice);
            else
                textoTiempo.text = "Fin de la demo.";
        }
    }
}

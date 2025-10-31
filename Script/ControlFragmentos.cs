using UnityEngine;
using TMPro;

public class ControlFragmentos : MonoBehaviour
{
    public static ControlFragmentos instancia;  // referencia global

    [Header("UI")]
    public TextMeshProUGUI textoFragmentos;     // texto que muestra “X / total”

    [Header("Configuración de nivel")]
    public int totalFragmentos = 4;             // cantidad total de fragmentos
    private int cantidadFragmentos = 0;

    [HideInInspector]
    public bool todosRecolectados = false;      // se marca true cuando se completan todos

    void Awake()
    {
        instancia = this;
    }

    // 🔹 Llamar cuando Avian recoge un fragmento
    public void SumarFragmento()
    {
        if (todosRecolectados) return; // evita sumar más de lo necesario

        cantidadFragmentos++;
        ActualizarTexto();

        // ✅ Si ya consiguió todos
        if (cantidadFragmentos >= totalFragmentos)
        {
            todosRecolectados = true;
            Debug.Log("✨ Todos los fragmentos recolectados.");

            // Informa al sistema de tiempo que puede pasar de nivel
            if (ControlTiempo.instancia != null)
            {
                ControlTiempo.instancia.Invoke("VerificarFragmentos", 0f);
            }
            else
            {
                // Fallback por si ControlTiempo no existe
                Debug.Log("No se encontró ControlTiempo en la escena.");
            }
        }
    }

    // 🔸 Actualiza texto UI
    private void ActualizarTexto()
    {
        if (textoFragmentos != null)
            textoFragmentos.text = cantidadFragmentos + "/" + totalFragmentos;
        else
            Debug.LogWarning("⚠️ No se ha asignado el texto de fragmentos en el inspector.");
    }
}

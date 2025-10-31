using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlNiveles : MonoBehaviour
{
    public static ControlNiveles instancia;

    [Header("Sistema General")]
    public int vidas = 3; // vidas totales del jugador
    public int ultimoCheckpoint = 1; // 1 = inicio

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);

            // Recupera checkpoint guardado (si existe)
            ultimoCheckpoint = PlayerPrefs.GetInt("ultimoCheckpoint", 1);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 💔 Quitar una vida globalmente
   public void QuitarVida()
{
    vidas--;

    if (vidas <= 0)
    {
        Debug.Log(" Avian ha perdido todas las vidas");
        vidas = 3; // Reinicia contador de vidas
        ReiniciarDesdeCheckpoint(); // 🔁 vuelve al checkpoint correspondiente
    }
    else
    {
        Debug.Log(" Avian ha perdido una vida. Reiniciando nivel actual...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // recarga el mismo nivel si aún tiene vidas
    }
}


    // 🌸 Llamar cuando se completa un nivel (por ControlTiempo)
    public void CompletarNivel(string nombreNivel)
    {
        switch (nombreNivel)
        {
            // 🩶 BLOQUE 1 (niveles 1–3)
            case "Nivel1":
                CargarNivel("Nivel2");
                break;
            case "Nivel2":
                CargarNivel("Nivel3"); // Boss 1
                break;
            case "Nivel3":
                ultimoCheckpoint = 3;
                PlayerPrefs.SetInt("ultimoCheckpoint", ultimoCheckpoint);
                PlayerPrefs.Save();
                CargarNivel("Nivel4");
                break;

            // 🔥 BLOQUE 2 (niveles 4–6)
            case "Nivel4":
                CargarNivel("Nivel5");
                break;
            case "Nivel5":
                CargarNivel("Nivel6"); // Boss 2
                break;
            case "Nivel6":
                ultimoCheckpoint = 6;
                PlayerPrefs.SetInt("ultimoCheckpoint", ultimoCheckpoint);
                PlayerPrefs.Save();
                CargarNivel("Nivel7");
                break;

            // 💀 BLOQUE 3 (niveles 7–9)
            case "Nivel7":
                CargarNivel("Nivel8");
                break;
            case "Nivel8":
                CargarNivel("Nivel9"); // Boss 3
                break;
            case "Nivel9":
                ultimoCheckpoint = 9;
                PlayerPrefs.SetInt("ultimoCheckpoint", ultimoCheckpoint);
                PlayerPrefs.Save();
                CargarNivel("Nivel10");
                break;

            // 🌑 BLOQUE FINAL
            case "Nivel10":
                Debug.Log(" ¡Has completado El Renacer de la Sombra!");
                break;
        }
    }

    // 🔁 Reiniciar desde el checkpoint correcto
    public void ReiniciarDesdeCheckpoint()
    {
        switch (ultimoCheckpoint)
        {
            case 1:
                CargarNivel("Nivel1"); // primer bloque
                break;
            case 3:
                CargarNivel("Nivel3"); // checkpoint 1 (boss 1)
                break;
            case 6:
                CargarNivel("Nivel6"); // checkpoint 2 (boss 2)
                break;
            case 9:
                CargarNivel("Nivel9"); // checkpoint 3 (boss 3)
                break;
            default:
                CargarNivel("Nivel1");
                break;
        }
    }

    // ⚙️ Cargar escena
    private void CargarNivel(string nombre)
    {
        Debug.Log("➡️ Cargando " + nombre);
        SceneManager.LoadScene(nombre);
    }
}

using UnityEngine;
using TMPro;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    public TextMeshProUGUI textoTutorial; // referencia al texto en pantalla
    public float duracionMensaje = 3f;
    private bool mostrando = false;

    private void Start()
    {
        textoTutorial.text = "";
        textoTutorial.alpha = 0;
    }

    public void MostrarMensaje(string mensaje)
    {
        if (!mostrando)
            StartCoroutine(MostrarSecuencia(mensaje));
    }

    private IEnumerator MostrarSecuencia(string mensaje)
    {
        mostrando = true;
        textoTutorial.text = mensaje;

        // Fade in
        for (float i = 0; i <= 1; i += Time.deltaTime)
        {
            textoTutorial.alpha = i;
            yield return null;
        }

        yield return new WaitForSeconds(duracionMensaje);

        // Fade out
        for (float i = 1; i >= 0; i -= Time.deltaTime)
        {
            textoTutorial.alpha = i;
            yield return null;
        }

        textoTutorial.text = "";
        mostrando = false;
    }
}

using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public TMP_Text textoVidas;
    public TMP_Text textoFragmentos;

    private int vidas = 3;
    private int fragmentos = 0;
    private int totalFragmentos = 4;

    void Start()
    {
        ActualizarHUD();
    }

    public void CambiarVidas(int nuevaCantidad)
    {
        vidas = Mathf.Clamp(nuevaCantidad, 0, 3);
        ActualizarHUD();
    }

    public void SumarFragmento()
    {
        fragmentos++;
        ActualizarHUD();
    }

    void ActualizarHUD()
    {
        textoVidas.text = " " + vidas;
        textoFragmentos.text = fragmentos + "/" + totalFragmentos;
    }
}

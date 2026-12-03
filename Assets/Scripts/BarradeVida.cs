using TMPro;
using UnityEngine;

public class BarraVida3D : MonoBehaviour
{
    public Transform relleno;
    public TextMeshPro textoVida;

    private Vector3 escalaInicial;

    void Awake()
    {
        if (relleno != null)
        {
            escalaInicial = relleno.localScale;
        }
    }

    public void ActualizarVida(float vidaActual, float vidaMaxima)
    {
        float porcentaje = (vidaMaxima > 0f) ? Mathf.Clamp01(vidaActual / vidaMaxima) : 0f;

        if (relleno != null)
        {
            Vector3 escala = escalaInicial;
            escala.x = escalaInicial.x * porcentaje;
            relleno.localScale = escala;

            Vector3 posicion = relleno.localPosition;
            posicion.x = -escalaInicial.x * (1f - porcentaje) / 2f;
            relleno.localPosition = posicion;
        }

        if (textoVida != null)
        {
            textoVida.text = Mathf.RoundToInt(Mathf.Clamp(vidaActual, 0f, vidaMaxima)).ToString();
        }
    }
}
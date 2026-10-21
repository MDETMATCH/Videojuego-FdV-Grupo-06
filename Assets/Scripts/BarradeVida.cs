using UnityEngine;
using TMPro;

public class BarraVida3D : MonoBehaviour
{
    public Transform relleno;
    public TextMeshPro textoVida;

    private Vector3 escalaInicial;

    void Awake()
    {
        
            escalaInicial = relleno.localScale;
      
    }

    public void ActualizarVida(float vidaActual, float vidaMaxima)
    {
        float porcentaje;

        if (vidaMaxima > 0f)
        {
            porcentaje = vidaActual / vidaMaxima;
            porcentaje = Mathf.Clamp01(porcentaje);
        }
        else
        {
            porcentaje = 0f;
        }

       
            Vector3 escala = escalaInicial;
            escala.x = escalaInicial.x * porcentaje;
            relleno.localScale = escala;

            Vector3 posicion = relleno.localPosition;
            posicion.x = -escalaInicial.x * (1f - porcentaje) / 2f;
            relleno.localPosition = posicion;
  

       
            textoVida.text = Mathf.RoundToInt(Mathf.Clamp(vidaActual, 0f, vidaMaxima)).ToString();
      
    }
}
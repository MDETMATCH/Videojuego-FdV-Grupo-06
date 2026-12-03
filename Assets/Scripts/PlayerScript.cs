using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float vidaMaxima = 100f;
    [HideInInspector] public float vidaActual;
    [HideInInspector] public float defensaActual = 0f;

    public BarraVida3D barraDeVida;
    public Defensa defensa;

    public void Inicializar()
    {
        vidaActual = vidaMaxima;
        defensaActual = 0f;
        if (defensa != null) defensa.ActualizarDefensa(defensaActual);
        ActualizarVisual();
    }
    public bool EstaMuerto()
    {
        return vidaActual <= 0f;
    }

    public void RecibirDano(float cantidad)
    {
        float danoRestante = cantidad;

        if (defensaActual > 0f)
        {
            float danoCubierto = Mathf.Min(defensaActual, danoRestante);
            defensaActual -= danoCubierto;
            danoRestante -= danoCubierto;
            Debug.Log("Has cubierto " + danoCubierto + " gracias a tu defensa");
        }

        if (defensa != null) defensa.ActualizarDefensa(defensaActual);
        vidaActual = Mathf.Clamp(vidaActual - danoRestante, 0f, vidaMaxima);

        Debug.Log("El enemigo te ha hecho " + danoRestante + " puntos de daño");
        ActualizarVisual();
    }

    public void Curar(float cantidad)
    {
        vidaActual = Mathf.Clamp(vidaActual + cantidad, 0f, vidaMaxima);
        Debug.Log("Te has curado " + cantidad + " puntos de salud");
        ActualizarVisual();
    }

    public void Defender(float cantidad)
    {
        defensaActual += cantidad;
        if (defensa != null) defensa.ActualizarDefensa(defensaActual);
    }

    public void ActualizarVisual()
    {
        if (barraDeVida != null)
        {
            barraDeVida.ActualizarVida(vidaActual, vidaMaxima);
        }
    }
}
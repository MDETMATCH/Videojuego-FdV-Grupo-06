using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float vidaMaxima = 100f;
    public float vidaActual;

    public BarraVida3D barraDeVida;

    void Start()
    {
        vidaActual = vidaMaxima;
        ActualizarVisual();
    }

    public void RecibirDano(float cantidad)
    {
        vidaActual = Mathf.Clamp(
            vidaActual - cantidad, 0f, vidaMaxima
        );

        Debug.Log("El enemigo te ha hecho " + cantidad + " puntos de daño");

        ActualizarVisual();

        if (vidaActual <= 0f)
        {
            // Morir();
        }
    }

    public void Curar(float cantidad)
    {
        vidaActual = Mathf.Clamp(vidaActual + cantidad, 0f, vidaMaxima);

        Debug.Log("Te has curado " + cantidad + " puntos de salud");

        ActualizarVisual();
    }

    public void ActualizarVisual()
    {
        
            barraDeVida.ActualizarVida(vidaActual, vidaMaxima);
        
    }
}
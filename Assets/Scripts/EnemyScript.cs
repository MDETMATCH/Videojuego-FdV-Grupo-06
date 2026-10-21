using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public float vidaMaxima = 80f;
    public float vidaActual;

    public BarraVida3D barraDeVida;

    void Start()
    {
        vidaActual = vidaMaxima;
        ActualizarVisual();
    }

    public void RecibirDano(float cantidad)
    {
        vidaActual = Mathf.Clamp(vidaActual - cantidad, 0f, vidaMaxima);

        Debug.Log("Has hecho " + cantidad + " puntos de daño al enemigo");

        ActualizarVisual();

        if (vidaActual <= 0f)
        {
            // Morir();
        }
    }

    public void Curar(float cantidad)
    {
        vidaActual = Mathf.Clamp(
            vidaActual + cantidad, 0f, vidaMaxima
        );

        Debug.Log("El enemigo se ha curado " + cantidad + " puntos de salud");

        ActualizarVisual();
    }

    public void ActualizarVisual()
    {
        
            barraDeVida.ActualizarVida(vidaActual, vidaMaxima);
        
    }
}
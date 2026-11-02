using UnityEngine;


public class PlayerScript : MonoBehaviour
{
    public float vidaMaxima = 100f;
    public float vidaActual;

    public float defensaActual= 0f;
    private float danoRecibido;

    public BarraVida3D barraDeVida;
    public Defensa defensa;

    void Start()
    {
        vidaActual = vidaMaxima;
        //Defender(15); //Puedes iniciar con esta defensa si quieres comprobar que funciona bien
        ActualizarVisual();
    }

    public void RecibirDano(float cantidad)
    {
        danoRecibido = cantidad;

        if (defensaActual > 0)
        {
            if (defensaActual >= cantidad)
            {
                defensaActual -= cantidad;
                danoRecibido=0;
            }
            else
            {
                danoRecibido = cantidad - defensaActual;
                defensaActual=0;
            }
            float danoCubierto = cantidad - danoRecibido;
            Debug.Log("Has cubierto " + danoCubierto + "gracias a tu defensa");

            
        }
        defensa.ActualizarDefensa(defensaActual);
        vidaActual = Mathf.Clamp(
            vidaActual - danoRecibido, 0f, vidaMaxima
        );

        Debug.Log("El enemigo te ha hecho " + danoRecibido + " puntos de daño");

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

    public void Defender(float cantidad)
    {
        defensaActual += cantidad;
        defensa.ActualizarDefensa(defensaActual);
    }

    /*public void quitarDefensa()
    {
        defensaActual=0;
        defensa.ActualizarDefensa(0);
    }*/

    public void ActualizarVisual()
    {
        
            barraDeVida.ActualizarVida(vidaActual, vidaMaxima);
        
    }
    
}
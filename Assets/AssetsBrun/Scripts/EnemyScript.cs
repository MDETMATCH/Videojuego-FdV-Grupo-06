using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    public float vidaMaxima = 80f;
    public float vidaActual;
    public BarraDeVida barraDeVidaUI;

    void Start()
    {
        vidaActual = vidaMaxima;
        
        if(barraDeVidaUI != null){
            barraDeVidaUI.ActualizarVida(vidaActual,vidaMaxima);
        }
        
    }

    public void RecibirDano(float cantidad){
        vidaActual-=cantidad;
        vidaActual=Mathf.Clamp(vidaActual, 0, vidaMaxima);

        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.ActualizarVida(vidaActual, vidaMaxima);
        }
        if (vidaActual <= 0)
        {
            Morir();
        }
    }
    public void Curar(float cantidad){
        vidaActual+=cantidad;
        vidaActual=Mathf.Clamp(vidaActual, 0, vidaMaxima);

        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.ActualizarVida(vidaActual, vidaMaxima);
        }

    }
    void Morir()
    {
        Debug.Log("El jugador ha muerto");
        // Aquí falta pooling de enemigos probablemente
    }

    void Update()
    {
        
        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.ActualizarVida(vidaActual, vidaMaxima);
        }
    }

}

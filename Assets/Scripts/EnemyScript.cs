using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    public float vidaMaxima = 80f;
    public float vidaActual;
    public BarraDeVida barraDeVidaUI;

    void Start()
    {
        vidaActual = vidaMaxima;
        
        if(barraDeVidaUI == null){
            barraDeVidaUI= GetComponentInChildren<BarraDeVida>();
        }
        barraDeVidaUI.ActualizarVida(vidaActual,vidaMaxima);
        
    }

    public void RecibirDano(float cantidad){
        vidaActual-=cantidad;
        vidaActual=Mathf.Clamp(vidaActual, 0, vidaMaxima);
        Debug.Log("Has hecho " + cantidad + " puntos de daño al enemigo");
        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.ActualizarVida(vidaActual, vidaMaxima);
        }
        if (vidaActual <= 0)
        {
            //Morir();
        }
    }
    public void Curar(float cantidad){
        vidaActual+=cantidad;
        vidaActual=Mathf.Clamp(vidaActual, 0, vidaMaxima);
        Debug.Log("El enemigo se ha curado " + cantidad + " puntos de salud");
        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.ActualizarVida(vidaActual, vidaMaxima);
        }

    }
    void Morir()
    {
        Debug.Log("El enemigo ha muerto");
        // Aqu� falta pooling de enemigos probablemente
    }

    void Update()
    {
        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.ActualizarVida(vidaActual,vidaMaxima);
        }
    }

}

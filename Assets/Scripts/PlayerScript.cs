using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float vidaMaxima = 100f;
    public float vidaActual;
    public BarraDeVida barraDeVidaUI;

   void Start()
    {
        vidaActual = vidaMaxima;

        if(barraDeVidaUI == null){
            barraDeVidaUI= GetComponent<BarraDeVida>();
        }
        barraDeVidaUI.ActualizarVida(vidaActual,vidaMaxima);
        
    }

    public void RecibirDano(float cantidad){
        vidaActual-=cantidad;
        vidaActual=Mathf.Clamp(vidaActual, 0, vidaMaxima);
        Debug.Log("El enemigo te ha hecho " + cantidad + " puntos de daño");
        
            barraDeVidaUI.ActualizarVida(vidaActual, vidaMaxima);
        
        if (vidaActual <= 0)
        {
            //Morir();
        }
    }
    public void Curar(float cantidad){
        vidaActual+=cantidad;
        vidaActual=Mathf.Clamp(vidaActual, 0, vidaMaxima);
        Debug.Log("Te has curado " + cantidad + " puntos de salud");
        
        barraDeVidaUI.ActualizarVida(vidaActual, vidaMaxima);
        

    }
    void Morir()
    {
        Debug.Log("El jugador ha muerto");
        // Aqu� falta
    }

    void Update()
    {
        
        barraDeVidaUI.ActualizarVida(vidaActual,vidaMaxima);
        
    }
}

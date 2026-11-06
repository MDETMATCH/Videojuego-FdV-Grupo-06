using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public float vidaMaxima = 100f;
    public float vidaActual;
    public bool estado = false;
    public GameObject imagenEstado;
    public GameObject ataqueEnemigo;
    public GameObject curaEnemigo;
    public BarraVida3D barraDeVida;

    void Awake()
    {
        ataqueEnemigo.SetActive(false);
        curaEnemigo.SetActive(false);
        imagenEstado.SetActive(false);
        
    }
    
    void Start()
    {
        vidaActual = vidaMaxima;
        ActualizarVisual();
    }
    public void efectoEstado(){
        if(estado){
            vidaActual = Mathf.Clamp(vidaActual - 5, 0f, vidaMaxima);
            estado = false;

            imagenEstado.SetActive(false);
            Debug.Log("Has hecho 5 puntos de daño al enemigo");
            ActualizarVisual();
        }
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
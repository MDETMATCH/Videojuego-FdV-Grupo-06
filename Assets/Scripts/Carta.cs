using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Carta : MonoBehaviour
{
    [Header("Configuración de Carta")] //Esto permite agrupar en el editor de Unity los campos para que se vea mejor
    public string tipo;
    public float poder;
    public int peso;
    public bool esDiestro;
    public TMP_Text textoCarta;

    [Header("Ajustes Visuales")] 
    [SerializeField] private float desSelecCarta = 1f; //SerializeField permite que una variable privada se vea y pueda modificar en el editor

    [HideInInspector] public string nombre; //HideInInspector justo lo contrario, que una variable pública no se vea.
    [HideInInspector] public bool enMano = false;
    [HideInInspector] public bool cartaSel = false;
    [HideInInspector] public bool Usada = false;


    public bool ratonEncima=false;
    void OnMouseDown()
    {
        
        if(MenuPausa.juegoPausado) return;
        AudioManager.instance.PlaySeleccionar();
        if (!GestorCombate.Instance.esTurnoJugador || GestorCombate.Instance.combateTerminado)
        {
            return;
        }

        if (enMano) return;

        if (!cartaSel)
        {
            GestorCartas.Instance.DeseleccionarCartaActual();
            SeleccionarCarta();
            Debug.Log("Selecciono carta: " + nombre);
        }
        else
        {
            NoSeleccionarCarta();
            Debug.Log("Deselecciono carta: " + nombre);
        }
    }

    void OnMouseEnter()
    {
        transform.position -= new Vector3(0f, -0.1f, 1f);
        ratonEncima=true;
    }

    void OnMouseExit()
    {
        if (ratonEncima)
        {
            transform.position += new Vector3(0f, -0.1f, 1f);
            ratonEncima=false;
        }
    }

    private void SeleccionarCarta()
    {
        cartaSel = true;
        transform.position += new Vector3(0f, desSelecCarta, 0f);
    }

    public void NoSeleccionarCarta()
    {
        cartaSel = false;
        transform.position -= new Vector3(0f, desSelecCarta, 0f);
    }
}

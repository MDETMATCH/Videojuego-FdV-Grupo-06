using UnityEngine;

public class Tablero : MonoBehaviour //Hay que cambiarle el nombre al script a Mano para que sea mas consistente, que queda raro
{
    public bool esDiestro;
    [HideInInspector] public bool manoOcupada;
    public int numMano;
    [HideInInspector] public bool estaBloqueada = false;

    public GameObject Mano;
    public GameObject ManoBloq;
    public bool manoPuesta;
    void Start()
    {
        manoOcupada = false;
        estaBloqueada = false;
        GestorCartas.Instance.RegistrarMano(this);
        manoPuesta=false;
        Mano.SetActive(false);
        ManoBloq.SetActive(false);
    }


    void Update()
    {
        if (gameObject.activeInHierarchy && !manoPuesta)
        {
            Mano.SetActive(true);
            manoPuesta=true;
        }

        if (estaBloqueada)
        {
            Mano.SetActive(false);
            ManoBloq.SetActive(true);
        }
        else
        {
           ManoBloq.SetActive(false);
           Mano.SetActive(true); 
        }
    }
    void OnMouseDown()
    {
        if (!GestorCombate.Instance.esTurnoJugador || GestorCombate.Instance.combateTerminado)
        {
            return;
        }

        if (estaBloqueada)
        {
            if(esDiestro){
                AudioManager.instance.PlayQuitarmanoD();
            }
            else
            {
                AudioManager.instance.PlayQuitarmanoI();
            }
            Debug.Log("Esta mano está bloqueada durante este turno");
            return;
        }

        if(manoOcupada){
            if(esDiestro){
                AudioManager.instance.PlayQuitarmanoD();
            }
            else
            {
                AudioManager.instance.PlayQuitarmanoI();
            }
        }

        if (!manoOcupada)
        {
            manoOcupada = GestorCartas.Instance.EnviarMano(esDiestro, numMano);
        }
    }

    public void LiberarMano()
    {
        manoOcupada = false;
    }

    public void EstablecerBloqueo(bool bloqueada)
    {
        estaBloqueada = bloqueada;
    }
}

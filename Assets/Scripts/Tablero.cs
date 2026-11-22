using UnityEngine;

public class Tablero : MonoBehaviour
{
    public bool esDiestro;
    public bool manoOcupada;
    public int numMano;
    void Start()
    {
        manoOcupada=false;
    }
    void OnMouseDown()
    {
        Debug.Log("Se puede clickar perfectamente en esta mano");
        if (!manoOcupada)
        {
            manoOcupada=GestorCartas.EnviarMano(esDiestro,numMano);
        }
    }
    void Update()
    {
        if (GestorCartas.InicioRonda)
        {
            manoOcupada=false;
        }
    }
}

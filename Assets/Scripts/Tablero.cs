using UnityEngine;

public class Tablero : MonoBehaviour
{
    public bool esDiestro;
    public bool manoOcupada;
    void OnMouseDown()
    {
        if (!manoOcupada)
        {
            manoOcupada=GestorCartas.EnviarMano(esDiestro);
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

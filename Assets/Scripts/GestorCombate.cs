using UnityEngine;
public class GestorCombate : MonoBehaviour
{
    public static GestorCombate Instance;
    
    public bool esTurnoJugador = true;
    public bool combateTerminado = false;

    public PlayerScript jugador;
    public EnemyScript enemigo;



    void Awake()
    {
        Instance = this;
    }
    
    public void EjecutarTurnoJugador(float danoCarta, float curaCarta)
    {
        if (!esTurnoJugador || combateTerminado)
        {
            return;
        }
        esTurnoJugador = false;

        enemigo.RecibirDano(danoCarta);
        jugador.Curar(curaCarta);

        if (enemigo.vidaActual <= 0)
        {
            Debug.Log("El enemigo ha muerto");
            combateTerminado = true;
        }
        else
        {
            finTurno();
            TurnoDelEnemigo();
        }
    }

    void TurnoDelEnemigo()
    {

        int accion = Random.Range(0, 2);
        if (accion == 0)
        {
            float danoAleatorio = Random.Range(15, 21);
            jugador.RecibirDano(danoAleatorio);
        }
        else
        {
            enemigo.Curar(10);
        }

        if (jugador.vidaActual <= 0)
        {
            combateTerminado = true;
            Debug.Log("El jugador ha muerto");
        }
        else
        {
            finTurno();
            esTurnoJugador = true;
            GestorCartas.InicioRonda = true;
        }
    }

    void finTurno()
    {
        Debug.Log("Vida jugador: " + jugador.vidaActual + "\nVida enemigo: " + enemigo.vidaActual);
    }
}

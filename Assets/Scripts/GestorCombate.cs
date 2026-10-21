using UnityEngine;
using UnityEngine.SceneManagement;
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
    void Start()
{
    jugador.vidaActual = jugador.vidaMaxima;
    enemigo.vidaActual = enemigo.vidaMaxima;

    jugador.ActualizarVisual();
    enemigo.ActualizarVisual();
}
    /*void Update()
    {
        if (jugador.vidaActual==0 || enemigo.vidaActual==0)
        {
            jugador.vidaActual=jugador.vidaMaxima;
            enemigo.vidaActual=enemigo.vidaMaxima;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }*/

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
            jugador.vidaActual=jugador.vidaMaxima;
            enemigo.vidaActual=enemigo.vidaMaxima;
            combateTerminado = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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
            jugador.vidaActual=jugador.vidaMaxima;
            enemigo.vidaActual=enemigo.vidaMaxima;
            Debug.Log("El jugador ha muerto");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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

using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GestorCombate : MonoBehaviour
{
    public static GestorCombate Instance;
    public int accion;
    private float danoCarta=0;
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
    calcularAtaqueEnemigo();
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
    

    public void EjecutarTurnoIzquierda(Carta cartaIzq)
    {
        if (cartaIzq.tipo.Equals("Defensa"))
        {
            danoCarta = Random.Range(5,11);
            jugador.Defender(danoCarta);
            Debug.Log("El jugador se protege");
        }
        else if (cartaIzq.tipo == "Estado")
        {
            enemigo.RecibirDano(cartaIzq.poder);
            enemigo.estado = true;
            enemigo.imagenEstado.SetActive(true);
            Debug.Log("El jugador realiza estado");
        }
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
        }
    }

    public void EjecutarTurnoDerecha(Carta cartaDer)
    {
        if (cartaDer.tipo.Equals("Daño"))
        {
            
            danoCarta = Random.Range(15,21);
            enemigo.RecibirDano(danoCarta);
            Debug.Log("El jugador realiza "+ danoCarta +" al enemigo");

        }else if (cartaDer.tipo.Equals("Cura"))
        {
            jugador.Curar(cartaDer.poder);
            Debug.Log("El jugador se cura");
        }
        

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
            GestorCartas.InicioRonda = true;

        }
    }
    
    public void EjecutarTurnoJugador(Carta cartaIzq, Carta cartaDer)
    {   
        if (!esTurnoJugador || combateTerminado)
        {
            return;
        }
        enemigo.efectoEstado();

        if (enemigo.vidaActual <= 0)
        {
            Debug.Log("El enemigo ha muerto");
            jugador.vidaActual=jugador.vidaMaxima;
            enemigo.vidaActual=enemigo.vidaMaxima;
            combateTerminado = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        
        EjecutarTurnoIzquierda(cartaIzq);
        if (combateTerminado) return;
        EjecutarTurnoEnemigo(accion);
        if (combateTerminado) return;
        EjecutarTurnoDerecha(cartaDer);
        if (combateTerminado) return;
        
        calcularAtaqueEnemigo();
        esTurnoJugador = true;
        
    }

    void EjecutarTurnoEnemigo(int accion)
    {

        if (accion < 7)
        {
            float danoAleatorio = Random.Range(20, 26);
            enemigo.ataqueEnemigo.SetActive(false);
            jugador.RecibirDano(danoAleatorio);
            
        }
        else
        {
            enemigo.Curar(20);
            enemigo.curaEnemigo.SetActive(false);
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
            //jugador.quitarDefensa();
            esTurnoJugador = true;
        }
    }

    void calcularAtaqueEnemigo()
    {
        accion = Random.Range(0, 10);
        if(accion < 7)
            enemigo.ataqueEnemigo.SetActive(true);
        else
            enemigo.curaEnemigo.SetActive(true);
    }
    void finTurno()
    {
        Debug.Log("Vida jugador: " + jugador.vidaActual + "\nVida enemigo: " + enemigo.vidaActual);
    }


}

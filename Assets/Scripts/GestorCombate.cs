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

    private bool sinergDD = false;
    private bool sinergED = false;
    private bool sinergDC = false;
    private bool sinergEC = false;

    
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
    
    public void ComprobarSinergias(Carta cartaIzq, Carta cartaDer)
    {
        ResetearSingergias();
        sinergDD = cartaIzq.nombre=="Plato" && cartaDer.nombre=="Tenedor";
        sinergDC = cartaIzq.nombre=="Papel Albal" && cartaDer.nombre=="Bocata BQ";
        sinergED = cartaIzq.nombre=="Cutter Ox" && cartaDer.nombre=="Cuchillo";
        sinergEC = cartaIzq.nombre=="Mechero" && cartaDer.nombre=="Desodorante";

    }
    public void ResetearSingergias()
    {
        sinergDC = false;
        sinergDD = false;
        sinergEC = false;
        sinergED = false;
    }
    public void EjecutarTurnoIzquierda(Carta cartaIzq)
    {
        if (cartaIzq.tipo.Equals("Defensa"))
        {
            danoCarta = Random.Range(5,11);
            jugador.Defender(danoCarta);
            Debug.Log("El jugador se protege"); 
        }
        else if (cartaIzq.tipo.Equals("Defensa2"))
        {
            danoCarta = Random.Range(15,26);
            jugador.Defender(danoCarta);
            Debug.Log("El jugador se protege"); 
        }
        else if (cartaIzq.tipo == "Estado")
        {
            float danoEstado = cartaIzq.poder;
            if (sinergEC)
            {
                danoEstado +=5;
                enemigo.danoEstadoExtra=5;
                Debug.Log("Sinergia Mechero y Desodorante activada: Lanzallamas casero, haces 5 de daño de estado extra");
            }
            enemigo.RecibirDano(danoEstado);
            enemigo.estado = true;
            enemigo.imagenEstado.SetActive(true);
            Debug.Log("El jugador realiza estado");
        }
        else if (cartaIzq.tipo == "Estado2")
        {
            float danoEstado = cartaIzq.poder;
            enemigo.RecibirDano(danoEstado);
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
            if (sinergED)
            {
                danoCarta+=10;
                Debug.Log("Sinergia Cuchillo y Cutter activada: Realizas un doble corte provocando una herida profunda de +10 de daño");
            }
            enemigo.RecibirDano(danoCarta);
            Debug.Log("El jugador realiza "+ danoCarta +" al enemigo");

        }
        if (cartaDer.tipo.Equals("Daño2"))
        {
            
            danoCarta = Random.Range(35,45);
            enemigo.RecibirDano(danoCarta);
            Debug.Log("El jugador realiza "+ danoCarta +" al enemigo");

        }
        else if (cartaDer.tipo.Equals("Cura"))
        {
            float curacion=cartaDer.poder;
            if (sinergDC)
            {
                curacion+=10;
                Debug.Log("Sinergia Papel Abal y Bocata BQ activada: Te preparas un bocata y recibes +15 de curacion");
            }

            jugador.Curar(curacion);
            Debug.Log("El jugador se cura");
        }
        else if (cartaDer.tipo.Equals("Cura2"))
        {
            float curacion=cartaDer.poder;
            jugador.Curar(curacion);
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
    
    public void EjecutarTurnoJugador(Carta cartaIzq1,Carta cartaIzq2,Carta cartaDer1, Carta cartaDer2)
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
        if(cartaIzq1!=null && cartaDer1!=null){
            ComprobarSinergias(cartaIzq1,cartaDer1);
        }else if (cartaIzq1!=null && cartaDer2!=null)
        {
            ComprobarSinergias(cartaIzq1,cartaDer2);
        }
        if (cartaIzq2!=null && cartaDer1!=null)
        {
            ComprobarSinergias(cartaIzq2,cartaDer1);
        }else if (cartaIzq2!=null && cartaDer2!=null)
        {
            ComprobarSinergias(cartaIzq2,cartaDer2);
        }
        if (cartaIzq1!=null)
        {
            EjecutarTurnoIzquierda(cartaIzq1);
        }
        if (cartaIzq2!=null)
        {
            EjecutarTurnoIzquierda(cartaIzq2);
        }
        
        if (combateTerminado) return;
        EjecutarTurnoEnemigo(accion);
        if (combateTerminado) return;
        if (cartaDer1!=null)
        {
            EjecutarTurnoDerecha(cartaDer1);
        }
        if (cartaDer2!=null)
        {
            EjecutarTurnoDerecha(cartaDer2);
        }
        
        if (combateTerminado) return;
        
        calcularAtaqueEnemigo();
        esTurnoJugador = true;
        
    }

    void EjecutarTurnoEnemigo(int accion)
    {

        if (accion < 7)
        {
            float danoAleatorio = Random.Range(25, 30);
            if (sinergDD)
            {
                danoAleatorio-=10;
                Debug.Log("Sinergia de Tenedor y Plato Activada: El enemigo sufre el chirrido hace 10 menos de daño");
            }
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

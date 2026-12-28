using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorCombate : MonoBehaviour
{
    public static GestorCombate Instance { get; private set; } //get permite que otros lean, private set hace que solo GestorCombate pueda modificar GestorCombate.Instance
    public static int indiceEnemigoActual = 0;
    
    public bool esTurnoJugador = true;
    public bool combateTerminado = false;
    
    [Header("Tiempos del Turno")]
    public float tiempoEntreAcciones = 0.8f;
    public float tiempoFinCombate = 1f;
    
    private bool sinergDD = false;
    private bool sinergED = false;
    private bool sinergDC = false;
    private bool sinergEC = false;

    public MenuInicio menuI;
 
    public PlayerScript jugador;
    public EnemyScript[] enemigos;
    [HideInInspector] public EnemyScript enemigo;
    

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        if(MenuInicio.nuevaPartida){
            Debug.Log("Descativar menu inicio");
            menuI.menuInicio.SetActive(false);
            MenuInicio.nuevaPartida = false;
        }
        ActivarEnemigoActual();
        jugador.Inicializar();
        enemigo.Inicializar();
        GestorCartas.Instance.ConfigurarPesoMaximo(enemigo.pesoMaximoJugador);
        GestorCartas.Instance.ConfigurarSlotsPorMano(enemigo.slotsPorMano);
        enemigo.DecidirSiguienteAccion();
        Debug.Log("/// COMBATE " + (indiceEnemigoActual + 1) + "/" + enemigos.Length + " | Peso máximo: " + enemigo.pesoMaximoJugador + " ///");
    }
    private void ActivarEnemigoActual()
    {
        if (enemigos == null || enemigos.Length == 0)
        {
            Debug.LogError("Asigna los 3 enemigos en el array 'Enemigos' de GestorCombate.");
            return;
        }

        if (indiceEnemigoActual < 0 || indiceEnemigoActual >= enemigos.Length)
        {
            indiceEnemigoActual = 0;
        }

        for (int i = 0; i < enemigos.Length; i++)
        {
            if (enemigos[i] != null && i != indiceEnemigoActual)
            {
                enemigos[i].gameObject.SetActive(false);
            }
        }

        enemigo = enemigos[indiceEnemigoActual];
        enemigo.gameObject.SetActive(true);
    }
    public void ComprobarSinergias(List<Carta> cartasIzq, List<Carta> cartasDer)
    {
        ResetearSinergias();

        foreach (Carta cartaIzq in cartasIzq)
        {
            foreach (Carta cartaDer in cartasDer)
            {
                sinergDD |= cartaIzq.nombre == "Plato" && cartaDer.nombre == "Tenedor"; // a |= b es lo mismo que a = a || b
                sinergDC |= cartaIzq.nombre == "Papel Albal" && cartaDer.nombre == "Bocata BQ";
                sinergED |= cartaIzq.nombre == "Cutter Ox" && cartaDer.nombre == "Cuchillo";
                sinergEC |= cartaIzq.nombre == "Mechero" && cartaDer.nombre == "Desodorante";
            }
        }
    }

    public void ResetearSinergias()
    {
        sinergDC = false;
        sinergDD = false;
        sinergEC = false;
        sinergED = false;
    }

    public void EjecutarTurnoJugador(List<Carta> cartasIzq, List<Carta> cartasDer)
    {
        if (!esTurnoJugador || combateTerminado)
        {
            return;
        }

        StartCoroutine(EjecutarTurnoRutina(cartasIzq, cartasDer));
    }

    private IEnumerator EjecutarTurnoRutina(List<Carta> cartasIzq, List<Carta> cartasDer)
    {
        esTurnoJugador = false;
        GestorCartas.Instance.LimpiarPenalizacionesTurno();
        if (enemigo.estado)
        {
            enemigo.AplicarEfectoEstado();
            if (ComprobarFinCombate()) yield break;
            yield return new WaitForSeconds(tiempoEntreAcciones);
        }

        ComprobarSinergias(cartasIzq, cartasDer);

        foreach (Carta cartaIzq in cartasIzq)
        {
            EjecutarCartaIzquierda(cartaIzq);
            if (ComprobarFinCombate()) yield break;
            yield return new WaitForSeconds(tiempoEntreAcciones);
        }

        float reduccionDano = sinergDD ? 10f : 0f;
        if (sinergDD)
        {
            Debug.Log("Sinergia de Tenedor y Plato activada: el enemigo hace 10 menos de daño");
        }
        enemigo.EjecutarAccion(jugador, reduccionDano);
        if (ComprobarFinCombate()) yield break;
        yield return new WaitForSeconds(tiempoEntreAcciones);

        foreach (Carta cartaDer in cartasDer)
        {
            EjecutarCartaDerecha(cartaDer);
            if (ComprobarFinCombate()) yield break;
            yield return new WaitForSeconds(tiempoEntreAcciones);

        }

        enemigo.DecidirSiguienteAccion();
        RegistrarEstadoTurno();
        GestorCartas.Instance.FinalizarTurnoCartas();
        esTurnoJugador = true;
    }

    private void EjecutarCartaIzquierda(Carta cartaIzq)
    {
        if (cartaIzq.tipo == "Defensa")
        {
            float cantidadDefensa = Random.Range(5, 11);
            jugador.Defender(cantidadDefensa);
            Debug.Log("El jugador se protege con " + cantidadDefensa);
        }
        else if (cartaIzq.tipo == "Defensa2")
        {
            float cantidadDefensa = Random.Range(15, 26);
            jugador.Defender(cantidadDefensa);
            Debug.Log("El jugador se protege con " + cantidadDefensa);
        }
        else if (cartaIzq.tipo == "Estado")
        {
            float danoEstado = cartaIzq.poder;
            if (sinergEC)
            {
                danoEstado += 5f;
                enemigo.danoEstadoExtra = 5f;
                Debug.Log("Sinergia Mechero y Desodorante activada: Lanzallamas casero (+5 daño de estado)");
            }
            enemigo.RecibirDano(danoEstado);
            enemigo.AplicarEstado();
            Debug.Log("El jugador aplica estado al enemigo");
        }
        else if (cartaIzq.tipo == "Estado2")
        {
            float danoEstado = cartaIzq.poder;
            enemigo.RecibirDano(danoEstado);
            enemigo.AplicarEstado();
            Debug.Log("El jugador aplica estado al enemigo");
        }
    }

    private void EjecutarCartaDerecha(Carta cartaDer)
    {
        if (cartaDer.tipo == "Daño")
        {
            float danoCalculado = Random.Range(15, 21);
            if (sinergED)
            {
                danoCalculado += 10f;
                Debug.Log("Sinergia Cuchillo y Cutter activada: doble corte (+10 de daño)");
            }
            enemigo.RecibirDano(danoCalculado);
            Debug.Log("El jugador realiza " + danoCalculado + " de daño al enemigo");
        }
        else if (cartaDer.tipo == "Daño2")
        {
            float danoCalculado = Random.Range(35, 45);
            enemigo.RecibirDano(danoCalculado);
            Debug.Log("El jugador realiza " + danoCalculado + " de daño al enemigo");
        }
        else if (cartaDer.tipo == "Cura")
        {
            float curacion = cartaDer.poder;
            if (sinergDC)
            {
                curacion += 10f;
                Debug.Log("Sinergia Papel Albal y Bocata BQ activada: recibes +10 de curación");
            }
            jugador.Curar(curacion);
            Debug.Log("El jugador se cura " + curacion);
        }
        else if (cartaDer.tipo == "Cura2")
        {
            float curacion = cartaDer.poder;
            jugador.Curar(curacion);
            Debug.Log("El jugador se cura " + curacion);
        }
    }

    private bool ComprobarFinCombate()
    {
        if (enemigo.EstaMuerto())
        {
            FinalizarCombate(true);
            return true;
        }

        if (jugador.EstaMuerto())
        {
            FinalizarCombate(false);
            return true;
        }

        return false;
    }

    private void FinalizarCombate(bool victoria)
    {
        combateTerminado = true;
        StartCoroutine(FinalizarCombateRutina(victoria));
    }

    private IEnumerator FinalizarCombateRutina(bool victoria)
    {
        if (victoria)
        {
            indiceEnemigoActual++;
            if (indiceEnemigoActual >= enemigos.Length)
            {
                Debug.Log("¡HAS DERROTADO A TODOS LOS ENEMIGOS! Reiniciando desde el Enemigo 1.");
                indiceEnemigoActual = 0;
            }
            else
            {
                Debug.Log("Enemigo derrotado. Pasando al Enemigo " + (indiceEnemigoActual + 1));
            }
        }
        else
        {
            Debug.Log("El jugador ha muerto. Reiniciando desde el Enemigo 1.");
            indiceEnemigoActual = 0;
        }

        yield return new WaitForSeconds(tiempoFinCombate);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void RegistrarEstadoTurno()
    {
        Debug.Log("Vida jugador: " + jugador.vidaActual + " | Vida enemigo: " + enemigo.vidaActual);
    }
}
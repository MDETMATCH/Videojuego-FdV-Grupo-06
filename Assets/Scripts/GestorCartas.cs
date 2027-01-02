using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GestorCartas : MonoBehaviour
{
    public static GestorCartas Instance { get; private set; }

    [Header("Prefabs de Cartas")]
    public GameObject cartaDaño;
    public GameObject cartaCura;
    public GameObject cartaDefensa;
    public GameObject cartaEstado;



    public Sprite Manta;
    public Sprite Plato;
    public Sprite PapelAlbal;
    public Sprite Bombilla;
    public Sprite Mechero;
    public Sprite CutterOx;
    public Sprite Sarten;
    public Sprite Tenedor;
    public Sprite Cuchillo;
    public Sprite Bocata;
    public Sprite Desodorante;
    public Sprite Macarrones;


    [Header("Visuales de Baraja")]
    public BarajaVisual BarajaVista;
    public BarajaVisual PilaDescartes;

    [Header("Reglas del Turno")]
    public int tamBarajaMax = 20;
    public int maximoCartasUso = 2;
    private int pesoMaximoBase = 2;
    private int penalizacionPeso = 0;
    private int slotsPorManoActual = 1;
    private bool slotsConfigurados = false;

    private List<Carta> baraja = new List<Carta>();
    private Carta[] juego = new Carta[8];

    private int[] posManosIzq = { -1, -1 };
    private int[] posManosDer = { -1, -1 };
    private int cartaTurno = 0;

    private List<Tablero> manosRegistradas = new List<Tablero>();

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
        InicializarBaraja();
        MostrarCartasIniciales();
        ActualizarContadoresVisuales();
    }
    public void ConfigurarPesoMaximo(int nuevoPeso)
    {
        pesoMaximoBase = nuevoPeso;
        penalizacionPeso = 0;
        maximoCartasUso = pesoMaximoBase;
    }
    public void ConfigurarSlotsPorMano(int slotsPorMano)
    {
        slotsPorManoActual = slotsPorMano;
        slotsConfigurados = true;

        foreach (Tablero mano in manosRegistradas)
        {
            if (mano != null)
            {
                mano.gameObject.SetActive(mano.numMano <= slotsPorManoActual);
            }
        }
    }

    public void AplicarPenalizacionPeso(int cantidad)
    {
        AudioManager.instance.PlayQuitarmana();
        penalizacionPeso += cantidad;
        maximoCartasUso = Mathf.Max(1, pesoMaximoBase - penalizacionPeso);
        Debug.Log("Penalización activa: tu peso máximo para el próximo turno es " + maximoCartasUso);
    }

    public void BloquearManoAleatoria()
    {
        bool bloquearDerecha = Random.Range(0, 2) == 0; //Elige si verdadero o falso random

        foreach (Tablero mano in manosRegistradas)
        {
            if (mano != null && mano.gameObject.activeInHierarchy && mano.esDiestro == bloquearDerecha)
            {
                mano.EstablecerBloqueo(true);
            }
        }

        Debug.Log("Mano bloqueada para el próximo turno: " + (bloquearDerecha ? "Derecha (ambos slots)" : "Izquierda (ambos slots)"));
    }

    public void LimpiarPenalizacionesTurno()
    {
        penalizacionPeso = 0;
        maximoCartasUso = pesoMaximoBase;

        foreach (Tablero mano in manosRegistradas)
        {
            if (mano != null)
            {
                mano.EstablecerBloqueo(false);
            }
        }
    }

    public void RegistrarMano(Tablero mano)
    {
        if (!manosRegistradas.Contains(mano))
        {
            manosRegistradas.Add(mano);
            if (slotsConfigurados)
            {
                mano.gameObject.SetActive(mano.numMano <= slotsPorManoActual);
            }
        }
    }

    private void InicializarBaraja()
    {
        baraja.Clear();
        if(GestorCombate.indiceEnemigoActual < 1){
            Debug.Log("Primera baraja");
            CrearGrupoCartas(cartaDefensa, 6,0, "Manta", "Defensa2", 5f, "Plato", 3, "Papel Albal", "(De)",Manta , Plato, PapelAlbal);
            CrearGrupoCartas(cartaEstado, 4,0, "Bombilla", "Estado2", 0f, "Mechero", 2, "Cutter Ox", "(E)", Bombilla, Mechero, CutterOx);
            CrearGrupoCartas(cartaDaño, 6,0, "sarten", "Daño2", 5f, "Tenedor", 3, "Cuchillo", "(D)", Sarten, Tenedor, Cuchillo);
            CrearGrupoCartas(cartaCura, 4,0, "Macarrones con tomate", "Cura2", 5f, "Desodorante", 2, "Bocata BQ", "(C)", Macarrones, Desodorante, Bocata);
        }
        else{
            Debug.Log("Cambio de baraja");
            CrearGrupoCartas(cartaDefensa, 6,1, "Manta", "Defensa2", 5f, "Plato", 3, "Papel Albal", "(De)",Manta , Plato, PapelAlbal);
            CrearGrupoCartas(cartaEstado, 4,1, "Bombilla", "Estado2", 0f, "Mechero", 2, "Cutter Ox", "(E)", Bombilla, Mechero, CutterOx);
            CrearGrupoCartas(cartaDaño, 6,1, "sarten", "Daño2", 5f, "Tenedor", 3, "Cuchillo", "(D)", Sarten, Tenedor, Cuchillo);
            CrearGrupoCartas(cartaCura, 4,1, "Macarrones con tomate", "Cura2", 5f, "Desodorante", 2, "Bocata BQ", "(C)", Macarrones, Desodorante, Bocata);
        }
    }

    private void CrearGrupoCartas(
        GameObject prefab,
        int total,
        int limiteP,
        string nombrePesada,
        string tipoPesada,
        float bonusPoderPesada,
        string nombreA,
        int limiteA,
        string nombreB,
        string etiqueta,
        Sprite imagenPesada,
        Sprite imagenA,
        Sprite imagenB)
    {
        for (int i = 0; i < total; i++)
        {
            Vector2 tamanoCarta=new Vector2(40,65);
            GameObject objetoCarta = Instantiate(prefab);
            Carta carta = objetoCarta.GetComponent<Carta>();

            if (i < limiteP)
            {
                carta.nombre = nombrePesada;
                carta.tipo = tipoPesada;
                carta.poder = carta.poder * 2f + bonusPoderPesada;
                carta.peso++;
                objetoCarta.GetComponent<SpriteRenderer>().sprite=imagenPesada;
            }
            else if (i < limiteA)
            {
                carta.nombre = nombreA;
                objetoCarta.GetComponent<SpriteRenderer>().sprite=imagenA;
            }
            else
            {
                carta.nombre = nombreB;
                objetoCarta.GetComponent<SpriteRenderer>().sprite=imagenB;
            }

            ConfigurarTextoCarta(carta, etiqueta);
            carta.Usada = false;
            carta.gameObject.SetActive(false);
            baraja.Add(carta);
        }
    }

    private void ConfigurarTextoCarta(Carta carta, string etiqueta)
    {
        if (etiqueta == "(De)")
        {
            carta.textoCarta.text = $"{carta.nombre}{etiqueta} Aplica {carta.poder - 5}-{carta.poder} de defensa";
        }
        else if (etiqueta == "(E)")
        {
            carta.textoCarta.text = $"{carta.nombre}{etiqueta} Quema al enemigo y provoca {carta.poder} de daño por 2 turnos";
        }
        else if (etiqueta == "(D)")
        {
            carta.textoCarta.text = $"{carta.nombre}{etiqueta} Haz {carta.poder - 5}-{carta.poder} daño al enemigo";
        }
        else if (etiqueta == "(C)")
        {
            carta.textoCarta.text = $"{carta.nombre}{etiqueta} Cúrate {carta.poder} puntos de vida";
        }
    }

    public void DeseleccionarCartaActual()
    {
        for (int i = 0; i < juego.Length; i++)
        {
            if (juego[i] != null && juego[i].cartaSel)
            {
                juego[i].NoSeleccionarCarta();
                return;
            }
        }
    }

    public bool EnviarMano(bool manoDer, int numMano)
    {
        
        int indiceSeleccionada = BuscarIndiceCartaSeleccionada();
        if (indiceSeleccionada == -1)
        {
            return false;
        }

        Carta carta = juego[indiceSeleccionada];
        if (carta.esDiestro != manoDer)
        {
            return false;
        }

        int costeCarta = (carta.peso == 1) ? 2 : 1;
        if (cartaTurno + costeCarta > maximoCartasUso)
        {
            if(carta.esDiestro){
                AudioManager.instance.PlayQuitarmanoD();
            }
            else
            {
                AudioManager.instance.PlayQuitarmanoI();
            }
            return false;
        }

        int indiceMano = numMano - 1;
        int[] arrayManos = manoDer ? posManosDer : posManosIzq;
        if (indiceMano < 0 || indiceMano >= arrayManos.Length)
        {
            Debug.LogWarning("numMano fuera de rango en Tablero: " + numMano);
            return false;
        }
        AudioManager.instance.PlayColocar();
        /*
        Vector3 posiciondestino=ObtenerPosicionMano(manoDer, numMano, carta.transform.position.z);
        Vector3 direccion=(posiciondestino-carta.transform.position).normalized;
        if (Vector3.Distance(posiciondestino,carta.transform.position)>0.01f)
        {
            carta.transform.Translate(0.01f * direccion * Time.deltaTime);
        }
        */
        carta.transform.position = ObtenerPosicionMano(manoDer, numMano, carta.transform.position.z);
        carta.enMano = true;
        carta.cartaSel = false;
        arrayManos[indiceMano] = indiceSeleccionada;
        cartaTurno += costeCarta;

        Debug.Log("Carta enviada a la mano " + (manoDer ? "derecha" : "izquierda") + ". Restantes este turno: " + (maximoCartasUso - cartaTurno));
        return true;
    }

    private int BuscarIndiceCartaSeleccionada()
    {
        for (int i = 0; i < juego.Length; i++)
        {
            if (juego[i] != null && juego[i].cartaSel)
            {
                return i;
            }
        }
        return -1;
    }

    private Vector3 ObtenerPosicionMano(bool esDiestro, int numMano, float zActual)
    {
        float x = (numMano == 1) ? 13f : 11f;
        if (!esDiestro) x = -x;
        return new Vector3(x, 1f, zActual);
    }

    private Vector3 ObtenerPosicionMesa(int indiceMesa, float zActual)
    {
        if (indiceMesa < 4)
        {
            return new Vector3(-2f * (4 - indiceMesa), -4.69f, zActual);
        }
        return new Vector3(2f * (4 - (indiceMesa - 4)), -4.69f, zActual);
    }

    private void MostrarCartasIniciales()
    {
        for (int i = 0; i < 4; i++)
        {
            RellenarHueco(i, false);
        }
        for (int i = 4; i < 8; i++)
        {
            RellenarHueco(i, true);
        }
    }

    private void RellenarHueco(int indiceMesa, bool esDiestro)
    {
        if (indiceMesa < 0 || indiceMesa >= juego.Length) return;

        Carta nueva = SeleccionarCartaAleatoria(esDiestro);
        if (nueva != null)
        {
            nueva.gameObject.SetActive(true);
            nueva.transform.position = ObtenerPosicionMesa(indiceMesa, nueva.transform.position.z);
            juego[indiceMesa] = nueva;
        }
    }

    private Carta SeleccionarCartaAleatoria(bool esDiestro)
    {
        List<Carta> disponibles = ObtenerCartasDisponibles(esDiestro);

        if (disponibles.Count == 0)
        {
            ReciclarDescartes(esDiestro);
            disponibles = ObtenerCartasDisponibles(esDiestro);
        }

        if (disponibles.Count == 0)
        {
            return null;
        }

        return disponibles[Random.Range(0, disponibles.Count)];
    }

    private List<Carta> ObtenerCartasDisponibles(bool esDiestro)
    {
        List<Carta> disponibles = new List<Carta>();
        foreach (Carta c in baraja)
        {
            if (c.esDiestro == esDiestro && !c.gameObject.activeInHierarchy && !c.Usada)
            {
                disponibles.Add(c);
            }
        }
        return disponibles;
    }

    private void ReciclarDescartes(bool esDiestro)
    {
        foreach (Carta c in baraja)
        {
            if (c.esDiestro == esDiestro && !c.gameObject.activeInHierarchy)
            {
                c.Usada = false;
            }
        }
    }

    private void ActualizarContadoresVisuales()
    {
        int enBaraja = 0;
        int enDescartes = 0;

        foreach (Carta c in baraja)
        {
            if (!c.gameObject.activeInHierarchy)
            {
                if (c.Usada) enDescartes++;
                else enBaraja++;
            }
        }

        if (BarajaVista != null) BarajaVista.ActualizarNumBaraja(enBaraja);
        if (PilaDescartes != null) PilaDescartes.ActualizarNumBaraja(enDescartes);
    }

    public void IniciarTurno()
    {
        AudioManager.instance.PlayClick();
        if (!GestorCombate.Instance.esTurnoJugador || GestorCombate.Instance.combateTerminado)
        {
            return;
        }

        List<Carta> cartasIzq = RecogerCartasEnManos(posManosIzq);
        List<Carta> cartasDer = RecogerCartasEnManos(posManosDer);

        GestorCombate.Instance.EjecutarTurnoJugador(cartasIzq, cartasDer);
    }
    public void FinalizarTurnoCartas()
    {
        DescartarYRellenarManos(posManosIzq, false);
        DescartarYRellenarManos(posManosDer, true);

        cartaTurno = 0;
        LiberarTodasLasManos();
        ActualizarContadoresVisuales();
    }

    private List<Carta> RecogerCartasEnManos(int[] posicionesManos)
    {
        List<Carta> resultado = new List<Carta>();
        for (int i = 0; i < posicionesManos.Length; i++)
        {
            int indiceMesa = posicionesManos[i];
            if (indiceMesa != -1 && juego[indiceMesa] != null)
            {
                resultado.Add(juego[indiceMesa]);
            }
        }
        return resultado;
    }

    private void DescartarYRellenarManos(int[] posicionesManos, bool esDiestro)
    {
        for (int i = 0; i < posicionesManos.Length; i++)
        {
            int indiceMesa = posicionesManos[i];
            if (indiceMesa != -1)
            {
                Carta usada = juego[indiceMesa];
                usada.Usada = true;
                usada.enMano = false;
                usada.gameObject.SetActive(false);

                RellenarHueco(indiceMesa, esDiestro);
                posicionesManos[i] = -1;
            }
        }
    }

    private void LiberarTodasLasManos()
    {
        foreach (Tablero mano in manosRegistradas)
        {
            if(mano != null)
               mano.LiberarMano();
        }
    }
}
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    [Header("Estadísticas")]
    public float vidaMaxima = 100f;
    public int pesoMaximoJugador = 2;
    public int slotsPorMano = 1;
    [HideInInspector] public float vidaActual;
    public float danoEstadoBase = 5f;
    public float danoAtaqueMin = 25f;
    public float danoAtaqueMax = 30f;
    public float cantidadCura = 20f;

    [Header("Gimmick")]
    public bool usarGimmick = true;
    public GameObject accionEspecialEnemigo;
    
    [Header("Estado y Referencias Visuales")]
    [HideInInspector] public bool estado = false;
    [HideInInspector] public float danoEstadoExtra = 0f;
    public GameObject imagenEstado;
    public GameObject ataqueEnemigo;
    public GameObject curaEnemigo;
    public BarraVida3D barraDeVida;

    [Header("IA - Pesos y Umbrales")]
    [Range(0f, 1f)] public float umbralVidaBajaJugador = 0.35f;
    [Range(0f, 1f)] public float umbralVidaBajaEnemigo = 0.35f;
    public float pesoAtaqueBase = 70f;
    public float pesoCuraBase = 30f;
    public float bonusAtaqueJugadorBajo = 45f;
    public float bonusCuraEnemigoBajo = 50f;

    [Header("IA - Gimmick")]
    [Range(0f, 1f)] public float probabilidadGimmickInicial = 0.10f;
    public float pesoGimmickBase = 12f;
    public float bonusGimmickNeutro = 15f;

    [Header("Referencias")]
    public PlayerScript jugadorRef;

    protected const int ACCION_ATAQUE = 0;
    protected const int ACCION_CURA = 1;
    protected const int ACCION_GIMMICK = 2;

    protected int accionActual;

    protected virtual void Awake()
    {
        OcultarIntenciones();
        if (imagenEstado != null) imagenEstado.SetActive(false);
    }

    public virtual void Inicializar()
    {
        vidaActual = vidaMaxima;
        estado = false;
        danoEstadoExtra = 0f;
        if (imagenEstado != null) imagenEstado.SetActive(false);
        ActualizarVisual();
    }
    public bool EstaMuerto()
    {
        return vidaActual <= 0f;
    }

    public virtual void DecidirSiguienteAccion()
    {
        OcultarIntenciones();
        accionActual = ElegirAccion(false);

        if (accionActual == ACCION_ATAQUE)
        {
            if (ataqueEnemigo != null) ataqueEnemigo.SetActive(true);
        }
        else
        {
            if (curaEnemigo != null) curaEnemigo.SetActive(true);
        }
    }

    public virtual void EjecutarAccion(PlayerScript jugador, float reduccionDano)
    {
        if (jugador != null) jugadorRef = jugador;
        OcultarIntenciones();

        if (accionActual == ACCION_ATAQUE)
        {
            AtacarJugador(jugador, reduccionDano);
        }
        else
        {
            Curar(cantidadCura);
        }
    }

    protected int ElegirAccion(bool permitirGimmick)
    {
        float ratioEnemigo = (vidaMaxima > 0f) ? Mathf.Clamp01(vidaActual / vidaMaxima) : 1f;
        float ratioJugador = ObtenerRatioVidaJugador();

        bool enemigoVidaBaja = ratioEnemigo <= umbralVidaBajaEnemigo;
        bool jugadorVidaBaja = ratioJugador <= umbralVidaBajaJugador;

        // Tirada de gimmick antes de los pesos
        if (permitirGimmick && Random.value < probabilidadGimmickInicial)
        {
            return ACCION_GIMMICK;
        }

        // Pesos base (ataque > cura) y ajustes por vida
        float pesoAtaque = pesoAtaqueBase;
        float pesoCura = pesoCuraBase;
        float pesoGimmick = permitirGimmick ? pesoGimmickBase : 0f;

        if (jugadorVidaBaja)
        {
            pesoAtaque += bonusAtaqueJugadorBajo;
        }

        if (enemigoVidaBaja)
        {
            pesoCura += bonusCuraEnemigoBajo;
        }

        // Si ninguno tiene vida baja, el gimmick sube un poco
        if (permitirGimmick && !jugadorVidaBaja && !enemigoVidaBaja)
        {
            pesoGimmick += bonusGimmickNeutro;
        }

        // Probabilidades con pesos ponderados
        pesoAtaque = Mathf.Max(0f, pesoAtaque);
        pesoCura = Mathf.Max(0f, pesoCura);
        pesoGimmick = Mathf.Max(0f, pesoGimmick);

        float total = pesoAtaque + pesoCura + pesoGimmick;
        if (total <= 0f)
        {
            return ACCION_ATAQUE;
        }

        float tirada = Random.Range(0f, total);

        if (!permitirGimmick)
        {
            return (tirada < pesoAtaque) ? ACCION_ATAQUE : ACCION_CURA;
        }

        if (tirada < pesoAtaque)
        {
            return ACCION_ATAQUE;
        }
        else if (tirada < pesoAtaque + pesoCura)
        {
            return ACCION_CURA;
        }
        else
        {
            return ACCION_GIMMICK;
        }
    }

    protected float ObtenerRatioVidaJugador()
    {
        if (jugadorRef == null)
        {
            jugadorRef = FindFirstObjectByType<PlayerScript>();
        }

        if (jugadorRef == null || jugadorRef.vidaMaxima <= 0f)
        {
            return 1f;
        }

        return Mathf.Clamp01(jugadorRef.vidaActual / jugadorRef.vidaMaxima);
    }
    protected void AtacarJugador(PlayerScript jugador, float reduccionDano)
    {
        AudioManager.instance.PlayEataque();
        float danoAleatorio = Random.Range(danoAtaqueMin, danoAtaqueMax);
        danoAleatorio = Mathf.Max(0f, danoAleatorio - reduccionDano);
        jugador.RecibirDano(danoAleatorio);
    }

    protected void MostrarIntencionEspecial()
    {
        if (accionEspecialEnemigo != null)
        {
            accionEspecialEnemigo.SetActive(true);
            if (ataqueEnemigo != null) ataqueEnemigo.SetActive(false);
            if (curaEnemigo != null) curaEnemigo.SetActive(false);
        }
        else if (ataqueEnemigo != null)
        {
            ataqueEnemigo.SetActive(true);
            if (curaEnemigo != null) curaEnemigo.SetActive(false);
        }
    }

    public void AplicarEstado()
    {
        estado = true;
        if (imagenEstado != null) imagenEstado.SetActive(true);
    }

    public void AplicarEfectoEstado()
    {
        if (estado)
        {
            float danoEstado = danoEstadoBase + danoEstadoExtra;
            vidaActual = Mathf.Clamp(vidaActual - danoEstado, 0f, vidaMaxima);
            estado = false;
            danoEstadoExtra = 0f;

            if (imagenEstado != null) imagenEstado.SetActive(false);
            Debug.Log("El estado ha hecho " + danoEstado + " puntos de daño al enemigo");
            ActualizarVisual();
        }
    }

    public void RecibirDano(float cantidad)
    {
        vidaActual = Mathf.Clamp(vidaActual - cantidad, 0f, vidaMaxima);
        Debug.Log("Has hecho " + cantidad + " puntos de daño al enemigo");
        ActualizarVisual();
    }

    public void Curar(float cantidad)
    {
        AudioManager.instance.PlayEcura();
        vidaActual = Mathf.Clamp(vidaActual + cantidad, 0f, vidaMaxima);
        Debug.Log("El enemigo se ha curado " + cantidad + " puntos de salud");
        ActualizarVisual();
    }

    public void ActualizarVisual()
    {
        if (barraDeVida != null)
        {
            barraDeVida.ActualizarVida(vidaActual, vidaMaxima);
        }
    }

    protected virtual void OcultarIntenciones()
    {
        if (ataqueEnemigo != null) ataqueEnemigo.SetActive(false);
        if (curaEnemigo != null) curaEnemigo.SetActive(false);
        if (accionEspecialEnemigo != null) accionEspecialEnemigo.SetActive(false);
    }
}
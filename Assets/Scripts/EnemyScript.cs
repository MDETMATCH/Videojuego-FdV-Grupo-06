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
        accionActual = Random.Range(0, 10);

        if (accionActual < 7)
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
        OcultarIntenciones();

        if (accionActual < 7)
        {
            AtacarJugador(jugador, reduccionDano);
        }
        else
        {
            Curar(cantidadCura);
        }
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
        }
        else if (ataqueEnemigo != null)
        {
            ataqueEnemigo.SetActive(true);
        }

        ataqueEnemigo.SetActive(false);
        curaEnemigo.SetActive(false);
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
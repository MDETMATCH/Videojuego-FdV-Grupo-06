using UnityEngine;

public class Enemigo2 : EnemyScript
{
    [Header("Gimmick Enemigo 2")]
    public int pesoRobado = 1;

    void Reset()
    {
        vidaMaxima = 120f;
        pesoMaximoJugador = 3;
    }

    public override void DecidirSiguienteAccion()
    {
        if (!usarGimmick)
        {
            base.DecidirSiguienteAccion();
            return;
        }

        OcultarIntenciones();
        accionActual = ElegirAccion(true);

        if (accionActual == ACCION_ATAQUE)
        {
            if (ataqueEnemigo != null) ataqueEnemigo.SetActive(true);
        }
        else if (accionActual == ACCION_CURA)
        {
            if (curaEnemigo != null) curaEnemigo.SetActive(true);
        }
        else
        {
            MostrarIntencionEspecial();
            Debug.Log("Intención Enemigo 2: te robará " + pesoRobado + " de peso en el próximo turno");
        }
    }

    public override void EjecutarAccion(PlayerScript jugador, float reduccionDano)
    {
        if (jugador != null) jugadorRef = jugador;

        if (!usarGimmick)
        {
            base.EjecutarAccion(jugador, reduccionDano);
            return;
        }

        OcultarIntenciones();

        if (accionActual == ACCION_ATAQUE)
        {
            AtacarJugador(jugador, reduccionDano);
        }
        else if (accionActual == ACCION_CURA)
        {
            Curar(cantidadCura);
        }
        else
        {
            GestorCartas.Instance.AplicarPenalizacionPeso(pesoRobado);
        }
    }
    }
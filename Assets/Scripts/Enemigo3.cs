using UnityEngine;

public class Enemigo3 : EnemyScript
{
    void Reset()
    {
        vidaMaxima = 150f;
        pesoMaximoJugador = 4;
        slotsPorMano = 2;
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
            Debug.Log("Intención Enemigo 3: bloqueará 1 mano en el próximo turno");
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
            GestorCartas.Instance.BloquearManoAleatoria();
        }
    }
}
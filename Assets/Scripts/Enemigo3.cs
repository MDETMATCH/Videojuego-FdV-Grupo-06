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
        accionActual = Random.Range(10, 11);

        if (accionActual < 6)
        {
            if (ataqueEnemigo != null) ataqueEnemigo.SetActive(true);
        }
        else if (accionActual < 8)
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
        if (!usarGimmick)
        {
            base.EjecutarAccion(jugador, reduccionDano);
            return;
        }

        OcultarIntenciones();

        if (accionActual < 6)
        {
            AtacarJugador(jugador, reduccionDano);
        }
        else if (accionActual < 8)
        {
            Curar(cantidadCura);
        }
        else
        {
            GestorCartas.Instance.BloquearManoAleatoria();
        }
    }
}
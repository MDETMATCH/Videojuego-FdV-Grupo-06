using UnityEngine;

public class Enemigo1 : EnemyScript
{
    [Header("Tutorial")]
    public GameObject panelTutorial;

    private bool primerTurno = true;

    void Reset()
    {
        vidaMaxima = 100f;
        pesoMaximoJugador = 2;
    }

    public override void Inicializar()
    {
        base.Inicializar();
        primerTurno = true;

        if (panelTutorial != null)
        {
            panelTutorial.SetActive(true);
        }
        else
        {
            Debug.Log("TUTORIAL: Primero actúa tu mano izquierda (Defensa/Estado), luego el enemigo, y después tu mano derecha (Daño/Cura). ¡Prueba combinaciones de objetos para descubrir sinergias!");
        }
    }

    public override void EjecutarAccion(PlayerScript jugador, float reduccionDano)
    {
        base.EjecutarAccion(jugador, reduccionDano);

        if (primerTurno)
        {
            primerTurno = false;
            if (panelTutorial != null)
            {
                panelTutorial.SetActive(false);
            }
        }
    }
}
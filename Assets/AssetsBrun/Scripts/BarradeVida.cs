using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class BarraDeVida : MonoBehaviour
{
 
    public Image barraDeVida;

    public TextMeshProUGUI textoVida;

    public void ActualizarVida(float vidaActual, float vidaMaxima)
    {
        float aux = vidaActual;
        if (vidaMaxima > 0 && barraDeVida != null)
        {
            if(vidaActual>=0 && vidaActual<=vidaMaxima){
                barraDeVida.fillAmount = vidaActual / vidaMaxima;
            }
            if(vidaActual<0){
                aux=0;
            }
            if(vidaActual>vidaMaxima){
                aux=vidaMaxima;
            }
        }
        

        if (textoVida != null)
        {
            textoVida.text = aux.ToString("F0");
        }
    
    }
}

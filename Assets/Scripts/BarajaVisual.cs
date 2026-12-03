using TMPro;
using UnityEngine;

public class BarajaVisual : MonoBehaviour
{
    public TextMeshPro textoUso;
    public int tamanoMaximo = 20;

    public void ActualizarNumBaraja(int numero)
    {
        if (textoUso != null)
        {
            textoUso.text = numero + "/" + tamanoMaximo;
        }
    }
}

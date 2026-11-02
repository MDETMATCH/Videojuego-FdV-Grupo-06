using TMPro;
using UnityEngine;

public class BarajaVisual : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshPro textoUso;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ActualizarNumBaraja(int numero)
    {
        textoUso.text=numero.ToString() + "/20"; 
    }
}

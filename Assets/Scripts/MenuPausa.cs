using UnityEngine;
using UnityEngine.InputSystem;

public class MenuPausa : MonoBehaviour
{

    public GameObject menuPausa;
    public GameObject botonPausa;
    public GameObject menuInicio;
    public bool juegoPausado = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is create

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (juegoPausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Pausar()
    {
        menuPausa.SetActive(true);
        botonPausa.SetActive(false);
        Time.timeScale = 0;
        juegoPausado = true;
    }

    public void Reanudar()
    {
        menuPausa.SetActive(false);
         botonPausa.SetActive(true);
        Time.timeScale = 1;
        juegoPausado = false;
    }

    public void salir()
    {
        menuPausa.SetActive(false);
        botonPausa.SetActive(true);
        menuInicio.SetActive(true);
        Time.timeScale = 0;
    }

}


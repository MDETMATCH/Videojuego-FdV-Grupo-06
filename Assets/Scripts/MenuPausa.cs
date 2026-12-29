using UnityEngine;
using UnityEngine.InputSystem;

public class MenuPausa : MonoBehaviour
{

    public GameObject menuPausa;
    public GameObject botonPausa;
    public GameObject menuInicio;
    public static bool juegoPausado = false;
    public bool ajustes = false;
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
        AudioManager.instance.PlayClick();
        menuPausa.SetActive(true);
        botonPausa.SetActive(false);
        Time.timeScale = 0;
        juegoPausado = true;
    }

    public void Ajustes(){
        AudioManager.instance.PlayClick();
        menuInicio.SetActive(false);
        menuPausa.SetActive(true);
        Time.timeScale = 0;
        ajustes = true;
    }

    public void Reanudar()
    {
        AudioManager.instance.PlayClick();
        if(ajustes){
            menuPausa.SetActive(false);
            botonPausa.SetActive(true);
            menuInicio.SetActive(true);
            ajustes = false;
        }
        else{
        menuPausa.SetActive(false);
        botonPausa.SetActive(true);
        Time.timeScale = 1;
        juegoPausado = false;
        }
    }

    public void salir()
    {
        AudioManager.instance.PlayAtras();
        menuPausa.SetActive(false);
        botonPausa.SetActive(true);
        menuInicio.SetActive(true);
        Time.timeScale = 0;
        ajustes = false;
    }

}


using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;


public class MenuInicio : MonoBehaviour
{

    public GameObject menuInicio;
    public static bool nuevaPartida = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    


    public void NuevaPartida()
    {
        AudioManager.instance.PlayClick();
        menuInicio.SetActive(false);
        Time.timeScale = 1;
        nuevaPartida = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Continuar()
    {
        AudioManager.instance.PlayClick();
        menuInicio.SetActive(false);
        Time.timeScale = 1;
       
    }

    public void salir()
    {
        AudioManager.instance.PlayAtras();
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else 
            Application.Quit();
        #endif
        
    }
}

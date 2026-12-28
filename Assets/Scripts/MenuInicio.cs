using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;


public class MenuInicio : MonoBehaviour
{

    public GameObject menuInicio;
    public static bool nuevaPartida = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    


    public void NuevaPartida()
    {
        menuInicio.SetActive(false);
        Time.timeScale = 1;
        nuevaPartida = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Continuar()
    {
        menuInicio.SetActive(false);
        Time.timeScale = 1;
    }

    public void salir()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else 
            Application.Quit();
        #endif
        
    }
}

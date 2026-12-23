using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;


public class MenuInicio : MonoBehaviour
{

    public GameObject menuInicio;
    public bool nuevaPartida = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nuevaPartida = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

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

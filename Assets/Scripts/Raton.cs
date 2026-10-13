using UnityEngine;

public class Raton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Camera camara;
    public Vector2 posRaton;

    public GameObject Carta;
    void Start()
    {
        camara=Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        posRaton=camara.ScreenToWorldPoint(Input.mousePosition);
        if (Input.GetMouseButtonDown(0))
        {
           // Carta.      
        }
    }
}

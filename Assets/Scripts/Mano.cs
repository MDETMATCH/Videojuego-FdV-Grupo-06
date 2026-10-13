using UnityEngine;

public class Mano : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool esDiestro;

    public GameObject CartaSeleccionada;
    void Start()
    {
        
    }
    void OnMouseDown()
    {
        Carta c1=CartaSeleccionada.GetComponent<Carta>();
        if (c1.cartaSel)
        {
            if (esDiestro)
            {
                c1.transform.position=gameObject.transform.position;
                Destroy(c1,4f);
            }
            else
            {
                c1.transform.position=gameObject.transform.position;
                Destroy(c1,4f);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}

using System;
using UnityEngine;

public class Carta : MonoBehaviour
{
    //Cuando tenga hecho tambien la ranura, vamos a crear un gameObject de la ranura
    // gameObject ranuraPrefab;
    private float desSelecCarta=2f;
    public bool cartaSel=false;
    public float poder;
    public bool esDiestro;
    private Rigidbody _rigid;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        _rigid=GetComponent<Rigidbody>();
    }

    /*void OnMouseEnter()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!cartaSel)
            {
                SeleccionarCarta();
                cartaSel=true;
            }
            else
            {
                NoSeleccionarCarta();
                cartaSel=false;
            }
        }
    }
    */
    // Update is called once per frame
    void OnMouseDown()
    {
        if (!cartaSel)
        {
            SeleccionarCarta();
            cartaSel=true;
        }else
        {
            NoSeleccionarCarta();
            cartaSel=false;
        }
    }
    void Update()
    {

        

    }
    private void SeleccionarCarta()
    {
        transform.position=new Vector3(transform.position.x,transform.position.y + desSelecCarta,transform.position.z);    
    }
    private void NoSeleccionarCarta()
    {
        transform.position=new Vector3(transform.position.x, transform.position.y- desSelecCarta,transform.position.z);
    }
    public virtual void DefinirTipos()
    {
        
    }
}

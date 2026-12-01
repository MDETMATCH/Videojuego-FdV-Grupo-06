using System;
using UnityEngine;
using System.Collections.Generic;
using Object = System.Object;
using TMPro;

public class Carta : MonoBehaviour
{
    //Cuando tenga hecho tambien la ranura, vamos a crear un gameObject de la ranura
    // gameObject ranuraPrefab;
    private float desSelecCarta=1f;

    public bool enMano=false; 
    public string tipo;
    public string mano;
    public bool cartaSel=false;
    public float poder;
    public float peso;
    public bool esDiestro;
    public string nombre;
    public TMP_Text textoCarta;
    private Rigidbody _rigid;

    public bool Usada;
    private GestorCombate gestor;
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
        if (!GestorCombate.Instance.esTurnoJugador || GestorCombate.Instance.combateTerminado)
        {
            return;   
        }
        
        if(!enMano){
            if (!cartaSel)
            {
                if (GestorCartas.EstaSeleccionada())
                {
                    SeleccionarCarta();
                    cartaSel=true;
                    Debug.Log("Selecciono una carta por otra");
                }
                else
                {
                    SeleccionarCarta();
                    cartaSel=true; 
                    Debug.Log("Selecciono una carta"); 
                }
            
            }else
            {
                NoSeleccionarCarta();
                cartaSel=false;
                Debug.Log("Deselecciono una carta"); 
            }
        }
    }
    void Update()
    {

        

    }
    private void SeleccionarCarta()
    {
        transform.position=new Vector3(transform.position.x,transform.position.y + desSelecCarta,transform.position.z);    
    }
    public void NoSeleccionarCarta()
    {
        transform.position=new Vector3(transform.position.x, transform.position.y- desSelecCarta,transform.position.z);
    }
    
}

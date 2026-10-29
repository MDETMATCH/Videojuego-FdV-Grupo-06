using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class GestorCartas : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public GameObject cartaDaño;
    public GameObject cartaCura;
    public GameObject cartaDefensa;
    public GameObject cartaEstados;
    public static List<Carta> baraja;
    public static bool InicioRonda=true;

    public static int posManoIzq=-1;
    public static int posManoDer=-1;
    //public GameObject CartaPrefab;
    private static int cantidad;
    void Start()
    {
        cantidad=0;
        baraja=new List<Carta>();
        for(int i = 0; i < 4; i++)
        {
            GameObject Daño=Instantiate(cartaDaño,new Vector3(-2*(4-i),cartaDaño.transform.position.y,cartaDaño.transform.position.z),Quaternion.identity);
            Carta c1=Daño.GetComponent<Carta>();
            //c1.tipo="Daño";
            //GameObject g1=GameObject.FindGameObjectWithTag("TIPO");
            //g1.GetComponent<Text>().text=c1.tipo;
            baraja.Add(c1);
            cantidad++;
        }  
        for(int i=0;i<4; i++)
        {
            GameObject Cura=Instantiate(cartaCura, new Vector3(2*(4-i),cartaCura.transform.position.y,cartaCura.transform.position.z),Quaternion.identity);
            Carta c1=Cura.GetComponent<Carta>();
            //c1.tipo="Cura";
            //GameObject g1=GameObject.FindGameObjectWithTag("TIPO");
            //g1.GetComponent<Text>().text=c1.tipo;
            baraja.Add(c1);
            cantidad++;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (cantidad==0)
        {
            if (posManoDer==-1)
            {
                if (posManoIzq==-1)
                {
                    MostrarPantalla();
                }
            }
        }
    }
    public static bool EstaSeleccionada()
    {
        InicioRonda=false;
        bool seleccionada=false;
        int i=0;
        while (!seleccionada && i<8)
        {
            seleccionada=baraja[i].cartaSel;
            i++;   
        }
        if (seleccionada)
        {
            baraja[i-1].NoSeleccionarCarta();
            baraja[i-1].cartaSel=false;
        }
        return seleccionada;
    }
    public static bool EnviarMano(bool manoDer)
    {
        InicioRonda=false;
        bool seleccionada=false;
        int i=0;
        while (!seleccionada && i<8 )
        {
            seleccionada=baraja[i].cartaSel;
            i++;
        }
        if (seleccionada)
        {
            seleccionada=false;
            if (manoDer)
            {
                if (baraja[i-1].esDiestro)
                {
                    baraja[i-1].transform.position=new Vector3(12,1,baraja[i-1].transform.position.z);
                    baraja[i-1].enMano=true;
                    baraja[i-1].cartaSel=false;
                    //deck[i-1].NoSeleccionarCarta();
                    seleccionada=true;
                    posManoDer=i-1;
                }
            }
            
            else
            {
                if (!baraja[i-1].esDiestro)
                {
                    baraja[i-1].transform.position=new Vector3(-12,1,baraja[i-1].transform.position.z);
                    baraja[i-1].enMano=true;
                    baraja[i-1].cartaSel=false;
                    //deck[i-1].NoSeleccionarCarta();
                    seleccionada=true;
                    posManoIzq=i-1; 
                }
                

            }

            if (posManoDer!=-1)
            {
                if (posManoIzq!=-1)
                {
                    float poderDano = baraja[posManoIzq].poder;
                    float poderCura = baraja[posManoDer].poder;

                    GestorCombate.Instance.EjecutarTurnoJugador(poderDano, poderCura);
                    
                    baraja[posManoDer].enMano=false;
                    baraja[posManoIzq].enMano=false;
                    baraja[posManoDer].gameObject.SetActive(false);
                    baraja[posManoIzq].gameObject.SetActive(false);
                    cantidad=cantidad-2;
                    InicioRonda=true;
                    posManoDer=-1;
                    posManoIzq=-1;
                }               
            }
        }
        
        return seleccionada;
    }


    void MostrarPantalla()
    {
        for (int i=0;i<4;i++)
        {
            baraja[i].gameObject.SetActive(true);
            baraja[i].transform.position=new Vector3(-2*(4-i),cartaDaño.transform.position.y,cartaDaño.transform.position.z);
            cantidad++;
        }
        for (int i=0;i<4;i++)
        {
            baraja[i+4].gameObject.SetActive(true);
            baraja[i+4].transform.position=new Vector3(2*(4-i),cartaCura.transform.position.y,cartaCura.transform.position.z);
            cantidad++;
        }
    }
    
}
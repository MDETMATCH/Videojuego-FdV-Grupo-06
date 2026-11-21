using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class GestorCartas : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public GameObject cartaDaño;
    public GameObject cartaCura;

    public GameObject cartaDefensa;

    /*De momento, las cartas de estado no las tenemos
    definidas del todo, entonces se pone una carta general
    y luego se van añadiendo las necesarias*/
    public GameObject cartaEstado;

    public BarajaVisual BarajaVista;
    public static int tamBarajaMax=20;

    //Vamos a meter un contador de cartas usadas en cada tipo de mano
    public static int cartasUseManoIzq;
    public static int cartasUseManoDer;
    /*Tengo que crear una randomización de las cartas que sea 
    efectiva para que pueda generar una sensación de aleatoriedad.
    Ademas de poder crear una baraja de descartes*/
    public static List<Carta> baraja;

    //Creo un Array de cartas en el que vamos a ir colocando las cartas que entran en juego
    public static Carta[] juego;

    public static bool InicioRonda=true;
    public static bool turnoIniciado = false;
    
    public static int posManoIzq=-1;
    public static int posManoDer=-1;

    private static int numEnBaraja;

    //public GameObject CartaPrefab;
    private static int cantidad;
    void Start()
    {
        numEnBaraja=tamBarajaMax;
        cartasUseManoIzq=0;
        cartasUseManoDer=0;
        cantidad=tamBarajaMax;
        baraja=new List<Carta>();
        juego=new Carta[8];
        for(int i=0; i<6; i++)
        {
            GameObject Defensa=Instantiate(cartaDefensa);
            Carta def=Defensa.GetComponent<Carta>();
            if (i < 3)
            {
                def.nombre="Plato";
            }
            else
            {
                def.nombre="Papel Albal";
            }
            ConfigurarTextoCarta(def, "(De)");
            def.gameObject.SetActive(false);
            //c1.tipo="Daño";
            //GameObject g1=GameObject.FindGameObjectWithTag("TIPO");
            //g1.GetComponent<Text>().text=c1.tipo;
            baraja.Add(def);
        }

        for (int i=0; i<4; i++)
        {
            GameObject Estado=Instantiate(cartaEstado);
            Carta es=Estado.GetComponent<Carta>();
             if (i < 2)
            {
                es.nombre="Mechero";
            }
            else
            {
                es.nombre="Cutter Ox";
            }
            ConfigurarTextoCarta(es, "(E)");
            es.gameObject.SetActive(false);
            //c1.tipo="Daño";
            //GameObject g1=GameObject.FindGameObjectWithTag("TIPO");
            //g1.GetComponent<Text>().text=c1.tipo;
            baraja.Add(es);
        }
        for(int i = 0; i < 6; i++)
        {
            GameObject Daño=Instantiate(cartaDaño);
            Carta c1=Daño.GetComponent<Carta>();
             if (i < 3)
            {
                c1.nombre="Tenedor";
            }
            else
            {
                c1.nombre="Cuchillo";
            }
            ConfigurarTextoCarta(c1, "(D)");
            c1.gameObject.SetActive(false);
            //c1.tipo="Daño";
            //GameObject g1=GameObject.FindGameObjectWithTag("TIPO");
            //g1.GetComponent<Text>().text=c1.tipo;
            baraja.Add(c1);
        }  
        for(int i=0; i<4 ; i++)
        {
            GameObject Cura=Instantiate(cartaCura);
            Carta c1=Cura.GetComponent<Carta>();
             if (i < 2)
            {
                c1.nombre="Desodorante";
            }
            else
            {
                c1.nombre="Bocata BQ";
            }
            ConfigurarTextoCarta(c1, "(C)");
            c1.gameObject.SetActive(false);
            //c1.tipo="Cura";
            //GameObject g1=Game
            //Object.FindGameObjectWithTag("TIPO");
            //g1.GetComponent<Text>().text=c1.tipo;
            baraja.Add(c1);
        }
        MostrarPantalla();
        
    }
    private void ConfigurarTextoCarta(Carta carta,string etiqueta)
    {
        carta.textoCarta.text = $"{carta.nombre}{etiqueta}";
    }

    // Update is called once per frame
    void Update()
    {
        BarajaVista.ActualizarNumBaraja(numEnBaraja);
        if (InicioRonda && cantidad==0)
        {
            if (posManoDer==-1)
            {
                if (posManoIzq==-1)
                {
                    cantidad=tamBarajaMax;
                    numEnBaraja=tamBarajaMax;
                    cartasUseManoDer=0;
                    cartasUseManoIzq=0;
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
            seleccionada=juego[i].cartaSel;
            i++;   
        }
        if (seleccionada)
        {
            juego[i-1].NoSeleccionarCarta();
            juego[i-1].cartaSel=false;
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
            seleccionada=juego[i].cartaSel;
            i++; //Buscas la posición de la carta seleccionada
        }
        if (seleccionada)
        {
            seleccionada=false;
            if (manoDer)
            {
                if (juego[i-1].esDiestro) //Si es de la mano derecha
                {
                    juego[i-1].transform.position=new Vector3(12,1,juego[i-1].transform.position.z);
                    juego[i-1].enMano=true;
                    juego[i-1].cartaSel=false;
                    seleccionada=true;
                    posManoDer=i-1;
                    Debug.Log("Se envia a la mano derecha");
                }
            }else
            {
                if (!juego[i-1].esDiestro)
                {
                    juego[i-1].transform.position=new Vector3(-12,1,juego[i-1].transform.position.z);
                    juego[i-1].enMano=true;
                    juego[i-1].cartaSel=false;
                    seleccionada=true;
                    posManoIzq=i-1; 
                    Debug.Log("Se envia a la mano izquierda");
                }
            }

            
        }
        
        return seleccionada;
    }


    void MostrarPantalla()
    {
        QuitarUso();
        for (int i=0;i<4;i++)
        {
            Carta nueva=SeleccionRandomCartaIzq();
            if(nueva!=null){
                nueva.gameObject.SetActive(true);
                nueva.transform.position=new Vector3(-2*(4-i),-2,nueva.transform.position.z);
                juego[i]=nueva;
                numEnBaraja--;
            }
        }
        for (int i=0;i<4;i++)
        {
            Carta nueva=SeleccionRandomCartaDer();
            if(nueva!=null){
                nueva.gameObject.SetActive(true);
                nueva.transform.position=new Vector3(2*(4-i),-2,nueva.transform.position.z);
                juego[i+4]=nueva;
                numEnBaraja--;
            }
        }
    }

    static Carta SeleccionRandomCartaIzq()
    {        
        int pos=Random.Range(0,10);
        while (baraja[pos].gameObject.activeInHierarchy || baraja[pos].Usada)
        {
            pos=Random.Range(0,10);
        }
        
        return baraja[pos];
    }
    static Carta SeleccionRandomCartaDer()
    {
        
        int pos=Random.Range(10,20);
        while (baraja[pos].gameObject.activeInHierarchy || baraja[pos].Usada)
        {
            pos=Random.Range(10,20);
        }
        

        return baraja[pos];
    }
    static void RellenarHuecos(int HuecoIzq, int HuecoDer)
    {

        //Rellenar Mano derecha
        Carta der=SeleccionRandomCartaDer();
        if (der!=null)
        {
            der.gameObject.SetActive(true);
            der.transform.position=new Vector3(2*(4-(HuecoDer-4)),-2,der.transform.position.z);
            juego[HuecoDer]=der;
            numEnBaraja--;
            cartasUseManoDer++;
        }

        //Rellenar Mano izquierda
        Carta izq=SeleccionRandomCartaIzq();

        if (izq!=null)
        {
            izq.gameObject.SetActive(true);
            izq.transform.position=new Vector3(-2*(4-HuecoIzq),-2,izq.transform.position.z);
            juego[HuecoIzq]=izq;
            numEnBaraja--;
            cartasUseManoIzq++;
        }
    }

    void QuitarUso()
    {
        for (int i=0;i<20;i++)
        {
            baraja[i].Usada=false;
        }
    }

    public void IniciarTurno()
    {
        turnoIniciado=true;
        if (posManoDer!=-1 && posManoIzq != -1)
        {
            Carta cartaIzq = juego[posManoIzq];
            Carta cartaDer = juego[posManoDer];
                
            GestorCombate.Instance.EjecutarTurnoJugador(cartaIzq, cartaDer);

            if (GestorCombate.Instance.combateTerminado)
            {
                return;
            }
            
            turnoIniciado = false;
            cartaDer.Usada=true;
            cartaIzq.Usada=true;
            cartaDer.enMano=false;
            cartaIzq.enMano=false;
            cartaDer.gameObject.SetActive(false);
            cartaIzq.gameObject.SetActive(false);
            cantidad-=2;
            if((cartasUseManoIzq)<6 && (cartasUseManoDer)<6){
                RellenarHuecos(posManoIzq,posManoDer);
            }
            posManoDer=-1;
            posManoIzq=-1;
            InicioRonda=true;
            Debug.Log("Faltan:" + cantidad + "Cartas");
        }
    }
    
}
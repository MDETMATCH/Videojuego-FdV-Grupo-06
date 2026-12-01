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
    public BarajaVisual PilaDescartes;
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
    
    public static int posManoIzq1;
    public static int posManoIzq2;
    public static int posManoDer1;
    public static int posManoDer2;

    private static int numEnBaraja;

    //public GameObject CartaPrefab;
    private static int cantidad;
    public static int cartaTurno;
    //IMPORTANTISIMO:La siguiente variable va a definir el número de cartas que se pueden
    //utilizar como máximo en cada turno, para tenerlo en cuenta en los otros combates
    public static int maximoCartasUso=2;
    void Start()
    {
        posManoDer1=-1;
        posManoDer2=-1;
        posManoIzq1=-1;
        posManoIzq2=-1;
        cartaTurno=0;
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
            if(i<1){
                def.nombre="Manta";
                def.tipo = "Defensa2";
                def.poder = def.poder*2+5;
                def.peso++;
            }
            else if (i < 3)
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
            if(i<1){
                es.nombre="Bombilla";
                es.tipo = "Estado2";
                es.poder = es.poder*2;
                es.peso++;
            }
            else if (i < 2)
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
            if(i<1){
                c1.nombre="sarten";
                c1.tipo = "Daño2";
                c1.poder = c1.poder*2+5;
                c1.peso++;
            }
            else if (i < 3)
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
            if(i<1){
                c1.nombre="Macarrones con tomate";
                c1.tipo = "Cura2";
                c1.poder = c1.poder*2+5;
                c1.peso++;
            }
            else if (i < 2)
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
        if(etiqueta.Equals("(De)")){
            carta.textoCarta.text = $"{carta.nombre}{etiqueta} Aplica {carta.poder-5}-{carta.poder} de defensa";
        }
        else if(etiqueta.Equals("(E)")){
            carta.textoCarta.text = $"{carta.nombre}{etiqueta} Quema al enemigo y provoca {carta.poder} de daño por 2 turnos";
        }
        else if(etiqueta.Equals("(D)")){
            carta.textoCarta.text = $"{carta.nombre}{etiqueta} Haz {carta.poder-5}-{carta.poder} daño al enemigo";
        }
        else if(etiqueta.Equals("(C)")){ 
            carta.textoCarta.text = $"{carta.nombre}{etiqueta} Cúrate {carta.poder} puntos de vida";
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        BarajaVista.ActualizarNumBaraja(numEnBaraja);
        PilaDescartes.ActualizarNumBaraja(12-numEnBaraja);
        /*if (InicioRonda && cantidad==0)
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
        }*/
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
    public static bool EnviarMano(bool manoDer,int mano)
    {
        InicioRonda=false;
        bool seleccionada=false;
        int i=0;
        while (!seleccionada && i<8 )
        {
            seleccionada=juego[i].cartaSel;
            i++; //Buscas la posición de la carta seleccionada
        }
        if (seleccionada && maximoCartasUso>cartaTurno+juego[i-1].peso)
        {
            seleccionada=false;
            if (manoDer)
            {
                if (juego[i-1].esDiestro) //Si es de la mano derecha
                {
                    //juego[i-1].transform.position=new Vector3(,,juego[i-1].transform.position.z);
                    if (mano==1)
                    {
                        juego[i-1].transform.position=new Vector3(13,1,juego[i-1].transform.position.z);
                    }
                    else
                    {
                        juego[i-1].transform.position=new Vector3(11,1,juego[i-1].transform.position.z);
                    }
                    juego[i-1].enMano=true;
                    juego[i-1].cartaSel=false;
                    seleccionada=true;
                    if (mano==1)
                    {
                        posManoDer1=i-1;
                    }
                    else
                    {
                        posManoDer2=i-1;
                    }
                    //posManoDer=i-1;
                    Debug.Log("Se envia a la mano derecha");
                }
            }else
            {
                if (!juego[i-1].esDiestro)
                {
                    if (mano==1)
                    {
                        juego[i-1].transform.position=new Vector3(-13,1,juego[i-1].transform.position.z);
                    }
                    else
                    {
                        juego[i-1].transform.position=new Vector3(-11,1,juego[i-1].transform.position.z);
                    }
                    //juego[i-1].transform.position=new Vector3(,,juego[i-1].transform.position.z);
                    juego[i-1].enMano=true;
                    juego[i-1].cartaSel=false;
                    seleccionada=true;
                    //posManoIzq=i-1;
                    if (mano==1)
                    {
                        posManoIzq1=i-1;
                    }
                    else
                    {
                        posManoIzq2=i-1;
                    } 
                    Debug.Log("Se envia a la mano izquierda");
                }
            }
            Debug.Log(juego[i-1].peso);
            if(juego[i-1].peso == 1) {
                
                cartaTurno += 2;
            }
            else{
                cartaTurno++;
            }
            
            Debug.Log("Se pueden utilizar aun " + (maximoCartasUso-cartaTurno));
            return seleccionada;
            
        }
        return false;
        
    }


    void MostrarPantalla()
    {
        QuitarUso(-1);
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
    static void RellenarHuecos(int HuecoIzq1,int HuecoIzq2, int HuecoDer1,int HuecoDer2)
    {

        //Rellenar Mano derecha
        Carta der1=SeleccionRandomCartaDer();
        if (der1!=null && HuecoDer1!=-1)
        {
            der1.gameObject.SetActive(true);
            der1.transform.position=new Vector3(2*(4-(HuecoDer1-4)),-2,der1.transform.position.z);
            juego[HuecoDer1]=der1;
            //numEnBaraja--;
            //cartasUseManoDer++;
        }

        Carta der2=SeleccionRandomCartaDer();
        if (der2!=null && HuecoDer2!=-1)
        {
            der2.gameObject.SetActive(true);
            der2.transform.position=new Vector3(2*(4-(HuecoDer2-4)),-2,der2.transform.position.z);
            juego[HuecoDer2]=der2;
            //numEnBaraja--;
            //cartasUseManoDer++;
        }
        //Rellenar Mano izquierda
        Carta izq1=SeleccionRandomCartaIzq();

        if (izq1!=null && HuecoIzq1!=-1)
        {
            izq1.gameObject.SetActive(true);
            izq1.transform.position=new Vector3(-2*(4-HuecoIzq1),-2,izq1.transform.position.z);
            juego[HuecoIzq1]=izq1;
            //numEnBaraja--;
            //cartasUseManoIzq++;
        }
        Carta izq2=SeleccionRandomCartaIzq();

        if (izq2!=null && HuecoIzq2!=-1)
        {
            izq2.gameObject.SetActive(true);
            izq2.transform.position=new Vector3(-2*(4-HuecoIzq2),-2,izq2.transform.position.z);
            juego[HuecoIzq2]=izq2;
            //numEnBaraja--;
            //cartasUseManoIzq++;
        }
    }
    
    void QuitarUso(int izq)
    {
        if (izq == -1)
        {
            for (int i=0;i<20;i++)
        {
            if (!baraja[i].gameObject.activeInHierarchy)
            {
                baraja[i].Usada=false;
            }
           
        }
        }else if (izq==0)
        {
            for (int i=0;i<20;i++)
        {
            if (!baraja[i].gameObject.activeInHierarchy && !baraja[i].esDiestro)
            {
                baraja[i].Usada=false;
            }
           
        }
        }else if (izq==1)
        {
           for (int i=0;i<20;i++)
        {
            if (!baraja[i].gameObject.activeInHierarchy && baraja[i].esDiestro)
            {
                baraja[i].Usada=false;
            }
           
        } 
        }
        
    }

    public void IniciarTurno()
    {
        turnoIniciado=true;
        Carta cartaIzq1=null;
        Carta cartaIzq2=null;
        Carta cartaDer1=null;
        Carta cartaDer2=null;
        
        //if (posManoDer!=-1 && posManoIzq != -1)
        //{
        if (posManoIzq1!=-1)
        {
            cartaIzq1 = juego[posManoIzq1];
            
        }
        if (posManoIzq2!=-1)
        {
            cartaIzq2 = juego[posManoIzq2];
        }
        if (posManoDer1!=-1)
        {
            cartaDer1 = juego[posManoDer1];
        }
        if (posManoDer2!=-1)
        {
            cartaDer2 = juego[posManoDer2];
        }
          
                
            GestorCombate.Instance.EjecutarTurnoJugador(cartaIzq1,cartaIzq2, cartaDer1,cartaDer2);

            if (GestorCombate.Instance.combateTerminado)
            {
                return;
            }
            
            turnoIniciado = false;
        /*cartaDer.Usada=true;
        cartaIzq.Usada=true;
        cartaDer.enMano=false;
        cartaIzq.enMano=false;
        cartaDer.gameObject.SetActive(false);
        cartaIzq.gameObject.SetActive(false);
        cantidad-=2;*/
        if (posManoIzq1!=-1)
        {
            cartaIzq1.Usada=true;
            cartaIzq1.enMano=false;
            cartaIzq1.gameObject.SetActive(false);
            numEnBaraja--;
            cartasUseManoIzq++;
        }
         if (posManoIzq2!=-1)
        {
            cartaIzq2.Usada=true;
            cartaIzq2.enMano=false;
            cartaIzq2.gameObject.SetActive(false);
            numEnBaraja--;
            cartasUseManoIzq++;
        }
        if (posManoDer1!=-1)
        {
            cartaDer1.Usada=true;
            cartaDer1.enMano=false;
            cartaDer1.gameObject.SetActive(false);
            numEnBaraja--;
            cartasUseManoDer++;
        }
        if (posManoDer2!=-1)
        {
            cartaDer2.Usada=true;
            cartaDer2.enMano=false;
            cartaDer2.gameObject.SetActive(false);
            numEnBaraja--;
            cartasUseManoDer++;
        }
        if (numEnBaraja==0)
        {
            QuitarUso(-1);
            numEnBaraja=12;
            cartasUseManoDer=0;
            cartasUseManoDer=0;
        }
        else if (numEnBaraja<0)
        {
            QuitarUso(-1);
            numEnBaraja=11;
            cartasUseManoDer=0;
            cartasUseManoDer=0;
        }
        if (cartasUseManoDer>6)
        {
            QuitarUso(1);
            numEnBaraja+=cartasUseManoDer;
            cartasUseManoDer=0;
        }
        if (cartasUseManoIzq>6)
        {
            QuitarUso(0);
            numEnBaraja+=cartasUseManoIzq;
            cartasUseManoIzq=0;
        }
            //if((cartasUseManoIzq)<6 && (cartasUseManoDer)<6){
        RellenarHuecos(posManoIzq1,posManoIzq2,posManoDer1, posManoDer2);
            //}
            posManoDer1=-1;
            posManoDer2=-1;
            posManoIzq1=-1;
            posManoIzq2=-1;
            cartaTurno=0;
            InicioRonda=true;
            Debug.Log("Faltan:" + cantidad + "Cartas");
        //}
    }
    
}
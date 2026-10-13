using UnityEngine;
using UnityEngine.UI;

public class DañoCarta : Carta
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public DañoCarta()
    {
        int num=Random.Range(0,5);
        if (num==0)
        {
            this.poder=10;
        }
        else if(num==1)
        {
            this.poder=11;
        }
        else if(num==2)
        {
            this.poder=12;
        }
        else if(num==3)
        {
            this.poder=13;
        }
        else if(num==4)
        {
            this.poder=14;
        }
        else if(num==5)
        {
            this.poder=15;
        }
        this.esDiestro=false;

    }
    /*void Start()
    {
        
    }
    */

    // Update is called once per frame
    void Update()
    {
        
    }
    public override void DefinirTipos()
    {
        GameObject tipo=GameObject.FindGameObjectWithTag("TIPO");
        tipo.GetComponent<Text>().text="Daño";
        GameObject mano=GameObject.FindGameObjectWithTag("MANO");
        mano.GetComponent<Text>().text="I";
    }
}

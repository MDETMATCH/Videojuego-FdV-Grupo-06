using UnityEngine;
using UnityEngine.UI;

public class CuraCarta : Carta
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public CuraCarta()
    {
        this.poder=10;
        this.esDiestro=true;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public override void DefinirTipos()
    {
        GameObject tipo=GameObject.FindGameObjectWithTag("TIPO");
        tipo.GetComponent<Text>().text="Cura";
        GameObject mano=GameObject.FindGameObjectWithTag("MANO");
        mano.GetComponent<Text>().text="D";
    }
}

using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GestorCartas : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<Carta> deck;
    public GameObject CartaPrefab;
    private int cantidad=0;
    void Start()
    {
        for(int i = 0; i < 4; i++)
        {
            deck.Add(new DañoCarta());
        }  
        for(int i=0;i<4; i++)
        {
            deck.Add(new CuraCarta());
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (cantidad==0)
        {
            MostrarPantalla();
        }
    }

    void MostrarPantalla()
    {
        for (int i=0;i<8;i++)
        {
            Carta c= deck[i];
            if (c is DañoCarta)
            {
                DañoCarta c1= (DañoCarta) c;
                c1.DefinirTipos();
                GameObject carta=Instantiate(c1.gameObject,new Vector3(-6f,-2f+i,0),Quaternion.identity);
            }else if (c is CuraCarta)
            {
                CuraCarta c1= (CuraCarta) c;
                c1.DefinirTipos();
                GameObject carta=Instantiate(c1.gameObject,new Vector3(-6f,-2f+i,0),Quaternion.identity);
            }
        }
    }
}

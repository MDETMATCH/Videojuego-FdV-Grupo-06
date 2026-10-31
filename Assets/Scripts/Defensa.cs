using UnityEngine;
using TMPro;

public class Defensa : MonoBehaviour
{
    public TextMeshProUGUI textoDef;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    public void ActualizarDefensa(float numDef)
    {
        textoDef.text= numDef.ToString();
        gameObject.SetActive(numDef>0);
    }

}

using TMPro;
using UnityEngine;

public class Defensa : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI textoDef;

    void Start()
    {
        //textoDef.text="0";
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ActualizarDefensa(float numDef)
    {
        textoDef.text = numDef.ToString();
        gameObject.SetActive(numDef>0);
    }
}

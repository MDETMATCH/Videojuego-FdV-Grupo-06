using TMPro;
using UnityEngine;

public class Defensa : MonoBehaviour
{
    public TextMeshProUGUI textoDef;

    void Awake()
    {
        gameObject.SetActive(true);
    }

    public void ActualizarDefensa(float numDef)
    {
        if (textoDef != null)
        {
            textoDef.text = Mathf.RoundToInt(numDef).ToString();
        }
        gameObject.SetActive(numDef > 0f);
       
    }
}
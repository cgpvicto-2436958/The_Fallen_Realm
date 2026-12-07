using UnityEngine;
using TMPro;

public class ControllerInterface : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tipsTexte;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangerTipsTexte(string texte) 
    {
        tipsTexte.text = texte;
    }

    public void ResetTipsTexte()
    {
        tipsTexte.text = "";
    }
}

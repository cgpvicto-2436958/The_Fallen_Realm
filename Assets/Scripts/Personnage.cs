using UnityEngine;

public class Personnage : MonoBehaviour
{
    [SerializeField] private int degats;
    [SerializeField] private int pvMax = 100;
    [SerializeField] private PersonnageAnimatorController controllerAnim;
    [SerializeField] private MiniPorteAnimatorController controllerAnimMiniPorte;
    [SerializeField] private GrandePorteAnimatorController controllerAnimGrandePorte;

    [SerializeField] private ControllerInterface controllerInterface;


    private int pv;
    private bool invulnerabilite;
    private bool vivant;
    void Start()
    {
        if (controllerAnim == null)
            controllerAnim = GetComponent<PersonnageAnimatorController>();

        pv = pvMax;
        vivant = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void RecevoirDegats(int degatsRecus) 
    {
        if (!vivant || invulnerabilite)
            return;

        pv -= degatsRecus;

        if (pv <= 0)
        {
            pv = 0;
            vivant = false;
            controllerAnim.mourir = true;
        }
    }

    private int InfligerDegats(int vieAutre) 
    {
        return vieAutre - degats;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MiniPorte"))
        {
            controllerAnimMiniPorte = other.GetComponentInParent<MiniPorteAnimatorController>();
            controllerAnimMiniPorte.joueurProche = true;
            controllerInterface.ChangerTipsTexte("Appuyez sur e pour interagir");
        }

        else if (other.CompareTag("GrandePorte"))
        {
            controllerAnimGrandePorte = other.GetComponentInParent<GrandePorteAnimatorController>();
            controllerAnimGrandePorte.joueurProche = true;
            controllerInterface.ChangerTipsTexte("Appuyez sur e pour interagir");
        }

        else if (other.CompareTag("tipSaut"))
        {
            controllerInterface.ChangerTipsTexte("Appuyez sur espace pour sauter");
        }

        else if (other.CompareTag("tipAccroupir"))
        {
            controllerInterface.ChangerTipsTexte("Appuyez sur control gauche pour s'accroupir");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("tipBouger"))
        {
            controllerInterface.ChangerTipsTexte("Appuyez sur wasd pour bouger");
        }

        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("MiniPorte"))
        {
            if (controllerAnimMiniPorte != null)
                controllerAnimMiniPorte.joueurProche = false;
            controllerInterface.ResetTipsTexte();
        }
        else if (other.CompareTag("GrandePorte"))
        {
            if (controllerAnimGrandePorte != null)
                controllerAnimGrandePorte.joueurProche = false;
            controllerInterface.ResetTipsTexte();
        }
        else if (other.CompareTag("tipSaut") || other.CompareTag("tipAccroupir") || other.CompareTag("tipBouger"))
        {
            controllerInterface.ResetTipsTexte();
        }
    }
    //TODO faire une coroutine pour l'esquive
}

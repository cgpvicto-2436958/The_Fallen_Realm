
using UnityEngine;
using UnityEngine.InputSystem;

public class MiniPorteAnimatorController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private ControllerInterface controllerInterface;
    [SerializeField] private InputActionAsset inputActionsMaison;

    private InputActionMap joueur;
    private InputAction interagirAction;

    private bool joueurProche;
    private bool porteOuverte;

    private void Awake()
    {
        joueur = inputActionsMaison.FindActionMap("Joueur");
        interagirAction = joueur.FindAction("Interagir");
    }

    private void OnEnable()
    {
        joueur.Enable();
    }

    private void OnDisable()
    {
        joueur.Disable();
    }

    private void Update()
    {
        if (!joueurProche)
            return;

        if (interagirAction.WasPressedThisFrame())
        {
            porteOuverte = !porteOuverte;
            animator.SetBool("ouvert", porteOuverte);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Joueur"))
        {
            joueurProche = true;
            controllerInterface.PorteTipsTexte();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Joueur"))
        {
            joueurProche = false;
            controllerInterface.ResetTipsTexte();
        }
    }
}

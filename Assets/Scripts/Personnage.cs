using UnityEngine;

public class Personnage : MonoBehaviour
{
    [SerializeField] private int degats;
    [SerializeField] private int pvMax = 100;
    [SerializeField] private PersonnageAnimatorController controllerAnim;
    [SerializeField] private MiniPorteAnimatorController controllerAnimMiniPorte;
    [SerializeField] private GrandePorteAnimatorController controllerAnimGrandePorte;

    [SerializeField] private ControllerInterface controllerInterface;
    [SerializeField] private Boss boss;

    [SerializeField] private GameObject barreBoss;

    private MachineEtatsJoueur machineEtats;
    private StarterAssets.ThirdPersonController controleur;

    [SerializeField] private Transform pointRespawn;

    [SerializeField] private float porteeAttaque = 3.5f;
    [SerializeField] private float angleMax = 90f;

    [SerializeField] private PersonnageData personnageSansCasque;
    [SerializeField] private PersonnageData personnageAvecCasque;

    [SerializeField] private GameObject modeleActuelDansScene;

    private int pv;
    private bool invulnerabilite;

    private bool EstMort => machineEtats != null && machineEtats.EtatActuel == EtatJoueur.Mort;

    private CharacterController controllerPersonnage;
    private Vector3 positionDepart;
    private Quaternion rotationDepart;

    private GameObject modeleInstancie;

    private bool possedeArmure;

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (controllerAnim == null)
            controllerAnim = GetComponent<PersonnageAnimatorController>();

        if (boss == null)
            boss = FindFirstObjectByType<Boss>();

        if (barreBoss != null)
            barreBoss.SetActive(false);

        machineEtats = GetComponent<MachineEtatsJoueur>();
        if (machineEtats == null)
            Debug.LogWarning("Il manque le script MachineEtatsJoueur sur le joueur");

        controleur = GetComponent<StarterAssets.ThirdPersonController>();
        if (controleur == null)
            Debug.LogWarning("Il manque le script ThirdPersonController sur le joueur");

        controllerPersonnage = GetComponent<CharacterController>();
        positionDepart = transform.position;
        rotationDepart = transform.rotation;

        if (machineEtats != null)
            machineEtats.EtatChange += SurChangementEtat;

        pv = personnageSansCasque.pointsDeVie;
        ChangerModele(personnageSansCasque);

        controllerInterface.ChangerRemplissageJoueur((float)pv / pvMax);
    }

    private void OnDestroy()
    {
        if (machineEtats != null)
            machineEtats.EtatChange -= SurChangementEtat;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
            RecupererCasque();
    }

    public void RecevoirDegats(int degatsRecus)
    {
        if (EstMort || invulnerabilite)
            return;

        pv -= degatsRecus;

        if (possedeArmure && pv < pvMax / 2)
        {
            possedeArmure = false;
            ChangerModele(personnageSansCasque);
        }

        if (pv <= 0)
        {
            pv = 0;
        }

        controllerInterface.ChangerRemplissageJoueur((float)pv / pvMax);

        if (machineEtats != null)
            machineEtats.MettreAJour(pv, pvMax);
    }

    private void SurChangementEtat(EtatJoueur nouvelEtat)
    {
        switch (nouvelEtat)
        {
            case EtatJoueur.Mort:
                GererMort();
                break;

            case EtatJoueur.MidLife:
                Debug.Log("Le joueur est sous la moitié de sa vie");
                break;

            case EtatJoueur.Vivant:
                break;
        }
    }

    private void GererMort()
    {
        if (controleur != null)
            controleur.enabled = false;

        // Le curseur doit être visible pour pouvoir cliquer sur le bouton
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // DÉBUT : l'écran de mort cache aussi la barre du joueur (géré dans ControllerInterface)
        controllerInterface.AfficherEcranMort();
        // FIN : l'écran de mort cache aussi la barre du joueur (géré dans ControllerInterface)

        // Met tout le jeu en pause
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    // Méthode publique appelée par le bouton Réapparaître (OnClick)
    public void Reapparaitre()
    {
        // Le bouton ne fait rien si le joueur n'est pas mort
        if (!EstMort)
            return;

        Vector3 position = pointRespawn != null ? pointRespawn.position : positionDepart;
        Quaternion rotation = pointRespawn != null ? pointRespawn.rotation : rotationDepart;

        // Le CharacterController doit être désactivé pour pouvoir téléporter le joueur
        controllerPersonnage.enabled = false;
        transform.SetPositionAndRotation(position, rotation);
        controllerPersonnage.enabled = true;

        pv = pvMax;
        controllerInterface.ChangerRemplissageJoueur((float)pv / pvMax);

        if (machineEtats != null)
            machineEtats.MettreAJour(pv, pvMax);

        controllerInterface.CacherEcranMort();

        // Le jeu repart
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // La barre du boss est cachée, elle reviendra en entrant dans la Zone Boss
        if (barreBoss != null)
            barreBoss.SetActive(false);

        // DÉBUT : le boss retrouve toute sa vie
        if (boss != null)
            boss.Reinitialiser();
        // FIN : le boss retrouve toute sa vie

        // Le curseur est de nouveau verrouillé pour jouer
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (controleur != null)
            controleur.enabled = true;
    }

    public void Frapper()
    {
        if (EstMort || boss == null) return;

        Vector3 versBoss = boss.transform.position - transform.position;
        versBoss.y = 0f;

        bool assezProche = versBoss.magnitude <= porteeAttaque;
        bool devant = Vector3.Angle(transform.forward, versBoss) <= angleMax;

        Debug.Log("Distance = " + versBoss.magnitude + " (portée " + porteeAttaque + "), angle = " + Vector3.Angle(transform.forward, versBoss) + " (max " + angleMax + ")");

        if (assezProche && devant)
        {
            boss.RecevoirDegats(degats);
        }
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

        else if (other.CompareTag("Zone Boss"))
        {
            if (barreBoss != null)
                barreBoss.SetActive(true);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("tipBouger"))
        {
            controllerInterface.ChangerTipsTexte("Appuyez sur wasd pour bouger");
        }

        else if (other.CompareTag("Attaque"))
        {
            controllerInterface.ChangerTipsTexte("Cliquez pour attaquer");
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
        else if (other.CompareTag("tipSaut") || other.CompareTag("tipAccroupir") || other.CompareTag("tipBouger") || other.CompareTag("Attaque"))
        {
            controllerInterface.ResetTipsTexte();
        }
    }

    private void ChangerModele(PersonnageData donnees)
    {
        if (donnees == null || donnees.modele == null)
        {
            Debug.LogError("Les données du personnage ou son modèle sont manquants.");
            return;
        }

        GameObject nouveauModele = Instantiate(donnees.modele, transform);

        nouveauModele.transform.localPosition = Vector3.zero;
        nouveauModele.transform.localRotation = Quaternion.identity;
        nouveauModele.transform.localScale = Vector3.one;

        Animator nouvelAnimator = nouveauModele.GetComponentInChildren<Animator>();

        if (nouvelAnimator == null)
        {
            Debug.LogError("Aucun Animator trouvé sur le nouveau modèle.");
            Destroy(nouveauModele);
            return;
        }

        controllerAnim.ChangerAnimator(nouvelAnimator);

        if (modeleActuelDansScene != null)
            Destroy(modeleActuelDansScene);

        modeleActuelDansScene = nouveauModele;
    }

    public void RecupererCasque()
    {
        if (possedeArmure) return;

        possedeArmure = true;
        pv = pvMax;

        ChangerModele(personnageAvecCasque);

        controllerInterface.ChangerRemplissageJoueur((float)pv / pvMax);

        if (machineEtats != null)
            machineEtats.MettreAJour(pv, pvMax);
    }

    //TODO faire une coroutine pour l'esquive
}
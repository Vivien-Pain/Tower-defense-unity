using UnityEngine;

public class Ennemi : MonoBehaviour
{
    [Header("Caractéristiques GDD")]
    public string nomJouet = "Pion d'Échecs";
    public float pvMax = 30f;
    public float vitesseBase = 3f;
    public int recompenseOr = 10;
    public int degatsBase = 1;

    [Header("Immunités & Spécialités")]
    public bool estVolant = false; // Avion en papier : ignore LEGO et Colle, vole en hauteur
    public bool immuniseLego = false; // Figurine LEGO : marche sur les briques sans dégâts
    public float hauteurVol = 2.2f;

    [Header("Division (Poupée Russe)")]
    public GameObject prefabDivision; // Laisser vide sauf pour la grande Matriochka
    public int nombreDivisions = 2;

    private float pvActuels;
    private float multiplicateurRalentissement = 1f;
    private float timerRalentissement = 0f;
    private Transform[] waypoints;
    private int indexWaypoint = 0;
    private bool estMort = false;
    private BarreVieEnnemi barreVie;

    public void Initialiser(Transform[] chemin, int indexDepart = 0)
    {
        waypoints = chemin;
        // L'avion en papier ignore les virages et fonce tout droit vers le dernier waypoint (Château)
        indexWaypoint = estVolant ? (waypoints.Length - 1) : indexDepart;
        pvActuels = pvMax;
        barreVie = GetComponent<BarreVieEnnemi>();

        if (estVolant)
        {
            Vector3 pos = transform.position;
            pos.y = hauteurVol;
            transform.position = pos;
        }
    }

    void Update()
    {
        if (waypoints == null || indexWaypoint >= waypoints.Length) return;

        // Gestion de la fin du ralentissement (Pot de Colle)
        if (timerRalentissement > 0f)
        {
            timerRalentissement -= Time.deltaTime;
            if (timerRalentissement <= 0f) multiplicateurRalentissement = 1f;
        }

        // Cible actuelle (en gardant l'altitude si volant)
        Vector3 cible = waypoints[indexWaypoint].position;
        cible.y = estVolant ? hauteurVol : 0f;

        float vitesseActuelle = vitesseBase * multiplicateurRalentissement;
        transform.position = Vector3.MoveTowards(transform.position, cible, vitesseActuelle * Time.deltaTime);

        Vector3 direction = (cible - transform.position).normalized;
        if (direction != Vector3.zero) transform.rotation = Quaternion.LookRotation(direction);

        if (Vector3.Distance(transform.position, cible) < 0.1f)
        {
            indexWaypoint++;
            if (indexWaypoint >= waypoints.Length)
            {
                AtteindreChateau();
            }
        }
    }

    public void SubirDegats(float degats)
    {
        if (estMort) return;

        pvActuels -= degats;
        if (barreVie != null) barreVie.MettreAJourRatio(pvActuels / pvMax);

        if (pvActuels <= 0f)
        {
            Mourir();
        }
    }

    public void AppliquerRalentissement(float facteur, float duree)
    {
        if (estVolant) return; // L'avion en papier ignore la colle au sol

        multiplicateurRalentissement = Mathf.Min(multiplicateurRalentissement, facteur);
        timerRalentissement = Mathf.Max(timerRalentissement, duree);
    }

    public void SubirBousculade(float distanceRecul)
    {
        if (estVolant || waypoints == null || indexWaypoint <= 0) return;

        // Recule strictement vers le waypoint précédent (reste sur la route)
        Vector3 pointPrecedent = waypoints[indexWaypoint - 1].position;
        pointPrecedent.y = 0f;
        transform.position = Vector3.MoveTowards(transform.position, pointPrecedent, distanceRecul);
    }

    void Mourir()
    {
        estMort = true;

        // Division type Poupée Russe (Matriochka)
        if (prefabDivision != null)
        {
            for (int i = 0; i < nombreDivisions; i++)
            {
                Vector3 decalage = new Vector3(Random.Range(-0.4f, 0.4f), 0f, Random.Range(-0.4f, 0.4f));
                GameObject mini = Instantiate(prefabDivision, transform.position + decalage, Quaternion.identity);
                if (mini.TryGetComponent(out Ennemi scriptMini))
                {
                    scriptMini.Initialiser(waypoints, indexWaypoint);
                }
            }
        }

        if (GestionnaireEconomie.Instance != null)
            GestionnaireEconomie.Instance.AjouterPieces(recompenseOr);

        Destroy(gameObject);
    }

    void AtteindreChateau()
    {
        if (BaseChateau.Instance != null)
            BaseChateau.Instance.SubirDegats(degatsBase);

        Destroy(gameObject);
    }
}
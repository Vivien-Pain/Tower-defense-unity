using UnityEngine;

public class Tour : MonoBehaviour
{
    public enum TypeAttaque { Projectile, RayonContinu }

    [Header("Identité & Économie")]
    public string nomTour = "Petit Soldat Vert";
    public int coutConstruction = 30;
    public TypeAttaque modeAttaque = TypeAttaque.Projectile;

    [Header("Ciblage & Portée")]
    public float portee = 5.5f;
    public bool peutViserAir = true; // True pour Soldat & Loupe, False pour Canon à Billes
    public Transform teteRotative;   // Sous-objet qui pivote vers l'ennemi
    public Transform pointDeTir;     // Origine de la bille ou du rayon

    [Header("Mode Projectile (Soldat / Canon)")]
    public GameObject prefabProjectile;
    public float cadenceTir = 1.2f;     // Tirs par seconde
    public float vitesseProjectile = 16f;
    public float degatsProjectile = 12f;
    public float rayonZoneImpact = 0f;  // 0 = Soldat Vert, 2.2 = Canon à Billes

    [Header("Mode Rayon Continu (Loupe / Lampe)")]
    public LineRenderer rayonVisuel;
    public float degatsParSecondeBase = 10f;
    public float bonusMultiplicateurMax = 3.5f; // Monte jusqu'à x3.5 tant que verrouillé
    public float vitesseMonteeChauffe = 0.8f;

    [Header("Améliorations (Niveau 1 à 3)")]
    public int niveauActuel = 1;
    public int niveauMax = 3;
    public int coutAmeliorationBase = 40;

    private Ennemi cibleActuelle;
    private float timerTir = 0f;
    private float multiplicateurActuel = 1f;

    void Start()
    {
        if (rayonVisuel != null)
            rayonVisuel.enabled = false;
    }

    void Update()
    {
        if (timerTir > 0f) timerTir -= Time.deltaTime;

        VerifierOuTrouverCible();

        if (cibleActuelle == null)
        {
            multiplicateurActuel = 1f;
            if (rayonVisuel != null) rayonVisuel.enabled = false;
            return;
        }

        // Rotation vers la cible
        if (teteRotative != null)
        {
            Vector3 dir = cibleActuelle.transform.position - teteRotative.position;
            dir.y = 0f;
            if (dir != Vector3.zero)
                teteRotative.rotation = Quaternion.LookRotation(dir);
        }

        if (modeAttaque == TypeAttaque.Projectile)
        {
            if (timerTir <= 0f)
            {
                TirerProjectile();
                timerTir = 1f / cadenceTir;
            }
        }
        else if (modeAttaque == TypeAttaque.RayonContinu)
        {
            AppliquerRayonContinu();
        }
    }

    void VerifierOuTrouverCible()
    {
        // Garde la cible verrouillée tant qu'elle est vivante et à portée (crucial pour la Loupe)
        if (cibleActuelle != null)
        {
            float dist = Vector3.Distance(transform.position, cibleActuelle.transform.position);
            if (dist <= portee) return;
        }

        cibleActuelle = null;
        multiplicateurActuel = 1f;

        Ennemi[] tousEnnemis = FindObjectsByType<Ennemi>(FindObjectsSortMode.None);
        float distanceMin = Mathf.Infinity;

        foreach (Ennemi ennemi in tousEnnemis)
        {
            if (ennemi.estVolant && !peutViserAir) continue;

            float dist = Vector3.Distance(transform.position, ennemi.transform.position);
            if (dist <= portee && dist < distanceMin)
            {
                distanceMin = dist;
                cibleActuelle = ennemi;
            }
        }
    }

    void TirerProjectile()
    {
        if (prefabProjectile == null) return;
        Vector3 origine = (pointDeTir != null) ? pointDeTir.position : transform.position + Vector3.up * 0.8f;

        GameObject projObj = Instantiate(prefabProjectile, origine, Quaternion.identity);
        if (projObj.TryGetComponent(out Projectile proj))
        {
            proj.Initialiser(cibleActuelle.transform, vitesseProjectile, degatsProjectile, rayonZoneImpact);
        }
        if (GestionnaireAudio.Instance != null)
    GestionnaireAudio.Instance.JouerSFX(rayonZoneImpact > 0 ? GestionnaireAudio.Instance.sonExplosion : GestionnaireAudio.Instance.sonTir, 0.5f);   
    }

    void AppliquerRayonContinu()
    {
        multiplicateurActuel = Mathf.Min(bonusMultiplicateurMax, multiplicateurActuel + vitesseMonteeChauffe * Time.deltaTime);
        cibleActuelle.SubirDegats(degatsParSecondeBase * multiplicateurActuel * Time.deltaTime);

        if (rayonVisuel != null)
        {
            rayonVisuel.enabled = true;
            Vector3 origine = (pointDeTir != null) ? pointDeTir.position : transform.position + Vector3.up * 1.2f;
            rayonVisuel.SetPosition(0, origine);
            rayonVisuel.SetPosition(1, cibleActuelle.transform.position + Vector3.up * 0.4f);

            // Épaissit visuellement le rayon quand il chauffe
            float largeur = Mathf.Lerp(0.06f, 0.22f, (multiplicateurActuel - 1f) / (bonusMultiplicateurMax - 1f));
            rayonVisuel.startWidth = largeur;
            rayonVisuel.endWidth = largeur * 0.7f;
        }
    }

    public int ObtenirCoutAmelioration()
    {
        return coutAmeliorationBase * niveauActuel;
    }

    public bool PeutAmeliorer()
    {
        return niveauActuel < niveauMax;
    }

    public void Ameliorer()
    {
        if (!PeutAmeliorer()) return;

        niveauActuel++;
        coutConstruction += ObtenirCoutAmelioration() / 2; // Augmente la valeur de revente
        degatsProjectile *= 1.4f;
        degatsParSecondeBase *= 1.4f;
        portee *= 1.1f;

        // Feedback visuel : la tour gagne 12% de taille par niveau
        transform.localScale *= 1.12f;
    }
}


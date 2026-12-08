using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GestionnaireVagues : MonoBehaviour
{
   [Header("Chemins & Prefabs des 5 Ennemis")]
    public List<Transform> conteneursChemins; 
    public GameObject prefabPion;
    public GameObject prefabPetiteVoiture;
    public GameObject prefabFigurineLego;
    public GameObject prefabAvionPapier;
    public GameObject prefabPoupeeRusse;

    private List<Transform[]> tousLesChemins = new List<Transform[]>();

    [Header("Rythme Automatique & Difficulté")]
    public float tempsEntreVagues = 6f;
    public float multiplicateurPvParVague = 0.22f;      // +22% de PV par vague
    public float multiplicateurVitesseParVague = 0.03f; // +3% de vitesse par vague
    public float multiplicateurOrParVague = 0.94f;      // L'or rapporté baisse légèrement à chaque 
    // vague

    [Header("UI")]
    public TextMeshProUGUI texteVague;

    private Transform[] waypoints;
    private int numeroVague = 0;
    public int VagueActuelle => numeroVague;
    

   void Start()
    {
        tousLesChemins.Clear();
        foreach (Transform conteneur in conteneursChemins)
        {
            if (conteneur == null) continue;
            Transform[] chemin = new Transform[conteneur.childCount];
            for (int i = 0; i < conteneur.childCount; i++)
            {
                chemin[i] = conteneur.GetChild(i);
            }
            if (chemin.Length > 0) tousLesChemins.Add(chemin);
        }

        StartCoroutine(BoucleVaguesInfinie());
    }

    IEnumerator BoucleVaguesInfinie()
    {
        while (true) // Boucle infinie tant que le Château a des PV
        {
            numeroVague++;

            // Compte à rebours automatique
            float chrono = tempsEntreVagues;
            while (chrono > 0f)
            {
                if (texteVague != null)
                    texteVague.text = $"Vague {numeroVague} dans {Mathf.CeilToInt(chrono)}s";
                chrono -= Time.deltaTime;
                yield return null;
            }

            if (texteVague != null)
                texteVague.text = $"Vague {numeroVague} EN COURS";

            yield return StartCoroutine(GenererVagueProcedurale(numeroVague));

            // Attend la fin de la vague avant le prochain timer
            while (FindObjectsByType<Ennemi>(FindObjectsSortMode.None).Length > 0)
            {
                yield return new WaitForSeconds(0.4f);
            }
        }
    }

    IEnumerator GenererVagueProcedurale(int vague)
    {
        // Budget de menace qui grimpe à chaque vague
        int nombreTotalEnnemis = 5 + Mathf.RoundToInt(vague * 2.5f);
        float intervalleSpawn = Mathf.Max(0.25f, 0.85f - (vague * 0.04f));

        for (int i = 0; i < nombreTotalEnnemis; i++)
        {
            GameObject prefabChoisi = ChoisirEnnemiPourVague(vague);
            ApparaitreEnnemiAvecScaling(prefabChoisi, vague);
            yield return new WaitForSeconds(intervalleSpawn);
        }
    }

    GameObject ChoisirEnnemiPourVague(int vague)
    {
        List<GameObject> pool = new List<GameObject>();
        if (prefabPion != null) pool.Add(prefabPion);
        if (vague >= 2 && prefabPetiteVoiture != null) pool.Add(prefabPetiteVoiture);
        if (vague >= 3 && prefabFigurineLego != null) pool.Add(prefabFigurineLego);
        if (vague >= 4 && prefabAvionPapier != null) pool.Add(prefabAvionPapier);
        if (vague >= 5 && prefabPoupeeRusse != null)
        {
            pool.Add(prefabPoupeeRusse);
            if (vague >= 8) pool.Add(prefabPoupeeRusse); // Plus de tanks en late-game
        }

        return pool.Count > 0 ? pool[Random.Range(0, pool.Count)] : null;
    }

    void ApparaitreEnnemiAvecScaling(GameObject prefab, int vague)
    {
        if (prefab == null || tousLesChemins.Count == 0) return;

        Transform[] cheminChoisi = tousLesChemins[Random.Range(0, tousLesChemins.Count)];

        GameObject obj = Instantiate(prefab, cheminChoisi[0].position, Quaternion.identity);
        if (obj.TryGetComponent(out Ennemi ennemi))
        {
            float facteurPv = 1f + (vague - 1) * multiplicateurPvParVague;
            float facteurVitesse = Mathf.Min(2.2f, 1f + (vague - 1) * multiplicateurVitesseParVague);
            float facteurOr = Mathf.Max(0.35f, Mathf.Pow(multiplicateurOrParVague, vague - 1));

            ennemi.pvMax *= facteurPv;
            ennemi.vitesseBase *= facteurVitesse;
            ennemi.recompenseOr = Mathf.Max(2, Mathf.RoundToInt(ennemi.recompenseOr * facteurOr));

            ennemi.Initialiser(cheminChoisi, 1);
        }
    }
}
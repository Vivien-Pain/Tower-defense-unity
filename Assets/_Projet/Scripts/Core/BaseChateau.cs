using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class BaseChateau : MonoBehaviour
{
    public static BaseChateau Instance { get; private set; }

    [Header("Statistiques Château de Cartes")]
    public int pvMax = 20;
    public int pvActuels;

    [Header("Visuel Étages (Optionnel en Greyboxing)")]
    public Transform[] etagesCartes; // À remplir plus tard pour l'effondrement

    [Header("UI")]
    public TextMeshProUGUI textePvBase;

    void Awake()
    {
        Instance = this;
        pvActuels = pvMax;
    }

    void Start()
    {
        MettreAJourUI();
    }

    public void SubirDegats(int degats)
    {
        pvActuels = Mathf.Max(0, pvActuels - degats);
        MettreAJourUI();
        MettreAJourVisuelEtages();

        if (pvActuels <= 0)
        {
            Debug.Log("DÉFAITE : Le Château de Cartes s'est effondré !");
            if (GestionnaireFinPartie.Instance != null)
    GestionnaireFinPartie.Instance.AfficherFinPartie(false);
        }   
        if (GestionnaireAudio.Instance != null)
    GestionnaireAudio.Instance.JouerSFX(GestionnaireAudio.Instance.sonDegatsChateau, 0.9f);
    }

    void MettreAJourVisuelEtages()
    {
        if (etagesCartes == null || etagesCartes.Length == 0) return;
        float ratio = (float)pvActuels / pvMax;
        int etagesActifs = Mathf.CeilToInt(ratio * etagesCartes.Length);

        for (int i = 0; i < etagesCartes.Length; i++)
        {
            if (etagesCartes[i] != null)
                etagesCartes[i].gameObject.SetActive(i < etagesActifs);
        }
    }

    void MettreAJourUI()
    {
        if (textePvBase != null)
            textePvBase.text = $"Château : {pvActuels}/{pvMax}";
    }
}
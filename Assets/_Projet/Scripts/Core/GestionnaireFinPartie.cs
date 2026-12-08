using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GestionnaireFinPartie : MonoBehaviour
{
    public static GestionnaireFinPartie Instance { get; private set; }

    [Header("Écran Fin de Partie")]
    public GameObject panneauFinPartie;
    public TextMeshProUGUI texteResultatFin;
    public string nomSceneMenu = "Menu_Principal";

    private bool partieTerminee = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        if (panneauFinPartie != null)
            panneauFinPartie.SetActive(false);
    }

    public void AfficherFinPartie(bool victoire)
    {
        if (partieTerminee) return;
        partieTerminee = true;

        int vagueAtteinte = 1;
        GestionnaireVagues gv = FindFirstObjectByType<GestionnaireVagues>();
        if (gv != null) vagueAtteinte = Mathf.Max(1, gv.VagueActuelle);

        int record = Mathf.Max(vagueAtteinte, PlayerPrefs.GetInt("RecordVague", 1));
        PlayerPrefs.SetInt("RecordVague", record);
        PlayerPrefs.Save();

        if (panneauFinPartie != null)
            panneauFinPartie.SetActive(true);

        if (texteResultatFin != null)
        {
            texteResultatFin.text = $"DÉFAITE...\nLe Château de Cartes s'est effondré !\n\nVague atteinte : {vagueAtteinte}\nMeilleur record : {record}";
        }

        Time.timeScale = 0f;
    }

    public void RejouerNiveau()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RetourMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomSceneMenu);
    }
}
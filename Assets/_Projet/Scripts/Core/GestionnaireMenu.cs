using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GestionnaireMenu : MonoBehaviour
{
    [Header("Navigation")]
    public string nomSceneJeu = "Niveau_Chambre";

    [Header("Décor & Record")]
    public Transform toupieDecorative;
    public float vitesseRotationMenu = 180f;
    public TextMeshProUGUI texteRecordMenu;

    void Start()
    {
        Time.timeScale = 1f;
        int record = PlayerPrefs.GetInt("RecordVague", 0);
        if (texteRecordMenu != null)
        {
            texteRecordMenu.text = record > 0 ? $"Meilleur record : Vague {record}" : "Aucune partie jouée";
        }
    }

    void Update()
    {
        if (toupieDecorative != null)
        {
            toupieDecorative.Rotate(Vector3.up, vitesseRotationMenu * Time.deltaTime, Space.Self);
        }
    }

    public void LancerPartie()
    {
        SceneManager.LoadScene(nomSceneJeu);
    }

    public void QuitterJeu()
    {
        Application.Quit();
        Debug.Log("Fermeture du jeu (actif uniquement dans le Build .exe)");
    }
}
using UnityEngine;
using TMPro;

public class GestionnaireEconomie : MonoBehaviour
{
    public static GestionnaireEconomie Instance { get; private set; }

    [Header("Économie")]
    public int piecesActuelles = 100; // Budget de départ
    public TextMeshProUGUI textePieces;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        MettreAJourUI();
    }

    public void AjouterPieces(int montant)
    {
        piecesActuelles += montant;
        MettreAJourUI();
    }

    public bool DepenserPieces(int montant)
    {
        if (piecesActuelles < montant) return false;

        piecesActuelles -= montant;
        MettreAJourUI();
        return true;
    }

    void MettreAJourUI()
    {
        if (textePieces != null)
            textePieces.text = $"Pièces : {piecesActuelles}";
    }
}
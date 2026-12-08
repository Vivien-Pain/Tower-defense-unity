using UnityEngine;

public class PiegeRoute : MonoBehaviour
{
    public enum TypePiege { BriqueLego, PotDeColle }

    [Header("Identité & Économie")]
    public string nomPiege = "Brique LEGO";
    public int coutConstruction = 20;
    public TypePiege typePiege = TypePiege.BriqueLego;

    [Header("Paramètres Brique LEGO")]
    public float degatsParTick = 6f;
    public float intervalleDegats = 0.5f;

    [Header("Paramètres Pot de Colle")]
    [Range(0.1f, 0.9f)] public float facteurRalentissement = 0.45f; // 0.45 = réduit la vitesse à 45%
    public float dureeRalentissement = 1.5f;

    private float timerTick = 0f;

    void Update()
    {
        if (timerTick > 0f) timerTick -= Time.deltaTime;
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.TryGetComponent(out Ennemi ennemi)) return;
        if (ennemi.estVolant) return; // L'Avion en papier ignore les pièges au sol

        if (typePiege == TypePiege.BriqueLego)
        {
            if (ennemi.immuniseLego) return; // La Figurine LEGO s'emboîte dessus sans dégâts !

            if (timerTick <= 0f)
            {   
                ennemi.SubirDegats(degatsParTick);
                timerTick = intervalleDegats;
            }
        }
        else if (typePiege == TypePiege.PotDeColle)
        {
            ennemi.AppliquerRalentissement(facteurRalentissement, dureeRalentissement);
        }
    }
}
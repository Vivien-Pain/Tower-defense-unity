using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Transform cible;
    private Vector3 dernierePosCible;
    private float vitesse;
    private float degats;
    private float rayonExplosion; // 0 = cible unique (Soldat), > 0 = zone (Canon à Billes)
    private bool estInitialise = false;

    public void Initialiser(Transform cibleEnnemi, float vitesseProj, float degatsProj, float rayonZone = 0f)
    {
        cible = cibleEnnemi;
        vitesse = vitesseProj;
        degats = degatsProj;
        rayonExplosion = rayonZone;
        if (cible != null) dernierePosCible = cible.position;
        estInitialise = true;
        Destroy(gameObject, 4f); // Sécurité anti-fuite mémoire
    }

    void Update()
    {
        if (!estInitialise) return;

        if (cible != null)
            dernierePosCible = cible.position;

        Vector3 direction = (dernierePosCible - transform.position).normalized;
        transform.position += direction * vitesse * Time.deltaTime;

        if (Vector3.Distance(transform.position, dernierePosCible) < 0.25f)
        {
            Impacter();
        }
    }

  void Impacter()
{
    if (rayonExplosion > 0f)
    {
        // Effet visuel de l'onde de choc
        GameObject onde = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(onde.GetComponent<Collider>());
        onde.transform.position = transform.position;
        onde.transform.localScale = Vector3.one * (rayonExplosion * 2f);
        onde.GetComponent<Renderer>().material.color = new Color(1f, 0.5f, 0f, 0.5f);
        Destroy(onde, 0.15f);

        // Artillerie : Canon à Billes (dégâts de zone au sol)
        Collider[] touches = Physics.OverlapSphere(transform.position, rayonExplosion);
        foreach (Collider col in touches)
        {
            if (col.TryGetComponent(out Ennemi ennemi) && !ennemi.estVolant)
            {
                ennemi.SubirDegats(degats);
            }
        }
    }
    else if (cible != null && cible.TryGetComponent(out Ennemi ennemiUnique))
    {
        // Tir précis : Petit Soldat Vert
        ennemiUnique.SubirDegats(degats);
    }

    Destroy(gameObject);
}
}
using UnityEngine;

public class BarreVieEnnemi : MonoBehaviour
{
    public Vector3 decalage = new Vector3(0f, 1.3f, 0f);
    public float largeurMax = 0.9f;

    private Transform barreVerte;
    private Transform conteneur;

    void Start()
    {
        conteneur = new GameObject("BarreVie").transform;
        conteneur.SetParent(transform);
        conteneur.localPosition = decalage;

        // Fond noir
        GameObject fond = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(fond.GetComponent<Collider>());
        fond.transform.SetParent(conteneur);
        fond.transform.localPosition = Vector3.zero;
        fond.transform.localScale = new Vector3(largeurMax, 0.1f, 0.05f);
        fond.GetComponent<Renderer>().material.color = Color.black;

        // Jauge verte
        GameObject jauge = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(jauge.GetComponent<Collider>());
        jauge.transform.SetParent(conteneur);
        jauge.transform.localPosition = new Vector3(0f, 0f, -0.01f);
        jauge.transform.localScale = new Vector3(largeurMax, 0.08f, 0.05f);
        jauge.GetComponent<Renderer>().material.color = Color.green;
        barreVerte = jauge.transform;
    }

    void LateUpdate()
    {
        if (conteneur != null && Camera.main != null)
            conteneur.rotation = Camera.main.transform.rotation;    
    }

    public void MettreAJourRatio(float ratio)
    {
        if (barreVerte == null) return;
        ratio = Mathf.Clamp01(ratio);
        barreVerte.localScale = new Vector3(largeurMax * ratio, 0.08f, 0.05f);
        barreVerte.localPosition = new Vector3(-(largeurMax * (1f - ratio)) * 0.5f, 0f, -0.01f);
    }
}
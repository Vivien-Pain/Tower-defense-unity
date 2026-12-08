using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ConstructeurHeros : MonoBehaviour
{
    [System.Serializable]
    public class PlanConstruction
    {
        public string nom;
        public GameObject prefab;
        public bool doitEtreSurRoute;

        public int ObtenirCout()
        {
            if (prefab == null) return 0;
            if (prefab.TryGetComponent(out Tour tour)) return tour.coutConstruction;
            if (prefab.TryGetComponent(out PiegeRoute piege)) return piege.coutConstruction;
            return 0;
        }
    }

    [Header("Catalogue des 5 Défenses (Touches 1 à 5)")]
    public List<PlanConstruction> catalogue;
    public float distancePoseDevant = 1.6f;
    public float rayonAntiSuperposition = 0.9f;
    public float hauteurPosePiege = 0.04f;

    [Header("Prévisualisation & UI")]
    public Material matFantomeValide;
    public Material matFantomeInvalide;
    public TextMeshProUGUI texteSelectionBuild;

    private int indexSelection = 0;
    private Vector3 derniereDirection = Vector3.forward;
    private GameObject objetFantome;
    private LineRenderer lignePorteeFantome;
    private Renderer[] renderersFantome;

    void Start()
    {
        CreerFantome();
        ActualiserInfoContextuelle(transform.position + derniereDirection * distancePoseDevant);
    }

    void Update()
    {
        GererSelectionTouches();

        if (catalogue == null || catalogue.Count == 0) return;

        Vector3 dir = LireDirection();
        if (dir != Vector3.zero) derniereDirection = dir;

        Vector3 posPose = transform.position + derniereDirection * distancePoseDevant;
        posPose.y = catalogue[indexSelection].doitEtreSurRoute ? hauteurPosePiege : 0f;

        bool peutConstruire = VerifierEmplacementValide(posPose, catalogue[indexSelection]);
        ActualiserFantome(posPose, peutConstruire);

        if (Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame && peutConstruire)
            {
                TenterConstruction(posPose);
            }
            else if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                TenterVente(posPose);
            }
            else if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                TenterAmelioration(posPose);
            }
        }

        ActualiserInfoContextuelle(posPose);
    }

    Vector3 LireDirection()
    {
        if (Keyboard.current == null) return Vector3.zero;
        float h = 0f, v = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.qKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) v -= 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) v += 1f;

       Transform cam = Camera.main != null ? Camera.main.transform : null;
    if (cam != null && (h != 0f || v != 0f))
    {
        Vector3 avant = cam.forward;
        avant.y = 0f;
        if (avant.sqrMagnitude < 0.01f)
        {
            avant = cam.up;
            avant.y = 0f;
        }

        Vector3 droite = cam.right;
        droite.y = 0f;
        return (avant.normalized * v + droite.normalized * h).normalized;
    }
        return new Vector3(h, 0f, v).normalized;
    }

    void GererSelectionTouches()
    {
        if (Keyboard.current == null || catalogue.Count == 0) return;

        int nouveau = -1;
        if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.numpad1Key.wasPressedThisFrame) nouveau = 0;
        if (Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.numpad2Key.wasPressedThisFrame) nouveau = 1;
        if (Keyboard.current.digit3Key.wasPressedThisFrame || Keyboard.current.numpad3Key.wasPressedThisFrame) nouveau = 2;
        if (Keyboard.current.digit4Key.wasPressedThisFrame || Keyboard.current.numpad4Key.wasPressedThisFrame) nouveau = 3;
        if (Keyboard.current.digit5Key.wasPressedThisFrame || Keyboard.current.numpad5Key.wasPressedThisFrame) nouveau = 4;

        if (nouveau >= 0 && nouveau < catalogue.Count && nouveau != indexSelection)
        {
            indexSelection = nouveau;
        }
    }

    bool VerifierEmplacementValide(Vector3 pos, PlanConstruction plan)
    {
        bool estSurRoute = false;
        bool estSurTapis = false;

        RaycastHit[] hits = Physics.RaycastAll(pos + Vector3.up * 3f, Vector3.down, 5f);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("Route")) estSurRoute = true;
            if (hit.collider.gameObject.name == "Sol_Tapis") estSurTapis = true;
        }

        if (!estSurTapis) return false;
        if (plan.doitEtreSurRoute && !estSurRoute) return false;
        if (!plan.doitEtreSurRoute && estSurRoute) return false;

        Collider[] proches = Physics.OverlapSphere(pos, rayonAntiSuperposition);
        foreach (Collider col in proches)
        {
            if (col.GetComponentInParent<Tour>() != null || col.GetComponentInParent<PiegeRoute>() != null)
                return false;
        }

        if (GestionnaireEconomie.Instance != null && GestionnaireEconomie.Instance.piecesActuelles < plan.ObtenirCout())
            return false;

        return true;
    }

   void TenterConstruction(Vector3 pos)
{
    PlanConstruction plan = catalogue[indexSelection];
    int cout = plan.ObtenirCout();

    if (GestionnaireEconomie.Instance != null && !GestionnaireEconomie.Instance.DepenserPieces(cout))
        return;

    if (GestionnaireAudio.Instance != null)
        GestionnaireAudio.Instance.JouerSFX(GestionnaireAudio.Instance.sonConstruction, 0.8f);

    Instantiate(plan.prefab, pos, Quaternion.identity);
}

    void TenterVente(Vector3 pos)
    {
        Collider[] proches = Physics.OverlapSphere(pos, rayonAntiSuperposition);
        foreach (Collider col in proches)
        {
            Tour tour = col.GetComponentInParent<Tour>();
            if (tour != null)
            {
                if (GestionnaireEconomie.Instance != null)
                    GestionnaireEconomie.Instance.AjouterPieces(Mathf.RoundToInt(tour.coutConstruction * 0.5f));
                Destroy(tour.gameObject);
                return;
            }

            PiegeRoute piege = col.GetComponentInParent<PiegeRoute>();
            if (piege != null)
            {
                if (GestionnaireEconomie.Instance != null)
                    GestionnaireEconomie.Instance.AjouterPieces(Mathf.RoundToInt(piege.coutConstruction * 0.5f));
                Destroy(piege.gameObject);
                return;
            }
        }
    }

   void TenterAmelioration(Vector3 pos)
{
    Collider[] proches = Physics.OverlapSphere(pos, rayonAntiSuperposition);
    foreach (Collider col in proches)
    {
        Tour tour = col.GetComponentInParent<Tour>();   
        if (tour != null && tour.PeutAmeliorer())
        {
            int cout = tour.ObtenirCoutAmelioration();
            if (GestionnaireEconomie.Instance != null && GestionnaireEconomie.Instance.DepenserPieces(cout))
            {
                if (GestionnaireAudio.Instance != null)
                    GestionnaireAudio.Instance.JouerSFX(GestionnaireAudio.Instance.sonConstruction, 0.8f);

                tour.Ameliorer();
            }
            return;
        }
    }
}

    void ActualiserInfoContextuelle(Vector3 pos)
    {
        if (texteSelectionBuild == null || catalogue.Count == 0) return;

        Collider[] proches = Physics.OverlapSphere(pos, rayonAntiSuperposition);
        foreach (Collider col in proches)
        {
            Tour tour = col.GetComponentInParent<Tour>();
            if (tour != null)
            {
                string texteUp = tour.PeutAmeliorer()
                    ? $"[F] Améliorer Niv.{tour.niveauActuel + 1} ({tour.ObtenirCoutAmelioration()}p)"
                    : "NIVEAU MAX";
                texteSelectionBuild.text = $"{tour.nomTour} (Niv.{tour.niveauActuel}) | {texteUp} | [R] Vendre";
                return;
            }
        }

        PlanConstruction p = catalogue[indexSelection];
        string zone = p.doitEtreSurRoute ? "Sur Route" : "Hors Route";
        texteSelectionBuild.text = $"[{indexSelection + 1}] {p.nom} ({p.ObtenirCout()}p - {zone}) | [E] Poser | [R] Vendre";
    }

    void CreerFantome()
    {
        objetFantome = GameObject.CreatePrimitive(PrimitiveType.Cube);
        objetFantome.name = "Preview_Construction";
        Destroy(objetFantome.GetComponent<Collider>());
        objetFantome.transform.localScale = new Vector3(0.9f, 0.25f, 0.9f);
        renderersFantome = objetFantome.GetComponentsInChildren<Renderer>();

        GameObject objCercle = new GameObject("Preview_Portee");
        objCercle.transform.SetParent(objetFantome.transform);
        objCercle.transform.localPosition = Vector3.zero;

        lignePorteeFantome = objCercle.AddComponent<LineRenderer>();
        lignePorteeFantome.useWorldSpace = false;
        lignePorteeFantome.loop = true;
        lignePorteeFantome.startWidth = 0.06f;
        lignePorteeFantome.endWidth = 0.06f;
        lignePorteeFantome.positionCount = 36;
    }

    void ActualiserFantome(Vector3 pos, bool valide)
    {
        if (objetFantome == null) return;
        objetFantome.transform.position = pos + Vector3.up * 0.15f;

        Material mat = valide ? matFantomeValide : matFantomeInvalide;
        if (mat != null)
        {
            foreach (Renderer r in renderersFantome) r.sharedMaterial = mat;
            if (lignePorteeFantome != null) lignePorteeFantome.sharedMaterial = mat;
        }

        if (lignePorteeFantome != null && catalogue[indexSelection].prefab != null)
        {
            if (catalogue[indexSelection].prefab.TryGetComponent(out Tour tour))
            {
                lignePorteeFantome.enabled = true;
                float rayon = tour.portee / 0.9f;
                for (int i = 0; i < 36; i++)
                {
                    float angle = i * Mathf.PI * 2f / 36f;
                    lignePorteeFantome.SetPosition(i, new Vector3(Mathf.Cos(angle) * rayon, 0f, Mathf.Sin(angle) * rayon));
                }
            }
            else
            {
                lignePorteeFantome.enabled = false;
            }
        }
    }
}
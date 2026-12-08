using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class HerosToupie : MonoBehaviour
{
    [Header("Déplacement & Limites")]
    public float vitesseDeplacement = 6.5f;
    public Transform solTapis;
    public float margeBord = 0.6f;

    [Header("Visuel Beyblade")]
    public Transform visuelToupie;
    public float vitesseRotation = 1200f;

    [Header("Combat au Contact (Multi-Cibles)")]
    public float degatsContact = 14f;
    public float cadenceDegatsContact = 0.35f;
    public float reculEnnemiSurRoute = 0.7f;

    [Header("Capacité Spéciale : Dash Onde de Choc (Espace)")]
    public float forceDash = 18f;
    public float cooldownDash = 2.5f;
    public float rayonOndeChoc = 2.6f;
    public float degatsOndeChoc = 25f;
    public float reculOndeChoc = 1.4f;
    public int bonusOrParEnnemiDash = 2;

 [Header("Audio Continu Beyblade")]
    public AudioSource sourceBruitToupie;
    public float pitchRepos = 0.85f;
    public float pitchMouvement = 1.25f;
    public float pitchDash = 1.75f;
    [Range(0f, 1f)] public float volumeRepos = 0.04f;
    [Range(0f, 1f)] public float volumeMouvement = 0.10f;
    [Range(0f, 1f)] public float volumeDash = 0.20f;

    private Rigidbody rb;
    private Vector3 directionMouvement;
    private Vector3 derniereDirection = Vector3.forward;
    private float timerCooldownDash = 0f;
    private float timerDashActif = 0f;

    // Suivi individuel du cooldown par ennemi pour toucher tout le groupe
    private Dictionary<Ennemi, float> prochainsDegatsParEnnemi = new Dictionary<Ennemi, float>();

    private float minX = -11.5f, maxX = 11.5f, minZ = -7.5f, maxZ = 7.5f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
    }

    void Start()
    {
        if (solTapis != null)
        {
            Renderer rend = solTapis.GetComponentInChildren<Renderer>();
            if (rend != null)
            {
                minX = rend.bounds.min.x + margeBord;
                maxX = rend.bounds.max.x - margeBord;
                minZ = rend.bounds.min.z + margeBord;
                maxZ = rend.bounds.max.z - margeBord;
            }
        }
    }

    void Update()
    {
       LireEntrees();
        AnimerToupie();
        AnimerAudioToupie();
        GererTimers();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (directionMouvement == Vector3.zero && timerDashActif <= 0f) return;

        Vector3 dir = (directionMouvement != Vector3.zero) ? directionMouvement : derniereDirection;
        float vitesseActuelle = (timerDashActif > 0f) ? forceDash : vitesseDeplacement;
        Vector3 nouvellePos = rb.position + dir * vitesseActuelle * Time.fixedDeltaTime;

        nouvellePos.x = Mathf.Clamp(nouvellePos.x, minX, maxX);
        nouvellePos.y = 0f;
        nouvellePos.z = Mathf.Clamp(nouvellePos.z, minZ, maxZ);

        rb.MovePosition(nouvellePos);
    }

    void LireEntrees()
    {
        float h = 0f;
        float v = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.qKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) v -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) v += 1f;

            // Dash + Onde de choc déclenchable même à l'arrêt
            if (Keyboard.current.spaceKey.wasPressedThisFrame && timerCooldownDash <= 0f)
            {
                DeclencherDashOndeDeChoc();
            }
        }

        Transform cam = Camera.main != null ? Camera.main.transform : null;
        if (cam != null)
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
            directionMouvement = (avant.normalized * v + droite.normalized * h).normalized;
        }
        else
        {
            directionMouvement = new Vector3(h, 0f, v).normalized;
        }

        if (directionMouvement != Vector3.zero)
        {
            derniereDirection = directionMouvement;
        }
    }

    void DeclencherDashOndeDeChoc()
    {
        timerDashActif = 0.22f;
        timerCooldownDash = cooldownDash;

        // Onde de choc autour de la toupie : repousse et blesse tous les ennemis dans le rayon
        Collider[] touches = Physics.OverlapSphere(transform.position, rayonOndeChoc);
        int ennemisTouches = 0;

        foreach (Collider col in touches)
        {
            if (col.TryGetComponent(out Ennemi ennemi))
            {
                ennemi.SubirDegats(degatsOndeChoc);
                ennemi.SubirBousculade(reculOndeChoc);
                ennemisTouches++;
            }
        }

        // Récompense en or si tu percutes un groupe d'ennemis
       if (ennemisTouches > 0 && GestionnaireEconomie.Instance != null)
        {
            GestionnaireEconomie.Instance.AjouterPieces(ennemisTouches * bonusOrParEnnemiDash);
        }

        if (GestionnaireAudio.Instance != null)
        {
            GestionnaireAudio.Instance.JouerSFX(GestionnaireAudio.Instance.sonExplosion, 0.6f);
        }
    }

    void AnimerToupie()
    {
        if (visuelToupie != null)
        {
            float mult = (timerDashActif > 0f) ? 3f : 1f;
            visuelToupie.Rotate(Vector3.up, vitesseRotation * mult * Time.deltaTime, Space.Self);

            // Léger grossissement visuel pendant l'onde de choc pour ressentir l'impact
            float echelleCible = (timerDashActif > 0f) ? 1.25f : 1f;
            visuelToupie.localScale = Vector3.Lerp(visuelToupie.localScale, Vector3.one * echelleCible, 15f * Time.deltaTime);
        }
    }

  
    void GererTimers()
    {
        if (timerCooldownDash > 0f) timerCooldownDash -= Time.deltaTime;
        if (timerDashActif > 0f) timerDashActif -= Time.deltaTime;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out Ennemi ennemi))
        {
            if (prochainsDegatsParEnnemi.TryGetValue(ennemi, out float prochainTemps) && Time.time < prochainTemps)
                return;

            float multDash = (timerDashActif > 0f) ? 1.8f : 1f;
            ennemi.SubirDegats(degatsContact * multDash);
            ennemi.SubirBousculade(reculEnnemiSurRoute * multDash);

            prochainsDegatsParEnnemi[ennemi] = Time.time + cadenceDegatsContact;
        }
    }

    // Affiche le rayon de l'onde de choc dans la vue Scene pour le réglage
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, rayonOndeChoc);
    }

     void AnimerAudioToupie()
    {
        if (sourceBruitToupie == null) return;

        // Coupe le son proprement si le jeu est en Pause ou Game Over
        if (Time.timeScale == 0f)
        {
            if (sourceBruitToupie.isPlaying) sourceBruitToupie.Pause();
            return;
        }
        else if (!sourceBruitToupie.isPlaying)
        {
            sourceBruitToupie.UnPause();
        }

        float pitchCible = pitchRepos;
        float volumeCible = volumeRepos;

        if (timerDashActif > 0f)
        {
            pitchCible = pitchDash;
            volumeCible = volumeDash;
        }
        else if (directionMouvement != Vector3.zero)
        {
            pitchCible = pitchMouvement;
            volumeCible = volumeMouvement;
        }

        sourceBruitToupie.pitch = Mathf.Lerp(sourceBruitToupie.pitch, pitchCible, 10f * Time.deltaTime);
        sourceBruitToupie.volume = Mathf.Lerp(sourceBruitToupie.volume, volumeCible, 10f * Time.deltaTime);
    }

}
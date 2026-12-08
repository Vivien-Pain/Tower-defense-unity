using UnityEngine;
using UnityEngine.InputSystem;

public class CameraHybride : MonoBehaviour
{
    [Header("Cible")]
    public Transform cibleToupie;

    [Header("Mode 1 : 3ème Personne (Défaut)")]
    public float distanceArriere = 5.5f;
    public float hauteurTPS = 3.2f;
    public float angleHorizontal = 180f; // 180f = de l'autre côté de la toupie
    public float sensibiliteSouris = 0.25f;
    public float fluiditeSuivi = 12f;

    [Header("Mode 2 : Vue Tactique Haute (Touche C)")]
    public Vector3 positionVueHaute = new Vector3(0f, 18f, 14f);
    public Vector3 rotationVueHaute = new Vector3(55f, 180f, 0f);


    private bool modeVueHaute = false;


    void LateUpdate()
    {
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            modeVueHaute = !modeVueHaute;
        }

        if (modeVueHaute || cibleToupie == null)
        {
            transform.position = Vector3.Lerp(transform.position, positionVueHaute, fluiditeSuivi * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(rotationVueHaute), fluiditeSuivi * Time.deltaTime);
            return;
        }

        // Rotation caméra TPS en maintenant le Clic Droit (pratique pour garder le curseur libre)
        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            float deltaX = Mouse.current.delta.ReadValue().x;
            angleHorizontal += deltaX * sensibiliteSouris;
        }

        Quaternion rotationOrbite = Quaternion.Euler(0f, angleHorizontal, 0f);
        Vector3 offset = rotationOrbite * new Vector3(0f, hauteurTPS, -distanceArriere);
        Vector3 positionDesiree = cibleToupie.position + offset;

        transform.position = Vector3.Lerp(transform.position, positionDesiree, fluiditeSuivi * Time.deltaTime);
        transform.LookAt(cibleToupie.position + Vector3.up * 0.8f);
    }
}
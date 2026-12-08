using UnityEngine;

public class GestionnaireAudio : MonoBehaviour
{
    public static GestionnaireAudio Instance { get; private set; }

    [Header("Sources Audio")]
    public AudioSource sourceMusique;
    public AudioSource sourceSFX;

    [Header("Bruitages (SFX)")]
    public AudioClip sonTir;
    public AudioClip sonExplosion;
    public AudioClip sonConstruction;
    public AudioClip sonDegatsChateau;

    void Awake()
    {
        Instance = this;
    }

    public void JouerSFX(AudioClip clip, float volume = 0.7f)
    {
        if (clip != null && sourceSFX != null)
        {
            sourceSFX.pitch = Random.Range(0.92f, 1.08f);
            sourceSFX.PlayOneShot(clip, volume);
        }
    }
}
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GestionnairePause : MonoBehaviour
{
    public GameObject panneauPause;
    public string nomSceneMenu = "Menu_Principal";
    private bool estEnPause = false;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            BasculerPause();
        }
    }

    public void BasculerPause()
    {
        if (Time.timeScale == 0f && !estEnPause) return;

        estEnPause = !estEnPause;
        if (panneauPause != null) panneauPause.SetActive(estEnPause);
        Time.timeScale = estEnPause ? 0f : 1f;
    }

    public void RetourMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomSceneMenu);
    }
}
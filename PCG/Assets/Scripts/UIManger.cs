using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager: MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject mapConfigPanel;
    public Generator mapConfig;

    public void OpenMapConfig()
    {
        mainMenuPanel.SetActive(false);
        mapConfigPanel.SetActive(true);
    }

    public void OpenWalkAroundScene()
    {
        SceneManager.LoadScene("WalkAround");
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // Stop play mode in editor
        #else
            Application.Quit(); // Quits the game in a build
        #endif
    }
}

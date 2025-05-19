using UnityEngine.UI;
using UnityEngine;

public class UIManager: MonoBehaviour
{
    public GameObject player;

    [Header("Menus")]
    public GameObject menuCanvas;
    public GameObject mainMenuPanel;
    public GameObject mapConfigPanel;
    public GameObject walkAround;

    [Header("Main Menu Buttons")]
    public Button config;
    public Button start;
    public Button exit;

    [Header("Map Config Buttons")]
    public Button play;

    private void Start()
    {
        menuCanvas.SetActive(false);
        config.onClick.AddListener(OpenMapConfig);
        start.onClick.AddListener(OpenWalkAround);
        exit.onClick.AddListener(ExitGame);
        play.onClick.AddListener(OpenWalkAround);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M) && !menuCanvas.activeSelf)
            OpenMainMenu();
    }

    private void OpenMainMenu()
    {
        CursorState(true);
        menuCanvas.SetActive(true);
        mainMenuPanel.SetActive(true);
        mapConfigPanel.SetActive(false);
    }

    public void OpenMapConfig()
    {
        mainMenuPanel.SetActive(false);
        mapConfigPanel.SetActive(true);
    }

    public void OpenWalkAround()
    {
        menuCanvas.SetActive(false);
        CursorState(false);
        player.transform.position = new Vector3(64f, 50f, 64f);
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    private void CursorState(bool state)
    {
        if (state)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = state;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = state;
        }
    }
}

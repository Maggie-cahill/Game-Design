using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public enum GameState {Playing, Won, Lost}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set;}

    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject notePanel;
    [SerializeField] private InputActionReference interactAction;

    public GameState State {get; private set;} = GameState.Playing;

    private bool tutorialOpen = true;
    private bool noteOpen = false;
    private string collectedItem = "";


    private void Awake()
    {
        Instance = this;
        tutorialPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void OnEnable()
    {
        if (interactAction != null) interactAction.action.Enable();
    }

    private void OnDisable()
    {
        if (interactAction != null) interactAction.action.Disable();
    }

    private void Update()
    {
        if (interactAction == null || !interactAction.action.WasPressedThisFrame())
        {
            return;
        }


        if (tutorialOpen)
        {
            CloseTutorial();
        }

        if (noteOpen)
        {
            CloseNote();
        }
    }

    public void CloseTutorial()
    {
        if (State != GameState.Playing)
        {
            return;
        }
        
        tutorialOpen = false;
        tutorialPanel.SetActive(false);
        Time.timeScale = 1f;
      
    }

    public void OpenNote(string itemName)
    {
        if (State != GameState.Playing)
        {
            return;
        }

        noteOpen = true;
        notePanel.SetActive(true);
        Time.timeScale = 0f;
        collectedItem = itemName;

    }

    public void CloseNote()
    {
        if (State != GameState.Playing)
        {
            return;
        }
        
        noteOpen = false;
        notePanel.SetActive(false);
        Time.timeScale = 1f;
        Messages.Instance.ShowMessage("Room Key collected!");

      
    }

    public void Win()
    {
        if (State != GameState.Playing)
        {
            return;
        }

        State = GameState.Won;
        winPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Lose()
    {
        if (State != GameState.Playing)
        {
            return;
        }

        State = GameState.Lost;
        losePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}

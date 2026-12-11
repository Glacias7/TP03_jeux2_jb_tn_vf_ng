using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private InputActionReference pauseAction;

    public bool IsPaused => Time.timeScale == 0;

    private void Update()
    {
        pauseCanvas.SetActive(IsPaused);
        if (pauseAction.action.triggered)
        {
            if (IsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        Time.timeScale = 1;
    }

    public void Pause()
    {
        Time.timeScale = 0;
    }

    public void Exit()
    {
        Resume();
        Finder.AppController.LoadMainMenu();
    }
}
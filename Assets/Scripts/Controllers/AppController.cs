using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AppController : MonoBehaviour
{
    private static AppController instance;

    private void Awake()
    {
        if(instance == null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    private void Start()
    {
        if (!SceneManager.GetSceneByName("MainMenu").isLoaded)
        {
            LoadMainMenu();
        }
    }

    public void LoadMainMenu()
    {
        IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);
        }
        StartCoroutine(Load());

    }

    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

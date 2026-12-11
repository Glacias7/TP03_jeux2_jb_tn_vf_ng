using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AppController : MonoBehaviour
{
    private static AppController instance;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        if (!SceneManager.GetSceneByName("MainMenu").isLoaded)
        {
            LoadNextLevel("MainMenu");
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

    public void LoadLevel1()
    {
        IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("Level1", LoadSceneMode.Single);
        }
        StartCoroutine(Load());
    }

    public void LoadNextLevel(string level)
    {
        IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync(level, LoadSceneMode.Single);
        }
        StartCoroutine(Load());
    }

    public void ReloadCurrentScene()
    {
        IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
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

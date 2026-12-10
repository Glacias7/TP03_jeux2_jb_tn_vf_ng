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

    public void LoadLevel1()
    {
        IEnumerator Load()
        {
            Debug.Log("Attempting to load scene");
            yield return SceneManager.LoadSceneAsync("Level1", LoadSceneMode.Single);
        }
        StartCoroutine(Load());
    }

    public void LoadLevel2()
    {
        IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("Level2", LoadSceneMode.Single);
        }
        StartCoroutine(Load());
    }

    public void LoadLevel3()
    {
        IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("Level3", LoadSceneMode.Single);
        }
        StartCoroutine(Load());
    }

    public void LoadLevel4()
    {
        IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("Level4", LoadSceneMode.Single);
        }
        StartCoroutine(Load());
    }

    public void LoadCredits()
    {
        IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("Credits", LoadSceneMode.Single);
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

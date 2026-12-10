using UnityEngine;

public class Finder
{
    private static ObjectPools objectPools;
    public static ObjectPools ObjectPools
    {
        get
        {
            if (objectPools == null)
                objectPools = GetWithTag<ObjectPools>("GameController");
            return objectPools;
        }
    }

    private static GameController gameController;
    public static GameController GameController
    {
        get
        {
            if (gameController == null)
                gameController = Object.FindAnyObjectByType<GameController>();
            return gameController;
        }
    }

    private static AppController appController;
    public static AppController AppController
    {
        get
        {
            if (appController == null)
                appController = Object.FindAnyObjectByType<AppController>();
            return appController;
        }
    }

    private static PauseController pauseController;
    public static PauseController PauseController
    {
        get
        {
            if (pauseController == null)
                pauseController = GetWithTag<PauseController>("GameController");
            return pauseController;
        }
    }

    private static Player player;
    public static Player Player
    {
        get
        {
            if (player == null)
                player = GetWithTag<Player>("Player");
            return player;
        }
    }

    private static T GetWithTag<T>(string tag) where T : class
    {
        var gameObject = GameObject.FindWithTag(tag);
        if (gameObject == null) return null;
        return gameObject.GetComponent<T>();
    }
}

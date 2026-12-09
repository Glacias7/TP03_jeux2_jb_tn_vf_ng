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

    private static AppController appController;
    public static AppController AppController
    {
        get
        {
            if (appController == null)
                appController = AddOrGetWithTag<AppController>("AppController");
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

    private static T AddOrGetWithTag<T>(string tag) where T : Component
    {
        var gameObject = GameObject.FindWithTag(tag);
        if (gameObject == null) gameObject = new GameObject { tag = tag };

        var component = gameObject.GetComponent<T>();
        if (component == null) component = gameObject.AddComponent<T>();

        return component;
    }
}

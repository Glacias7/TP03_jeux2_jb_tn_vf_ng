using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    private List<Enemy> enemies = new List<Enemy>(0);
    public List<Enemy> Enemies => enemies;

    private static GameController instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Update()
    {

    }

    private void OnDestroy()
    {
        enemies.Clear();
    }
}

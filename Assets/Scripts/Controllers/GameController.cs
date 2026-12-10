using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    private List<Enemy> enemies = new List<Enemy>(0);
    public List<Enemy> Enemies => enemies;

    public bool IsLevelFinished => enemies.Count == 0;

    private void OnDestroy()
    {
        enemies.Clear();
    }
}

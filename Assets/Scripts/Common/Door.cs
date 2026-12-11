using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{

    [SerializeField] private string level;

    private void FixedUpdate()
    {
        if (Finder.GameController.IsLevelFinished)
        {
            gameObject.GetComponent<SpriteRenderer>().enabled = true;
        } else
        {
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var player = collision.gameObject.GetComponent<IHurtable>();
        if (player == null) return;

        Debug.Log(Finder.GameController.IsLevelFinished);

        if (Finder.GameController.IsLevelFinished)
        {
            Finder.AppController.LoadNextLevel(level);
        }
    }
}
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{

    [SerializeField] private string level;
    [SerializeField] private Object endMessage;

    private void FixedUpdate()
    {
        if (Finder.GameController.IsLevelFinished)
        {
            gameObject.GetComponent<SpriteRenderer>().enabled = true;
            endMessage.GameObject().SetActive(true);
        } else
        {
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            endMessage.GameObject().SetActive(false);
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
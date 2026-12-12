using UnityEngine;

public class FindDoor : MonoBehaviour
{
    // https://discussions.unity.com/t/draw-a-line-between-two-game-objects/471003/4
    private LineRenderer lineRenderer;

    private void OnEnable()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    private void Update()
    {
        if (Finder.GameController.IsLevelFinished)
        {
            Vector3 playerPosition = Finder.Player.transform.position;
            Vector3 doorPosition = transform.position;

            lineRenderer.SetPosition(0, playerPosition);
            lineRenderer.SetPosition(1, doorPosition);

            lineRenderer.enabled = true;
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }
}

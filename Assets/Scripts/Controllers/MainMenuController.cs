using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public void OnPlayButtonClicked()
    {
        Finder.AppController.LoadLevel1();
    }

    public void OnExitButtonClicked()
    {
        Finder.AppController.Exit();
    }
}

using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [Header("String Formats")]
    [SerializeField] private string bulletsAmountFormat = "{0:00}";
    [SerializeField] private string enemiesAmountFormat = "{0:00}";

    [Header("Text")]
    [SerializeField] private TMP_Text bulletsAmountText;
    [SerializeField] private TMP_Text enemiesAmountText;

    private void Update()
    {
        bulletsAmountText.text = string.Format(bulletsAmountFormat, Finder.Player.NumberBulletsAvailable);
        enemiesAmountText.text = string.Format(enemiesAmountFormat, Finder.GameController.Enemies.Count);
    }
}

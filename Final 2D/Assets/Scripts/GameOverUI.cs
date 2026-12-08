using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TextMeshProUGUI _commonPointsText;
    [SerializeField] private TextMeshProUGUI _uncommonPointsText;
    [SerializeField] private TextMeshProUGUI _rarePointsText;
    [SerializeField] private TextMeshProUGUI _finalPointsText;

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        _commonPointsText.text = "Common items: " +commonPoints.ToString();
        _uncommonPointsText.text = "Uncommon items:  " + uncommonPoints.ToString();
        _rarePointsText.text = "Rare items:  " + rarePoints.ToString();
        _finalPointsText.text = "Final Score: " + finalPoints.ToString();
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   

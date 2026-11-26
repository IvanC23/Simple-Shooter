using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text enemiesLeftText;
    [SerializeField] private GameObject youWinText;

    int enemiesLeft = 0;

    const string ENEMIES_LEFT_TEXT = "Enemies Left: ";

    public void AdjustEnemiesLeftUI(int amount)
    {
        enemiesLeft += amount;

        enemiesLeftText.text = ENEMIES_LEFT_TEXT + enemiesLeft.ToString();

        if(enemiesLeft <= 0)
        {
            youWinText.SetActive(true);
        }
    }

    public void RestartLevelButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}

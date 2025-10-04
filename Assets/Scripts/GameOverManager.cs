using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    public GameObject gameOverUI;
    public AudioClip gameOverSound;

    private bool hasGameOverPlayed = false;

    void Awake()
    {
        Instance = this;
        gameOverUI.SetActive(false); // cacher au début
    }

    public void TriggerGameOver()
    {
        if (hasGameOverPlayed) return; // éviter doublons
        hasGameOverPlayed = true;

        if (gameOverSound != null)
        {
            AudioSource.PlayClipAtPoint(gameOverSound, Camera.main.transform.position);
        }

        gameOverUI.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

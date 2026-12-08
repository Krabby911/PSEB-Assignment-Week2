using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthManager : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float damageCooldown = 1f;

    private static int health = 100;
    private static GameObject gameOverPanel;
    private TMP_Text healthText;
    private float nextDamageTime;

    private void Awake()
    {
        healthText = GameObject.Find("HealthText").GetComponent<TMP_Text>();
        health = 100;
        healthText.text = "Health: " + health;

        Time.timeScale = 1f; // undo the pause from a previous game over

        if (gameOverPanel == null)
        {
            // Find inactive objects too, since the panel starts hidden
            foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
            {
                if (t.name == "GameOverPanel" && t.gameObject.scene.IsValid())
                {
                    gameOverPanel = t.gameObject;
                    break;
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) TryDamage(); }
    private void OnTriggerStay(Collider other) { if (other.CompareTag("Player")) TryDamage(); }
    private void OnCollisionEnter(Collision c) { if (c.gameObject.CompareTag("Player")) TryDamage(); }
    private void OnCollisionStay(Collision c) { if (c.gameObject.CompareTag("Player")) TryDamage(); }

    private void TryDamage()
    {
        if (health <= 0 || Time.time < nextDamageTime) return;
        nextDamageTime = Time.time + damageCooldown;

        health = Mathf.Max(health - damage, 0);
        healthText.text = "Health: " + health;

        if (health <= 0) GameOver();
    }

    private void GameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // freezes movement, obstacles and the enemy
        Cursor.lockState = CursorLockMode.None; // so the mouse can click Restart
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
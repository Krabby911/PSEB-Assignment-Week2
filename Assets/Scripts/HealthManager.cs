using TMPro;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   [SerializeField] private int damage = 10;

    private static int health = 100;
    private TMP_Text healthText;

    private void Awake()
    {
        healthText = GameObject.Find("HealthText").GetComponent<TMP_Text>();
        health = 100; // reset so the value doesn't carry over between plays
        healthText.text = "Health: " + health;
    }

    // If the obstacle collider has "Is Trigger" checked (same as your coins)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) TakeDamage();
    }

    // If the obstacle collider is solid
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) TakeDamage();
    }

    private void TakeDamage()
    {
        health = Mathf.Max(health - damage, 0);
        healthText.text = "Health: " + health;
    }
}

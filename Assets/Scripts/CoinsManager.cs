using UnityEngine;
using TMPro;

public class CoinsCollection : MonoBehaviour

{
    private int coinValue = 1;
    private static int totalCoins = 0;

    [SerializeField] private TMP_Text coinsText;
    private void Awake()
{
    coinsText = GameObject.Find("CoinText").GetComponent<TMP_Text>();
}

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        totalCoins += coinValue;
        coinsText.text = "Coins: " + totalCoins;

        Destroy(gameObject);
    }
}

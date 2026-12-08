using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CoinsCollection : MonoBehaviour

{
    [SerializeField] private int requiredCoins = 5;

    private int coinValue = 1;
    private static int totalCoins = 0;
    private static bool levelFinished;
    private static GameObject levelCompletePanel;
    private static Renderer padRenderer;
    private static Transform player;

    private TMP_Text coinsText;
    private bool collected;

    private void Awake()
    {
        totalCoins = 0;
        levelFinished = false;
        Time.timeScale = 1f;

        coinsText = GameObject.Find("CoinText").GetComponent<TMP_Text>();
        coinsText.text = "Coins: " + totalCoins;

        // Cached lookups (static fields are rebuilt after a scene reload)
        foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (!t.gameObject.scene.IsValid()) continue;
            if (t.name == "LevelCompletePanel") levelCompletePanel = t.gameObject;
            if (t.name == "FinishPad") padRenderer = t.GetComponentInChildren<Renderer>();
        }
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
    }

    private void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;

        collected = true;
        totalCoins += coinValue;
        coinsText.text = "Coins: " + totalCoins;

        // Hide instead of Destroy, so this script keeps running
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
    }

    private void Update()
    {
        if (levelFinished || totalCoins < requiredCoins) return;
        if (player == null || padRenderer == null) return;

        // Ignore height, so standing anywhere on the pad counts
        Bounds b = padRenderer.bounds;
        Vector3 p = player.position;
        p.y = b.center.y;

        if (b.Contains(p)) LevelComplete();
    }

    private void LevelComplete()
    {
        levelFinished = true;
        if (levelCompletePanel != null) levelCompletePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // For a Restart button: wire its On Click to any coin in the scene
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

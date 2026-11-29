using UnityEngine;
using UnityEngine.UI;
namespace HW6 {
public class GameDirector : MonoBehaviour {
    public float duration = 60f;
    public Text scoreText, timerText, stageText, messageText, resultText;
    public GameObject endPanel;
    public ItemFactory factory;
    public BasketController basket;
    public AudioSource speaker;
    public AudioClip appleSound, bombSound;
    public bool Running { get; private set; }
    public float Remaining { get; private set; }
    public int Score { get; private set; }
    float messageUntil;
    void Start() { RestartGame(); }
    void Update() {
        if (HW6Input.RestartPressed()) RestartGame();
        if (!Running) return;
        Remaining = Mathf.Max(0, Remaining - Time.deltaTime);
        if (Time.time > messageUntil) messageText.text = "";
        if (Remaining <= 0) {
            Running = false;
            endPanel.SetActive(true);
            resultText.text = "TIME'S UP!\n\nFINAL SCORE  " + Score;
        }
        RefreshUI();
    }
    public void RestartGame() {
        Running = false;
        if (factory.liveItems) foreach (Transform child in factory.liveItems) {
            child.gameObject.SetActive(false); Destroy(child.gameObject);
        }
        Score = 0; Remaining = Mathf.Max(1f, duration);
        endPanel.SetActive(false);
        messageText.color = new Color(0.35f, 1f, 0.55f);
        messageText.text = "Catch apples. Avoid bombs!";
        messageUntil = Time.time + 3f;
        basket.ResetBasket(); factory.ResetFactory(); Running = true; RefreshUI();
    }
    public void CatchApple() {
        if (!Running) return;
        Score += 100; Notify("+100", new Color(0.35f,1f,0.55f), appleSound); RefreshUI();
    }
    public void CatchBomb() {
        if (!Running) return;
        Score /= 2; Notify("BOMB!  SCORE / 2", new Color(1f,0.45f,0.3f), bombSound); RefreshUI();
    }
    void Notify(string message, Color color, AudioClip sound) {
        messageText.text = message; messageText.color = color; messageUntil = Time.time + 1f;
        if (speaker && sound) speaker.PlayOneShot(sound);
    }
    void RefreshUI() {
        scoreText.text = "SCORE  " + Score;
        timerText.text = "TIME  " + Mathf.CeilToInt(Remaining);
        stageText.text = "STAGE " + factory.Stage + " / 3";
        timerText.color = Remaining <= 10 ? new Color(1f,0.4f,0.3f) : Color.white;
    }
}}

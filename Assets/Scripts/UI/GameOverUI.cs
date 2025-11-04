using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour {


    [SerializeField] private TextMeshProUGUI recipesDeliveredText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button resetScoreButton;
    private void Awake()
    {
        playAgainButton.onClick.AddListener(() => {
            Loader.Load(Loader.Scene.GameScene); // Restart lại màn chơi
        });
        resetScoreButton.onClick.AddListener(() => {
            PlayerPrefs.DeleteKey("HighScore"); // Xóa High Score
            PlayerPrefs.Save();
            if (highScoreText != null)
                highScoreText.text = "0"; // Cập nhật lại UI
            Debug.Log("✅ High Score đã được reset!");
        });
    }

    private void Start() {
        KitchenGameManager.Instance.OnStateChanged += KitchenGameManager_OnStateChanged;

        Hide();
    }

    private void KitchenGameManager_OnStateChanged(object sender, System.EventArgs e) {
        if (KitchenGameManager.Instance.IsGameOver()) {
            Show();
            int currentScore = DeliveryManager.Instance.GetSuccessfulRecipesAmount();

            recipesDeliveredText.text = DeliveryManager.Instance.GetSuccessfulRecipesAmount().ToString();
            // 🆕 Lưu và hiển thị High Score
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            if (currentScore > highScore)
            {
                highScore = currentScore;
                PlayerPrefs.SetInt("HighScore", highScore);
                PlayerPrefs.Save();
            }

            if (highScoreText != null)
                highScoreText.text =  highScore.ToString();
        } else {
            Hide();
        }
    }

    private void Show() {
        gameObject.SetActive(true);
        playAgainButton.Select();
    }

    private void Hide() {
        gameObject.SetActive(false);
    }


}
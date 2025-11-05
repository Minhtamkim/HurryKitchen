using System;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    private DeliveryManager delivery;

    private void Awake()
    {
        // Nếu quên kéo thả, tự tìm con TextMeshProUGUI gần nhất
        if (scoreText == null) scoreText = GetComponentInChildren<TextMeshProUGUI>(true);
    }

    private void Start()
    {
        delivery = FindObjectOfType<DeliveryManager>();
        if (delivery != null)
        {
            // Nghe sự kiện điểm
            delivery.OnScoreChanged += OnScoreChanged;

            // (dự phòng) nếu bạn chưa bắn OnScoreChanged ở chỗ khác,
            // UI vẫn sẽ refresh lần đầu
            Refresh();
        }
        else
        {
            Debug.LogWarning("[ScoreUI] Cannot find DeliveryManager in scene.");
        }
    }

    private void OnDestroy()
    {
        if (delivery != null)
            delivery.OnScoreChanged -= OnScoreChanged;
    }

    private void OnScoreChanged(object s, EventArgs e) => Refresh();

    private void Refresh()
    {
        if (scoreText != null && delivery != null)
            scoreText.text = $" {delivery.GetScore()}";
    }
}

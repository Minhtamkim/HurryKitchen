using System.Collections;
using UnityEngine;

public class GameplayHUDVisibility : MonoBehaviour
{
    private KitchenGameManager gm;

    private void Start()
    {
        // Đợi 1 frame để đảm bảo KitchenGameManager đã khởi tạo
        StartCoroutine(InitAndWatch());
    }

    private IEnumerator InitAndWatch()
    {
        yield return null; // 1 frame
        gm = KitchenGameManager.Instance;

        // Lần đầu cập nhật ngay
        Refresh();

        // Lắng nghe đổi state (nếu có)
        if (gm != null) gm.OnStateChanged += (_, __) => Refresh();

        // Dự phòng: poll mỗi 0.25s để tránh miss event
        while (true)
        {
            Refresh();
            yield return new WaitForSeconds(0.25f);
        }
    }

    private void Refresh()
    {
        // CHỈ hiện khi đang chơi
        bool show = (gm != null) && gm.IsGamePlaying();
        if (gameObject.activeSelf != show)
            gameObject.SetActive(show);
    }
}

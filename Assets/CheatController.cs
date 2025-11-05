using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CheatController : MonoBehaviour
{
    [SerializeField] private float extraSecondsPerPress = 30f; // số giây cộng thêm khi nhấn O

    private void Update()
    {
        var gm = KitchenGameManager.Instance;
        if (gm != null && !gm.IsGamePlaying()) return;

#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb == null) return;

        bool shiftHeld = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
        bool rightHeld = kb.rightArrowKey.isPressed;
        bool leftHeld = kb.leftArrowKey.isPressed;
        bool downHeld = kb.downArrowKey.isPressed;

        bool mPressed = kb.mKey.wasPressedThisFrame;
        bool oPressed = kb.oKey.wasPressedThisFrame;
        bool pPressed = kb.pKey.wasPressedThisFrame;

        // 1) Hoàn tất TẤT CẢ đơn: Shift + → + M (đã có)
        if (shiftHeld && rightHeld && mPressed)
        {
            var dm = FindObjectOfType<DeliveryManager>();
            if (dm != null) dm.CompleteAllWaitingRecipes();
            Debug.Log("[CHEAT] Completed ALL waiting recipes.");
        }

        // 2) Tăng thời gian: Shift + ← + O
        if (shiftHeld && leftHeld && oPressed)
        {
            if (gm != null)
            {
                gm.AddPlayingTime(extraSecondsPerPress);
                Debug.Log($"[CHEAT] Added {extraSecondsPerPress} seconds.");
            }
        }

        // 3) Hoàn thành từng đơn: Shift + ↓ + P
        if (shiftHeld && downHeld && pPressed)
        {
            var dm = FindObjectOfType<DeliveryManager>();
            if (dm != null) dm.CompleteOneWaitingRecipe();
            Debug.Log("[CHEAT] Completed ONE recipe.");
        }

     #else
        // Legacy Input fallback
        bool shiftHeld   = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool rightHeld   = Input.GetKey(KeyCode.RightArrow);
        bool leftHeld    = Input.GetKey(KeyCode.LeftArrow);
        bool downHeld    = Input.GetKey(KeyCode.DownArrow);

        bool mPressed    = Input.GetKeyDown(KeyCode.M);
        bool oPressed    = Input.GetKeyDown(KeyCode.O);
        bool pPressed    = Input.GetKeyDown(KeyCode.P);

        if (shiftHeld && rightHeld && mPressed)
        {
            var dm = FindObjectOfType<DeliveryManager>();
            if (dm != null) dm.CompleteAllWaitingRecipes();
            Debug.Log("[CHEAT] Completed ALL waiting recipes.");
        }

        if (shiftHeld && leftHeld && oPressed)
        {
            if (gm != null)
            {
                gm.AddPlayingTime(extraSecondsPerPress);
                Debug.Log($"[CHEAT] Added {extraSecondsPerPress} seconds.");
            }
        }

        if (shiftHeld && downHeld && pPressed)
        {
            var dm = FindObjectOfType<DeliveryManager>();
            if (dm != null) dm.CompleteOneWaitingRecipe();
            Debug.Log("[CHEAT] Completed ONE recipe.");
        }
#endif
    }
}

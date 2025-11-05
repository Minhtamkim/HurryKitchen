//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class DeliveryManager : MonoBehaviour {


//    public event EventHandler OnRecipeSpawned;
//    public event EventHandler OnRecipeCompleted;
//    public event EventHandler OnRecipeSuccess;
//    public event EventHandler OnRecipeFailed;


//    public static DeliveryManager Instance { get; private set; }


//    [SerializeField] private RecipeListSO recipeListSO;


//    private List<RecipeSO> waitingRecipeSOList;
//    private float spawnRecipeTimer;
//    private float spawnRecipeTimerMax = 4f;
//    private int waitingRecipesMax = 4;
//    private int successfulRecipesAmount;


//    private void Awake() {
//        Instance = this;


//        waitingRecipeSOList = new List<RecipeSO>();
//    }

//    private void Update() {
//        spawnRecipeTimer -= Time.deltaTime;
//        if (spawnRecipeTimer <= 0f) {
//            spawnRecipeTimer = spawnRecipeTimerMax;

//            if (KitchenGameManager.Instance.IsGamePlaying() && waitingRecipeSOList.Count < waitingRecipesMax) {
//                RecipeSO waitingRecipeSO = recipeListSO.recipeSOList[UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count)];

//                waitingRecipeSOList.Add(waitingRecipeSO);

//                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
//            }
//        }
//    }

//    public void DeliverRecipe(PlateKitchenObject plateKitchenObject) {
//        for (int i = 0; i < waitingRecipeSOList.Count; i++) {
//            RecipeSO waitingRecipeSO = waitingRecipeSOList[i];

//            if (waitingRecipeSO.kitchenObjectSOList.Count == plateKitchenObject.GetKitchenObjectSOList().Count) {
//                // Has the same number of ingredients
//                bool plateContentsMatchesRecipe = true;
//                foreach (KitchenObjectSO recipeKitchenObjectSO in waitingRecipeSO.kitchenObjectSOList) {
//                    // Cycling through all ingredients in the Recipe
//                    bool ingredientFound = false;
//                    foreach (KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList()) {
//                        // Cycling through all ingredients in the Plate
//                        if (plateKitchenObjectSO == recipeKitchenObjectSO) {
//                            // Ingredient matches!
//                            ingredientFound = true;
//                            break;
//                        }
//                    }
//                    if (!ingredientFound) {
//                        // This Recipe ingredient was not found on the Plate
//                        plateContentsMatchesRecipe = false;
//                    }
//                }

//                if (plateContentsMatchesRecipe) {
//                    // Player delivered the correct recipe!

//                    successfulRecipesAmount++;

//                    waitingRecipeSOList.RemoveAt(i);

//                    OnRecipeCompleted?.Invoke(this, EventArgs.Empty); AddScore(1);
//                    OnRecipeSuccess?.Invoke(this, EventArgs.Empty); AddScore(1);
//                    return;
//                }
//            }
//        }

//        // No matches found!
//        // Player did not deliver a correct recipe
//        OnRecipeFailed?.Invoke(this, EventArgs.Empty);
//    }

//    public List<RecipeSO> GetWaitingRecipeSOList() {
//        return waitingRecipeSOList;
//    }

//    public int GetSuccessfulRecipesAmount() {
//        return successfulRecipesAmount;
//    }
//    public void CompleteAllWaitingRecipes()
//    {
//        if (waitingRecipeSOList == null || waitingRecipeSOList.Count == 0) return;

//        var toComplete = new List<RecipeSO>(waitingRecipeSOList);
//        foreach (var recipe in toComplete)
//        {
//            waitingRecipeSOList.Remove(recipe);
//            successfulRecipesAmount++;

//            // +1 điểm cho mỗi đơn
//            AddScore(1);

//            OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
//            OnRecipeSuccess?.Invoke(this, EventArgs.Empty);
//        }
//    }
//    public void CompleteOneWaitingRecipe()
//    {
//        if (waitingRecipeSOList == null || waitingRecipeSOList.Count == 0) return;

//        var recipe = waitingRecipeSOList[0];
//        waitingRecipeSOList.RemoveAt(0);
//        successfulRecipesAmount++;

//        // +1 điểm cho 1 đơn
//        AddScore(1);

//        OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
//        OnRecipeSuccess?.Invoke(this, EventArgs.Empty);
//    }
//    private int score = 0;
//    public event EventHandler OnScoreChanged;

//    public int GetScore() => score;

//    private void AddScore(int amount)
//    {
//        score += amount;
//        OnScoreChanged?.Invoke(this, EventArgs.Empty);
//    }

//    // (tuỳ chọn) gọi khi bắt đầu game mới
//    public void ResetScore()
//    {
//        score = 0;
//        OnScoreChanged?.Invoke(this, EventArgs.Empty);
//    }


//}
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeSuccess;
    public event EventHandler OnRecipeFailed;

    public event EventHandler OnScoreChanged;

    public static DeliveryManager Instance { get; private set; }

    [SerializeField] private RecipeListSO recipeListSO;

    private List<RecipeSO> waitingRecipeSOList;
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 4f;
    private int waitingRecipesMax = 4;
    private int successfulRecipesAmount;

    // điểm
    private int score = 0;
    public int GetScore() => score;

    private void Awake()
    {
        Instance = this;
        waitingRecipeSOList = new List<RecipeSO>();
    }

    private void Update()
    {
        spawnRecipeTimer -= Time.deltaTime;
        if (spawnRecipeTimer <= 0f)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;

            if (KitchenGameManager.Instance.IsGamePlaying() && waitingRecipeSOList.Count < waitingRecipesMax)
            {
                RecipeSO waitingRecipeSO = recipeListSO.recipeSOList[UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count)];
                waitingRecipeSOList.Add(waitingRecipeSO);
                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    // ====== HÀM CHUẨN khi giao đúng món (dùng chung cho "thật" & cheat) ======
    private void HandleRecipeSuccess(RecipeSO recipe)
    {
        // cập nhật danh sách & thống kê
        waitingRecipeSOList.Remove(recipe);
        successfulRecipesAmount++;

        // +1 điểm (chỉ 1 lần)
        AddScore(1);

        // bắn event
        OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
        OnRecipeSuccess?.Invoke(this, EventArgs.Empty);
    }

    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        for (int i = 0; i < waitingRecipeSOList.Count; i++)
        {
            RecipeSO waitingRecipeSO = waitingRecipeSOList[i];

            if (waitingRecipeSO.kitchenObjectSOList.Count == plateKitchenObject.GetKitchenObjectSOList().Count)
            {
                bool plateContentsMatchesRecipe = true;

                foreach (KitchenObjectSO recipeKitchenObjectSO in waitingRecipeSO.kitchenObjectSOList)
                {
                    bool ingredientFound = false;
                    foreach (KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList())
                    {
                        if (plateKitchenObjectSO == recipeKitchenObjectSO)
                        {
                            ingredientFound = true;
                            break;
                        }
                    }
                    if (!ingredientFound)
                    {
                        plateContentsMatchesRecipe = false;
                        break;
                    }
                }

                if (plateContentsMatchesRecipe)
                {
                    // Dùng hàm chuẩn (chỉ +1 điểm)
                    HandleRecipeSuccess(waitingRecipeSO);
                    return;
                }
            }
        }

        // Sai món
        OnRecipeFailed?.Invoke(this, EventArgs.Empty);
    }

    public List<RecipeSO> GetWaitingRecipeSOList() => waitingRecipeSOList;

    public int GetSuccessfulRecipesAmount() => successfulRecipesAmount;

    // ===== CHEAT: hoàn tất tất cả =====
    public void CompleteAllWaitingRecipes()
    {
        if (waitingRecipeSOList == null || waitingRecipeSOList.Count == 0) return;

        var copy = new List<RecipeSO>(waitingRecipeSOList);
        foreach (var recipe in copy)
        {
            HandleRecipeSuccess(recipe);
        }
    }

    // ===== CHEAT: hoàn tất 1 đơn =====
    public void CompleteOneWaitingRecipe()
    {
        if (waitingRecipeSOList == null || waitingRecipeSOList.Count == 0) return;

        var recipe = waitingRecipeSOList[0];
        HandleRecipeSuccess(recipe);
    }

    private void AddScore(int amount)
    {
        score += amount;
        OnScoreChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ResetScore()
    {
        score = 0;
        OnScoreChanged?.Invoke(this, EventArgs.Empty);
    }
}

using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;

public class BartenderManager : MonoBehaviour
{
    [Header("Müşteri Siparişi")]
    public DrinkRecipe currentOrder;

    [Header("Sahnedeki Ingredient Objeleri")]
    public List<GameObject> ingredientObjects = new List<GameObject>();

    // YENİ: Masada beliren büyük bardakları bu listede tutacağız
    [Header("Masadaki Büyük Bardaklar")]
    public List<GameObject> tableGlasses = new List<GameObject>();

    [Header("Oyuncunun Hazırladığı")]
    public GlassSize selectedGlass;
    public List<Ingredient> addedIngredients = new List<Ingredient>();

    [Header("Oyun Verileri")]
    public int playerScore = 0;

    [Header("Arayüz (UI) Elemanları")]
    public TextMeshProUGUI scoreText;

    void Start()
    {
        UpdateScoreUI();
    }

    public void SelectGlass(GlassSize size)
    {
        selectedGlass = size;
        Debug.Log("Seçilen Bardak: " + size);
    }

    public void AddIngredient(Ingredient ingredient)
    {
        addedIngredients.Add(ingredient);
        Debug.Log(ingredient + " eklendi! Toplam malzeme sayısı: " + addedIngredients.Count);
    }

    public void ServeDrink()
    {
        if (currentOrder == null)
        {
            Debug.LogWarning("Şu an bekleyen bir sipariş yok!");
            return;
        }

        bool isGlassCorrect = (selectedGlass == currentOrder.requiredGlass);
        bool areIngredientsCorrect = CheckIngredients(addedIngredients, currentOrder.requiredIngredients);

        if (isGlassCorrect && areIngredientsCorrect)
        {
            Debug.Log("Good, +10");
            playerScore += 10;
        }
        else
        {
            Debug.Log("Wrong, -10");
            playerScore -= 10;
        }

        UpdateScoreUI();
        ClearMixer();
    }

    private bool CheckIngredients(List<Ingredient> playerList, List<Ingredient> recipeList)
    {
        if (playerList.Count != recipeList.Count) return false;

        var sortedPlayer = playerList.OrderBy(x => x).ToList();
        var sortedRecipe = recipeList.OrderBy(x => x).ToList();

        return sortedPlayer.SequenceEqual(sortedRecipe);
    }

    private void ClearMixer()
    {
        // 1. İçindeki malzemeleri sıfırla
        addedIngredients.Clear();

        // 2. Raftaki/Şişelerdeki malzemeleri tekrar görünür yap
        foreach (GameObject obj in ingredientObjects)
        {
            obj.SetActive(true);
        }

        // 3. YENİ: Masada beliren büyük bardağı tekrar gizle
        foreach (GameObject glass in tableGlasses)
        {
            if (glass != null)
            {
                glass.SetActive(false);
            }
        }

        Debug.Log("Next customer waited");
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + playerScore.ToString();
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

// Bardak boyutu ve malzeme türlerini belirlediğimiz Enum'lar
public enum GlassSize { Small, Large }
public enum Ingredient { Vodka, Lemon, Mint, Whiskey, Tequila, Orange, Cherry, Gin, Pineapple, Lime }

// ScriptableObject sayesinde Unity editöründe sağ tıklayıp yeni tarifler oluşturabileceğiz
[CreateAssetMenu(fileName = "NewDrinkRecipe", menuName = "Bartender/Drink Recipe")]
public class DrinkRecipe : ScriptableObject
{
    public string drinkName; // Örn: "Margarita"
    public GlassSize requiredGlass; // Örn: GlassSize.Small
    public List<Ingredient> requiredIngredients; // Örn: Vodka, Lemon, Ice

    // Opsiyonel: Müşterinin bu içeceği isterken kuracağı cümleler eklenebilir
    // public string orderDialogue; 
}
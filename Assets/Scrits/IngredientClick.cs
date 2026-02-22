using UnityEngine;

public class IngredientClick : MonoBehaviour
{
    [Header("Bu Obje Hangi Malzeme?")]
    // Enum listemizden bu objenin ne olduğunu seçeceğiz (Votka, Limon vs.)
    public Ingredient myIngredient;

    private BartenderManager manager;

    void Start()
    {
        // Sahnedeki BartenderManager'ı oyun başlar başlamaz otomatik bulur
        manager = FindFirstObjectByType<BartenderManager>();
    }

    // Farenin sol tuşuyla bu objenin Collider'ına tıklandığında otomatik çalışır
    void OnMouseDown()
    {
        if (manager != null)
        {
            // Yöneticideki listeye bu malzemeyi ekle
            manager.AddIngredient(myIngredient);

            // Konsola bilgi yazdır
            Debug.Log(gameObject.name + " clicked " + myIngredient + " added!");
            gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("Sahnede BartenderManager bulunamadı!");
        }
    }
}
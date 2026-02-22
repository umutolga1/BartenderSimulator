using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void LoadNextScene()
    {
        // Şu anki sahnenin indexini alır
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        // Bir sonraki sahneyi yükler
        SceneManager.LoadScene(currentSceneIndex + 1);
    }
}
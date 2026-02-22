using UnityEngine;

public class GlassSelect : MonoBehaviour
{
    public GameObject Glass;

    void OnMouseDown()
    {
        Glass.SetActive(true);
    }
}
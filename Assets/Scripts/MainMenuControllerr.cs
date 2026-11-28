using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string battleScene = "Game";

    public void Play()
    {
        SceneManager.LoadScene("ModeSelection");
    }

    public void Training()
    {
        Debug.Log("Training");
    }

    public void Fighters()
    {
        Debug.Log("Fighters");
    }

    public void Shop()
    {
        Debug.Log("Shop");
    }

    public void Settings()
    {
        Debug.Log("Settings");
    }
}
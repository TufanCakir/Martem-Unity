using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public void Back()
    {
        SceneManager.LoadScene("ModeSelection");
    }
}
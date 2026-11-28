using UnityEngine;
using UnityEngine.SceneManagement;

public class ModeSelectionController : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string battleScene = "Game";
    [SerializeField] private string menuScene = "MainMenu";

    public void QuickDuel()
    {
        StartBattle(GameMode.QuickDuel);
    }

    public void Instinct()
    {
        StartBattle(GameMode.Instinct);
    }

    public void SuddenDeath()
    {
        StartBattle(GameMode.SuddenDeath);
    }

    public void Survival()
    {
        StartBattle(GameMode.Survival);
    }

    public void TimeAttack()
    {
        StartBattle(GameMode.TimeAttack);
    }

    public void Overdrive()
    {
        StartBattle(GameMode.Overdrive);
    }

    public void MartemMartial()
    {
        StartBattle(GameMode.MartemMartial);
    }

    public void Back()
    {
        SceneManager.LoadScene(menuScene);
    }

    private void StartBattle(GameMode mode)
    {
        GameSession.SelectedMode = mode;

        Debug.Log($"Selected Mode: {mode}");

        SceneManager.LoadScene(battleScene);
    }
}
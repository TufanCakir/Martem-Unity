public enum GameMode
{
    QuickDuel,
    Instinct,
    SuddenDeath,
    Survival,
    TimeAttack,
    Overdrive,
    MartemMartial
}

public static class GameSession
{
    public static GameMode SelectedMode { get; set; }
        = GameMode.QuickDuel;
}
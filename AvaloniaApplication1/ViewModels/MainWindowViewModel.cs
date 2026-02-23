using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private GameViewModel? _game;
    [ObservableProperty] private bool _isInMenu = true;
    [ObservableProperty] private ObservableCollection<ScoreEntry> _highScores = new();
    [ObservableProperty] private int _selectedLevel = 1;
    [ObservableProperty] private int _maxUnlockedLevel = 1;

    public int TotalLevels => LevelData.TotalLevels;

    public MainWindowViewModel()
    {
        LoadHighScores();
    }

    private void LoadHighScores()
    {
        HighScores.Clear();
        foreach (var s in ScoreService.LoadScores())
            HighScores.Add(s);
    }

    [RelayCommand]
    private void StartGame()
    {
        LaunchLevel(SelectedLevel, 0, 3);
    }

    [RelayCommand]
    private void SelectLevel(string levelStr)
    {
        if (int.TryParse(levelStr, out int level) && level >= 1 && level <= MaxUnlockedLevel)
            SelectedLevel = level;
    }

    private void LaunchLevel(int level, int score, int lives)
    {
        var game = new GameViewModel(level, score, lives);
        game.OnReturnToMenu = ReturnToMenu;
        game.OnLevelComplete = OnLevelComplete;
        Game = game;
        Game.Start();
        IsInMenu = false;
    }

    private void OnLevelComplete(int completedLevel)
    {
        int nextLevel = completedLevel + 1;

        // Desbloquear el siguiente nivel
        if (nextLevel > MaxUnlockedLevel && nextLevel <= LevelData.TotalLevels)
            MaxUnlockedLevel = nextLevel;

        if (nextLevel <= LevelData.TotalLevels && Game != null)
        {
            // Pasar al siguiente nivel conservando score y vidas
            int currentScore = Game.Score;
            int currentLives = Game.Lives;
            Game.StopGame();
            LaunchLevel(nextLevel, currentScore, currentLives);
        }
        else
        {
            // Completó todos los niveles
            if (Game != null)
                ScoreService.SaveScore(Game.Score);
            ReturnToMenu();
        }
    }

    private void ReturnToMenu()
    {
        Game?.StopGame();
        Game = null;
        LoadHighScores();
        IsInMenu = true;
    }
}
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private GameViewModel? _game;

    [ObservableProperty]
    private bool _isInMenu = true;

    [ObservableProperty]
    private ObservableCollection<ScoreEntry> _highScores = new();

    public MainWindowViewModel()
    {
        LoadHighScores();
    }

    private void LoadHighScores()
    {
        HighScores.Clear();
        var scores = ScoreService.LoadScores();
        foreach (var s in scores)
        {
            HighScores.Add(s);
        }
    }

    [RelayCommand]
    private void StartGame()
    {
        var game = new GameViewModel();
        game.OnReturnToMenu = ReturnToMenu;
        Game = game;
        Game.Start();
        IsInMenu = false;
    }

    private void ReturnToMenu()
    {
        Game?.StopGame();
        Game = null;
        LoadHighScores();
        IsInMenu = true;
    }
}
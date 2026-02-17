using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.ViewModels;


public partial class GhostViewModel : ViewModelBase
{
    private readonly Ghost _ghost;

    [ObservableProperty]
    private double _x;

    [ObservableProperty]
    private double _y;

    [ObservableProperty]
    private bool _isVulnerable;

    [ObservableProperty]
    private bool _isEaten;

    public GhostType Type => _ghost.Type;
    
    public string Name => _ghost.Type.ToString();

    public IBrush Color => IsVulnerable 
        ? Brushes.Blue 
        : new SolidColorBrush(Avalonia.Media.Color.Parse(_ghost.Color));

    public GhostViewModel(Ghost ghost, double cellSize)
    {
        _ghost = ghost;
        UpdatePosition(cellSize);
    }

    public void UpdatePosition(double cellSize)
    {
        X = _ghost.Position.Column * cellSize;
        Y = _ghost.Position.Row * cellSize;
    }

    public void UpdateFromModel()
    {
        IsVulnerable = _ghost.IsVulnerable;
        IsEaten = _ghost.IsEaten;
        OnPropertyChanged(nameof(Color));
    }

    public Ghost Model => _ghost;
}


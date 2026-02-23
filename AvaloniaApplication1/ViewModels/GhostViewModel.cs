using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.ViewModels;


public partial class GhostViewModel : ViewModelBase
{
    private readonly Ghost _ghost;
    private double _prevX, _prevY;
    private double _targetX, _targetY;

    [ObservableProperty] private double _x;
    [ObservableProperty] private double _y;
    [ObservableProperty] private bool _isVulnerable;
    [ObservableProperty] private bool _isEaten;
    [ObservableProperty] private bool _isVisible = true;
    [ObservableProperty] private bool _isBlinking;

    public GhostType Type => _ghost.Type;
    public string Name => _ghost.Type.ToString();

    public IBrush Color => IsVulnerable 
        ? (IsBlinking ? Brushes.White : Brushes.Blue)
        : new SolidColorBrush(Avalonia.Media.Color.Parse(_ghost.NormalColor));

    public GhostViewModel(Ghost ghost, double cellSize)
    {
        _ghost = ghost;
        double ix = ghost.Position.Column * cellSize;
        double iy = ghost.Position.Row * cellSize;
        _prevX = _targetX = X = ix;
        _prevY = _targetY = Y = iy;
    }

    /// <summary>Se llama al hacer tick lógico.</summary>
    public void UpdatePosition(double cellSize)
    {
        _prevX = _targetX;
        _prevY = _targetY;
        _targetX = _ghost.Position.Column * cellSize;
        _targetY = _ghost.Position.Row * cellSize;
    }

    /// <summary>Se llama cada frame (~60fps). t va de 0 a 1.</summary>
    public void Interpolate(double t)
    {
        X = _prevX + (_targetX - _prevX) * t;
        Y = _prevY + (_targetY - _prevY) * t;
    }

    public void SnapToTarget(double cellSize)
    {
        _prevX = _targetX = X = _ghost.Position.Column * cellSize;
        _prevY = _targetY = Y = _ghost.Position.Row * cellSize;
    }

    public void UpdateFromModel()
    {
        IsVulnerable = _ghost.State == GhostState.Vulnerable;
        IsEaten = _ghost.State == GhostState.Eaten;
        IsVisible = _ghost.State != GhostState.InJail || _ghost.JailTimer > 0;
        IsBlinking = IsVulnerable && _ghost.VulnerableTimer < 20 && _ghost.VulnerableTimer % 4 < 2;
        OnPropertyChanged(nameof(Color));
    }

    public Ghost Model => _ghost;
}


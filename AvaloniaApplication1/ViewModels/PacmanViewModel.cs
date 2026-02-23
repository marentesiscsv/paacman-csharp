using CommunityToolkit.Mvvm.ComponentModel;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.ViewModels;

public partial class PacmanViewModel : ViewModelBase
{
    private readonly Pacman _pacman;
    private readonly double _cellSize;

    // Posiciones de interpolación
    private double _prevX, _prevY;
    private double _targetX, _targetY;

    [ObservableProperty] private double _x;
    [ObservableProperty] private double _y;
    [ObservableProperty] private double _rotationAngle;
    [ObservableProperty] private bool _isAlive;

    public PacmanViewModel(Pacman pacman, double cellSize)
    {
        _pacman = pacman;
        _cellSize = cellSize;
        double ix = _pacman.Position.Column * _cellSize;
        double iy = _pacman.Position.Row * _cellSize;
        _prevX = _targetX = X = ix;
        _prevY = _targetY = Y = iy;
        RotationAngle = _pacman.GetRotationAngle();
        IsAlive = _pacman.IsAlive;
    }

    /// <summary>Se llama al hacer un tick lógico (mover celda).</summary>
    public void UpdatePosition()
    {
        _prevX = _targetX;
        _prevY = _targetY;
        _targetX = _pacman.Position.Column * _cellSize;
        _targetY = _pacman.Position.Row * _cellSize;
        RotationAngle = _pacman.GetRotationAngle();
        IsAlive = _pacman.IsAlive;
    }

    /// <summary>Se llama cada frame (~60fps). t va de 0 a 1.</summary>
    public void Interpolate(double t)
    {
        X = _prevX + (_targetX - _prevX) * t;
        Y = _prevY + (_targetY - _prevY) * t;
    }

    /// <summary>Snap inmediato (para resets).</summary>
    public void SnapToTarget()
    {
        _prevX = _targetX = X = _pacman.Position.Column * _cellSize;
        _prevY = _targetY = Y = _pacman.Position.Row * _cellSize;
    }

    public Pacman GetModel() => _pacman;
}


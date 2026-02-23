using CommunityToolkit.Mvvm.ComponentModel;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.ViewModels;

public partial class PacmanViewModel : ViewModelBase
{
    private readonly Pacman _pacman;
    private readonly double _cellSize;

    [ObservableProperty]
    private double _x;

    [ObservableProperty]
    private double _y;

    [ObservableProperty]
    private double _rotationAngle;

    [ObservableProperty]
    private bool _isAlive;

    public PacmanViewModel(Pacman pacman, double cellSize)
    {
        _pacman = pacman;
        _cellSize = cellSize;
        UpdatePosition();
    }

    public void UpdatePosition()
    {
        X = _pacman.Position.Column * _cellSize;
        Y = _pacman.Position.Row * _cellSize;
        RotationAngle = _pacman.GetRotationAngle();
        IsAlive = _pacman.IsAlive;
    }

    public Pacman GetModel() => _pacman;
}


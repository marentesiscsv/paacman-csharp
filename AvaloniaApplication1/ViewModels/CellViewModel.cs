using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.ViewModels;


public partial class CellViewModel : ViewModelBase
{
    [ObservableProperty]
    private CellType _cellType;

    [ObservableProperty]
    private bool _hasDot;

    [ObservableProperty]
    private bool _hasPowerPellet;

    [ObservableProperty]
    private bool _hasCherry;

    public int Row { get; }
    public int Column { get; }

    public CellViewModel(int row, int column, CellType cellType)
    {
        Row = row;
        Column = column;
        CellType = cellType;
        HasDot = cellType == CellType.Dot;
        HasPowerPellet = cellType == CellType.PowerPellet;
        HasCherry = cellType == CellType.Cherry;
    }

    public IBrush BackgroundColor => CellType switch
    {
        CellType.Wall => Brushes.DarkBlue,
        _ => Brushes.Black
    };

    public bool IsWall => CellType == CellType.Wall;
}


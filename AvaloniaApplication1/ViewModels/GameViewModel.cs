using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.ViewModels;


public partial class GameViewModel : ViewModelBase
{
    private readonly GameBoard _gameBoard;
    private const double CellSize = 24;

    [ObservableProperty]
    private ObservableCollection<CellViewModel> _cells = new();

    [ObservableProperty]
    private ObservableCollection<GhostViewModel> _ghosts = new();

    [ObservableProperty]
    private int _score;

    [ObservableProperty]
    private int _lives = 3;

    [ObservableProperty]
    private double _boardWidth;

    [ObservableProperty]
    private double _boardHeight;

    [ObservableProperty]
    private int _boardRows;

    [ObservableProperty]
    private int _boardColumns;

    public double CellSizeValue => CellSize;

    public GameViewModel()
    {
        _gameBoard = new GameBoard();
        BoardRows = _gameBoard.Rows;
        BoardColumns = _gameBoard.Columns;
        BoardWidth = _gameBoard.Columns * CellSize;
        BoardHeight = _gameBoard.Rows * CellSize;
        
        InitializeBoard();
        InitializeGhosts();
    }

    private void InitializeBoard()
    {
        Cells.Clear();
        
        for (int row = 0; row < _gameBoard.Rows; row++)
        {
            for (int col = 0; col < _gameBoard.Columns; col++)
            {
                var cellType = _gameBoard.Cells[row, col];
                var cellVm = new CellViewModel(row, col, cellType);
                Cells.Add(cellVm);
            }
        }
    }

    private void InitializeGhosts()
    {
        Ghosts.Clear();

        // Crear los 4 fantasmas clásicos
        var ghostTypes = new[] { GhostType.Blinky, GhostType.Pinky, GhostType.Inky, GhostType.Clyde };
        
        for (int i = 0; i < ghostTypes.Length && i < _gameBoard.GhostSpawns.Count; i++)
        {
            var ghost = new Ghost(ghostTypes[i], _gameBoard.GhostSpawns[i]);
            var ghostVm = new GhostViewModel(ghost, CellSize);
            Ghosts.Add(ghostVm);
        }

        // Si hay menos spawns que fantasmas, crear en la primera posición
        for (int i = _gameBoard.GhostSpawns.Count; i < ghostTypes.Length; i++)
        {
            var spawnPos = _gameBoard.GhostSpawns.Count > 0 
                ? _gameBoard.GhostSpawns[0] 
                : new Position(10, 10);
            var ghost = new Ghost(ghostTypes[i], spawnPos);
            var ghostVm = new GhostViewModel(ghost, CellSize);
            Ghosts.Add(ghostVm);
        }
    }

    [RelayCommand]
    private void ResetGame()
    {
        Score = 0;
        Lives = 3;
        InitializeBoard();
        InitializeGhosts();
    }
}


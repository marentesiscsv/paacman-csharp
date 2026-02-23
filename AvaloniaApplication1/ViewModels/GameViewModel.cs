using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApplication1.Models;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AvaloniaApplication1.ViewModels;


public partial class GameViewModel : ViewModelBase
{
    private readonly GameBoard _gameBoard;
    private const double CellSize = 20;
    private CancellationTokenSource? _gameCts;
    private int _ghostMoveCounter;

    public Action? OnReturnToMenu { get; set; }

    [ObservableProperty]
    private ObservableCollection<CellViewModel> _cells = new();

    [ObservableProperty]
    private ObservableCollection<GhostViewModel> _ghosts = new();

    [ObservableProperty]
    private PacmanViewModel? _pacman;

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

    [ObservableProperty]
    private bool _isGameRunning;

    [ObservableProperty]
    private bool _isGameOver;

    [ObservableProperty]
    private string _gameOverText = "";

    public double CellSizeValue => CellSize;

    public GameViewModel()
    {
        _gameBoard = new GameBoard();
        BoardRows = _gameBoard.Rows;
        BoardColumns = _gameBoard.Columns;
        BoardWidth = _gameBoard.Columns * CellSize;
        BoardHeight = _gameBoard.Rows * CellSize;
        
        SoundService.Initialize();
        InitializeBoard();
        InitializeGhosts();
        InitializePacman();
    }

    public void Start()
    {
        StartGame();
    }

    private void InitializePacman()
    {
        var pacman = new Pacman(_gameBoard.PacmanSpawn);
        Pacman = new PacmanViewModel(pacman, CellSize);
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

        var ghostTypes = new[] { GhostType.Blinky, GhostType.Pinky, GhostType.Inky, GhostType.Clyde };
        
        for (int i = 0; i < ghostTypes.Length && i < _gameBoard.GhostSpawns.Count; i++)
        {
            var ghost = new Ghost(ghostTypes[i], _gameBoard.GhostSpawns[i]);
            var ghostVm = new GhostViewModel(ghost, CellSize);
            Ghosts.Add(ghostVm);
        }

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
        _gameCts?.Cancel();
        Score = 0;
        Lives = 3;
        IsGameOver = false;
        GameOverText = "";
        _ghostMoveCounter = 0;
        
        // Reiniciar el tablero (restaurar puntos)
        _gameBoard.ResetCells();
        InitializeBoard();
        InitializeGhosts();
        InitializePacman();
        StartGame();
    }

    private void StartGame()
    {
        _gameCts?.Cancel();
        _gameCts = new CancellationTokenSource();
        IsGameRunning = true;
        IsGameOver = false;
        _ = GameLoop(_gameCts.Token);
    }

    private async Task GameLoop(CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested && Lives > 0)
            {
                await Task.Delay(150, ct);

                if (Pacman == null) continue;

                var pacmanModel = Pacman.GetModel();

                // Mover Pacman
                pacmanModel.Move(_gameBoard);
                Pacman.UpdatePosition();

                // Comprobar colisión con puntos
                CheckDotCollision(pacmanModel.Position);

                // Mover fantasmas (más lento que Pacman)
                _ghostMoveCounter++;
                if (_ghostMoveCounter >= 2)
                {
                    _ghostMoveCounter = 0;
                    MoveGhosts(pacmanModel.Position);
                }

                // Comprobar colisión fantasma-pacman
                if (CheckGhostCollision(pacmanModel))
                {
                    // Pacman fue atrapado
                    Lives--;

                    if (Lives <= 0)
                    {
                        // Game Over
                        IsGameRunning = false;
                        IsGameOver = true;
                        GameOverText = $"GAME OVER\nPuntuación: {Score}";
                        
                        // Guardar puntaje
                        ScoreService.SaveScore(Score);
                        return;
                    }

                    // Resetear posiciones (Pacman y fantasmas)
                    await Task.Delay(500, ct); // Pausa breve
                    ResetPositions();
                }
            }
        }
        catch (TaskCanceledException)
        {
            // Juego cancelado, ignorar
        }

        IsGameRunning = false;
    }

    private void MoveGhosts(Position pacmanPosition)
    {
        foreach (var ghostVm in Ghosts)
        {
            ghostVm.Model.Move(_gameBoard, pacmanPosition);
            ghostVm.UpdatePosition(CellSize);
        }
    }

    private bool CheckGhostCollision(Pacman pacman)
    {
        foreach (var ghostVm in Ghosts)
        {
            if (ghostVm.Model.Position == pacman.Position)
            {
                return true;
            }
        }
        return false;
    }

    private void ResetPositions()
    {
        // Resetear Pacman a su spawn
        if (Pacman != null)
        {
            var pacmanModel = Pacman.GetModel();
            pacmanModel.Position = _gameBoard.PacmanSpawn;
            pacmanModel.Direction = Direction.None;
            pacmanModel.NextDirection = Direction.None;
            Pacman.UpdatePosition();
        }

        // Resetear fantasmas a sus spawns
        foreach (var ghostVm in Ghosts)
        {
            ghostVm.Model.Reset();
            ghostVm.UpdatePosition(CellSize);
        }
    }

    private void CheckDotCollision(Position position)
    {
        var cellType = _gameBoard.GetCell(position);
        
        if (cellType == CellType.Dot)
        {
            Score += 10;
            _gameBoard.Cells[position.Row, position.Column] = CellType.Empty;
            UpdateCell(position);
            SoundService.PlayDotSound();
        }
        else if (cellType == CellType.PowerPellet)
        {
            Score += 50;
            _gameBoard.Cells[position.Row, position.Column] = CellType.Empty;
            UpdateCell(position);
            SoundService.PlayPowerPelletSound();
        }
    }

    private void UpdateCell(Position position)
    {
        var index = position.Row * _gameBoard.Columns + position.Column;
        if (index >= 0 && index < Cells.Count)
        {
            var newCell = new CellViewModel(position.Row, position.Column, _gameBoard.Cells[position.Row, position.Column]);
            Cells[index] = newCell;
        }
    }

    public void MovePacman(Direction direction)
    {
        if (Pacman != null && IsGameRunning)
        {
            Pacman.GetModel().SetNextDirection(direction);
        }
    }

    [RelayCommand]
    private void GoToMenu()
    {
        _gameCts?.Cancel();
        IsGameRunning = false;
        OnReturnToMenu?.Invoke();
    }

    public void StopGame()
    {
        _gameCts?.Cancel();
        IsGameRunning = false;
    }
}


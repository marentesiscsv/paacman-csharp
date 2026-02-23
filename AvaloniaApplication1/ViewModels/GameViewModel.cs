using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApplication1.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;

namespace AvaloniaApplication1.ViewModels;


public partial class GameViewModel : ViewModelBase
{
    private GameBoard _gameBoard = null!;
    private LevelInfo _levelInfo = null!;
    private const double CellSize = 20;

    // ── Timing ──
    // Tick lógico cada LogicMs milisegundos; renderizado a ~60fps (16ms).
    private const int LogicMs = 150;       // velocidad del juego (movimiento por celda)
    private const int FrameMs = 16;        // ~60 fps para renderizado
    private const int JailTicksPerGhost = 67; // ~10 s entre fantasma

    // ── Cherry ──
    private const int CherryScoreInterval = 800;
    private int _nextCherryAt;
    private readonly Random _rng = new();

    private CancellationTokenSource? _gameCts;
    private int _eatCombo;
    private int _totalDots;

    public Action? OnReturnToMenu { get; set; }
    public Action<int>? OnLevelComplete { get; set; }

    [ObservableProperty] private ObservableCollection<CellViewModel> _cells = new();
    [ObservableProperty] private ObservableCollection<GhostViewModel> _ghosts = new();
    [ObservableProperty] private PacmanViewModel? _pacman;
    [ObservableProperty] private int _score;
    [ObservableProperty] private int _lives = 3;
    [ObservableProperty] private double _boardWidth;
    [ObservableProperty] private double _boardHeight;
    [ObservableProperty] private int _boardRows;
    [ObservableProperty] private int _boardColumns;
    [ObservableProperty] private bool _isGameRunning;
    [ObservableProperty] private bool _isGameOver;
    [ObservableProperty] private bool _isLevelComplete;
    [ObservableProperty] private string _gameOverText = "";
    [ObservableProperty] private string _levelCompleteText = "";
    [ObservableProperty] private int _currentLevel;

    public double CellSizeValue => CellSize;

    public GameViewModel(int level, int score = 0, int lives = 3)
    {
        _currentLevel = level;
        _score = score;
        _lives = lives;
        _nextCherryAt = (score / CherryScoreInterval + 1) * CherryScoreInterval;
        _levelInfo = LevelData.GetLevel(level);
        _gameBoard = new GameBoard(_levelInfo.Map);

        BoardRows = _gameBoard.Rows;
        BoardColumns = _gameBoard.Columns;
        BoardWidth = _gameBoard.Columns * CellSize;
        BoardHeight = _gameBoard.Rows * CellSize;

        SoundService.Initialize();
        InitializeBoard();
        InitializeGhosts();
        InitializePacman();
        CountDots();
    }

    public void Start() => StartGame();

    // ──────────── Inicialización ────────────

    private void InitializePacman()
    {
        Pacman = new PacmanViewModel(new Pacman(_gameBoard.PacmanSpawn), CellSize);
    }

    private void InitializeBoard()
    {
        Cells.Clear();
        for (int r = 0; r < _gameBoard.Rows; r++)
        for (int c = 0; c < _gameBoard.Columns; c++)
            Cells.Add(new CellViewModel(r, c, _gameBoard.Cells[r, c]));
    }

    private void InitializeGhosts()
    {
        Ghosts.Clear();
        var types = new[] { GhostType.Blinky, GhostType.Pinky, GhostType.Inky, GhostType.Clyde };
        for (int i = 0; i < types.Length && i < _gameBoard.GhostSpawns.Count; i++)
            Ghosts.Add(new GhostViewModel(new Ghost(types[i], _gameBoard.GhostSpawns[i], i * JailTicksPerGhost), CellSize));
        for (int i = _gameBoard.GhostSpawns.Count; i < types.Length; i++)
        {
            var sp = _gameBoard.GhostSpawns.Count > 0 ? _gameBoard.GhostSpawns[0] : new Position(14, 14);
            Ghosts.Add(new GhostViewModel(new Ghost(types[i], sp, i * JailTicksPerGhost), CellSize));
        }
    }

    private void CountDots()
    {
        _totalDots = 0;
        for (int r = 0; r < _gameBoard.Rows; r++)
        for (int c = 0; c < _gameBoard.Columns; c++)
        {
            var ct = _gameBoard.Cells[r, c];
            if (ct == CellType.Dot || ct == CellType.PowerPellet) _totalDots++;
        }
    }

    // ──────────── Control ────────────

    [RelayCommand]
    private void ResetGame()
    {
        _gameCts?.Cancel();
        Score = 0; Lives = 3;
        IsGameOver = false; IsLevelComplete = false;
        GameOverText = ""; LevelCompleteText = "";
        _eatCombo = 0;
        _nextCherryAt = CherryScoreInterval;

        _gameBoard.ResetCells();
        InitializeBoard();
        InitializeGhosts();
        InitializePacman();
        CountDots();
        StartGame();
    }

    private void StartGame()
    {
        _gameCts?.Cancel();
        _gameCts = new CancellationTokenSource();
        IsGameRunning = true; IsGameOver = false; IsLevelComplete = false;
        _ = GameLoop(_gameCts.Token);
    }

    // ──────────── Game Loop 60fps ────────────

    private async Task GameLoop(CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        long lastLogicTick = 0;       // último tick lógico en ms
        long lastGhostTick = 0;       // último tick de fantasma en ms
        int ghostLogicMs = LogicMs * _levelInfo.GhostSpeedTicks;

        try
        {
            while (!ct.IsCancellationRequested && Lives > 0)
            {
                long now = sw.ElapsedMilliseconds;

                // ── Tick lógico de Pacman ──
                bool pacmanMoved = false;
                if (now - lastLogicTick >= LogicMs)
                {
                    lastLogicTick = now;
                    if (Pacman != null)
                    {
                        var pm = Pacman.GetModel();
                        pm.Move(_gameBoard);
                        Pacman.UpdatePosition();
                        pacmanMoved = true;

                        CheckDotCollision(pm.Position);
                        CheckCherrySpawn();

                        if (_totalDots <= 0)
                        {
                            IsGameRunning = false; IsLevelComplete = true;
                            LevelCompleteText = CurrentLevel < LevelData.TotalLevels
                                ? $"¡NIVEL {CurrentLevel} COMPLETADO!\nPuntuación: {Score}"
                                : $"¡FELICIDADES!\n¡Completaste todos los niveles!\nPuntuación: {Score}";
                            return;
                        }
                    }
                }

                // ── Tick lógico de fantasmas ──
                if (now - lastGhostTick >= ghostLogicMs)
                {
                    lastGhostTick = now;
                    if (Pacman != null)
                    {
                        var pm = Pacman.GetModel();
                        foreach (var gvm in Ghosts)
                        {
                            gvm.Model.Tick(_gameBoard, pm.Position, pm.Direction);
                            gvm.UpdatePosition(CellSize);
                            gvm.UpdateFromModel();
                        }
                    }
                }

                // ── Colisiones (cada tick lógico) ──
                if (pacmanMoved && Pacman != null)
                {
                    if (HandleGhostCollisions(Pacman.GetModel()))
                    {
                        Lives--;
                        if (Lives <= 0)
                        {
                            IsGameRunning = false; IsGameOver = true;
                            GameOverText = $"GAME OVER\nPuntuación: {Score}";
                            ScoreService.SaveScore(Score);
                            return;
                        }
                        await Task.Delay(400, ct);
                        ResetPositions();
                        lastLogicTick = sw.ElapsedMilliseconds;
                        lastGhostTick = lastLogicTick;
                        continue;
                    }
                }

                // ── Interpolación visual (~60fps) ──
                double t = Math.Clamp((double)(now - lastLogicTick) / LogicMs, 0, 1);
                Pacman?.Interpolate(t);

                double gt = Math.Clamp((double)(now - lastGhostTick) / ghostLogicMs, 0, 1);
                foreach (var gvm in Ghosts)
                    gvm.Interpolate(gt);

                // Esperar hasta el siguiente frame
                await Task.Delay(FrameMs, ct);
            }
        }
        catch (TaskCanceledException) { }
        IsGameRunning = false;
    }

    // ──────────── Fantasmas ────────────

    private bool HandleGhostCollisions(Pacman pm)
    {
        foreach (var gvm in Ghosts)
        {
            var ghost = gvm.Model;
            if (ghost.Position != pm.Position) continue;
            if (ghost.State == GhostState.Vulnerable)
            {
                ghost.Eat(); _eatCombo++;
                Score += 200 * _eatCombo;
                gvm.UpdateFromModel(); gvm.SnapToTarget(CellSize);
            }
            else if (ghost.State == GhostState.Active)
                return true;
        }
        return false;
    }

    private void ActivatePowerPellet()
    {
        _eatCombo = 0;
        foreach (var gvm in Ghosts) { gvm.Model.MakeVulnerable(_levelInfo.VulnerableTicks); gvm.UpdateFromModel(); }
    }

    private void ResetPositions()
    {
        if (Pacman != null)
        {
            var pm = Pacman.GetModel();
            pm.Position = _gameBoard.PacmanSpawn;
            pm.Direction = Direction.None; pm.NextDirection = Direction.None;
            Pacman.SnapToTarget();
        }
        foreach (var gvm in Ghosts) { gvm.Model.Reset(); gvm.SnapToTarget(CellSize); gvm.UpdateFromModel(); }
    }

    // ──────────── Puntos y cerezas ────────────

    private void CheckDotCollision(Position pos)
    {
        var cell = _gameBoard.GetCell(pos);
        if (cell == CellType.Dot)
        {
            Score += 10;
            _gameBoard.Cells[pos.Row, pos.Column] = CellType.Empty;
            UpdateCell(pos); _totalDots--;
            SoundService.PlayDotSound();
        }
        else if (cell == CellType.PowerPellet)
        {
            Score += 50;
            _gameBoard.Cells[pos.Row, pos.Column] = CellType.Empty;
            UpdateCell(pos); _totalDots--;
            SoundService.PlayPowerPelletSound();
            ActivatePowerPellet();
        }
        else if (cell == CellType.Cherry)
        {
            Lives++;
            _gameBoard.Cells[pos.Row, pos.Column] = CellType.Empty;
            UpdateCell(pos);
        }
    }

    private void CheckCherrySpawn()
    {
        if (Score >= _nextCherryAt)
        {
            _nextCherryAt += CherryScoreInterval;
            SpawnCherry();
        }
    }

    private void SpawnCherry()
    {
        // Solo en la mitad del mapa donde aparece Pacman (mitad inferior)
        int halfRow = _gameBoard.Rows / 2;
        int pacmanHalfStart = _gameBoard.PacmanSpawn.Row >= halfRow ? halfRow : 0;
        int pacmanHalfEnd = _gameBoard.PacmanSpawn.Row >= halfRow ? _gameBoard.Rows : halfRow;

        var emptyCells = new List<Position>();
        for (int r = pacmanHalfStart; r < pacmanHalfEnd; r++)
        for (int c = 0; c < _gameBoard.Columns; c++)
        {
            if (_gameBoard.Cells[r, c] == CellType.Empty)
                emptyCells.Add(new Position(r, c));
        }
        if (emptyCells.Count == 0) return;

        var pos = emptyCells[_rng.Next(emptyCells.Count)];
        _gameBoard.Cells[pos.Row, pos.Column] = CellType.Cherry;
        UpdateCell(pos);
    }

    private void UpdateCell(Position pos)
    {
        int idx = pos.Row * _gameBoard.Columns + pos.Column;
        if (idx >= 0 && idx < Cells.Count)
            Cells[idx] = new CellViewModel(pos.Row, pos.Column, _gameBoard.Cells[pos.Row, pos.Column]);
    }

    // ──────────── Input ────────────

    public void MovePacman(Direction direction)
    {
        if (Pacman != null && IsGameRunning)
            Pacman.GetModel().SetNextDirection(direction);
    }

    // ──────────── Navegación ────────────

    [RelayCommand]
    private void GoToMenu() { _gameCts?.Cancel(); IsGameRunning = false; OnReturnToMenu?.Invoke(); }

    [RelayCommand]
    private void NextLevel() { _gameCts?.Cancel(); IsGameRunning = false; OnLevelComplete?.Invoke(CurrentLevel); }

    public void StopGame() { _gameCts?.Cancel(); IsGameRunning = false; }
}


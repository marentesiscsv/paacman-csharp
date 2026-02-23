using System;
using System.Collections.Generic;
using System.Linq;

namespace AvaloniaApplication1.Models;

public enum GhostState
{
    InJail,
    Active,
    Vulnerable,
    Eaten
}

public class Ghost
{
    private static readonly Random Rng = new();

    public GhostType Type { get; }
    public Position Position { get; set; }
    public Position SpawnPosition { get; }
    public Direction CurrentDirection { get; set; }
    public GhostState State { get; set; }
    
    /// <summary>Ticks de juego que lleva en la jaula.</summary>
    public int JailTimer { get; set; }
    
    /// <summary>Ticks restantes de vulnerabilidad.</summary>
    public int VulnerableTimer { get; set; }

    public bool IsVulnerable => State == GhostState.Vulnerable;
    public bool IsEaten => State == GhostState.Eaten;
    public bool IsInJail => State == GhostState.InJail;
    public bool IsActive => State == GhostState.Active;

    /// <summary>Ticks de jaula antes de salir (cada fantasma sale 10 s después del anterior).</summary>
    private int JailDuration { get; }

    public Ghost(GhostType type, Position spawnPosition, int jailTicks)
    {
        Type = type;
        SpawnPosition = spawnPosition;
        Position = spawnPosition;
        CurrentDirection = Direction.Up;
        State = GhostState.InJail;
        JailTimer = 0;
        JailDuration = jailTicks;
        VulnerableTimer = 0;
    }

    public string NormalColor => Type switch
    {
        GhostType.Blinky => "#FF0000",
        GhostType.Pinky  => "#FFB8FF",
        GhostType.Inky   => "#00FFFF",
        GhostType.Clyde  => "#FFB852",
        _ => "#FFFFFF"
    };

    // ──────────────────────────────────────────────
    //  Tick principal
    // ──────────────────────────────────────────────
    public void Tick(GameBoard board, Position pacmanPosition, Direction pacmanDirection)
    {
        switch (State)
        {
            case GhostState.InJail:
                JailTimer++;
                if (JailTimer >= JailDuration)
                {
                    State = GhostState.Active;
                    // Salir de la jaula: moverse hacia arriba
                    var exitPos = Position.Move(Direction.Up);
                    if (board.IsWalkable(exitPos))
                    {
                        Position = exitPos;
                        CurrentDirection = Direction.Up;
                    }
                }
                break;

            case GhostState.Active:
                MoveChase(board, pacmanPosition, pacmanDirection);
                break;

            case GhostState.Vulnerable:
                VulnerableTimer--;
                if (VulnerableTimer <= 0)
                {
                    State = GhostState.Active;
                }
                MoveScatter(board, pacmanPosition);
                break;

            case GhostState.Eaten:
                MoveToBase(board);
                if (Position == SpawnPosition)
                {
                    State = GhostState.InJail;
                    JailTimer = JailDuration - 20; // sale rápido tras ser comido (~3 s)
                }
                break;
        }
    }

    // ──────────────────────────────────────────────
    //  Modos de movimiento
    // ──────────────────────────────────────────────

    /// <summary>Persecución: cada fantasma usa una estrategia diferente.</summary>
    private void MoveChase(GameBoard board, Position pacmanPos, Direction pacmanDir)
    {
        var dirs = GetPossibleDirections(board);
        if (dirs.Count == 0) return;
        RemoveOpposite(dirs);

        Direction chosen;
        switch (Type)
        {
            case GhostType.Blinky:
                // Blinky: persigue directamente la posición de Pacman.
                chosen = GetDirectionTowards(pacmanPos, dirs);
                break;

            case GhostType.Pinky:
                // Pinky: apunta 4 casillas por delante de Pacman.
                var target = pacmanPos;
                for (int i = 0; i < 4; i++) target = target.Move(pacmanDir);
                chosen = GetDirectionTowards(target, dirs);
                break;

            case GhostType.Inky:
                // Inky: 60 % persigue, 40 % aleatorio → impredecible.
                chosen = Rng.Next(100) < 60
                    ? GetDirectionTowards(pacmanPos, dirs)
                    : dirs[Rng.Next(dirs.Count)];
                break;

            case GhostType.Clyde:
                // Clyde: persigue si está lejos (>8), huye si está cerca.
                var dist = Math.Abs(Position.Row - pacmanPos.Row)
                         + Math.Abs(Position.Column - pacmanPos.Column);
                chosen = dist > 8
                    ? GetDirectionTowards(pacmanPos, dirs)
                    : GetDirectionAway(pacmanPos, dirs);
                break;

            default:
                chosen = dirs[Rng.Next(dirs.Count)];
                break;
        }

        CurrentDirection = chosen;
        Position = Position.Move(chosen);
    }

    /// <summary>Scatter / vulnerable: huye de Pacman con algo de aleatoriedad.</summary>
    private void MoveScatter(GameBoard board, Position pacmanPos)
    {
        var dirs = GetPossibleDirections(board);
        if (dirs.Count == 0) return;
        RemoveOpposite(dirs);

        // 70 % huye, 30 % aleatorio
        var chosen = Rng.Next(100) < 70
            ? GetDirectionAway(pacmanPos, dirs)
            : dirs[Rng.Next(dirs.Count)];

        CurrentDirection = chosen;
        Position = Position.Move(chosen);
    }

    /// <summary>Volver a la base (tras ser comido) – lo más rápido posible.</summary>
    private void MoveToBase(GameBoard board)
    {
        var dirs = GetPossibleDirections(board);
        if (dirs.Count == 0) return;
        // No quitar la dirección opuesta: puede dar la vuelta para llegar rápido.
        var chosen = GetDirectionTowards(SpawnPosition, dirs);
        CurrentDirection = chosen;
        Position = Position.Move(chosen);
    }

    // ──────────────────────────────────────────────
    //  Hacer vulnerables / comer
    // ──────────────────────────────────────────────

    public void MakeVulnerable(int ticks)
    {
        if (State == GhostState.Active)
        {
            State = GhostState.Vulnerable;
            VulnerableTimer = ticks;
            // Invierte dirección al volverse vulnerable (como en el arcade)
            CurrentDirection = GetOpposite(CurrentDirection);
        }
    }

    public void Eat()
    {
        State = GhostState.Eaten;
        VulnerableTimer = 0;
    }

    public void Reset()
    {
        Position = SpawnPosition;
        CurrentDirection = Direction.Up;
        State = GhostState.InJail;
        JailTimer = 0;
        VulnerableTimer = 0;
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────

    private List<Direction> GetPossibleDirections(GameBoard board)
    {
        var list = new List<Direction>(4);
        if (board.IsWalkable(Position.Move(Direction.Up)))    list.Add(Direction.Up);
        if (board.IsWalkable(Position.Move(Direction.Down)))  list.Add(Direction.Down);
        if (board.IsWalkable(Position.Move(Direction.Left)))  list.Add(Direction.Left);
        if (board.IsWalkable(Position.Move(Direction.Right))) list.Add(Direction.Right);
        return list;
    }

    private void RemoveOpposite(List<Direction> dirs)
    {
        if (dirs.Count > 1)
            dirs.Remove(GetOpposite(CurrentDirection));
    }

    private Direction GetDirectionTowards(Position target, List<Direction> dirs)
    {
        return dirs.OrderBy(d =>
        {
            var n = Position.Move(d);
            return Math.Abs(n.Row - target.Row) + Math.Abs(n.Column - target.Column);
        }).First();
    }

    private Direction GetDirectionAway(Position target, List<Direction> dirs)
    {
        return dirs.OrderByDescending(d =>
        {
            var n = Position.Move(d);
            return Math.Abs(n.Row - target.Row) + Math.Abs(n.Column - target.Column);
        }).First();
    }

    private static Direction GetOpposite(Direction d) => d switch
    {
        Direction.Up    => Direction.Down,
        Direction.Down  => Direction.Up,
        Direction.Left  => Direction.Right,
        Direction.Right => Direction.Left,
        _ => Direction.None
    };
}


using System;
using System.Collections.Generic;
using System.Linq;

namespace AvaloniaApplication1.Models;


public class Ghost
{
    private static readonly Random _random = new();
    
    public GhostType Type { get; }
    public Position Position { get; set; }
    public Position SpawnPosition { get; }
    public Direction CurrentDirection { get; set; }
    public bool IsVulnerable { get; set; }
    public bool IsEaten { get; set; }

    public Ghost(GhostType type, Position spawnPosition)
    {
        Type = type;
        SpawnPosition = spawnPosition;
        Position = spawnPosition;
        CurrentDirection = Direction.Up;
        IsVulnerable = false;
        IsEaten = false;
    }

    public string Color => Type switch
    {
        GhostType.Blinky => "#FF0000", // Rojo
        GhostType.Pinky => "#FFB8FF",  // Rosa
        GhostType.Inky => "#00FFFF",   // Cyan
        GhostType.Clyde => "#FFB852",  // Naranja
        _ => "#FFFFFF"
    };

    public void Reset()
    {
        Position = SpawnPosition;
        CurrentDirection = Direction.Up;
        IsVulnerable = false;
        IsEaten = false;
    }

    public void Move(GameBoard board, Position pacmanPosition)
    {
        var possibleDirections = GetPossibleDirections(board);

        if (possibleDirections.Count == 0)
            return;

        // No dar la vuelta (evitar ir en dirección opuesta)
        var opposite = GetOpposite(CurrentDirection);
        if (possibleDirections.Count > 1)
            possibleDirections.Remove(opposite);

        Direction chosen;

        switch (Type)
        {
            case GhostType.Blinky:
                // Persigue directamente a Pacman
                chosen = GetDirectionTowards(pacmanPosition, possibleDirections);
                break;
            case GhostType.Pinky:
                // Intenta emboscar: apunta 4 casillas delante de Pacman
                chosen = GetDirectionTowards(pacmanPosition, possibleDirections);
                break;
            case GhostType.Inky:
                // 50% persigue, 50% aleatorio
                chosen = _random.Next(2) == 0
                    ? GetDirectionTowards(pacmanPosition, possibleDirections)
                    : possibleDirections[_random.Next(possibleDirections.Count)];
                break;
            case GhostType.Clyde:
                // Aleatorio
                chosen = possibleDirections[_random.Next(possibleDirections.Count)];
                break;
            default:
                chosen = possibleDirections[_random.Next(possibleDirections.Count)];
                break;
        }

        CurrentDirection = chosen;
        Position = Position.Move(chosen);
    }

    private List<Direction> GetPossibleDirections(GameBoard board)
    {
        var directions = new List<Direction>();
        
        if (board.IsWalkable(Position.Move(Direction.Up)))
            directions.Add(Direction.Up);
        if (board.IsWalkable(Position.Move(Direction.Down)))
            directions.Add(Direction.Down);
        if (board.IsWalkable(Position.Move(Direction.Left)))
            directions.Add(Direction.Left);
        if (board.IsWalkable(Position.Move(Direction.Right)))
            directions.Add(Direction.Right);

        return directions;
    }

    private Direction GetDirectionTowards(Position target, List<Direction> possibleDirections)
    {
        // Elegir la dirección que más acerque al objetivo
        return possibleDirections
            .OrderBy(d =>
            {
                var next = Position.Move(d);
                return Math.Abs(next.Row - target.Row) + Math.Abs(next.Column - target.Column);
            })
            .First();
    }

    private static Direction GetOpposite(Direction direction) => direction switch
    {
        Direction.Up => Direction.Down,
        Direction.Down => Direction.Up,
        Direction.Left => Direction.Right,
        Direction.Right => Direction.Left,
        _ => Direction.None
    };
}


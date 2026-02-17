namespace AvaloniaApplication1.Models;

/// <summary>
/// Representa una posición en el tablero
/// </summary>
public record Position(int Row, int Column)
{
    public Position Move(Direction direction) => direction switch
    {
        Direction.Up => this with { Row = Row - 1 },
        Direction.Down => this with { Row = Row + 1 },
        Direction.Left => this with { Column = Column - 1 },
        Direction.Right => this with { Column = Column + 1 },
        _ => this
    };
}

public enum Direction
{
    None,
    Up,
    Down,
    Left,
    Right
}


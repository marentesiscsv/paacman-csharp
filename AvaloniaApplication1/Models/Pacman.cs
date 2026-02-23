namespace AvaloniaApplication1.Models;

public class Pacman
{
    public Position Position { get; set; }
    public Direction Direction { get; set; }
    public Direction NextDirection { get; set; }
    public int MouthAngle { get; set; }
    public bool IsAlive { get; set; }

    public Pacman(Position startPosition)
    {
        Position = startPosition;
        Direction = Direction.None;
        NextDirection = Direction.None;
        MouthAngle = 0;
        IsAlive = true;
    }

    public void Move(GameBoard board)
    {
        if (!IsAlive) return;

        // Intentar cambiar de dirección si hay una dirección pendiente
        if (NextDirection != Direction.None)
        {
            var nextPos = Position.Move(NextDirection);
            if (board.IsWalkable(nextPos))
            {
                Direction = NextDirection;
                NextDirection = Direction.None;
            }
        }

        // Mover en la dirección actual
        if (Direction != Direction.None)
        {
            var newPos = Position.Move(Direction);
            if (board.IsWalkable(newPos))
            {
                Position = newPos;
            }
        }
    }

    public void SetNextDirection(Direction direction)
    {
        NextDirection = direction;
    }

    public double GetRotationAngle() => Direction switch
    {
        Direction.Right => 0,
        Direction.Down => 90,
        Direction.Left => 180,
        Direction.Up => 270,
        _ => 0
    };
}

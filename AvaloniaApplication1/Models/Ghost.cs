namespace AvaloniaApplication1.Models;


public class Ghost
{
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
        CurrentDirection = Direction.None;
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
        CurrentDirection = Direction.None;
        IsVulnerable = false;
        IsEaten = false;
    }
}


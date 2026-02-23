using System.Collections.Generic;

namespace AvaloniaApplication1.Models;


public class GameBoard
{
    public int Rows { get; }
    public int Columns { get; }
    public CellType[,] Cells { get; }

    
    // Leyenda del mapa:
    // 0 = Vacío (Empty)
    // 1 = Pared (Wall)
    // 2 = Punto (Dot)
    // 3 = Punto de poder (PowerPellet)
    // 4 = Spawn de fantasma (GhostSpawn)
    // 5 = Spawn de Pacman (PacmanSpawn)
    
    // Mapa clásico de Pac-Man (31 filas × 28 columnas)
    private static readonly int[,] DefaultMap =
    {
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
        {1,2,2,2,2,2,2,2,2,2,2,2,2,1,1,2,2,2,2,2,2,2,2,2,2,2,2,1},
        {1,2,1,1,1,1,2,1,1,1,1,1,2,1,1,2,1,1,1,1,1,2,1,1,1,1,2,1},
        {1,3,1,1,1,1,2,1,1,1,1,1,2,1,1,2,1,1,1,1,1,2,1,1,1,1,3,1},
        {1,2,1,1,1,1,2,1,1,1,1,1,2,1,1,2,1,1,1,1,1,2,1,1,1,1,2,1},
        {1,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,1},
        {1,2,1,1,1,1,2,1,1,2,1,1,1,1,1,1,1,1,2,1,1,2,1,1,1,1,2,1},
        {1,2,1,1,1,1,2,1,1,2,1,1,1,1,1,1,1,1,2,1,1,2,1,1,1,1,2,1},
        {1,2,2,2,2,2,2,1,1,2,2,2,2,1,1,2,2,2,2,1,1,2,2,2,2,2,2,1},
        {1,1,1,1,1,1,2,1,1,1,1,1,0,1,1,0,1,1,1,1,1,2,1,1,1,1,1,1},
        {0,0,0,0,0,1,2,1,1,1,1,1,0,1,1,0,1,1,1,1,1,2,1,0,0,0,0,0},
        {0,0,0,0,0,1,2,1,1,0,0,0,0,0,0,0,0,0,0,1,1,2,1,0,0,0,0,0},
        {0,0,0,0,0,1,2,1,1,0,1,1,1,0,0,1,1,1,0,1,1,2,1,0,0,0,0,0},
        {1,1,1,1,1,1,2,1,1,0,1,0,0,0,0,0,0,1,0,1,1,2,1,1,1,1,1,1},
        {0,0,0,0,0,0,2,0,0,0,1,0,4,4,4,4,0,1,0,0,0,2,0,0,0,0,0,0},
        {1,1,1,1,1,1,2,1,1,0,1,0,0,0,0,0,0,1,0,1,1,2,1,1,1,1,1,1},
        {0,0,0,0,0,1,2,1,1,0,1,1,1,1,1,1,1,1,0,1,1,2,1,0,0,0,0,0},
        {0,0,0,0,0,1,2,1,1,0,0,0,0,0,0,0,0,0,0,1,1,2,1,0,0,0,0,0},
        {0,0,0,0,0,1,2,1,1,0,1,1,1,1,1,1,1,1,0,1,1,2,1,0,0,0,0,0},
        {1,1,1,1,1,1,2,1,1,0,1,1,1,1,1,1,1,1,0,1,1,2,1,1,1,1,1,1},
        {1,2,2,2,2,2,2,2,2,2,2,2,2,1,1,2,2,2,2,2,2,2,2,2,2,2,2,1},
        {1,2,1,1,1,1,2,1,1,1,1,1,2,1,1,2,1,1,1,1,1,2,1,1,1,1,2,1},
        {1,2,1,1,1,1,2,1,1,1,1,1,2,1,1,2,1,1,1,1,1,2,1,1,1,1,2,1},
        {1,3,2,2,1,1,2,2,2,2,2,2,2,5,5,2,2,2,2,2,2,2,1,1,2,2,3,1},
        {1,1,1,2,1,1,2,1,1,2,1,1,1,1,1,1,1,1,2,1,1,2,1,1,2,1,1,1},
        {1,1,1,2,1,1,2,1,1,2,1,1,1,1,1,1,1,1,2,1,1,2,1,1,2,1,1,1},
        {1,2,2,2,2,2,2,1,1,2,2,2,2,1,1,2,2,2,2,1,1,2,2,2,2,2,2,1},
        {1,2,1,1,1,1,1,1,1,1,1,1,2,1,1,2,1,1,1,1,1,1,1,1,1,1,2,1},
        {1,2,1,1,1,1,1,1,1,1,1,1,2,1,1,2,1,1,1,1,1,1,1,1,1,1,2,1},
        {1,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,1},
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
    };

    public Position PacmanSpawn { get; private set; } = new(0, 0);
    public List<Position> GhostSpawns { get; } = new();
    
    private int[,] _originalMap;

    public GameBoard() : this(DefaultMap)
    {
    }

    public GameBoard(int[,] map)
    {
        Rows = map.GetLength(0);
        Columns = map.GetLength(1);
        Cells = new CellType[Rows, Columns];
        _originalMap = map;

        ParseMap(map);
    }

    public void ResetCells()
    {
        GhostSpawns.Clear();
        ParseMap(_originalMap);
    }

    private void ParseMap(int[,] map)
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                int value = map[row, col];
                Cells[row, col] = value switch
                {
                    1 => CellType.Wall,
                    2 => CellType.Dot,
                    3 => CellType.PowerPellet,
                    4 => CellType.GhostSpawn,
                    5 => CellType.PacmanSpawn,
                    _ => CellType.Empty
                };

                if (value == 4)
                {
                    GhostSpawns.Add(new Position(row, col));
                }
                else if (value == 5)
                {
                    PacmanSpawn = new Position(row, col);
                }
            }
        }
    }

    public CellType GetCell(Position position)
    {
        if (IsValidPosition(position))
            return Cells[position.Row, position.Column];
        return CellType.Wall;
    }

    public bool IsValidPosition(Position position)
    {
        return position.Row >= 0 && position.Row < Rows &&
               position.Column >= 0 && position.Column < Columns;
    }

    public bool IsWalkable(Position position)
    {
        return IsValidPosition(position) && Cells[position.Row, position.Column] != CellType.Wall;
    }
}


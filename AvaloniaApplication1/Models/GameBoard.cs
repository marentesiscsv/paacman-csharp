using System.Collections.Generic;

namespace AvaloniaApplication1.Models;


public class GameBoard
{
    public int Rows { get; }
    public int Columns { get; }
    public CellType[,] Cells { get; }

    
    private static readonly string[] DefaultMap =
    {
        "#####################",
        "#.........#.........#",
        "#o###.###.#.###.###o#",
        "#.###.###.#.###.###.#",
        "#...................#",
        "#.###.#.#####.#.###.#",
        "#.....#...#...#.....#",
        "#####.### # ###.#####",
        "    #.#   G   #.#    ",
        "#####.# ##### #.#####",
        "     .  #GGG#  .     ",
        "#####.# ##### #.#####",
        "    #.#       #.#    ",
        "#####.# ##### #.#####",
        "#.........#.........#",
        "#.###.###.#.###.###.#",
        "#o..#.....P.....#..o#",
        "###.#.#.#####.#.#.###",
        "#.....#...#...#.....#",
        "#.#######.#.#######.#",
        "#...................#",
        "#####################"
    };

    public Position PacmanSpawn { get; private set; } = new(0, 0);
    public List<Position> GhostSpawns { get; } = new();

    public GameBoard() : this(DefaultMap)
    {
    }

    public GameBoard(string[] map)
    {
        Rows = map.Length;
        Columns = map[0].Length;
        Cells = new CellType[Rows, Columns];

        ParseMap(map);
    }

    private void ParseMap(string[] map)
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                char c = col < map[row].Length ? map[row][col] : ' ';
                Cells[row, col] = c switch
                {
                    '#' => CellType.Wall,
                    '.' => CellType.Dot,
                    'o' => CellType.PowerPellet,
                    'G' => CellType.GhostSpawn,
                    'P' => CellType.PacmanSpawn,
                    _ => CellType.Empty
                };

                if (c == 'G')
                {
                    GhostSpawns.Add(new Position(row, col));
                }
                else if (c == 'P')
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


using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;

namespace Labyrinth
{
    public class Map
    {
        private const char WallChar = '░';
        private const char PathChar = ' ';
        private const char VisitedChar = '.';
        private const char SolutionChar = '*';
        private const char EntranceChar = '<';
        private const char ExitChar = '>';

        public struct Settings
        {
            public int Height { get; set; }
            public int Width { get; set; }
            public bool VisualizeSearch { get; set; }

            public Settings(int width, int height, bool visualizeSearch)
            {
                Width = width;
                Height = height;
                VisualizeSearch = visualizeSearch;
            }
        }

        private Settings settings = new Settings();
        private Random random = new Random();
        private enum Direction
        {
            Up,
            Right,
            Down,
            Left
        }

        public readonly char[,] Cells;
        public (int X, int Y) StartPosition { get; private set; }
        public (int X, int Y) EndPosition { get; private set; }

        public Map(Map.Settings settings)
        {
            this.settings = settings;

            Cells = new char[this.settings.Height, this.settings.Width];
        }

        /* --- public methods --- */
        public void BuildMaze()
        {
            InitializeMap();
            RandomlyPlaceStartAndExit();
            GenerateMaze(StartPosition.X, StartPosition.Y);
            DrawStartAndExit();
            MoveCursorBelowMaze();
        }
        public void PlaceSymbol(int x, int y, char symbol)
        {
            Cells[x, y] = symbol;
            Console.SetCursorPosition(y, x);
            Console.Write(symbol);
        }
        public void FindPath()
        {
            var queue = new Queue<(int X, int Y)>();
            var visitedCells = new HashSet<(int X, int Y)>();
            var parentMap = new Dictionary<(int X, int Y), (int X, int Y)>();

            queue.Enqueue(StartPosition);
            visitedCells.Add(StartPosition);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (settings.VisualizeSearch)
                {
                    PlaceSymbol(current.X, current.Y, VisitedChar);
                    Thread.Sleep(20);
                }

                if (current == EndPosition)
                {
                    Console.SetCursorPosition(0, settings.Height);
                    DrawPath(parentMap, EndPosition);
                    return;
                }

                foreach (Direction direction in Enum.GetValues(typeof(Direction)))
                {
                    int newX = current.X, newY = current.Y;
                    (newX, newY) = NextCoords(current.X, current.Y, direction);

                    if (IsInside(newX, newY) && (Cells[newX, newY] == PathChar || Cells[newX, newY] == ExitChar) && !visitedCells.Contains((newX, newY)))
                    {
                        visitedCells.Add((newX, newY));
                        queue.Enqueue((newX, newY));
                        parentMap[(newX, newY)] = current;
                    }
                }
            }
        }
        public bool IsWalkable(int x, int y)
        {
            return IsInside(x, y) && (Cells[x, y] == PathChar || Cells[x, y] == ExitChar);
        }
        public void MoveCursorBelowMaze()
        {
            Console.SetCursorPosition(0, settings.Height + 2);
        }

        /* --- private methods --- */
        private void InitializeMap()
        {
            for (var i = 0; i < settings.Height; i++)
            {
                for (var j = 0; j < settings.Width; j++)
                {
                    Cells[i, j] = WallChar;
                    PlaceSymbol(i, j, WallChar);
                }
            }
        }
        private void RandomlyPlaceStartAndExit()
        {
            bool diagonalChoice = random.Next(2) == 0;

            if (diagonalChoice)
            {
                StartPosition = (1, 1);
                EndPosition = (settings.Height - 2, settings.Width - 2);
            }
            else
            {
                StartPosition = (settings.Height - 2, 1);
                EndPosition = (1, settings.Width - 2);
            }
        }
        private void DrawStartAndExit()
        {
            Cells[StartPosition.X, StartPosition.Y] = EntranceChar;
            Cells[EndPosition.X, EndPosition.Y] = ExitChar;
            PlaceSymbol(StartPosition.X, StartPosition.Y, EntranceChar);
            PlaceSymbol(EndPosition.X, EndPosition.Y, ExitChar);
        }
        private void GenerateMaze(int x, int y)
        {
            Cells[x, y] = PathChar;
            PlaceSymbol(x, y, PathChar);

            foreach (Direction direction in ShuffleDirections())
            {
                int newX, newY;
                (newX, newY) = NextCoords(x, y, direction, 2);

                if (IsInside(newX, newY) && Cells[newX, newY] == WallChar)
                {
                    PlaceSymbol((x + newX) / 2, (y + newY) / 2, PathChar);
                    Thread.Sleep(20);
                    GenerateMaze(newX, newY);
                }
            }
        }
        private Direction[] ShuffleDirections()
        {
            Direction[] directions = { Direction.Up, Direction.Right, Direction.Down, Direction.Left };
            for (int i = directions.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (directions[i], directions[j]) = (directions[j], directions[i]);
            }
            return directions;
        }
        private (int, int) NextCoords(int x, int y, Direction direction, int step = 1) => direction switch
        {
            Direction.Up => (x - step, y),
            Direction.Right => (x, y + step),
            Direction.Down => (x + step, y),
            Direction.Left => (x, y - step),
            _ => (x, y),
        };

        private bool IsInside(int x, int y)
        {
            return x > 0 && y > 0 && x < settings.Height - 1 && y < settings.Width - 1;
        }

        private void DrawPath(Dictionary<(int X, int Y), (int X, int Y)> parentMap, (int X, int Y) goal)
        {
            var current = goal;
            while (parentMap.TryGetValue(current, out var parent))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                PlaceSymbol(current.X, current.Y, SolutionChar);
                Thread.Sleep(20);
                current = parent;
            }
        }
    }
}

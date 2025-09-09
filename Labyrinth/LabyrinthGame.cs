namespace Labyrinth
{
    public class LabyrinthGame
    {
        private Player player;
        private Map labyrinthMap;
        private const char PlayerChar = '@';

        public LabyrinthGame(Map.Settings mapSettings)
        {
            labyrinthMap = new Map(mapSettings);
            player = new Player(0, 0);
        }

        public void Start()
        {
            labyrinthMap.BuildMaze();
            player.X = labyrinthMap.StartPosition.X;
            player.Y = labyrinthMap.StartPosition.Y;
            DisplayPlayer(player.X, player.Y);
            GameLoop();
        }

        private void GameLoop()
        {
            while (!IsAtExit())
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.Spacebar)
                {
                    ShowPathAndEndGame();
                    return;
                }
                HandleMovement(key);
            }

            EndGame("Congrats! You reached exit!");
        }

        private bool IsAtExit()
        {
            return player.X == labyrinthMap.EndPosition.X && player.Y == labyrinthMap.EndPosition.Y;
        }

        private void HandleMovement(ConsoleKey key)
        {
            int deltaX = 0, deltaY = 0;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    deltaX = -1;
                    break;
                case ConsoleKey.DownArrow:
                    deltaX = 1;
                    break;
                case ConsoleKey.LeftArrow:
                    deltaY = -1;
                    break;
                case ConsoleKey.RightArrow:
                    deltaY = 1;
                    break;
            }

            int newX = player.X + deltaX;
            int newY = player.Y + deltaY;

            if (labyrinthMap.IsWalkable(newX, newY))
            {
                ClearPlayerPosition(player.X, player.Y);
                player.Move(deltaX, deltaY);
                DisplayPlayer(player.X, player.Y);
            }
        }

        private void DisplayPlayer(int x, int y)
        {
            Console.SetCursorPosition(y, x);
            Console.Write(PlayerChar);
        }
        private void ClearPlayerPosition(int x, int y)
        {
            Console.SetCursorPosition(y, x);
            Console.Write(labyrinthMap.Cells[x, y]);
        }
        private void ShowPathAndEndGame()
        {
            labyrinthMap.FindPath();
            EndGame("Game Over");
        }
        private void EndGame(string message)
        {
            labyrinthMap.MoveCursorBelowMaze();
            Console.WriteLine(message);
            Console.ReadKey();
        }
    }
}

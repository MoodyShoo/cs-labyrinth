using System;
using System.Collections.Generic;

namespace Labyrinth
{
    class Menu
    {
        private readonly Dictionary<string, (int height, int width)> labyrinthSizes = new Dictionary<string, (int height, int width)>()
        {
            { "Small", (11, 21) },
            { "Medium", (21, 51) },
            { "Large", (21, 71) }
        };

        private Map.Settings settings;
        public Menu()
        {
            settings = new Map.Settings(labyrinthSizes["Small"].height, labyrinthSizes["Small"].width, false);
        }
        public void Show()
        {
            Console.CursorVisible = false;
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("Main Menu:");
                Console.WriteLine("[ ] 1. Play");
                Console.WriteLine("[ ] 2. Settings");
                Console.WriteLine("[ ] 3. Exit");

                ConsoleKey choice = Console.ReadKey(true).Key;
                switch (choice)
                {
                    case ConsoleKey.D1:
                        StartGame();
                        break;
                    case ConsoleKey.D2:
                        OpenSettings();
                        break;
                    case ConsoleKey.D3:
                        exit = true;
                        break;
                }
            }
        }
        private void StartGame()
        {
            LabyrinthGame game = new LabyrinthGame(settings);
            Console.Clear();
            ShowControlHint();
            game.Start();

            Console.ResetColor();
        }
        private void ShowControlHint()
        {
            string[] controls = {
                "Controls:",
                "↑ - Move Up",
                "↓ - Move Down",
                "← - Move Left",
                "→ - Move Right",
                "Space - Show Path"
            };

            int y = 1;
            foreach (string control in controls)
            {
                Console.SetCursorPosition(settings.Width + 2, y);
                Console.Write(control);
                y++;
            }
        }
        private void OpenSettings()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("Settings Menu:");
                Console.WriteLine("Map size:");
                Console.WriteLine($"[ {(settings.Height == labyrinthSizes["Small"].height && settings.Width == labyrinthSizes["Small"].width ? "*" : " ")} ] 1. Small");
                Console.WriteLine($"[ {(settings.Height == labyrinthSizes["Medium"].height && settings.Width == labyrinthSizes["Medium"].width ? "*" : " ")} ] 2. Medium");
                Console.WriteLine($"[ {(settings.Height == labyrinthSizes["Large"].height && settings.Width == labyrinthSizes["Large"].width ? "*" : " ")} ] 3. Large");
                Console.WriteLine();
                Console.WriteLine($"[ {(settings.VisualizeSearch ? "*" : " ")} ] 4. Visualize search");
                Console.WriteLine();
                Console.WriteLine("[ ] 5. Back");

                ConsoleKey choice = Console.ReadKey(true).Key;
                switch (choice)
                {
                    case ConsoleKey.D1:
                        settings.Height = labyrinthSizes["Small"].height;
                        settings.Width = labyrinthSizes["Small"].width;
                        break;
                    case ConsoleKey.D2:
                        settings.Height = labyrinthSizes["Medium"].height;
                        settings.Width = labyrinthSizes["Medium"].width;
                        break;
                    case ConsoleKey.D3:
                        settings.Height = labyrinthSizes["Large"].height;
                        settings.Width = labyrinthSizes["Large"].width;
                        break;
                    case ConsoleKey.D4:
                        settings.VisualizeSearch = !settings.VisualizeSearch;
                        break;
                    case ConsoleKey.D5:
                        back = true;
                        break;
                }
            }
        }
    }
}

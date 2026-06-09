// See https://aka.ms/new-console-template for more information
using дз4._2;

Console.WriteLine("Hello, World!");
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Выберите уровень (1, 2 или 3):");
        int level = int.Parse(Console.ReadLine() ?? "1");

        bool battleLogExists = File.Exists("battle.log");
        bool saveFileExists = File.Exists("GameSaveFile");

        if (!battleLogExists || !saveFileExists)
        {
            GameLogger.InitNewLog();
            GameState state = new GameState(100, 300, 0);
            GameSaver.Save(state);
            Game game = new Game(state, level);
            await game.RunAsync();
        }
        else
        {
            Console.WriteLine("1 — Начать заново");
            Console.WriteLine("2 — Продолжить");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                GameLogger.InitNewLog();
                GameState state = new GameState(100, 300, 0);
                GameSaver.Save(state);
                Game game = new Game(state, level);
                await game.RunAsync();
            }
            else if (choice == "2")
            {
                GameState state = GameSaver.Load();
                var stats = BattleLogReader.GetStatistics();
                Console.WriteLine($"История: ATTACK={stats.attack}, HEAL={stats.heal}, EVENT={stats.evEvent}, " +
                                  $"CAST_CANCELLED={stats.castCancelled}, CAST_SUCCESS={stats.castSuccess}");
                Game game = new Game(state, level);
                await game.RunAsync();
            }
            else
            {
                Console.WriteLine("Неверный выбор. Выход.");
            }
        }
    }
Main(args);
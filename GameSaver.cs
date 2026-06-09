using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз4._2
{
public static class GameSaver
    {
        private const string SaveFile = "GameSaveFile";
        private static readonly object _saveLock = new object();

        public static void Save(GameState state)
        {
            lock (_saveLock)
            {
                string content = $"{state.PlayerHP},{state.EnemyHP},{state.Tick}";
                File.WriteAllText(SaveFile, content);
            }
        }

        public static GameState Load()
        {
            lock (_saveLock)
            {
                if (!File.Exists(SaveFile))
                    return new GameState(100, 300, 0);
                string[] parts = File.ReadAllText(SaveFile).Split(',');
                int playerHP = int.Parse(parts[0]);
                int enemyHP = int.Parse(parts[1]);
                int tick = int.Parse(parts[2]);
                return new GameState(playerHP, enemyHP, tick);
            }
        }

        public static void Delete()
        {
            lock (_saveLock)
            {
                if (File.Exists(SaveFile))
                    File.Delete(SaveFile);
            }
        }
    }
}

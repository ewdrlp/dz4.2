using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз4._2
{
public static class BattleLogReader
    {
        public static (int attack, int heal, int evEvent, int castCancelled, int castSuccess) GetStatistics()
        {
            if (!File.Exists("battle.log"))
                return (0, 0, 0, 0, 0);

            var lines = File.ReadAllLines("battle.log");
            int attack = 0, heal = 0, evEvent = 0, cancelled = 0, success = 0;

            foreach (var line in lines)
            {
                if (line.Contains("| ATTACK |")) attack++;
                else if (line.Contains("| HEAL |")) heal++;
                else if (line.Contains("| EVENT |")) evEvent++;
                else if (line.Contains("| CAST_CANCELLED |")) cancelled++;
                else if (line.Contains("| CAST_SUCCESS |")) success++;
            }

            return (attack, heal, evEvent, cancelled, success);
        }

        public static List<string> GetLastLines(int count)
        {
            if (!File.Exists("battle.log"))
                return new List<string>();

            var lines = File.ReadAllLines("battle.log");
            return lines.Reverse().Take(count).Reverse().ToList();
        }
    }
}

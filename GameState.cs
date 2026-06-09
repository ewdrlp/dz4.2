using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз4._2
{

public class GameState
    {
        private int _playerHP;
        private int _enemyHP;
        private int _tick;
        private readonly object _lock = new object();

        public int PlayerHP
        {
            get { lock (_lock) return _playerHP; }
            set { lock (_lock) { _playerHP = Math.Clamp(value, 0, 100); } }
        }

        public int EnemyHP
        {
            get { lock (_lock) return _enemyHP; }
            set { lock (_lock) { _enemyHP = Math.Max(value, 0); } }
        }

        public int Tick
        {
            get { lock (_lock) return _tick; }
            set { lock (_lock) { _tick = value; } }
        }

        public GameState(int playerHP, int enemyHP, int tick)
        {
            _playerHP = playerHP;
            _enemyHP = enemyHP;
            _tick = tick;
        }

        public void IncrementTick()
        {
            lock (_lock) { _tick++; }
        }
    }
}

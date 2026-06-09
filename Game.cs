using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз4._2
{
public class Game
    {
        private readonly GameState _state;
        private readonly int _level;
        private CancellationTokenSource _cts;
        private Task _clockTask;
        private Task _eventsTask;
        private CancellationTokenSource _castCts; 

        public Game(GameState state, int level)
        {
            _state = state;
            _level = level;
            _cts = new CancellationTokenSource();
        }

        public async Task RunAsync()
        {
            _clockTask = RunGameClockAsync(_cts.Token);
            if (_level >= 2)
                _eventsTask = RunRandomEventsAsync(_cts.Token);

            while (!_cts.IsCancellationRequested)
            {
                Console.Write("\n> ");
                string input = Console.ReadLine()?.Trim().ToLower();
                if (string.IsNullOrEmpty(input)) continue;

                switch (input)
                {
                    case "attack":
                        Attack();
                        break;
                    case "heal":
                        Heal();
                        break;
                    case "stats":
                        ShowStats();
                        break;
                    case "log":
                        if (_level >= 2) ShowLog();
                        else Console.WriteLine("Команда log доступна с уровня 2.");
                        break;
                    case "cast":
                        if (_level >= 3) await CastSpell();
                        else Console.WriteLine("Команда cast доступна только на уровне 3.");
                        break;
                    case "exit":
                        Console.WriteLine("Выход из игры...");
                        _cts.Cancel();
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда. Доступны: attack, heal, stats" +
                                          (_level >= 2 ? ", log" : "") + (_level >= 3 ? ", cast" : "") + ", exit");
                        break;
                }

                if (_level >= 3 && (_state.PlayerHP <= 0 || _state.EnemyHP <= 0))
                {
                    EndBattle();
                    return;
                }
            }

            await _clockTask;
            if (_eventsTask != null) await _eventsTask;
        }

        private void Attack()
        {
            Random rnd = new Random();
            int dmg = rnd.Next(8, 16);
            int oldEnemyHP = _state.EnemyHP;
            _state.EnemyHP -= dmg;
            int newEnemyHP = _state.EnemyHP;
            GameLogger.Log("ATTACK", ("dmg", dmg), ("enemyHP", newEnemyHP), ("playerHP", _state.PlayerHP));
            Console.WriteLine($"Вы нанесли {dmg} урона. У врага осталось {newEnemyHP} HP.");
            GameSaver.Save(_state);
        }

        private void Heal()
        {
            Random rnd = new Random();
            int healAmount = rnd.Next(5, 13);
            int oldHP = _state.PlayerHP;
            _state.PlayerHP += healAmount;
            int newHP = _state.PlayerHP;
            int actualHeal = newHP - oldHP;
            GameLogger.Log("HEAL", ("value", actualHeal), ("playerHP", newHP));
            Console.WriteLine($"Вы восстановили {actualHeal} HP. Теперь у вас {newHP} HP.");
            GameSaver.Save(_state);
        }

        private void ShowStats()
        {
            Console.WriteLine($"PlayerHP: {_state.PlayerHP} / 100");
            Console.WriteLine($"EnemyHP: {_state.EnemyHP} / 300");
            Console.WriteLine($"Tick: {_state.Tick}");
        }

        private void ShowLog()
        {
            var lines = BattleLogReader.GetLastLines(10);
            if (lines.Count == 0)
            {
                Console.WriteLine("Лог пуст.");
                return;
            }
            Console.WriteLine("Последние 10 записей лога:");
            foreach (var line in lines)
                Console.WriteLine(line);
        }

        private async Task CastSpell()
        {
            if (_castCts != null && !_castCts.IsCancellationRequested)
            {
                Console.WriteLine("Вы уже кастуете! Дождитесь завершения.");
                return;
            }

            _castCts = new CancellationTokenSource();
            Console.WriteLine("Начинается каст заклинания (3 секунды)...");
            GameLogger.Log("CAST_START", ("durationMs", 3000));

            try
            {
                await Task.Delay(3000, _castCts.Token);

                int bonusDmg = 25;
                int oldEnemyHP = _state.EnemyHP;
                _state.EnemyHP -= bonusDmg;
                GameLogger.Log("CAST_SUCCESS", ("bonusDmg", bonusDmg), ("enemyHP", _state.EnemyHP));
                Console.WriteLine($"Заклинание успешно! Нанесено {bonusDmg} урона врагу.");
                GameSaver.Save(_state);
            }
            catch (TaskCanceledException)
            {
                GameLogger.Log("CAST_CANCELLED", ("reason", "rage"));
                Console.WriteLine("Каст прерван из-за Ярости врага!");
                GameSaver.Save(_state);
            }
            finally
            {
                _castCts.Dispose();
                _castCts = null;
            }
        }

        private async Task RunGameClockAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(1000, token);
                _state.IncrementTick();
                GameSaver.Save(_state);
            }
        }

        private async Task RunRandomEventsAsync(CancellationToken token)
        {
            Random rnd = new Random();
            while (!token.IsCancellationRequested)
            {
                int delaySeconds = rnd.Next(2, 6);
                await Task.Delay(delaySeconds * 1000, token);

                int eventType = rnd.Next(0, 3);
                string kind = "";
                int hpDelta = 0;

                switch (eventType)
                {
                    case 0: 
                        int dmg = rnd.Next(2, 7);
                        int oldHP = _state.PlayerHP;
                        _state.PlayerHP -= dmg;
                        int newHP = _state.PlayerHP;
                        hpDelta = newHP - oldHP; 
                        kind = "RAGE";
                        Console.WriteLine($"Событие: Ярость врага! Вы теряете {dmg} HP.");
                        if (_castCts != null && !_castCts.IsCancellationRequested)
                        {
                            _castCts.Cancel();
                        }
                        break;
                    case 1: 
                        int heal = rnd.Next(1, 5);
                        oldHP = _state.PlayerHP;
                        _state.PlayerHP += heal;
                        newHP = _state.PlayerHP;
                        hpDelta = newHP - oldHP; 
                        kind = "BANDAGE";
                        Console.WriteLine($"Событие: Найден бинт! Вы восстанавливаете {heal} HP.");
                        break;
                    case 2: 
                        kind = "CALM";
                        hpDelta = 0;
                        Console.WriteLine("Событие: Тишина... Ничего не произошло.");
                        break;
                }

                GameLogger.Log("EVENT", ("kind", kind), ("hpDelta", hpDelta), ("playerHP", _state.PlayerHP));
                GameSaver.Save(_state);
            }
        }

        private void EndBattle()
        {
            string winner = _state.PlayerHP <= 0 ? "Противник" : "Игрок";
            Console.WriteLine($"\nБой закончен. Победил: {winner}");

            var stats = BattleLogReader.GetStatistics();
            Console.WriteLine($"История: ATTACK={stats.attack}, HEAL={stats.heal}, EVENT={stats.evEvent}, " +
                              $"CAST_CANCELLED={stats.castCancelled}, CAST_SUCCESS={stats.castSuccess}");

            _cts.Cancel();
            if (File.Exists("battle.log")) File.Delete("battle.log");
            GameSaver.Delete();

            Console.WriteLine("Лог и сохранение удалены. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
            Environment.Exit(0);
        }
    }
}

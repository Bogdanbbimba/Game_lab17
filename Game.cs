using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{

    public class Game
    {
        private Player player;
        private Monster monster;
        private bool gameRunning;

        public Game()
        {
            player = new Player("Hero", 100, 10, 20, 20, 2.0);
            monster = new Monster("Goblin", 80, 5, 15);
            gameRunning = true;
        }

        public void Start()
        {
            Console.WriteLine("Битва с монстром начинается!");
            Console.WriteLine($"{player.Name} против {monster.Name}\n");

            while (gameRunning)
            {
                PrintStatus();

                Console.WriteLine("Выберите действие: (1) Атака  (2) Спец. атака  (3) Лечение  (4) Сдаться");
                string choice = Console.ReadLine();

                string playerAction = PlayerTurn(choice);
                Console.WriteLine(playerAction);

                if (!monster.IsAlive)
                {
                    Console.WriteLine("Монстр побеждён! Победа игрока!");
                    break;
                }

                string monsterAction = MonsterTurn();
                Console.WriteLine(monsterAction);

                if (!player.IsAlive)
                {
                    Console.WriteLine("Игрок погиб. Поражение!");
                    break;
                }
            }

            Console.WriteLine("Игра окончена.");
        }

        private void PrintStatus()
        {
            Console.WriteLine($"\n{player.Name}: {player.Health}/{player.MaxHealth}");
            Console.WriteLine($"{monster.Name}: {monster.Health}/{monster.MaxHealth}");
        }

        private string PlayerTurn(string choice)
        {
            switch (choice)
            {
                case "1":
                    int damage = player.Attack();
                    monster.TakeDamage(damage);
                    return $"Вы нанесли {damage} урона.";

                case "2":
                    int specialDamage = player.SpecialAttack();
                    if (specialDamage == 0)
                        return "Спецатака уже использована!";
                    monster.TakeDamage(specialDamage);
                    return $"Вы нанесли {specialDamage} урона спецатакой!";

                case "3":
                    int healed = player.HealSelf();
                    return $"Вы восстановили {healed} здоровья.";

                case "4":
                    gameRunning = false;
                    return "Вы сдались.";

                default:
                    return "Некорректный ввод. Ход пропущен.";
            }
        }

        private string MonsterTurn()
        {
            int damage = monster.Attack();
            player.TakeDamage(damage);
            return $"Монстр атакует и наносит {damage} урона.";
        }
    }

}

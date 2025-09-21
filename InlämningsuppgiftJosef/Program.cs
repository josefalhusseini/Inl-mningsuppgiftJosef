
namespace InlämningsuppgiftJosef
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ange Namn: ");
            string name = Console.ReadLine();

            Console.WriteLine("Välj klass [1] Warrior [2] Mage");
            int choice = ReadInt();

            Player player = new Player();
            player.Name = string.IsNullOrWhiteSpace(name) ? "Spelare" : name;

            if (choice == 1)
            {
                player.ClassName = "Warrior";
                player.MaxHP = 30;
                player.HP = 30;
                player.Damage = 6;
                player.Gold = 0;
            }
            else
            {
                player.ClassName = "Mage";
                player.MaxHP = 22;
                player.HP = 22;
                player.Damage = 8;
                player.Gold = 0;
            }

            player.PrintStatus();

            string[] enemyNames = { "Rat", "Goblin", "Skeleton", "Bandit" };
            Random rng = new Random();
            int difficulty = 1;
            bool isRunning = true;

            while (isRunning && player.HP > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Meny:");
                Console.WriteLine("[1] Äventyr");
                Console.WriteLine("[2] Vila");
                Console.WriteLine("[3] Status");
                Console.WriteLine("[4] Avsluta");

                int menuChoice = ReadInt();

                if (menuChoice == 1)
                {
                    Enemy enemy = CreateRandomEnemy(enemyNames, rng, difficulty);
                    Console.WriteLine($"En {enemy.Name} dyker upp! HP: {enemy.HP}, Skada: {enemy.Damage}");

                    bool won = Fight(player, enemy, rng);

                    if (!won && player.HP <= 0)
                    {
                        Console.WriteLine("Du föll i strid. Game Over.");
                        isRunning = false;
                    }
                    else if (won)
                    {
                        player.Gold += enemy.GoldReward;
                        Console.WriteLine($"Du besegrade {enemy.Name}! +{enemy.GoldReward} guld. Totalt guld: {player.Gold}");
                        difficulty++;
                    }
                }
                else if (menuChoice == 2)
                {
                    int heal = rng.Next(3, 8);
                    player.Heal(heal);
                }
                else if (menuChoice == 3)
                {
                    player.PrintStatus();
                }
                else if (menuChoice == 4)
                {
                    isRunning = false;
                }
                else
                {
                    Console.WriteLine("Ogiltigt val.");
                }
            }

            Console.WriteLine("Tack för att du spelade :) ");
        }

        static int ReadInt()
        {
            while (true)
            {
                string s = Console.ReadLine();
                if (int.TryParse(s, out int n)) return n;
                Console.Write("Skriv ett heltal: ");
            }
        }

        static Enemy CreateRandomEnemy(string[] names, Random rng, int difficulty)
        {
            Enemy e = new Enemy();
            e.Name = names[rng.Next(names.Length)];
            e.HP = rng.Next(8, 14) + difficulty;
            e.Damage = rng.Next(2, 5) + (difficulty / 2);
            e.GoldReward = rng.Next(5, 10) + difficulty;
            return e;
        }

        static bool Fight(Player player, Enemy enemy, Random rng)
        {
            while (player.HP > 0 && enemy.HP > 0)
            {
                Console.WriteLine();
                Console.WriteLine($"{player.Name} HP: {player.HP}/{player.MaxHP} | {enemy.Name} HP: {enemy.HP}");
                Console.WriteLine("[1] Attack  [2] Heal  [3] Run");
                int action = ReadInt();

                if (action == 2)
                {
                    int heal = (player.ClassName == "Mage") ? 6 : 4;
                    player.Heal(heal);
                }
                else if (action == 3)
                {
                    bool escaped = rng.Next(0, 2) == 0;
                    if (escaped)
                    {
                        Console.WriteLine("Du lyckades fly!");
                        return false;
                    }
                    else
                    {
                        Console.WriteLine("Flykt misslyckades!");
                    }
                }
                else
                {
                    bool enemyDied = enemy.TakeDamage(player.Damage);
                    Console.WriteLine($"Du gör {player.Damage} skada. {enemy.Name} HP: {enemy.HP}");
                    if (enemyDied || enemy.HP <= 0) break;
                }

                if (enemy.HP > 0)
                {
                    bool playerDown = player.TakeDamage(enemy.Damage);
                    Console.WriteLine($"{enemy.Name} gör {enemy.Damage} skada. Din HP: {player.HP}");
                    if (playerDown || player.HP <= 0) break;
                }
            }
            return enemy.HP <= 0 && player.HP > 0;
        }
    }
}

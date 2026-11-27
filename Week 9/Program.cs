using System;

class Program
{
    static void Main()
    {
        Hero[] heroes = new Hero[5];

        heroes[0] = new Hero();
        heroes[0].name = "Mira";
        heroes[0].hp = 100;
        heroes[0].power = 20;

        heroes[1] = new Hero();
        heroes[1].name = "Arthur";
        heroes[1].hp = 100;
        heroes[1].power = 18;

        heroes[2] = new Hero();
        heroes[2].name = "Luna";
        heroes[2].hp = 100;
        heroes[2].power = 22;

        heroes[3] = new Hero();
        heroes[3].name = "Kai";
        heroes[3].hp = 100;
        heroes[3].power = 19;

        heroes[4] = new Hero();
        heroes[4].name = "Tarkan";
        heroes[4].hp = 100;
        heroes[4].power = 21;

        Random random = new Random();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- THE ARENA MANAGER ---");
            Console.WriteLine("1) List all heroes");
            Console.WriteLine("2) Duel");
            Console.WriteLine("3) Heal all");
            Console.WriteLine("4) Champion");
            Console.WriteLine("0) Exit");
            Console.Write("Choice: ");

            int choice;

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input!");
                continue;
            }

            switch (choice)
            {
                case 1:

                    for (int i = 0; i < heroes.Length; i++)
                    {
                        Console.Write($"{i}) ");
                        heroes[i].ShowInfo();
                    }

                    break;

                case 2:

                    Console.Write("Hero 1 (0-4): ");
                    int first;

                    if (!int.TryParse(Console.ReadLine(), out first)
                        || first < 0 || first > 4)
                    {
                        Console.WriteLine("Invalid hero!");
                        break;
                    }

                    Console.Write("Hero 2 (0-4): ");
                    int second;

                    if (!int.TryParse(Console.ReadLine(), out second)
                        || second < 0 || second > 4
                        || first == second)
                    {
                        Console.WriteLine("Invalid hero!");
                        break;
                    }

                    Hero hero1 = heroes[first];
                    Hero hero2 = heroes[second];

                    if (!hero1.IsAlive() || !hero2.IsAlive())
                    {
                        Console.WriteLine("Heal heroes before fighting!");
                        break;
                    }

                    while (hero1.IsAlive() && hero2.IsAlive())
                    {
                        int damage1 = hero1.power + random.Next(-5, 6);

                        hero2.TakeDamage(damage1);

                        Console.WriteLine(
                            $"{hero1.name} hits {hero2.name}: " +
                            $"-{damage1} (HP: {hero2.hp})");

                        if (!hero2.IsAlive())
                        {
                            break;
                        }

                        int damage2 = hero2.power + random.Next(-5, 6);

                        hero1.TakeDamage(damage2);

                        Console.WriteLine(
                            $"{hero2.name} hits {hero1.name}: " +
                            $"-{damage2} (HP: {hero1.hp})");
                    }

                    if (hero1.IsAlive())
                    {
                        hero1.wins++;

                        Console.WriteLine(
                            $"{hero1.name} wins! (Wins: {hero1.wins})");
                    }
                    else
                    {
                        hero2.wins++;

                        Console.WriteLine(
                            $"{hero2.name} wins! (Wins: {hero2.wins})");
                    }

                    break;

                case 3:

                    for (int i = 0; i < heroes.Length; i++)
                    {
                        heroes[i].Heal();
                    }

                    Console.WriteLine("All heroes healed!");

                    break;

                case 4:

                    Hero champion = heroes[0];

                    for (int i = 1; i < heroes.Length; i++)
                    {
                        if (heroes[i].wins > champion.wins)
                        {
                            champion = heroes[i];
                        }
                    }

                    if (champion.wins == 0)
                    {
                        Console.WriteLine("No champion yet!");
                    }
                    else
                    {
                        Console.WriteLine(
                            $"Champion: {champion.name} " +
                            $"| Wins: {champion.wins}");
                    }

                    break;

                case 0:

                    running = false;
                    Console.WriteLine("Goodbye!");

                    break;

                default:

                    Console.WriteLine("Invalid choice!");

                    break;
            }
        }
    }
}
using System;

public class Hero
{
    public string name;
    public int hp;
    public int power;
    public int wins;

    public void ShowInfo()
    {
        Console.WriteLine($"{name} | HP: {hp} | Power: {power} | Wins: {wins}");
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;

        if (hp < 0)
        {
            hp = 0;
        }
    }

    public void Heal()
    {
        hp = 100;
    }

    public bool IsAlive()
    {
        return hp > 0;
    }
}
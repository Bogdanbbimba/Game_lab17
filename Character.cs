using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Game;
public class Character
{
    public string Name { get; set; }
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public int MinAttack { get; private set; }
    public int MaxAttack { get; private set; }

    public bool IsAlive
    {
        get { return Health > 0; }
    }

    protected Random random = new Random();

    public Character(string name, int maxHealth, int minAttack, int maxAttack)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        MinAttack = minAttack;
        MaxAttack = maxAttack;
    }

    public int GetAttackDamage()
    {
        return random.Next(MinAttack, MaxAttack + 1);
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0)
            Health = 0;
    }

    public void Heal(int amount)
    {
        Health += amount;
        if (Health > MaxHealth)
            Health = MaxHealth;
    }
}


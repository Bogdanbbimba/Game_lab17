using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    public class Player : Character
    {
        public int HealAmount { get; private set; }
        public double SpecialAttackMultiplier { get; private set; }
        public bool UsedSpecialAttack { get; private set; }

        public Player(string name, int maxHealth, int minAttack, int maxAttack, int healAmount, double specialAttackMultiplier)
            : base(name, maxHealth, minAttack, maxAttack)
        {
            HealAmount = healAmount;
            SpecialAttackMultiplier = specialAttackMultiplier;
            UsedSpecialAttack = false;
        }

        public int Attack()
        {
            return GetAttackDamage();
        }

        public int SpecialAttack()
        {
            if (UsedSpecialAttack)
                return 0;

            UsedSpecialAttack = true;
            return (int)(GetAttackDamage() * SpecialAttackMultiplier);
        }

        public int HealSelf()
        {
            int before = Health;
            Heal(HealAmount);
            return Health - before;
        }
    }

}

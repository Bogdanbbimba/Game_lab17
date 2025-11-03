using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    public class Monster : Character
    {
        public Monster(string name, int maxHealth, int minAttack, int maxAttack)
            : base(name, maxHealth, minAttack, maxAttack)
        {
        }

        public int Attack()
        {
            return GetAttackDamage();
        }
    }
}

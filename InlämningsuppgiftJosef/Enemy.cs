using System;

namespace InlämningsuppgiftJosef
{
    public class Enemy
    {
        public string Name;
        public int HP;
        public int Damage;
        public int GoldReward;

        public bool TakeDamage(int amount)
        {
            HP -= amount;
            if (HP <= 0)
            {
                HP = 0;
                return true;
            }
            return false;
        }
    }
}

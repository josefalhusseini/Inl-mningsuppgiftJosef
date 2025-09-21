

namespace InlämningsuppgiftJosef
{
    public class Player
    {
        public string Name;
        public string ClassName;
        public int MaxHP;
        public int HP;
        public int Damage;
        public int Gold;

        public void PrintStatus()
        {
            Console.WriteLine($"{Name} the {ClassName}");
            Console.WriteLine($"HP: {HP}/{MaxHP} | Damage: {Damage} | Gold: {Gold}");
        }

        public void Heal(int amount)
        {
            HP += amount;
            if (HP > MaxHP) HP = MaxHP;
            Console.WriteLine($"{Name} vilar och återfår {amount} HP. Nuvarande HP: {HP}/{MaxHP}");
        }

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

namespace TestRepeation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mace mace = new Mace()
            {
                Damage = 120
            };
            Shield shield = new Shield()
            {
                DefensiveCapacity = 90
            };

            Warrior knight = new Warrior(mace, shield);

            Sword sword = new Sword()
            {
                Damage = 100
            }; 

            Warrior bandit = new Warrior(sword, sword);
        }
    }
}

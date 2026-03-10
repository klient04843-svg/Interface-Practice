using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestRepeation
{
    interface Iblock
    {
        decimal Block();
    }
    interface Ishock
    {
        decimal Shock();
    }
    interface Ishot
    {
        decimal Shot();
    }
    abstract class Weapon
    {
        public decimal Damage { get; set; }
    }
    class Sword : Weapon, Ishock, Iblock
    {
        public decimal Block()
        {
            return Damage;
        }

        public decimal Shock()
        {
            return Damage;
        }
    }
    class Mace : Weapon, Ishock
    {
        public decimal Shock()
        {
            return Damage;
        }
    }
    class Bow : Weapon, Ishot
    {
        public decimal Shot()
        {
            return Damage;
        }
    }
    abstract class Protection
    {
        public decimal DefensiveCapacity { get; set; }
    }
    class Shield : Protection, Iblock, Ishock
    {
        public decimal Block()
        {
            return DefensiveCapacity;
        }

        public decimal Shock()
        {
            return DefensiveCapacity;
        }
    }
    class Warrior
    {
        public Dictionary<string, Ishock> inventory {  get; set; }
        public Dictionary<string, Iblock> defense { get; set; }

        public decimal Health { get; set; } = 1000
            ;
        public void Attack(Ishock item, Warrior enemy)
        {
            enemy.Health -= item.Shock();
        }
        public void Def(Iblock item)
        {
            Health += item.Block();
        }
        public Warrior(Ishock weapon, Iblock protection)
        {
            inventory = new Dictionary<string, Ishock>
            {
                {"Weapon1", weapon},
            };

            defense = new Dictionary<string, Iblock>
            {
                {"Shield1", protection }
            }
        }
    }
}

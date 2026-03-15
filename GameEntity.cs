using System;
using System.Collections.Generic;
using System.Text;

namespace Advacned_C___1
{
    // Q12

    /*
        The Multiple Constraints (where T : BaseClass, IInterface, new()) allows you to specify multiple requirements for the type parameter $T$. 
        This means that $T$ must satisfy all of the listed constraints simultaneously. 
        For example, if you have where T : GameEntity, IDamageable, new(), then $T$ must be a class that inherits from GameEntity, implements the IDamageable interface, and has a public parameterless constructor.
        This is useful when you want to ensure that the type used in your generic class or method has a specific set of capabilities or characteristics.
        */


    public abstract class GameEntity
    {
        public string Name { get; set; }= "Unknown Entity";
    }

 
    public interface IDamageable
    {
        int Health { get; set; }
        void ApplyDamage(int amount);
    }


    public class Soldier : GameEntity, IDamageable
    {
        public int Health { get; set; } = 100;

        public void ApplyDamage(int amount)
        {
            Health -= amount;
            Console.WriteLine($"{Name} took {amount} damage! Remaining Health: {Health}");
        }
    }

  
    public class CombatManager<T> where T : GameEntity, IDamageable, new()
    {
        public T SpawnAndAttack(string name, int damage)
        {
           
            T character = new T();

           
            character.Name = name;

            
            character.ApplyDamage(damage);

            return character;
        }
    }
}

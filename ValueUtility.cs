using System;
using System.Collections.Generic;
using System.Text;

namespace Advacned_C___1
{
    using System;

    public class ValueUtility
    {
        // Q7
        /*
         The struct constraint in C# is a type of generic constraint that limits the placeholder type $T$ to be a value type.
         
        When you apply this constraint, you are telling the compiler that $T$ can only be types like int, double, bool, DateTime, or a custom struct. 
           It cannot be a reference type like a class or a string.

        It allows you to write logic that only makes sense for value types, and it ensures that the variable can never be null (unless you explicitly use a Nullable type like T?).
         */


        public static void ResetToDefault<T>(ref T value) where T : struct
        {
         
            value = default(T);
        }
    }

    public struct Point
    {
        public int X, Y;
    }




    //Q8

    /*
     The class constraint in C# is a type of generic constraint that limits the placeholder type $T$ to be a reference type. 
     When you apply this constraint, you are telling the compiler that $T$ can only be types like classes, interfaces, arrays, or delegates. 
     It cannot be a value type like int, double, or a struct.
     This constraint allows you to write logic that only makes sense for reference types, such as checking for null values or using polymorphism.
     */

    

public class DataManager<T> where T : class
    {
        private T? _data;

        public void SecureSave(T item)
        {
       
            if (item == null)
            {
                Console.WriteLine("Error: Cannot save a null object.");
                return;
            }

            _data = item;
            Console.WriteLine($"Saved object of type: {item.GetType().Name}");
        }

        public T? GetCurrent()
        {
            return      _data;   
        }
    }

    public class User { public string Name { get; set; } = "Unknown User";
    }


    

}

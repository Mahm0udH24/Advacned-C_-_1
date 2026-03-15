using System;
using System.Collections.Generic;
using System.Text;

namespace Advacned_C___1
{
    //Q3
    /*
     Multiple type parameters allow you to define a generic class, interface, or method that works with more than one placeholder type at the same time. 
                             While <T> is the standard for a single type, you can use multiple labels (usually starting with T like TKey, TValue, TInput, TOutput) separated by commas.
     */
    public class Pair<TKey, TValue>
    {
 
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public void Display()
        {
            Console.WriteLine($"Key: {Key} ({typeof(TKey).Name}), Value: {Value} ({typeof(TValue).Name})");
        }
    }




    //Q4

    //A Generic Method is a method that is defined with type parameters, allowing it to work with any data type while maintaining full type safety.



    public static class Utility
    {
       
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }



    // Q5

    public static class MathUtility
    {
        
        public static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
           
            return a.CompareTo(b) > 0 ? a : b;
        }
    }


}






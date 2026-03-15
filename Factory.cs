using System;
using System.Collections.Generic;
using System.Text;

namespace Advacned_C___1
{
    // Q9
    /*
     * The new() constraint tells the compiler that the type parameter $T$ must have a public, parameterless constructor.
     * Normally, if you try to write T item = new T(); inside a generic class, the compiler will throw an error. 
     *     This is because it doesn't know if $T$ is an int (no constructor), a class with only private constructors, or a class that requires specific parameters
     */


    using System;

    public class Factory<T> where T : new()
    {
        public T CreateInstance()
        {
          
            return new T();
        }
    }

    public class Laptop
    {
        public string Model { get; set; } = "Generic Model";
       
    }

    public class Car
    {
        public string Brand { get; set; }
      
        public Car(string brand) { Brand = brand; }
    }

    
}

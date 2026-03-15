using System;
using System.Collections.Generic;
using System.Text;

namespace Advacned_C___1
{
    internal class Answers
    {
        #region Q1
        /*
         Generic Class is a class that is defined with a placeholder for the type of data it stores or operates on. Instead of specifying a fixed data type (like int or string), 
                       you use a type parameter, typically represented by the letter <T>.
        Why Use Generics ? :
          a) Type Safety : Without generics, you would often have to use the object type to store different kinds of data. 
                           This is dangerous because the compiler cannot check if you are putting the "wrong" type into a collection. 
                           Generics enforce the type at compile-time.
          b) Code Reusability : With generics, you can write a single class or method that can work with any data type. 
                                    This promotes code reuse and reduces redundancy.
          c) Performance : Generics can improve performance because they eliminate the need for boxing and unboxing when working with value types. 
                        This can lead to faster execution and less memory overhead.
         */
        #endregion

        // Q13
        /*

        In generics, the default keyword is used to get the initial/default value of a type parameter T when you don't know whether T is a Value Type (like int or struct) or a Reference Type (like class or string).
        */

        // Q 15
        /*
         In C#, Covariance is a concept that allows you to use a "more derived" (more specific) type than what was originally specified.
        It essentially lets you treat a collection of Children as a collection of Parents.

        The out keyword is used in Generic Interfaces or Delegates to enable covariance. 
                        It signals to the compiler that the type parameter $T$ is only used as an output (it is returned from methods) and never as an input (passed into methods).
          */

        // Q 16
        /*
         Contravariance is the exact opposite of covariance. It allows you to use a "less derived" (more general) type than originally specified. In simpler terms, 
                it lets you treat a collection or action designed for Parents as if it were designed for Children.While covariance is about "output" (getting things out), 
                 contravariance is about "input" (passing things in).The in KeywordThe in keyword is used in Generic Interfaces or Delegates to enable contravariance. 
              It tells the compiler that the type parameter $T$ is only used as an input (passed into methods as parameters) and never as an output (never returned).
         */


        // Q 17
        /*
         The difference between covariance and contravariance : 
         Covariance allows a method to return a more derived type than specified by the generic parameter, while contravariance allows a method to accept parameters of a less derived type than specified by the generic parameter.

         */


        // Q 18
        /*
         Static members in generic types work differently than they do in non-generic types. 
          The most important rule to remember is: Static members are not shared across different closed types.

        When you define a static field in MyClass<T>, the runtime creates a new "slot" for that static field for every version of $T$ you use.

         */


        // Q 19
        /*
         Inheriting from a generic class depends on whether you want the child class to remain flexible (generic) or be specific to a certain data type.
            There are three primary ways to do this in C#.

        1. Inheriting with a Specific Type
                     In this scenario, you "close" the generic type by providing a specific class or struct. The child class is no longer generic.

        2. Inheriting and Staying Generic
                  If you want the child class to remain generic, you pass the type parameter from the child up to the base class.

        3. Inheriting with Additional Type Parameters
                You can keep the base type parameter and add even more specialized ones in the child class.


         */


    }
}

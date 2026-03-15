using System;
using System.Collections.Generic;
using System.Text;

namespace Advacned_C___1
{
    // Q6
    /*
     A Generic Interface is an interface defined with one or more type parameters (<T>). It acts as a blueprint or "contract" for classes, but instead of forcing them to work with a specific data type (like int or string), 
                         it allows the class that implements it to decide which type of data it will handle.
     */


    public interface IRepository<T>
    {
        void Add(T entity);
        void Delete(int id);
        T GetById(int id);
        IEnumerable<T> GetAll();
    }
}

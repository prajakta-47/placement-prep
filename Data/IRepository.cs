using System;
using System.Collections.Generic;

namespace PlacementPrep.Data
{
    /// <summary>
    /// Contract (interface) every persistent store implements: the C-R-U-D operations.
    /// </summary>
    public interface IRepository<T> where T : class
    {
        IList<T> GetAll();                       // Read (all)
        T GetById(int id);                       // Read (one)
        IList<T> Find(Predicate<T> match);       // Read (filtered by a delegate)
        int Add(T entity);                       // Create -> returns new key
        bool Update(T entity);                   // Update
        bool Delete(int id);                     // Delete
        int Count();
    }
}

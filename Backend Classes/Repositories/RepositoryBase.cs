using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Classes.Repositories;

public abstract class RepositoryBase<T> : IRepository<T> where T : class, IHasId
{
    public Dictionary<int, T> Data { get; }
    private static int newId;

    public RepositoryBase()
    {
        Data = new Dictionary<int, T>();

        using DbContext context = CreateDbContext();
        IQueryable<T> set = context.Set<T>();
        List<T> list = set.Cast<T>().ToList<T>();
       foreach (T item in list)
        {
            Data.Add(item.Id, item);
        }
    }

    public T? GetItem(int id)
    {
        return Data.TryGetValue(id, out T? item) ? item : null;
    }

    public virtual T Create(T t)
    { 
        Data.Add(t.Id, t);
        return t;
    }

    public virtual bool Delete(int id)
    {
        return Data.Remove(id);
    }

    public virtual T Update(User T)
    {
        throw new NotImplementedException("Update method is not implemented in the base repository. Please implement it in the derived class.");

    }   


    protected virtual DbContext CreateDbContext()
    {
        return new WeightDBContext();
    }
}

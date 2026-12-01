using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Classes.Repositories;

public class SimpleIngredientRepository : ISimpleIngredientRepository
{

    public Dictionary<string, SimpleIngredient> Data { get; }

    public SimpleIngredientRepository()
    {
        Data = new Dictionary<string, SimpleIngredient>();

        using DbContext context = CreateDbContext();
        IQueryable<SimpleIngredient> set = context.Set<SimpleIngredient>();
        List<SimpleIngredient> list = set.Cast<SimpleIngredient>().ToList<SimpleIngredient>();
        foreach (SimpleIngredient item in list)
        {
            Data.Add(item.Barcode, item);
        }
    }

    public SimpleIngredient? GetItemByName(string name)
    {
        return Data.Select(x => x.Value)
            .FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<SimpleIngredient> GetAll()
    {
        return Data.Select(x => x.Value); 
    }

    private DbContext CreateDbContext()
    {
        return new WeightDBContext();
    }
}

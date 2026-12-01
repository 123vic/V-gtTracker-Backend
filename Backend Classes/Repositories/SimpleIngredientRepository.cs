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
        : this(LoadIngredients())
    {
    }

    internal SimpleIngredientRepository(IEnumerable<SimpleIngredient> ingredients)
    {
        Data = new Dictionary<string, SimpleIngredient>();
        foreach (SimpleIngredient item in ingredients)
        {
            Data.Add(item.Barcode, item);
        }
    }

    private static List<SimpleIngredient> LoadIngredients()
    {
        using DbContext context = new WeightDBContext();
        return context.Set<SimpleIngredient>().ToList();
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

}

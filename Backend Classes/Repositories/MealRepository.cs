using Backend_Classes.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Classes.Repositories;

public class MealRepository : RepositoryBase<Meal>
{
    public IEnumerable<Meal> GetByUser(int userid)
    {
        return Data.Values
            .Where(m => m.UserId == userid)
            .OrderByDescending(m => m.Date)
            .ToList();
    }
}

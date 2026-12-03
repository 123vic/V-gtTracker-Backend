using System;
using System.Collections.Generic;
using System.Text;
using Backend_Classes.Models;
using Backend_Classes.Repositories;

namespace Backend_Classes.Mock;

public class MockIngredientRepository : RepositoryBase<Ingredient>
{
    public MockIngredientRepository() {
        Create(new Ingredient("Jasminris", "coop-test", 100, "7340011352198", 100, 100, 100));
        Create(new Ingredient("Hakket oksekød", "coop-test", 100, "4704310825600", 100, 100, 100));
        Create(new Ingredient("Hakket Tomat", "coop-test", 100, "5700002404053", 100, 100, 100));
        Create(new Ingredient("Mezze penne rigate", "coop-test", 100, "8001120721310", 100, 100, 100));
        Create(new Ingredient("Brown onions", "coop-test", 100, "20175863", 100, 100, 100));
        Create(new Ingredient("Økologiske Hvidløg", "coop-test", 100, "3000007029575", 100, 100, 100));
        //Hej Jonas

    }

    public Ingredient? GetIngredient(string barcode)
    {
        return Data.Select(x=> x.Value).FirstOrDefault(x=> x.BarcodeId == barcode);
    }

}

using Backend_Classes.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Classes.Models;

public class Ingredient : IHasId
{
    public Ingredient(string name, string brand, int calories, string barcodeId, double? proteinPer100g, double? kulhydratPer100g, double? fedtPer100g)
    {
        Name = name;
        Brand = brand;
        CaloriesPer100g = calories;
        BarcodeId = barcodeId;
        ProteinPer100g = proteinPer100g;
        KulhydratPer100g = kulhydratPer100g;
        FedtPer100g = fedtPer100g;
    }

    public int Id { get; set; }

    public string Name { get; set; }

    public string Brand { get; set; }

    public int CaloriesPer100g { get; set; }

    public string BarcodeId { get; set; }
    public double? ProteinPer100g { get; set; }
    public double? KulhydratPer100g { get; set; }
    public double? FedtPer100g { get; set; }


}

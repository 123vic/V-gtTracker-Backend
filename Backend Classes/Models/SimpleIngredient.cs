using Backend_Classes.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Classes.Models;

public class SimpleIngredient : IHasId
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string BarcodeId { get; set; }


    public SimpleIngredient(string name, string barcodeId) {
        Name = name;
        BarcodeId = barcodeId;
    }

}

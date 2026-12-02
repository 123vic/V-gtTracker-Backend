using System;
using System.Collections.Generic;
using System.Text;
using Backend_Classes.Interfaces;
using Microsoft.Identity.Client;

namespace Backend_Classes.Models;

public partial class User : IHasId
{

    public User() { }

    public User(int id, string name, string email, string password) { 
        Id = id;
        Name = name; 
        Email = email; 
        Password = password;    
   }

}

public partial class SimpleIngredient
{
    public SimpleIngredient() { }


    public SimpleIngredient(string name, string barcode)
    {
        Name = name;
        Barcode = barcode;
    }

}
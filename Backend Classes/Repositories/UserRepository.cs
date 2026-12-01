using System;
using System.Collections.Generic;
using System.Text;
using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend_Classes.Repositories;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    

    public UserRepository()
    {
       
    }


    public IEnumerable<User> GetAllUsers()
    {
        return Data.Select(x => x.Value).ToList();
    }

    public override User Create(User t)
    {
        using DbContext context = CreateDbContext();
        User? test = Data.Select(x => x.Value).FirstOrDefault(x => x.Email == t.Email);

        if (test != null)
        {
            throw new ArgumentException("User with email already exists");
        }


       User newUser = base.Create(t);
       context.Add(newUser);
       context.SaveChanges();
       return newUser;

    }

}

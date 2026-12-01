using System;
using System.Collections.Generic;
using System.Text;
using Backend_Classes.Interfaces;
using Backend_Classes.Models;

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
        User? test = Data.Select(x => x.Value).FirstOrDefault(x => x.Email == t.Email);

        if (test != null)
        {
            throw new ArgumentException("User with email already exists");
        }

       return base.Create(t);
    }

}

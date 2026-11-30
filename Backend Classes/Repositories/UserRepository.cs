using System;
using System.Collections.Generic;
using System.Text;
using Backend_Classes.Models;

namespace Backend_Classes.Repositories;

public class UserRepository : RepositoryBase<User>
{
    public override void Create(User t)
    {
        User? test = Data.Select(x => x.Value).FirstOrDefault(x => x.Email == t.Email);

        if (test != null)
        {
            throw new ArgumentException("User with email already exists");
        }
        
        base.Create(t);
    }

}

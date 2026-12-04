using System;
using System.Collections.Generic;
using System.Text;
using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace Backend_Classes.Repositories;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    private byte[] _salt = new byte[256 / 8];
    public string hashPassword(string password)
    {
        string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: password,
            salt: _salt,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 10000,
            numBytesRequested: 32));
        return hashed;
    }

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
        if (Data.Select(x => x.Value).Any(x => x.Name == t.Name))
        {
            throw new ArgumentException("User with name already exists");
        }
        byte[] salt = new byte[256 / 8];
        t.Password = hashPassword(t.Password);

        int newId = Data.Select(x => x.Key).DefaultIfEmpty(0).Max() + 1;
        t.Id = newId;

       User newUser = base.Create(t);
       context.Add(newUser);
       context.SaveChanges();
       return newUser;

    }
    public override User Update(User updatedUser)
    {
        
        using DbContext context = CreateDbContext();

        if(!Data.ContainsKey(updatedUser.Id))
        {
            throw new ArgumentException("User with id does not exist");
        }

        if(
            Data.Select(x => x.Value).Any(x => x.Email == updatedUser.Email && x.Id != updatedUser.Id))
        {
            throw new ArgumentException("User with email already exists");
        }

        if(Data.Select(x => x.Value).Any(x => x.Id != updatedUser.Id && x.Name == updatedUser.Name))
        {
            throw new ArgumentException("User with name already exists");
        }

        User test = Data.Select(x => x.Value).FirstOrDefault(x => x.Id == updatedUser.Id);




        context.Update(updatedUser);
        context.SaveChanges();
        return updatedUser;
    }
    public override bool Delete(int id)
    {
        using DbContext context = CreateDbContext();
        User? user = Data.GetValueOrDefault(id);
        if (user == null)
        {
            return false;
        }

        base.Delete(id);
        context.Remove(user);
        context.SaveChanges();
        return true;
    }

    public User GetUserByEmail(string email)
    {
        return Data.Select(x => x.Value).FirstOrDefault( x=> x.Email==email);
    }

}

using Backend_Classes.Interfaces;
using Backend_Classes.Repositories;
using Backend_Classes.Models;

namespace MsTests;

[TestClass]
public class UserRepositorytests
{
    [TestMethod]
    [DataRow(0,"test","test","test")]
    public void CreateUser_Succes(int id, string name, string email, string password)
    {
        IUserRepository userRepository = new UserRepository();

        User newUser = userRepository.Create(new User(id, name, email, password));
        userRepository.Delete(newUser.Id);

        Assert.AreNotEqual(id, newUser.Id);
    }
}

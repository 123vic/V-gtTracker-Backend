using Backend_Classes.Models;

namespace Backend_Classes.Interfaces
{
    public interface IUserRepository
    {
        User Create(User t);
        bool Delete(int id);
        User Update(User T);
        IEnumerable<User> GetAllUsers();
        string hashPassword(string password);
        public User GetUserByEmail(string email);


    }
}

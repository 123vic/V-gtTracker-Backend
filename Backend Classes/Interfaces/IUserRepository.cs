using Backend_Classes.Models;

namespace Backend_Classes.Interfaces
{
    public interface IUserRepository
    {
        User Create(User t);
    }
}
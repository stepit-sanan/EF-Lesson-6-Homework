using EF_Lesson_6___Homework.Database;
using EF_Lesson_6___Homework.Models;

namespace EF_Lesson_6___Homework.Service;

public class UserService
{
    private readonly UserDb _context;
    public UserService(UserDb context)
    {
        _context = context;
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
    }

    public void AddAll(ICollection<User> users)
    {
        _context.Users.AddRange(users);
    }

    public User GetByID(Guid id)
    {
        return _context.Users.FirstOrDefault(u => u.ID == id);
    }

    public User GetByUsernameAndPassword(string username, string password)
    {
        return _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
    }

    public IQueryable<User> GetAll()
    {
        return _context.Users.AsQueryable();
    }
}

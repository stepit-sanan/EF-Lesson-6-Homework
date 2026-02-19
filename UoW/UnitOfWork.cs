using EF_Lesson_6___Homework.Database;
using EF_Lesson_6___Homework.Service;

namespace EF_Lesson_6___Homework.UoW;

public class UnitOfWork
{
    private readonly UserDb _context;
    public UnitOfWork()
    {
        _context = new UserDb();
    }

    public UserService UserService => new UserService(_context);

    public void Save()
    {
        _context.SaveChanges();
    }
}

using EF_Lesson_6___Homework.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Lesson_6___Homework.Database;

public class UserDb : DbContext
{
    public DbSet<User> Users { get; set; }



    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseAzureSql("Data Source=LAPTOP-ARLQAJSU;Initial Catalog=EF6HomeworkDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
    }
}

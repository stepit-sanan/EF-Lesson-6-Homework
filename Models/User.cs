namespace EF_Lesson_6___Homework.Models;

public class User
{
    public Guid ID { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }

    public User() { }

    public User(string name, string surname, string username, string password)
    {
        Name = name;
        Surname = surname;
        Username = username;
        Password = password;
    }

    public override string ToString() => $"{Name} {Surname}";
}

using EF_Lesson_6___Homework.Models;
using EF_Lesson_6___Homework.UoW;

var uow = new UnitOfWork();

//Registration
//ICollection<User> users = new List<User> {
//    new User("Sanan", "Gambarov", "sanan", "sanan123"),
//    new User("Aysel", "Mammadova", "aysel", "aysel123"),
//    new User("Elvin", "Aliyev", "elvin", "elvin123"),
//    new User("Nigar", "Huseynova", "nigar", "nigar123"),
//    new User("Kamran", "Ismayilov", "kamran", "kamran123")
//};

//uow.UserService.AddAll(users);
//uow.Save();

//All
foreach (var item in uow.UserService.GetAll())
    Console.WriteLine(item.ToString());

Thread.Sleep(2000);
Console.Clear();

//Login
string username_input_1 = "sanan";
string password_input_1 = "sanan123";

Console.WriteLine($"Username: {username_input_1}");
Console.WriteLine($"Password: {password_input_1}");
Console.WriteLine();

User check_user = uow.UserService.GetByUsernameAndPassword(username_input_1, password_input_1);
if (!(check_user == null))
    Console.WriteLine("Entered");
else
    Console.WriteLine("User is not found");

using System;

public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }
}

public class UserRepository
{
    public void SaveToDatabase(User user)
    {
        Console.WriteLine($"Сохранён пользователь: {user.Name}");
    }
}

public class EmailService
{
    public void SendEmail(string to, string message)
    {
        Console.WriteLine($"Отправлено email для: {to}");
    }
}

class Program
{
    static void Main()
    {
        var user = new User
        {
            Name = "Алибек",
            Email = "alibek@mail.ru",
            Address = "Дом 15"
        };

        new UserRepository().SaveToDatabase(user);
        new EmailService().SendEmail(user.Email, "Привет!");
    }
}
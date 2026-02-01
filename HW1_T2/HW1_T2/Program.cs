using System;

public static class Config
{
    public static string ConnectionString =
        "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
}

public class DatabaseService
{
    public void Connect()
    {
        string connectionString = Config.ConnectionString;
    }
}
public class LoggingService
{
    public void Log(string message)
    {
        string connectionString = Config.ConnectionString;
    }
}

class Program
{
    static void Main()
    {
        new DatabaseService().Connect();
        new LoggingService().Log("test");
    }
}
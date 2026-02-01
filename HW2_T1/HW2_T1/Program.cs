using System;

enum Log_type
{
    Error,
    Warning,
    Info
}

class Program
{
    public static void Log(Log_type type, string message)
    {
        Console.WriteLine($"{type}: {message}");
    }

    static void Main()
    {
        Log(Log_type.Error, "Файл не найден");
        Log(Log_type.Warning, "недостаточно памяти");
        Log(Log_type.Info, "программа запущена");
    }
}

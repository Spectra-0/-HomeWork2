using System;

public class FileReader
{
    public string ReadFile(string filePath)
    {
        Console.WriteLine($"Чтение файла: {filePath}");
        return "file content";
    }
}

class Program
{
    static void Main()
    {
        var reader = new FileReader();
        string content = reader.ReadFile("test.txt");
        Console.WriteLine(content);
    }
}
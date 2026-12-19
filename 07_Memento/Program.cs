using System.Text;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Лабораторная работа №3. 7. Memento");
        Mementos.Demo.Run();
    }
}

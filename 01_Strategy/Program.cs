using System.Text;

internal static class Program
{
    private static void Main()
    {
    // Добавление криптовалюты:
    // 1. Создать CryptoPayment : PaymentStrategy.
    // 2. Переопределить ProcessPayment(decimal amount).
    // 3. Передать экземпляр в Order.SetStrategy.
    // 4. При необходимости добавить вариант выбора в интерфейс.
    // Существующие стратегии изменять не нужно.
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Лабораторная работа №3. 1. Strategy");
        Strategy.Demo.Run();
    }
}

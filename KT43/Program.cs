namespace KT43
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Синхронное освобождение");
            using (var connection = new DatabaseConnection())
            {
                connection.Execute("SELECT * FROM Users");
            }

            Console.WriteLine();

            Console.WriteLine("Асинхронное освобождение");
            await using (var connection = new DatabaseConnection())
            {
                connection.Execute("UPDATE Orders SET Paid = 1");
            }

            Console.WriteLine();

            Console.WriteLine("Проверка финализатора");
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            Console.WriteLine("Проверка завершена");

            Console.WriteLine();

            Console.WriteLine("Эксперимент без Dispose");
            ConnectionLeakExperiment.RunWithoutDispose();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            Console.WriteLine("Эксперимент завершен");
        }
    }
}
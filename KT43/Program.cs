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
            CreateConnectionWithoutDispose();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            Console.WriteLine("Эксперимент завершен");
        }

        private static void CreateConnectionWithoutDispose()
        {
            var connection = new DatabaseConnection();
            connection.Execute("SELECT 1");
        }
    }

    internal class DatabaseConnection : IDisposable, IAsyncDisposable
    {
        private readonly List<string> _logs = new List<string>();
        private int _connectionId;
        private bool _disposed;

        public int ConnectionId => _connectionId;
        public bool IsDisposed => _disposed;

        public DatabaseConnection()
        {
            _connectionId = Random.Shared.Next(1000, 9999);
            AddLog("Подключение к базе данных");
            Console.WriteLine($"Создано соединение №{_connectionId}");
        }

        public void Execute(string commandText)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            AddLog($"Выполнена команда: {commandText}");
            Console.WriteLine($"[Соединение №{_connectionId}] {commandText}");
        }

        private void AddLog(string message)
        {
            _logs.Add(message);
        }

        private void ReleaseManagedResources()
        {
            Console.WriteLine("Освобождение управляемых ресурсов");
            foreach (string log in _logs)
            {
                Console.WriteLine($"Лог: {log}");
            }
            _logs.Clear();
        }

        private void ReleaseNativeResource()
        {
            Console.WriteLine($"Закрытие нативного ресурса №{_connectionId}");
            _connectionId = 0;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                ReleaseManagedResources();
            }

            ReleaseNativeResource();
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
            Console.WriteLine("Выполнен Dispose()");
        }

        protected virtual async ValueTask DisposeAsyncCore()
        {
            Console.WriteLine("Начато асинхронное освобождение ресурсов");
            await Task.Delay(10);
            ReleaseManagedResources();
            Console.WriteLine("DisposeAsyncCore выполнен");
        }

        public async ValueTask DisposeAsync()
        {
            if (!_disposed)
            {
                await DisposeAsyncCore();
                Dispose(false);
                _disposed = true;
            }

            GC.SuppressFinalize(this);
            Console.WriteLine("Выполнен DisposeAsync()");
        }

        ~DatabaseConnection()
        {
            Console.WriteLine("Вызван финализатор");
            Dispose(false);
        }
    }
}
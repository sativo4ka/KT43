using System;
using System.Collections.Generic;
using System.Text;

namespace KT43
{
    internal static class ConnectionLeakExperiment
    {
        public static void RunWithoutDispose()
        {
            var connection = new DatabaseConnection();
            connection.Execute("SELECT 1");
        }
    }
}

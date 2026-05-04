using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInversionPrinciple
{
    public class FileLogger : ILogger
    {
        public void LogInfo(string message)
        {
            // Simulate logging to a file
            Console.WriteLine($"Logging to file: {message}");
        }
    }
}

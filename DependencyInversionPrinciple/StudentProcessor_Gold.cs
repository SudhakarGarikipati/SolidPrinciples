using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInversionPrinciple
{
    // This class violates the Dependency Inversion Principle because
    // it directly depends on a concrete implementation of ILogger (FileLogger).
    public class StudentProcessor_Gold
    {
        private readonly FileLogger _logger;
        public StudentProcessor_Gold()
        {
            _logger = new FileLogger(); // Direct dependency on a concrete class
        }

        public void Process(Student student)
        {
            // Process the student (e.g., validate, save to database, etc.)
            Console.WriteLine($"Processing student: {student.Name}");
            // Log the processing information
            _logger.LogInfo($"Processed student: {student.Name}");
        }
    }
}

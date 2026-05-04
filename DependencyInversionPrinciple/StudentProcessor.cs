using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInversionPrinciple
{
    // This class is a placeholder for the StudentProcessor that adheres to the Dependency Inversion Principle.
    public class StudentProcessor
    {
        private readonly ILogger _logger;
    
            // Constructor injection of the ILogger dependency
            public StudentProcessor(ILogger logger)
            {
                _logger = logger; // Dependency on an abstraction (interface) rather than a concrete class
            }
    
            public void Process(Student student)
            {
                // Process the student (e.g., validate, save to database, etc.)
                Console.WriteLine($"Processing student: {student.Name}");
                // Log the processing information using the injected logger
                _logger.LogInfo($"Processed student: {student.Name}");
        }

    }
}

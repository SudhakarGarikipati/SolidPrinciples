using DependencyInversionPrinciple;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        // Create a student object
        Student student = new()
        {
            Address = "123 Main St",
            Grade = "A",
            Id = 1,
            Name = "John Doe",
            Email = "jd@email.com"
        };

        // Create an instance of the logger class, which depends on the ILogger interface

        ILogger logger = new FileLogger();
        // This implementation adheres to the Dependency Inversion Principle
        StudentProcessor studentProcessor = new StudentProcessor(logger); // Dependency injection of the logger
        studentProcessor.Process(student);

        // This implementation violates the Dependency Inversion Principle
        // because it directly depends on a concrete implementation of ILogger (FileLogger) rather than an abstraction (interface).
        // The StudentProcessor_Gold class should depend on an abstraction (interface)
        // rather than a concrete class to adhere to the Dependency Inversion Principle.
        StudentProcessor_Gold studentProcessor_Gold = new StudentProcessor_Gold();
        studentProcessor_Gold.Process(student);

    }
}
using OpenClosedPrinciple;

// This is the main entry point of the application. It demonstrates the Open Closed Principle by showing how we can generate reports in different formats without modifying existing code, thus adhering to the principle of being open for extension but closed for modification.
public class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World output for open closed principle.!");

        // Create a student object
        Student student = new()
        {
            Id = 1,
            Name = "John Doe",
            Grade = "A",
            Address = "123 Main St"
        };

        // This is an example of a God Class, which violates the Open Closed Principle. It has multiple responsibilities such as generating reports in different formats, which should be handled by separate classes.
        ReportGeneratorBase reportGenerator = new PDFReportGenerator();
        StudentReportGenerator studentReportGenerator = new StudentReportGenerator(reportGenerator);
        studentReportGenerator.Generate(student.ToString());

        // This is an example of a God Class, which violates the Open Closed Principle. It has multiple responsibilities such as generating reports in different formats, which should be handled by separate classes.
        StudentReportGenerator_GodClass studentReportGeneratorOld = new StudentReportGenerator_GodClass();
        studentReportGeneratorOld.GenerateReport(student.ToString(), "PDF");
    }
}
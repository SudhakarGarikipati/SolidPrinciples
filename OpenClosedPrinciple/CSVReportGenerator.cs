namespace OpenClosedPrinciple
{
    // This class adheres to the Open/Closed Principle as it is open for extension (we can add new report formats by creating new classes) but closed for modification (we do not need to modify existing code to add new report formats).
    public class CSVReportGenerator : ReportGeneratorBase
    {
        public override void GenerateReport(string reportData)
        {
            // Code to generate CSV report
            Console.WriteLine($"CSV Report for {reportData}");
        }
    }
}

namespace OpenClosedPrinciple
{
    // This class adheres to the Open/Closed Principle as it is open for extension (we can add new report formats by creating new classes) but closed for modification (we do not need to modify existing code to add new report formats).
    public class PDFReportGenerator : ReportGeneratorBase
    {
        public override void GenerateReport(string reportData)
        {
            // Code to generate PDF report
            Console.WriteLine($"PDF Report for {reportData}");
        }
    }
}

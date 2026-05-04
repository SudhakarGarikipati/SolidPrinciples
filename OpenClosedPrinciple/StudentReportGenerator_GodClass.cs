namespace OpenClosedPrinciple
{
    public class StudentReportGenerator_GodClass
    {
        // This class violates the Open/Closed Principle as it has multiple responsibilities such as generating reports in different formats (PDF, Excel, CSV, HTML) and handling the logic for determining which report format to generate. If we want to add a new report format, we would need to modify this class, which can lead to bugs and maintenance issues. Instead, we should create separate classes for each report format and use an interface or abstract class to define the contract for generating reports, allowing us to add new report formats without modifying existing code.
        public void GenerateReport(string reportData, string reportFormat)
        {
            if (reportFormat == "PDF")
            {
                GeneratePDFReport(reportData);
            }
            else if (reportFormat == "Excel")
            {
                GenerateExcelReport(reportData);
            }
            else if (reportFormat == "CSV")
            {
                GenerateCSVReport(reportData);
            }
            else if (reportFormat == "HTML")
            {
                GenerateHTMLReport(reportData);
            }
            else
            {
                throw new NotSupportedException($"Report format {reportFormat} is not supported.");
            }
        }

        private void GenerateHTMLReport(string reportData)
        {
            // Code to generate HTML report
            Console.WriteLine($"HTML Report for {reportData}");
        }

        private void GenerateExcelReport(string reportData)
        {
            // Code to generate Excel report
            Console.WriteLine($"Excel Report for {reportData}");
        }

        private void GenerateCSVReport(string reportData)
        {
            // Code to generate CSV report
            Console.WriteLine($"CSV Report for {reportData}");
        }

        private void GeneratePDFReport(string studentData)
        {
            // Code to generate PDF report
            Console.WriteLine($"PDF Report for {studentData}");
        }
    }
}

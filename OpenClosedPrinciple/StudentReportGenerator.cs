
namespace OpenClosedPrinciple
{
    public class StudentReportGenerator 
    {
        private readonly ReportGeneratorBase _generator;

        public StudentReportGenerator(ReportGeneratorBase reportGeneratorBase) { 
            _generator = reportGeneratorBase;
        }

        public void Generate(string reportData)
        {
            _generator.GenerateReport(reportData);
        }
    }
}

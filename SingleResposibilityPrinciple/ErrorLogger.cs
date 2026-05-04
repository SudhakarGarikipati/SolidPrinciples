namespace SingleResponsibilityPrinciple
{
    public class ErrorLogger
    {

        public void LogError(int id, string operation, Exception ex)
        {
            // Handle the case where the student is not found
            File.WriteAllLines("..\\..\\log.txt", [$"Error {operation} student with ID {id}: {ex.Message}"]);
        }
    }
}
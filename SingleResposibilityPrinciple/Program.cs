namespace SingleResponsibilityPrinciple
{
    public class Program
    {
        static void Main(string[] arge)
        {
            // Create a student object
            Student student = new()
            {
                Id = 1,
                Name = "John Doe",
                Grade = "A",
                Address = "123 Main St"
            };

            // This is an example of a God Class, which violates the Single Responsibility Principle. It has multiple responsibilities such as validating student data and sending notifications, which should be handled by separate classes.
            StudentProcessor_GodClass studentProcessor_GodClass = new();
            studentProcessor_GodClass.ProcessStudent(student);
            studentProcessor_GodClass.PrintStudentCount();

            // Validate the student data
            StudentProcessor studentProcessor = new();
            // Process the student data, which includes validating the student information, creating a new student record, and sending a notification. It does not handle any other responsibilities such as counting students or managing student records, which are handled by other classes.
            studentProcessor.ProcessStudent(student);
            studentProcessor.PrintStudentCount();

        }
    }
}
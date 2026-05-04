namespace SingleResponsibilityPrinciple
{
    // The StudentProcessor class is responsible for processing student data, which includes validating the student information, creating a new student record, and sending a notification. It does not handle any other responsibilities such as counting students or managing student records, which are handled by other classes.
    public class StudentProcessor
    {
        private IEnumerable<Student> students;

        StudentController studentController = new();

        // This method is responsible for processing student data, which includes validating the student information, creating a new student record, and sending a notification. It does not handle any other responsibilities such as counting students or managing student records, which are handled by other classes.
        public void ProcessStudent(Student student)
        {
            students = [];
            ValidateService validateService = new(student);
            if (validateService.Validate(student))
            {
                studentController.CreateStudent(student);
                NotificationService.Notify(student);
            }
            students = studentController.GetStudents();
        }

        // This method is added to demonstrate that StudentProcessor is not responsible for counting students, it just processes them.
        public void PrintStudentCount()
        {
            if(students == null)
            {
                Console.WriteLine("No students found.");
                return;
            }
            Console.WriteLine($"Total number of students: {students.Count()}");
        }
    }
}

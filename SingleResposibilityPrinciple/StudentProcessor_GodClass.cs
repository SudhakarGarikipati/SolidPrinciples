namespace SingleResponsibilityPrinciple
{
    // This class violates the Single Responsibility Principle as it has multiple responsibilities such as processing student data, validating student data, sending notifications, and retrieving student records.
    public class StudentProcessor_GodClass
    {
        private IList<Student> students;

        public void ProcessStudent(Student student)
        {
            students = [];
            if (Validate(student))
            {
                // Code to create a new student record
                students.Add(student);
                Console.WriteLine($"Student {student.Name} created successfully.");
                Notify(student);
            }
            // Code to retrieve all students
            students = [student];

        }

        private bool Validate(Student student)
        {
            // Code to validate student data
            if (student.Id <= 0)
            {
                throw new ArgumentException("Student ID must be greater than zero.");
            }
            if (string.IsNullOrEmpty(student.Name))
            {
                throw new ArgumentException("Student name cannot be empty.");
            }
            if (string.IsNullOrEmpty(student.Address))
            {
                throw new ArgumentException("Student address cannot be empty.");
            }
            if (string.IsNullOrEmpty(student.Email))
            {
                throw new ArgumentException("Student age must be greater than zero.");
            }
            return true;
        }

        private static void Notify(Student student)
        {
            // Code to send notification to student
            Console.WriteLine($"Notification sent to {student.Name} at {student.Address}");
        }

        public void PrintStudentCount()
        {
            if (students == null)
            {
                Console.WriteLine("No students found.");
                return;
            }
            Console.WriteLine($"Total number of students: {students.Count}");
        }
    }
}

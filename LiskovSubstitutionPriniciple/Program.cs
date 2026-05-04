using LiskovSubstitutionPrinciple;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World! it is route to LSP");

        // Create a student object
        StudentProfile student_profile = new()
        {
            Address = "123 Main St",
            Grade = "A",
            Id = 1,
            Name = "John Doe",
            Email = "jd@email.com"
        };

        RegularStudent regularStudent = new(student_profile);
        regularStudent.Promote();

        ScholarshipStudent scholarshipStudent = new(student_profile);
        scholarshipStudent.Promote();

        GuestStudent guestStudent = new(student_profile);
        //guestStudent.Promote(); // This will throw an exception because the GuestStudent class does not implement the Promote method, which violates the Liskov Substitution Principle. The GuestStudent class should be able to be substituted for the RegularStudent and ScholarshipStudent classes without causing any issues, but in this case, it cannot be substituted because it does not implement the same functionality.
        guestStudent.DisplayStudent();

        // This is an example of a God Class, which violates the Liskov Substitution Principle.
        // It has multiple responsibilities such as processing student data,
        // validating student data, sending notifications, and retrieving student records,
        // which should be handled by separate classes.
        GuestStudent_GodClass guestStudent_GodClass = new(student_profile);
        guestStudent_GodClass.Promote();






    }
}
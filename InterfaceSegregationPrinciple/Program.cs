using InterfaceSegregationPrinciple;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        var student = new Student { 
            Name = "Alice", 
            Email = "ab@c.com",
            Address="Hbd", 
            Grade="First",
            Id=1 
        };

        // This implementation adheres to the Interface Segregation Principle
        FullTimeStudent_GodClass student_GodClass = new FullTimeStudent_GodClass(student);
        student_GodClass.Register();
        student_GodClass.Save();
        student_GodClass.Register();
        student_GodClass.Promote();
        student_GodClass.SendNotification();

        // This implementation violates the Interface Segregation Principle
        GuestStudent_GodClass guestStudent_GodClass = new GuestStudent_GodClass(student);
        guestStudent_GodClass.Register();
        guestStudent_GodClass.Save();
        guestStudent_GodClass.Promote();
        guestStudent_GodClass.SendNotification();

        // This implementation adheres to the Interface Segregation Principle
        ResidentialStudent residentialStudent = new ResidentialStudent(student);
        residentialStudent.Register();
        residentialStudent.Save();
        residentialStudent.Promote();
        residentialStudent.SendNotification();

        // This implementation adheres to the Interface Segregation Principle
        GuestStudent guestStudent = new GuestStudent(student);
        guestStudent.Register();
        guestStudent.Save();
    }
}
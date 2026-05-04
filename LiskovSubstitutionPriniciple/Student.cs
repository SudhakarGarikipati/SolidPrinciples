namespace LiskovSubstitutionPrinciple
{
    public class Student
    {
        protected readonly StudentProfile _studentProfile;

        public Student(StudentProfile studentProfile)
        {
            _studentProfile = studentProfile;
        }

        // Method to display student information
        public virtual void Promote()
        {
            // Logic to promote the student to the next grade
            Console.WriteLine($"Promoting student: {_studentProfile}.");
            Console.WriteLine($"Promoting student: {_studentProfile.Name} to the next grade.");
        }
    }
}

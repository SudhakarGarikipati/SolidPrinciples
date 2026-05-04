namespace DependencyInversionPrinciple
{
    // This class represents a student with properties such as Id, Name, Email, Grade, and Address.
    public class Student
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Grade { get; set; }

        public string Address { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Grade: {Grade}, Address: {Address}, Email: {Email}";
        }
    }
}

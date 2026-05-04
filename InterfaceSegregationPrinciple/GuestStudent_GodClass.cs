using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceSegregationPrinciple
{
    // This class violates the Interface Segregation Principle because it implements all methods of IStudentServices,
    // even those that are not relevant to guest students.
    public class GuestStudent_GodClass : IStudentServices
    {
        private readonly Student _student;

        public GuestStudent_GodClass(Student student)
        {
            _student = student;
        }

        // The following method is relevant to some implementations of IStudentServices, but not all
        public void Expel()
        {
            throw new NotSupportedException("Guest students cannot be expelled.");
        }

        // The following method is relevant to some implementations of IStudentServices, but not all
        public void Promote()
        {
            throw new NotSupportedException("Guest students cannot be promoted.");
        }

        // The following method is relevant to all implementations of IStudentServices
        public void Register()
        {
            Console.WriteLine($"Registering guest student: {_student.Name}");
        }

        // The following method is relevant to all implementations of IStudentServices
        public void Save()
        {
            Console.WriteLine($"Saving guest student: {_student.Name}");
        }

        // The following method is not relevant to all implementations of IStudentServices
        public void SendNotification()
        {
            throw new NotSupportedException("Guest students do not have email addresses.");
        }
    }
}

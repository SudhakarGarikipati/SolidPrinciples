using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceSegregationPrinciple
{
    // This class adheres to the Interface Segregation Principle
    public class GuestStudent : IRegisterService
    {
        private readonly Student _student;

        public GuestStudent(Student student)
        {
            _student = student;
        }

        public void Register()
        {
            Console.WriteLine($"Registering guest student: {_student.Name}");
        }

        public void Save()
        {
            Console.WriteLine($"Saving guest student: {_student.Name}");
        }
    }
}

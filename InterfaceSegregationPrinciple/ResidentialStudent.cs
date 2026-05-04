using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceSegregationPrinciple
{
    // This class adheres to the Interface Segregation Principle
    // by implementing only the relevant interfaces for residential students.
    public class ResidentialStudent : IRegisterService, IPromoteServices, INotifyServices
    {
        private readonly Student _student;

        public ResidentialStudent(Student student)
        {
            _student = student;
        }

        public void Promote()
        {
            Console.WriteLine($"Promoting student: {_student.Name}");

        }

        public void Register()
        {
            Console.WriteLine($"Registering student: {_student.Name}");
        }

        public void Save()
        {
            Console.WriteLine($"Saving student: {_student.Name}");
        }

        public void SendNotification()
        {
            Console.WriteLine($"Sending email to student: {_student.Email}");
        }
    }
}

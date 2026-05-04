using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceSegregationPrinciple
{
    
    public class FullTimeStudent_GodClass : IStudentServices
    {
        private readonly Student _student;
        
        public FullTimeStudent_GodClass(Student student)
        {
            _student = student;
        }

        // The following method is relevant to all implementations of IStudentServices
        public void Expel()
        {
            Console.WriteLine($"Expelling student: {_student.Name}");
        }

        // The following method is relevant to some implementations of IStudentServices, but not all
        public void Promote()
        {
            Console.WriteLine($"Promoting student: {_student.Name}");
        }

        // The following method is relevant to all implementations of IStudentServices
        public void Register()
        {
            Console.WriteLine($"Registering student: {_student.Name}");
        }

        // The following method is relevant to all implementations of IStudentServices
        public void Save()
        {
            Console.WriteLine($"Saving student: {_student.Name}");
        }

        // The following method is not relevant to all implementations of IStudentServices
        public void SendNotification()
        {
            Console.WriteLine($"Sending email to student: {_student.Email}");
        }
    }
}

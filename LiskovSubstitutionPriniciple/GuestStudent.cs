using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple
{
    // The GuestStudent class does not inherit from Student, as it does not need to implement the Promote method.
    public class GuestStudent
    {
        protected readonly StudentProfile _studentProfile;

        public GuestStudent(StudentProfile studentProfile)
        {
            _studentProfile = studentProfile;
        }

        // Method to display student information
        public void DisplayStudent()
        {
            // Logic to promote the student to the next grade
            Console.WriteLine($"Promoting guest student: {_studentProfile}.");
            Console.WriteLine($"Promoting guest student: {_studentProfile.Name} to the next grade.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple
{
    public class ScholarshipStudent : Student
    {
        public ScholarshipStudent(StudentProfile studentProfile) : base(studentProfile)
        {
        }

        public override void Promote()
        {
            // Logic to promote the scholarship student to the next grade
            Console.WriteLine($"Promoting scholarship student: {_studentProfile.Name} to the next grade.");
        }
    }
}

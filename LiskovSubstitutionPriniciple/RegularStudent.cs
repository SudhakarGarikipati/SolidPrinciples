using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple
{
    public class RegularStudent : Student
    {
        public RegularStudent(StudentProfile studentProfile) : base(studentProfile)
        {
        }

        public override void Promote()
        {
            // Logic to promote the scholarship student to the next grade
            Console.WriteLine($"Promoting regular student: {_studentProfile.Name} to the next grade.");
        }
    }
}

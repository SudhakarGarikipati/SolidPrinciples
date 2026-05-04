using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple
{
    // == Violation of Liskov Substitution Principle ==
    public class GuestStudent_GodClass : Student
    {
        public GuestStudent_GodClass(StudentProfile studentProfile) : base(studentProfile)
        {
        }

        // This method violates the Liskov Substitution Principle because
        // it throws an exception when called, which means that
        // it cannot be substituted for a regular Student without
        // causing issues in the code that uses it.
        // This is because the GuestStudent_GodClass does not adhere to the expected behavior of a Student,
        // which is to be promotable to the next grade.
        public override void Promote()
        {
           const string message = "Guest students cannot be promoted.";
           Console.WriteLine(message);
           throw new InvalidOperationException(message);
        }
    }
}

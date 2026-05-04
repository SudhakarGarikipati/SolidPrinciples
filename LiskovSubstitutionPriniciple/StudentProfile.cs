using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiskovSubstitutionPrinciple
{
    public class StudentProfile
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Grade { get; set; }

        public string Address { get; set; }

        public override string ToString()
        {
            return $"ID: {this.Id}, Name: {this.Name}, Grade: {this.Grade}, Address: {this.Address}, Email: {this.Email}";
        }
    }
}

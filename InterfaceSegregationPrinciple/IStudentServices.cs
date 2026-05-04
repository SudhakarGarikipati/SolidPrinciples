using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceSegregationPrinciple
{
    public interface IStudentServices
    {
        // The following method is relevant to all implementations of IStudentServices
        void Register();
        // The following method is relevant to all implementations of IStudentServices
        void Save();
        // The following method is relevant to some implementations of IStudentServices, but not all
        void Promote();
        // The following method is not relevant to all implementations of IStudentServices
        void SendNotification();
    }
}

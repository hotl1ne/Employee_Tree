using EmployeeService.Models;
using System.Collections.Generic;
using System.ServiceModel;

namespace EmployeeService.Interfaces
{
    [ServiceContract]
    public interface IEmployeeRepository
    {
        List<Employee> GetEmployee(int id);
        void EnableEmployee(int id, int enable);
    }
}

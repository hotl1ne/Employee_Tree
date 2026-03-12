using EmployeeService.Interfaces;
using EmployeeService.Models;
using EmployeeService.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public Service1() : this(new EmployeeRepository())
        {
        }

        public Service1(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public Employee GetEmployeeById(int id)
        {
            if(id <= 0)
            {
                throw new ArgumentException("Invalid employee ID.");
            }

            var allEmployee = _employeeRepository.GetEmployee(id);

            Employee employee = null;
            if (allEmployee.Count > 0)
            {
                employee = allEmployee.FirstOrDefault(e => e.ID == id);

                BuildTree(employee, allEmployee);
            }

            return employee;
        }

        public void EnableEmployee(int id, int enable)
        {
            if (id <= 0 && (enable != 1 && enable != 0))
            {
                throw new ArgumentException("Invalid arguments");
            }

            _employeeRepository.EnableEmployee(id, enable);
        }

        private void BuildTree(Employee parent, List<Employee> all)
        {
            var children = all.Where(e => e.ManagerID == parent.ID && e.ID != parent.ID).ToList();

            foreach (var child in children)
            {
                parent.Employees.Add(child);
                BuildTree(child, all);
            }
        }
    }
}
using System;

namespace GeoTest.Models
{
    public class Employee
    {
        public string EmployeeID { get; set; }

        public int DepartmentID { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public DateTime JoiningDate { get; set; }

        public string Status { get; set; }
    }
}
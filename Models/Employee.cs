using System;

namespace WorkSphere.Desktop.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Department { get; set; }

        public string Designation { get; set; }

        public decimal Salary { get; set; }

        public DateTime JoiningDate { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
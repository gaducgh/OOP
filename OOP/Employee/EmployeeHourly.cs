using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abad2.OOP
{
    internal class EmployeeHourly : Employee
    {
        
        private double comission;


        
        public EmployeeHourly(string n, double s, double c) : base(n, s)
        {
            this.name = n;
            this.Salary = s;
            this.comission = c; 
        }
        public override double GetNetSalary()
        {
            return (Salary +(Salary * comission))* 12; 
        }
    }
}

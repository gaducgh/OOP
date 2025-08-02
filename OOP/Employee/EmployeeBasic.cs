using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abad2.OOP
{
    internal class EmployeeBasic : Employee
    {
        
        private double overTime;

        public EmployeeBasic(string n, double s, double o) : base(n,s)
        {
            this.name = n;
            this.Salary = s;
            this.overTime = o;
        }
        public override double GetNetSalary() 
        {
            return (Salary + overTime) * 12;
        }

    }
}

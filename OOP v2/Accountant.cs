using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abad2.OOP.OOP_v2
{
    internal class Accountant : Employee
    {
        private double TaxDeduction;
        public Accountant(string n, double s, double taxDeduction) : base (n,s)
        {
            
            TaxDeduction = taxDeduction;
        }
        public override double GetNetSalary()
        {
            return Salary- TaxDeduction;
        }
        
    }
}

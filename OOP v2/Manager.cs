using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abad2.OOP.OOP_v2
{
    internal class Manager : Employee
    {

        private double Bonus;
        public Manager(string n, double s, double bonus) : base(n, s)
        {
           
            this.Bonus = bonus;
        }

        public override double GetNetSalary()
        {
            return Salary+ Bonus;
        }
    }
}

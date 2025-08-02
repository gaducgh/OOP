using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abad2.OOP.OOP_v2
{
    internal class Developer : Employee
    {

        private double HourlyRate { get; set; } ////////
        private double OverTimeHours;
        public Developer(string n, double s, double hourlyRate, double overTimeHours) : base (n, s)
        {
           
            this.HourlyRate = hourlyRate;
            this.OverTimeHours = overTimeHours;
        }
        public override double GetNetSalary()
        {
            return Salary+ (OverTimeHours* OverTimeHours);
        }
    }
}

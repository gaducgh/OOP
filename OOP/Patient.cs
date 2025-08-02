using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Abad2.OOP
{
    internal class Patient
    {
        private string name;
        private double height;
        private double weight;

        public Patient(string name, double height, double weight)
        {
            this.name = name;
            this.height = height;
            this.weight = weight;
        }

        //public int MyProperty { get; set; }
        public void setheight(double height)
        {
            this.height = height;
        }
        public void setweight(double weight)
        {
            this.weight = weight;
        }

        public double Getheight()
        {
            return height;
        }
        public double Getweight()
        {
            return weight;
        }

        public double GetBMI()
        {
            return weight / (height* height);
        }
    }
}

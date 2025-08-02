using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Abad2.OOP
{
    internal class Student
    {
        // public int Id { get; set; }
        private string name;
        private double mark;
        private double fullMark;
        private double percentage;

        public Student(string name, int mark, int fullMark)
        {
            this.name= name;
            this.mark= mark;
            this.fullMark = fullMark;
        }
        public double GetPercentage() {
            percentage=mark / fullMark * 100;
            return percentage;
        }

        public string Name { 
            get 
                { return this.name; } 
            set
            { this.name = value; }
        }
        public int Mark { 
            get
                { return this.Mark; }
            set {
                if (value >= 0)
                    this.mark = value;
            } }

        public string GetGrade() {
            if (percentage >= 85)
                return "Excellent";
            else if (percentage >= 75)
                return "Very Good";
            else if (percentage >= 65)
                return "Good";
            else if (percentage >= 50)
                return "Pass";
            else
                return "Failed";
        }

    }
}

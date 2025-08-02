//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Abad2.level_2
//{
//    internal class My_Function 
//    {
//        int grade;
//        public void Task3_Compute_BMI(string name, double height, double weight)
//        {
                

//                double IBM = weight / (height * height);
//                Console.WriteLine("\n--------------------------------");
//                Console.WriteLine("\nThe height :" + height + " The weight : " + weight);
//                Console.WriteLine("The IBM for " + name + " is: " + IBM);

//                Console.WriteLine("\n--------------------------------\n ");
//                if (IBM >= 18.5)
//                {
//                    Console.WriteLine("Under Weight");
//                }
//                else if (IBM >= 25)
//                {
//                    Console.WriteLine("Noral Weight");
//                }
//                else if (IBM >= 30)
//                {
//                    Console.WriteLine("Over Weight");
//                }
//                else
//                {
//                    Console.WriteLine("Obese");

//                }
//            }
 
//        public void Task2_Compute_PCT()
//        {
//            string[] names = new string[5];
//            int[] grades = new int[5];
//            double[] pct = new double[5];
//            Console.Write("Enter the full mark:");
//            double fMark = Convert.ToDouble(Console.ReadLine());

//            for (int x = 0; x < 5; x++)
//            {
//                Console.Write("Enter student name: ");
//                names[x] = Console.ReadLine();
//                Console.Write("Enter student mark:");
//                grades[x] = Convert.ToInt32(Console.ReadLine());
//                pct[x] = grades[x] / fMark * 100;
//                //Console.WriteLine("The enterd sub marks :" + grades[x] + " The full mark : " + fMark);
//                //Console.WriteLine("\nThe PCT for student " + name + " is: " + pct + "%");
//                //Console.WriteLine("\n--------------------------------------");

//            }

//            for (int x = 0; x < 5; x++)
//            {

//                Console.WriteLine("\n Student name: " + names[x] + " ,the enterd marks: " + grades[x] + "The PCT is:" + pct[x] + "%");
//                Console.WriteLine("\n--------------------------------------");
//                Console.Write("Your degree is: ");
//                if (pct[x] > 85)
//                    Console.WriteLine("Excellent");
//                else if (pct[x] >= 75)
//                    Console.WriteLine("Very Good");
//                else if (pct[x] >= 65)
//                    Console.WriteLine("Good");
//                else if (pct[x] >= 50)
//                    Console.WriteLine("Pass");
//                else
//                {
//                    Console.WriteLine("Failed");
//                }
//                Console.WriteLine("\n--------------------------------------");
//            }
//        }
        

//        public string[] Task2_Compute_PCT(string name, double mark, double fullmark)
//        {


//            double percentage = mark / fullmark * 100;

//            string[] data = { name, mark.ToString(), percentage.ToString() };

//            return data;
//        } 
//        public string type_PCT(string name, double mark, double percentage)
//        {


//            if (percentage >= 85)
//                return "Excellent";
//            else if (percentage >= 75)
//                return "Very Good";
//            else if (percentage >= 65)
//                return "Good";
//            else if (percentage >= 50)
//                return "Pass";
//            else
//                return "Failed";
//        }

//        public int sumNumper(int num1,int num2)
//        {
//            int sum = num1+num2;
//            return sum;
//        }
//        public int getAnnual(int salary)
//        {
//            int annual = salary * 12;
//            return annual;
//        }





//        /// <summary>
//        /// ////////////////
//        /// </summary>
//        /// <returns></returns>
//        public int getGrade()
//        {
//            return grade;
//        }
//        public void seGrade(int grade1)
//        {
//            grade = grade1;
//        }

//        public void setPCT(int[] grades)
//        {
            
//            int sub = 0;
//            for (int i = 0; i < grades.Length; i++)
//            {
                
//                grades[i] = getGrade();

//                sub += grades[i];
//            }
//            double pct = sub / grades.Length;
            

//            //Console.WriteLine("\n--------------------------------");
//            //Console.Write("Enter the Grade (from a-d &f):");
//            //char grade = Convert.ToChar(Console.ReadLine());

//            //Console.WriteLine("\n--------------------------------");
//            //switch (grade)
//            //{
//            //    case 'a':
//            //        Console.WriteLine("Excellent");
//            //        break;
//            //    case 'b':
//            //        Console.WriteLine("Very Good");
//            //        break;
//            //    case 'c':
//            //        Console.WriteLine("Good");
//            //        break;
//            //    case 'd':
//            //        Console.WriteLine("Pass");
//            //        break;
//            //    case 'f':
//            //        Console.WriteLine("Faild");
//            //        break;
//            //    default:
//            //        Console.WriteLine("Invalid");
//            //        break;
//            }
//        }


//    }


    


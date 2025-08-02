//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Abad2
//{
//    internal class Task3_GradesAverage
//    {

//        //static void Main(string[] args)
//        {

//            int[] grades = new int[4];
//        int sub = 0;
//            for (int i = 0; i<grades.Length; i++)
//            {
//                Console.Write("Enter the Grade " + (i + 1) + ": ");
//                grades[i] = Convert.ToInt32(Console.ReadLine());

//                sub += grades[i];
//            }
//            double pct = sub / grades.Length;
//            Console.WriteLine("The total is: " + pct + " and the PCT: " + sub);

//            Console.WriteLine("\n--------------------------------");
//            Console.Write("Enter the Grade (from a-d &f):");
//            char grade = Convert.ToChar(Console.ReadLine());

//    Console.WriteLine("\n--------------------------------");
//            switch (grade)
//            {
//                case 'a':
//                    Console.WriteLine("Excellent");
//                    break;
//                case 'b':
//                    Console.WriteLine("Very Good");
//                    break;
//                case 'c':
//                    Console.WriteLine("Good");
//                    break;
//                case 'd':
//                    Console.WriteLine("Pass");
//                    break;
//                case 'f':
//                    Console.WriteLine("Faild");
//                    break;
//                default:
//                    Console.WriteLine("Invalid");
//                    break;
//            }

//Console.ReadKey();

//        }
//    }
//}

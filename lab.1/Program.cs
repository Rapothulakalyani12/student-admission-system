using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace lab._1
{
    internal class Program
    {
    }
    class practical1
    {
        public int ademo;
        public string sns, stream;
        public double per;
        private double fees;
        public bool isscholorship;
        private string course;
        private int semester;
        private bool isscholorshipelegible;
        const double scholarship = 0.25;

        public practical1()
        {

            Console.WriteLine("Enter student admission number");
            Console.WriteLine("Enter student name");
            Console.WriteLine("Enter student stream");
            Console.WriteLine("Enter student percentage");
            Console.WriteLine("Enter student fees");

            course = "Computer Engeneering";
            semester = 5;
            Console.WriteLine("Student object created sucessfully");
            Console.WriteLine();
        }
        
        public void acceptdetails()
        {
            Console.Write("Enter student admission number: ");
            while (!int.TryParse(Console.ReadLine(), out ademo))
            {
                Console.Write("Invalid number. Enter admission number: ");
            }

            Console.Write("Enter student name: ");
            sns = Console.ReadLine();

            Console.Write("Enter student stream: ");
            stream = Console.ReadLine();

            Console.Write("Enter student percentage: ");
            while (!double.TryParse(Console.ReadLine(), out per))
            {
                Console.Write("Invalid percentage. Enter a numeric value: ");
            }

            Console.Write("Enter student fees: ");
            while (!double.TryParse(Console.ReadLine(), out fees))
            {
                Console.Write("Invalid fees. Enter a numeric value: ");
            }
        }

        public void checkscholarshipelegebility()
        {
            isscholorshipelegible = fees >= 50000;
            if (isscholorshipelegible)
            {
                isscholorship = true;
                fees = fees - (fees * scholarship); 
            }
            else
            {
                isscholorship = false;
            }
        }

        public void displaydetails()
        {
            double Finalfees = fees;
            Console.WriteLine();
            Console.WriteLine("Student admission number : " + ademo);
            Console.WriteLine("Student name : " + sns);
            Console.WriteLine("Student stream : " + stream);
            Console.WriteLine("Student semester : " + semester);
            Console.WriteLine("Student percentage : " + per);
            Console.WriteLine("Student fees : " + Finalfees);
            Console.WriteLine("Student course : " + course);

            if (isscholorshipelegible)
            {
                Console.WriteLine("Student is eligible for scholarship");
            }
            else
            {
                Console.WriteLine("Student is not eligible for scholarship");
            }
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                practical1 student = new practical1();
                student.acceptdetails();
                student.checkscholarshipelegebility();
                student.displaydetails();
                Console.ReadLine();
            }
            class student
            {
                public int ademo;
                public string sns, stream;
                public double per;
                private double fees;
                public bool isscholorship;
                private string course;
                private int semester;
                private bool isscholorshipelegible;
                const double scholarship = 0.25;
            }

        }
    }
}



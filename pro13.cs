using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CsharpVS
{
    internal class pro13
    {
        public class student
        {
            private string name;
            private int marks;
            private int totalMarks;
            private int grade;

            public string Name
            {
                get
                {
                    return name;
                }
                set
                {
                    name = value;
                }
            }
            public int Marks
            {
                get
                {
                    return marks;
                }
                set
                {
                    marks = value;
                }
            }
            public int TotalMarks
            {
                get
                {
                    return totalMarks;
                }
                set
                {
                    totalMarks = value;
                }
            }
            public int Grade
            {
                get
                {

                    return grade;
                }
                set
                {
                    grade = value;
                }
            }
        }

        public static void Run()
        {
            student std = new student();
            std.Name = "hassan";
            std.Marks = 26;
            std.TotalMarks = 40;
            std.Grade = (std.Marks * 100) / std.TotalMarks;
            Console.WriteLine(std.Name);
            Console.WriteLine(std.Marks);
            Console.WriteLine(std.TotalMarks);
            Console.WriteLine(std.Grade);
        }
    }

}

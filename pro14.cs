using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpVS
{
    internal class pro14
    {

       public class student
        {
            public string name { get; set ; }
            public string place { get; set; }
            // making default constructor 
            public student()
            {

                name = "hassan";
                place = "pcr";
            }
        }
        public class student2
        {
            public string name { get; set; }
            public string place { get; set; }
            private student2()
            {
                name = "hassana";
                place = "abatobad";
            }
            public static student2 Create()
            {
                return new student2();
            }
        }
        //static constructor 
        public static class student6
        {
            public static string name;
            public static string place;
            static student6()
            {
                name = "hassan";
                place = "pcr";
            }
        }

        public static void Run()
        {
            student student1 = new student();
            Console.WriteLine(student1.name);
            Console.WriteLine(student1.place);
            student2 student3 = student2.Create();
            Console.WriteLine("{0} , {1} ", student6.name, student6.place);


        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpVS
{
    internal class pro15
    {
       abstract public class father
        {
            public string name { get; set; }
            public string place { get; set; }

            public father(string name, string place)
            {
                this.name = name;
                this.place = place;
            }
            public virtual void displayinfo()
                // virtual method : child class chahe to override kar sakti hain
            {
                Console.WriteLine("father name is : " + name);
                Console.WriteLine("father place is : " + place);
            }

        }
        public class son : father
        {
            public string brothername { get; set; }
            public son(string name, string place) : base(name , place)
            {
                brothername = brothername;
            }
            public override void displayinfo()
            {
                // override method : child class mein lazmi override karna hai
                base.displayinfo();
                Console.WriteLine("son name is : " + brothername);
            }
          
        }
        public static void Run()
        {
            son sa = new son("hassan", "pcr");
            sa.brothername = "ahmed";
            sa.displayinfo();
 
        }
    }
}


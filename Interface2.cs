using System;
namespace CsharpVS
{
    public interface employeinfo
    {
        void employeinfo1();
    }
    public interface employesalery
    {
        void employesalery1();
    }
    public class employe : employeinfo , employesalery
{
    public string name { get; set; }
    public string place { get; set; }
    public int salery { get; set; }
    public void employeinfo1()
    {
        Console.WriteLine("employe name is : " + name);
        Console.WriteLine("employe place is : " + place);
    }
    public void employesalery1()
    {
        Console.WriteLine("employe salery is : " + salery);
    }
}


    public interface Interface2
    {
        public static void Run()
        {
            employe emp = new employe();
            emp.name = "ali";
            emp.place = "pcr";
            emp.salery = 50000;
            emp.employeinfo1();
            emp.employesalery1();
        }

    }
}

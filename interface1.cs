using System;
public interface studentinfo
{
    string name { get; set; }
    string place { get; set; }

}

public abstract class student : studentinfo
{
    public string name { get; set; } 
    public string place { get; set; } 
    public abstract string where();
}
public class student2 : student
{
    public override string where()
    {
        Console.WriteLine("student name is  " + name);
        Console.WriteLine("student place is  " + place);
        return "";
    }
    public void graduatuon()
    { 
        Console.WriteLine("student is graduated from : " + place);
    }
}
namespace CsharpVS
{
    class interface1
    {

        public static void Run()
        {
            student2 stud = new student2();
            // ERROR: Object initializer syntax requires properties to be set like this
            stud.name = "ali abbas";
            stud.place = "abotobad";

            student2 study = new student2();
            // ERROR: Object initializer syntax requires properties to be set like this
            study.name = "hassan abbas";
            study.place = "murree uni ";

            study.graduatuon();
            Console.WriteLine(study.where());
            Console.WriteLine(stud.where());
        }

    }

}



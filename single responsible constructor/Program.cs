using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace single_responsible_constructor
{
    class Student
    {
        int sid;
        string sname;
        int age;
        public Student()
        {
            sid= 1;
            sname = "Ramu";
            age = 22;
            Console.WriteLine("values are assigned");
        }
        public void display()
        {
            Console.WriteLine("Student id is :" + sid);
            Console.WriteLine("Student name is :" + sname);
            Console.WriteLine("Student age is :" + age);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student.display();
        }
        // constructors ,class should be do only one duty .
        // but those are doing multiple duties also but burdenin future ,
        // because if we do any changes in the class entire program will be changed then 
        // checking also hard .
    }
}

// See https://aka.ms/new-console-template for more information
using Homework21_Presko;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


class Program
{
    static void Main()
    {
        Course course1 = new Course("C# Programming", 10, true);
        Course course2 = new Course("Java Programming", 5, false);

        Console.WriteLine(course1.Enroll(3)); // true
        Console.WriteLine(course1.Enroll(8)); // false
        Console.WriteLine(course2.Enroll(1)); // false

        Console.WriteLine("\nCourse information:");

        course1.PrintInfo();
        course2.PrintInfo();
    }
}
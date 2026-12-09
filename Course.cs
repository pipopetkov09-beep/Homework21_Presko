using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework21_Presko
{
    internal class Course
    {
        public string Name { get; set; }
        public int FreePlaces { get; set; }
        public bool IsActive { get; set; }

        public Course(string name, int freePlaces, bool isActive)
        {
            Name = name;
            FreePlaces = freePlaces;
            IsActive = isActive;
        }

        public bool Enroll(int students)
        {
            if (IsActive && students > 0 && students <= FreePlaces)
            {
                FreePlaces -= students;
                return true;
            }

            return false;
        }

        
        public void PrintInfo()
        {
            Console.WriteLine($"Course: {Name}");
            Console.WriteLine($"Free places: {FreePlaces}");
            Console.WriteLine($"Is active: {IsActive}");
            Console.WriteLine();
        }
    }
}

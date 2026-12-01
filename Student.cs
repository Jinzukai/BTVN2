using System;
using System.Collections.Generic;
using System.Text;

namespace BTVN2
{
    internal class Student
    {
        public int Id { get; set; }

        public string Name { get; set; }
        
        public int Age { get; set; }

        public virtual void Printinfo()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Age: {Age}");
        }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Age: {Age}";
        }
    }
}

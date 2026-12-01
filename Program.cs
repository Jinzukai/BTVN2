using System;
using System.Collections.Generic;
using System.Linq;

namespace BaiTapLinq
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;



            List<Student> students = new List<Student>()
            {
                new Student { Id = 1, Name = "Alice", Age = 16 },
                new Student { Id = 2, Name = "mike", Age = 14 },
                new Student { Id = 3, Name = "Brian", Age = 18 },
                new Student { Id = 4, Name = "jenny", Age = 15 },
                new Student { Id = 5, Name = "mixi", Age = 19 }
            };

            Console.WriteLine("a. DSHS:");
            foreach (var s in students)
            {
                Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
            }



            Console.WriteLine("\nb. HS co tuoi tu 15 - 18:");
            var tuoi15Den18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in tuoi15Den18)
            {
                Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
            }



            Console.WriteLine("\nc. HS co tne bat dau bang chu \"A\":");
            var tenBatDauA = students.Where(s => s.Name.StartsWith("A"));
            foreach (var s in tenBatDauA)
            {
                Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
            }



            int tongTuoi = students.Sum(s => s.Age);
            Console.WriteLine($"\nd. Tong tuoi cac sv: {tongTuoi}");



            Console.WriteLine("\ne. HS tuoi cao nhat:");
            int maxTuoi = students.Max(s => s.Age);
            var tuoiLonNhat = students.Where(s => s.Age == maxTuoi);
            foreach (var s in tuoiLonNhat)
            {
                Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
            }



            Console.WriteLine("\nf. Sắp xếp danh sach theo:");
            var sapXepTuoi = students.OrderBy(s => s.Age);
            foreach (var s in sapXepTuoi)
            {
                Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
            }
        }
    }
}
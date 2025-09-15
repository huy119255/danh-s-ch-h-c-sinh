using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagement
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
            // Tạo danh sách học sinh
            List<Student> students = new List<Student>()
            {
                new Student(){ Id = 1, Name = "An", Age = 16 },
                new Student(){ Id = 2, Name = "Binh", Age = 15 },
                new Student(){ Id = 3, Name = "Cuong", Age = 18 },
                new Student(){ Id = 4, Name = "Anh", Age = 17 },
                new Student(){ Id = 5, Name = "Dung", Age = 14 },
            };

            // a. In toàn bộ danh sách học sinh
            Console.WriteLine("Danh sach toan bo hoc sinh:");
            foreach (var s in students)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // b. Học sinh có tuổi từ 15 đến 18
            Console.WriteLine("\nHoc sinh co tuoi tu 15 đen 18:");
            var ageRange = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in ageRange)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // c. Học sinh có tên bắt đầu bằng chữ 'A'
            Console.WriteLine("\nHoc sinh co ten bat đau bang chu 'A':");
            var nameA = students.Where(s => s.Name.StartsWith("A"));
            foreach (var s in nameA)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // d. Tổng tuổi các học sinh
            var totalAge = students.Sum(s => s.Age);
            Console.WriteLine($"\nTong tuoi cua tat ca hoc sinh: {totalAge}");

            // e. Học sinh có tuổi lớn nhất
            var maxAge = students.Max(s => s.Age);
            var oldest = students.Where(s => s.Age == maxAge);
            Console.WriteLine("\nHoc sinh co tuoi lon nhat:");
            foreach (var s in oldest)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // f. Sắp xếp học sinh theo tuổi tăng dần
            Console.WriteLine("\nDanh sach hoc sinh sau khi sap xep theo tuoi tang dan:");
            var sorted = students.OrderBy(s => s.Age);
            foreach (var s in sorted)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            Console.ReadKey();
        }
    }
}

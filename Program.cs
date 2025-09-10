using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyHocSinhLINQ
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Age: {Age}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Tạo danh sách học sinh
            List<Student> students = new List<Student>()
            {
                new Student { Id = 1, Name = "An", Age = 16 },
                new Student { Id = 2, Name = "Bình", Age = 18 },
                new Student { Id = 3, Name = "Anh", Age = 14 },
                new Student { Id = 4, Name = "Châu", Age = 19 },
                new Student { Id = 5, Name = "Hà", Age = 17 }
            };

            // a. In danh sách toàn bộ học sinh
            Console.WriteLine("Danh sách học sinh:");
            students.ForEach(s => Console.WriteLine(s));

            // b. Học sinh có tuổi từ 15 đến 18
            var tuoi1518 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            Console.WriteLine("\nHọc sinh có tuổi từ 15 đến 18:");
            foreach (var s in tuoi1518) Console.WriteLine(s);

            // c. Học sinh có tên bắt đầu bằng chữ 'A'
            var tenA = students.Where(s => s.Name.StartsWith("A"));
            Console.WriteLine("\nHọc sinh có tên bắt đầu bằng chữ A:");
            foreach (var s in tenA) Console.WriteLine(s);

            // d. Tổng tuổi của tất cả học sinh
            var tongTuoi = students.Sum(s => s.Age);
            Console.WriteLine($"\nTổng tuổi của tất cả học sinh: {tongTuoi}");

            // e. Học sinh có tuổi lớn nhất
            var maxAge = students.Max(s => s.Age);
            var hsLonNhat = students.Where(s => s.Age == maxAge);
            Console.WriteLine("\nHọc sinh có tuổi lớn nhất:");
            foreach (var s in hsLonNhat) Console.WriteLine(s);

            // f. Sắp xếp danh sách theo tuổi tăng dần
            var sapXep = students.OrderBy(s => s.Age);
            Console.WriteLine("\nDanh sách học sinh sau khi sắp xếp theo tuổi tăng dần:");
            foreach (var s in sapXep) Console.WriteLine(s);

            Console.ReadKey();
        }
    }
}

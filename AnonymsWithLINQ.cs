//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Linq;

//namespace ConsoleAppASPDOTNET
//{
//    class Student
//    {
//        public string Name { get; set; }// dto 
//        public string Course { get; set; }
//    }
//     class AnonymsWithLINQ
//    {
//        static void Main()
//        {
//            var students = new List<Student>
//            {
//                new Student { Name = "Chelsi", Course = "C#" },
//                new Student { Name = "Urvi", Course = "Java" },
//                new Student { Name = "Samarr", Course = "Python" }
//            };

//            var result = students.Select(s=> new
//            {
//                s.Name,
//                s.Course
//            });

//            foreach(var item in result)
//            {
//                Console.WriteLine(item.Name  +"  "+ item.Course );
//            }


//        }
//    }
//}

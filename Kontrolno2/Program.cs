using System;
using System.Collections.Generic;
using System.Text;

namespace Kontrolno2
{
    internal class Program
    {
        public static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            List<Student> students = new List<Student>();

            for(int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Въвеждане на студент №{i + 1}");
                Student student = ReadStudent();
                students.Add(student);
            }

            while (true)
            {
                Console.WriteLine("\n1. Добавяне на студент");
                Console.WriteLine("2. Извеждане на всички студенти");
                Console.WriteLine("3. Изчисляване на статистика");
                Console.WriteLine("4. Търсене на студент");
                Console.WriteLine("5. Изход");
                Console.Write("Избор: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        students.Add(ReadStudent());
                        break;

                    case "2":
                        SortStudents(students);
                        foreach (Student student in students)
                        {
                            PrintStudent(student);
                        }
                        break;

                    case "3":
                        ShowStatistics(students);
                        break;

                    case "4":
                        SearchStudent(students);
                        break;

                    case "5":
                    case null:
                        return;

                    default:
                        Console.WriteLine("Избери число от 1 до 5.");
                        break;
                }
            }


        }

        static Student ReadStudent()
        {
            Console.WriteLine("Факултетен номер: ");
            int number;

            while(!int.TryParse(Console.ReadLine(),out number))
            {
                Console.Write("Невалиден факултетен номер. Въведи отново: ");
            }

            Console.Write("Име: ");
            string name = Console.ReadLine();

            if(name == null)
            {
                name = "";
            }

            Console.Write("Брой оценки: ");
            int count = Convert.ToInt32(Console.ReadLine());

            while(count < 1)
            {
                Console.Write("Броят трябва да е поне 1. Въведи отново: ");
            }
            
            
             int[] grades = new int[count];

            for (int i = 0; i < grades.Length; i++)
            {
                Console.Write($"Оценка №{i + 1}(от 2 до 6): ");

                int grade;
                while (!int.TryParse(Console.ReadLine(), out grade) || grade < 2 || grade > 6)
                {
                    Console.Write("Невалидна оценка. Въведи цяло число от 2 до 6: ");
               
                }

                grades[i] = grade;
            }

            StudentAnalyzer.NormalizeGrades(ref grades);
            return new Student(number, name, grades);

        }

        static void PrintStudent(Student student)
        {
            Console.WriteLine(
                $"ФН: {student.FacultyNumber}, име: {student.Name}, " +
                $"среден успех: {student.AverageGrade:F2}");
        }

        static void SortStudents(List<Student> students)
        {
            for (int i = 0; i < students.Count - 1; i++)
            {
                for (int j = i + 1; j < students.Count; j++)
                {
                    if (students[j].FacultyNumber < students[i].FacultyNumber)
                    {
                        Student temp = students[i];
                        students[i] = students[j];
                        students[j] = temp;
                    }
                }
            }
        }

        static void SearchStudent(List<Student> students)
        {
            Console.Write("Въведи факултетен номер: ");
            int number = Convert.ToInt32(Console.ReadLine());

            foreach (Student student in students)
            {
                if (student.FacultyNumber == number)
                {
                    PrintStudent(student);
                    return;
                }
            }

            Console.WriteLine("Няма студент с този номер.");
        }

        static void ShowStatistics(List<Student> students)
        {
            Student best = students[0];
            bool hasAboveFive = false;

            Console.WriteLine("Студенти със среден успех над 5.00:");

            foreach (Student student in students)
            {
                if (student.AverageGrade > 5)
                {
                    PrintStudent(student);
                    hasAboveFive = true;
                }

                if (student.AverageGrade > best.AverageGrade)
                {
                    best = student;
                }
            }

            if (!hasAboveFive)
            {
                Console.WriteLine("Няма.");
            }

            Console.WriteLine("Студент с най-висок среден успех:");
            PrintStudent(best);

            Console.WriteLine("Минимална и максимална оценка за всеки студент:");

            foreach (Student student in students)
            {
                int min;
                int max;
                StudentAnalyzer.GetStatistics(student.Grades, out min, out max);
                Console.WriteLine($"{student.Name}: минимум {min}, максимум {max}");
            }
        }
    }
}

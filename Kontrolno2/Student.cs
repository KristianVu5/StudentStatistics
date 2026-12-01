using System;
using System.Collections.Generic;
using System.Text;

namespace Kontrolno2
{
    public class Student
    {
        public int FacultyNumber { get;}
        public string Name { get; }
        public int[] Grades { get; }

        public double AverageGrade
        {
            get
            {
                return StudentAnalyzer.CalculateAverage(Grades);
            }
        }


        public Student(int facultyNumber, string name, int[] grades)
        {
            FacultyNumber = facultyNumber;
            Name = name;
            Grades = grades;
        }



    }
}

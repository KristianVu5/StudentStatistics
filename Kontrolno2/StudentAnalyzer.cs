using System;
using System.Collections.Generic;
using System.Text;

namespace Kontrolno2
{
    public static class StudentAnalyzer
    {
        public static double CalculateAverageGrade(int[] grades)
        {
            if ((grades.Length == 0))
            {
                return 0;
            }

            double sum = 0;

            foreach (var grade in grades)
            {
                sum += grade;
            }

            return sum / grades.Length;
        }

        public static double CalculateAverageGrade(double[] grades)
        {
           if(grades.Length == 0)
            {
                return 0;
            }

            double sum = 0;

            foreach (var grade in grades)
            {
                sum += grade;
            }

            return sum / grades.Length;

        }

        public static void GetStatistics(int[] grades, out int min, out int max)
        {
            if(grades.Length == 0)
            {
                min = 0;
                max = 0;
                return;
            }

            min = grades[0];
            max = grades[0];

            foreach(int grade in grades)
            {
                if(grade < min)
                {
                    min = grade;
                }

                if(grade > max)
                {
                    max = grade;
                }

            }
        }

        public static void NormalizeGrades(ref int[] grades)
        {
            for(int i = 0; i < grades.Length; i++)
            {
                if (grades[i] < 2 || grades[i] > 6)
                {
                    grades[i] = 0;
                }
            }
        }

        public static double CalculateAverage(params int[] grades)
        {
            if(grades.Length == 0)
            {
                return 0;
            }

            double sum = 0;

            foreach(var grade in grades)
            {
                sum += grade;
            }

            return sum / grades.Length;
        }
    }
}

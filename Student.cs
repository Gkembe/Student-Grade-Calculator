using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeCalculator
{
    public class Student
    {
        //my property 

        public  int StudentId { get; set; }
        public  string FirstName { get; set; }  
        public string LastName { get; set; }
        public  string Email { get; set; }

        public string FullName => $"{StudentId} {FirstName} {LastName}";
        public List<Quizz> Quizzes { get; set; } = new List<Quizz>();

        public void AddQuizzes(Quizz q)
        {


            Quizzes.Add(q);


        }

        public double CalculateTheAverage()
        {
            if (Quizzes.Count == 0) return 0;

            double sum = 0;

            for (int i = 0; i < Quizzes.Count; i++)
            {


                sum += Quizzes[i].NumberOfCorrect / Quizzes[i].NumberOfQuestions * 100;


            }
            return sum / Quizzes.Count;


        }
        //My validation for the Grade of each points. 

        public string CalculateLetterGrade()
        {
            double average = CalculateTheAverage();


            if (average >= 90)
            {
                return "A";
            }
            if (average >= 80)
            {
                return "B";
            }
            if (average >= 70)
            {
                return "C";
            }
            if (average >= 60)
            {
                return "D";
            }

            return "F";
        }

        public override string ToString()
        {
         
            
            return StudentId + " " + FirstName + " " + LastName;
        }



    }
}

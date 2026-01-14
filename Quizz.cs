using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeCalculator
{
    public class Quizz
    {
        public int StudentId;

        public int NumberOfCorrect;

        public int NumberOfQuestions;

        public int QuizzesNumber;


        public override string ToString()
        {
            return "Id " + StudentId + " Quizz " + QuizzesNumber +
                   " | Number of Questions " + NumberOfQuestions +
                   " | Number of Correct " + NumberOfCorrect;
        }

    }
}

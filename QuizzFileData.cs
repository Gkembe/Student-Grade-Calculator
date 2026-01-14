using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace StudentGradeCalculator
{
    public static class QuizzFileData
    {
        public static List<Quizz> GetTheQuizzes(string thePart)
        {

            List<Quizz> quizzes = new List<Quizz>();



            string[] line = File.ReadAllLines(thePart);

            for (int i = 0; i < line.Length; i++)
            {


                string[] partes = line[i].Split(',');


                Quizz quizz = new Quizz();

                quizz.StudentId = int.Parse(partes[0]);


                quizz.QuizzesNumber = int.Parse(partes[1]);


                quizz.NumberOfQuestions = int.Parse(partes[2]);


                quizz.NumberOfCorrect = int.Parse(partes[3]);


                quizzes.Add(quizz);



            }

            return quizzes;
        }
    }
}

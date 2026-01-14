using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace StudentGradeCalculator
{
    public static class StudentFileData
    {
        public static List<Student> GetTheStudent(string thePart)
        {
            List<Student> students = new List<Student>();

            string[] line = File.ReadAllLines(thePart);

            for (int i = 0; i < line.Length; i++) {

                string[] partes = line[i].Split(',');

                Student stud = new Student();

                stud.StudentId = int.Parse(partes[0]);

                stud.FirstName = partes[1];

                stud.LastName = partes[2];

                stud.Email = partes[3];

                students.Add(stud);



        
            }
            return students;
        }
    }
}

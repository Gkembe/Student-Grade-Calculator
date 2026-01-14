using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeCalculator
{
    public static class DatabaseDA
    {
        public static void UploadAllStudents(List<Student> students, string instructor)
        {
            //my connection with SQLite 
            
            SQLiteConnection conn = new SQLiteConnection("Data Source=SchoolData.db");


            conn.Open();

          // Here are my SQL code that create a table CourseInfo if it not exist. 

            string create = @"CREATE TABLE IF NOT EXISTS CourseInfo (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Instructor TEXT,
            StudId INTEGER,
            FirstName TEXT,
            LastName TEXT,
            Score REAL,
            Grade TEXT)";

            //create my SQL object


            SQLiteCommand cmd = new SQLiteCommand(create, conn);

            cmd.ExecuteNonQuery();

           
            for (int i = 0; i < students.Count; i++)
            {
                Student stu = students[i];

                SQLiteCommand insert = new SQLiteCommand(conn);


            //iNSERT THE INformation to the Table CourseInfo

                insert.CommandText = "INSERT INTO CourseInfo (Instructor, StudId, FirstName, LastName, Score, Grade) " +
                                     "VALUES (@Instructor, @StudId, @FirstName, @LastName, @Score, @Grade)";


                insert.Parameters.AddWithValue("@Instructor", instructor);

                insert.Parameters.AddWithValue("@StudId", stu.StudentId);

                insert.Parameters.AddWithValue("@FirstName", stu.FirstName);

                insert.Parameters.AddWithValue("@LastName", stu.LastName);

                insert.Parameters.AddWithValue("@Score", stu.CalculateTheAverage());

                insert.Parameters.AddWithValue("@Grade", stu.CalculateLetterGrade());

                insert.ExecuteNonQuery();
            }

           
            conn.Close();
        }
    }
}

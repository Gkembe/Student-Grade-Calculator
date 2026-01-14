/*Gedeon Kembe
 * 5/11/2025
 * Desc: This app will upload the list of questions of each student and upload his questions and scores. 
 * 
 */

namespace StudentGradeCalculator
{
    public partial class Form1 : Form


    {
        List<Student> students = new List<Student>();

        public Form1()
        {
            InitializeComponent();
        }

        //my btnGetStudent even 
        private void btnGetStudents_Click(object sender, EventArgs e)
        {
            students = StudentFileData.GetTheStudent("Students.txt");


            
                lstStudents.DataSource = null;
                lstStudents.DataSource = students;
                lstStudents.DisplayMember = "FullName";

            
        }

        //my btnGetQuizzes even 
        private void btnGetQuizzes_Click(object sender, EventArgs e)
        {
            List<Quizz> quizzs = QuizzFileData.GetTheQuizzes("StuQuizzes.txt");

            for (int i = 0; i < quizzs.Count; i++)


            {
                Quizz quizz = quizzs[i];



                for (int d = 0; d < students.Count; d++)

                {

                    if (students[d].StudentId == quizz.StudentId)
                    {
                        students[d].AddQuizzes(quizz);

                    }


                }
            }

            MessageBox.Show("Quizz are loaded and added to students \nPlease click the name of student to see the result", "Success");
        }

        //I connect this methode to the even of lstStudent

        private void lstStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            Student sel = (Student)lstStudents.SelectedItem;

            if (sel != null)

            {
                lstQuizzes.Items.Clear();





                foreach (Quizz q in sel.Quizzes)
                {
                   
        // print to the listQuizzes
                    
                    lstQuizzes.Items.Add($"Id {q.StudentId} Quiz {q.QuizzesNumber} Questions {q.NumberOfQuestions} Number Correct {q.NumberOfCorrect}");
                }

         
        //Print my Average and Course Grade to the listBoxes


                lstQuizzes.Items.Add("Average Score: " + sel.CalculateTheAverage().ToString("F3"));


                lstQuizzes.Items.Add("Course Grade: " + sel.CalculateLetterGrade());


            }
        }

        private void btnUploadToSql_Click(object sender, EventArgs e)
        {
            DatabaseDA.UploadAllStudents(students, "Gedeon"); 


            MessageBox.Show("Upload complete!", "Complete");
        }
    }
}

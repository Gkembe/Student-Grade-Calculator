namespace StudentGradeCalculator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstStudents = new ListBox();
            label1 = new Label();
            lstQuizzes = new ListBox();
            btnGetStudents = new Button();
            btnGetQuizzes = new Button();
            btnUploadToSql = new Button();
            lblQuizzForSelect = new Label();
            SuspendLayout();
            // 
            // lstStudents
            // 
            lstStudents.FormattingEnabled = true;
            lstStudents.Location = new Point(73, 86);
            lstStudents.Name = "lstStudents";
            lstStudents.Size = new Size(364, 580);
            lstStudents.TabIndex = 0;
            lstStudents.SelectedIndexChanged += lstStudents_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(75, 29);
            label1.Name = "label1";
            label1.Size = new Size(107, 32);
            label1.TabIndex = 1;
            label1.Text = "Students";
            // 
            // lstQuizzes
            // 
            lstQuizzes.FormattingEnabled = true;
            lstQuizzes.Location = new Point(562, 293);
            lstQuizzes.Name = "lstQuizzes";
            lstQuizzes.Size = new Size(655, 324);
            lstQuizzes.TabIndex = 2;
            // 
            // btnGetStudents
            // 
            btnGetStudents.Location = new Point(733, 41);
            btnGetStudents.Name = "btnGetStudents";
            btnGetStudents.Size = new Size(561, 46);
            btnGetStudents.TabIndex = 3;
            btnGetStudents.Text = "Get Students from Students.txt";
            btnGetStudents.UseVisualStyleBackColor = true;
            btnGetStudents.Click += btnGetStudents_Click;
            // 
            // btnGetQuizzes
            // 
            btnGetQuizzes.Location = new Point(733, 138);
            btnGetQuizzes.Name = "btnGetQuizzes";
            btnGetQuizzes.Size = new Size(561, 46);
            btnGetQuizzes.TabIndex = 4;
            btnGetQuizzes.Text = "Load Quizzes from StuQuizzes.txt";
            btnGetQuizzes.UseVisualStyleBackColor = true;
            btnGetQuizzes.Click += btnGetQuizzes_Click;
            // 
            // btnUploadToSql
            // 
            btnUploadToSql.Location = new Point(918, 652);
            btnUploadToSql.Name = "btnUploadToSql";
            btnUploadToSql.Size = new Size(328, 46);
            btnUploadToSql.TabIndex = 5;
            btnUploadToSql.Text = "Upload Scores to SQL";
            btnUploadToSql.UseVisualStyleBackColor = true;
            btnUploadToSql.Click += btnUploadToSql_Click;
            // 
            // lblQuizzForSelect
            // 
            lblQuizzForSelect.AutoSize = true;
            lblQuizzForSelect.Location = new Point(562, 227);
            lblQuizzForSelect.Name = "lblQuizzForSelect";
            lblQuizzForSelect.Size = new Size(319, 32);
            lblQuizzForSelect.TabIndex = 6;
            lblQuizzForSelect.Text = "Quizzes for selected Student";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1340, 769);
            Controls.Add(lblQuizzForSelect);
            Controls.Add(btnUploadToSql);
            Controls.Add(btnGetQuizzes);
            Controls.Add(btnGetStudents);
            Controls.Add(lstQuizzes);
            Controls.Add(label1);
            Controls.Add(lstStudents);
            Name = "Form1";
            Text = "Student Grade Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstStudents;
        private Label label1;
        private ListBox lstQuizzes;
        private Button btnGetStudents;
        private Button btnGetQuizzes;
        private Button btnUploadToSql;
        private Label lblQuizzForSelect;
    }
}

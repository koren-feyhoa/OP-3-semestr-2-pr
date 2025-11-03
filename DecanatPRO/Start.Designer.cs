namespace DecanatPRO
{
    partial class Start
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.addNewStudent = new System.Windows.Forms.Button();
            this.listAllStudents = new System.Windows.Forms.Button();
            this.showGistogramma = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label1.Location = new System.Drawing.Point(149, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(944, 378);
            this.label1.TabIndex = 0;
            this.label1.Text = "Добро пожаловать в Деканат ПРО!";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // addNewStudent
            // 
            this.addNewStudent.Location = new System.Drawing.Point(229, 536);
            this.addNewStudent.Name = "addNewStudent";
            this.addNewStudent.Size = new System.Drawing.Size(218, 97);
            this.addNewStudent.TabIndex = 1;
            this.addNewStudent.Text = "Добавить нового студента";
            this.addNewStudent.UseVisualStyleBackColor = true;
            this.addNewStudent.Click += new System.EventHandler(this.addNewStudent_Click);
            // 
            // listAllStudents
            // 
            this.listAllStudents.Location = new System.Drawing.Point(529, 536);
            this.listAllStudents.Name = "listAllStudents";
            this.listAllStudents.Size = new System.Drawing.Size(226, 97);
            this.listAllStudents.TabIndex = 2;
            this.listAllStudents.Text = "Вывести весь список студентов";
            this.listAllStudents.UseVisualStyleBackColor = true;
            this.listAllStudents.Click += new System.EventHandler(this.listAllStudents_Click);
            // 
            // showGistogramma
            // 
            this.showGistogramma.Location = new System.Drawing.Point(844, 536);
            this.showGistogramma.Name = "showGistogramma";
            this.showGistogramma.Size = new System.Drawing.Size(240, 97);
            this.showGistogramma.TabIndex = 3;
            this.showGistogramma.Text = "Вывести гистограмму";
            this.showGistogramma.UseVisualStyleBackColor = true;
            this.showGistogramma.Click += new System.EventHandler(this.showGistogramma_Click);
            // 
            // Start
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1387, 1034);
            this.Controls.Add(this.showGistogramma);
            this.Controls.Add(this.listAllStudents);
            this.Controls.Add(this.addNewStudent);
            this.Controls.Add(this.label1);
            this.Name = "Start";
            this.Text = "DecanatPro";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button addNewStudent;
        private System.Windows.Forms.Button listAllStudents;
        private System.Windows.Forms.Button showGistogramma;
    }
}
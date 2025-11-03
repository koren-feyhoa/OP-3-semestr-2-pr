namespace DecanatPRO
{
    partial class AddNewStudentForm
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
            this.NameAddStudentTextBox = new System.Windows.Forms.TextBox();
            this.SpecialityAddStudentTextBox = new System.Windows.Forms.TextBox();
            this.GroupAddStudentTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.saveAddStudentButton = new System.Windows.Forms.Button();
            this.cleanAddStudentButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // NameAddStudentTextBox
            // 
            this.NameAddStudentTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.NameAddStudentTextBox.Location = new System.Drawing.Point(383, 173);
            this.NameAddStudentTextBox.Name = "NameAddStudentTextBox";
            this.NameAddStudentTextBox.Size = new System.Drawing.Size(412, 41);
            this.NameAddStudentTextBox.TabIndex = 0;
            // 
            // SpecialityAddStudentTextBox
            // 
            this.SpecialityAddStudentTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SpecialityAddStudentTextBox.Location = new System.Drawing.Point(383, 365);
            this.SpecialityAddStudentTextBox.Name = "SpecialityAddStudentTextBox";
            this.SpecialityAddStudentTextBox.Size = new System.Drawing.Size(412, 41);
            this.SpecialityAddStudentTextBox.TabIndex = 1;
            // 
            // GroupAddStudentTextBox
            // 
            this.GroupAddStudentTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.GroupAddStudentTextBox.Location = new System.Drawing.Point(383, 584);
            this.GroupAddStudentTextBox.Name = "GroupAddStudentTextBox";
            this.GroupAddStudentTextBox.Size = new System.Drawing.Size(412, 41);
            this.GroupAddStudentTextBox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(154, 166);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 46);
            this.label1.TabIndex = 3;
            this.label1.Text = "ФИО";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(56, 351);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(311, 46);
            this.label2.TabIndex = 4;
            this.label2.Text = "Специальность";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(63, 577);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(289, 46);
            this.label3.TabIndex = 5;
            this.label3.Text = "Номер группы";
            // 
            // saveAddStudentButton
            // 
            this.saveAddStudentButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.saveAddStudentButton.Location = new System.Drawing.Point(909, 230);
            this.saveAddStudentButton.Name = "saveAddStudentButton";
            this.saveAddStudentButton.Size = new System.Drawing.Size(279, 105);
            this.saveAddStudentButton.TabIndex = 6;
            this.saveAddStudentButton.Text = "Сохранить";
            this.saveAddStudentButton.UseVisualStyleBackColor = true;
            this.saveAddStudentButton.Click += new System.EventHandler(this.saveAddStudentButton_Click);
            // 
            // cleanAddStudentButton
            // 
            this.cleanAddStudentButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cleanAddStudentButton.Location = new System.Drawing.Point(909, 425);
            this.cleanAddStudentButton.Name = "cleanAddStudentButton";
            this.cleanAddStudentButton.Size = new System.Drawing.Size(279, 115);
            this.cleanAddStudentButton.TabIndex = 7;
            this.cleanAddStudentButton.Text = "Очистить поля";
            this.cleanAddStudentButton.UseVisualStyleBackColor = true;
            this.cleanAddStudentButton.Click += new System.EventHandler(this.cleanAddStudentButton_Click);
            // 
            // AddNewStudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1248, 790);
            this.Controls.Add(this.cleanAddStudentButton);
            this.Controls.Add(this.saveAddStudentButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GroupAddStudentTextBox);
            this.Controls.Add(this.SpecialityAddStudentTextBox);
            this.Controls.Add(this.NameAddStudentTextBox);
            this.Name = "AddNewStudentForm";
            this.Text = "Decanat Pro добавление нового студента";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox NameAddStudentTextBox;
        private System.Windows.Forms.TextBox SpecialityAddStudentTextBox;
        private System.Windows.Forms.TextBox GroupAddStudentTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button saveAddStudentButton;
        private System.Windows.Forms.Button cleanAddStudentButton;
    }
}
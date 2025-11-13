namespace DecanatPRO
{
    partial class Form1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.NameAddStudentTextBox = new System.Windows.Forms.TextBox();
            this.SpecialityAddStudentTextBox = new System.Windows.Forms.TextBox();
            this.GroupAddStudentTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button_Save = new System.Windows.Forms.Button();
            this.button_CleanForm = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.listViewStudents = new System.Windows.Forms.ListView();
            this.button_Delete = new System.Windows.Forms.Button();
            this.button_Update = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // NameAddStudentTextBox
            // 
            this.NameAddStudentTextBox.Location = new System.Drawing.Point(898, 144);
            this.NameAddStudentTextBox.Name = "NameAddStudentTextBox";
            this.NameAddStudentTextBox.Size = new System.Drawing.Size(364, 31);
            this.NameAddStudentTextBox.TabIndex = 0;
            // 
            // SpecialityAddStudentTextBox
            // 
            this.SpecialityAddStudentTextBox.Location = new System.Drawing.Point(898, 290);
            this.SpecialityAddStudentTextBox.Name = "SpecialityAddStudentTextBox";
            this.SpecialityAddStudentTextBox.Size = new System.Drawing.Size(364, 31);
            this.SpecialityAddStudentTextBox.TabIndex = 1;
            // 
            // GroupAddStudentTextBox
            // 
            this.GroupAddStudentTextBox.Location = new System.Drawing.Point(898, 460);
            this.GroupAddStudentTextBox.Name = "GroupAddStudentTextBox";
            this.GroupAddStudentTextBox.Size = new System.Drawing.Size(364, 31);
            this.GroupAddStudentTextBox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(893, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "ФИО";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(893, 212);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(166, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Специальность";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(893, 387);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "Группа";
            // 
            // button_Save
            // 
            this.button_Save.Location = new System.Drawing.Point(898, 557);
            this.button_Save.Name = "button_Save";
            this.button_Save.Size = new System.Drawing.Size(146, 69);
            this.button_Save.TabIndex = 6;
            this.button_Save.Text = "Сохранить";
            this.button_Save.UseVisualStyleBackColor = true;
            this.button_Save.Click += new System.EventHandler(this.button_Save_Click);
            // 
            // button_CleanForm
            // 
            this.button_CleanForm.Location = new System.Drawing.Point(1096, 557);
            this.button_CleanForm.Name = "button_CleanForm";
            this.button_CleanForm.Size = new System.Drawing.Size(166, 69);
            this.button_CleanForm.TabIndex = 7;
            this.button_CleanForm.Text = "Очистить форму";
            this.button_CleanForm.UseVisualStyleBackColor = true;
            this.button_CleanForm.Click += new System.EventHandler(this.button_CleanForm_Click);
            // 
            // chart1
            // 
            chartArea2.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart1.Legends.Add(legend2);
            this.chart1.Location = new System.Drawing.Point(71, 71);
            this.chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chart1.Series.Add(series2);
            this.chart1.Size = new System.Drawing.Size(714, 292);
            this.chart1.TabIndex = 8;
            this.chart1.Text = "chart1";
            // 
            // listViewStudents
            // 
            this.listViewStudents.HideSelection = false;
            this.listViewStudents.Location = new System.Drawing.Point(64, 408);
            this.listViewStudents.Name = "listViewStudents";
            this.listViewStudents.Size = new System.Drawing.Size(720, 342);
            this.listViewStudents.TabIndex = 9;
            this.listViewStudents.UseCompatibleStateImageBehavior = false;
            // 
            // button_Delete
            // 
            this.button_Delete.Location = new System.Drawing.Point(64, 768);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(720, 69);
            this.button_Delete.TabIndex = 10;
            this.button_Delete.Text = "Удалить";
            this.button_Delete.UseVisualStyleBackColor = true;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // button_Update
            // 
            this.button_Update.Location = new System.Drawing.Point(898, 655);
            this.button_Update.Name = "button_Update";
            this.button_Update.Size = new System.Drawing.Size(364, 69);
            this.button_Update.TabIndex = 11;
            this.button_Update.Text = "Редактировать";
            this.button_Update.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1337, 894);
            this.Controls.Add(this.button_Update);
            this.Controls.Add(this.button_Delete);
            this.Controls.Add(this.listViewStudents);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.button_CleanForm);
            this.Controls.Add(this.button_Save);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GroupAddStudentTextBox);
            this.Controls.Add(this.SpecialityAddStudentTextBox);
            this.Controls.Add(this.NameAddStudentTextBox);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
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
        private System.Windows.Forms.Button button_Save;
        private System.Windows.Forms.Button button_CleanForm;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.ListView listViewStudents;
        private System.Windows.Forms.Button button_Delete;
        private System.Windows.Forms.Button button_Update;
    }
}
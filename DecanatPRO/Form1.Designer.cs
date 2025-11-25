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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.GroupAddStudentTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button_Save = new System.Windows.Forms.Button();
            this.button_CleanForm = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.listViewStudents = new System.Windows.Forms.ListView();
            this.button_Delete = new System.Windows.Forms.Button();
            this.button_Update = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.NameAddStudentTextBox = new System.Windows.Forms.TextBox();
            this.button_SaveUpdate = new System.Windows.Forms.Button();
            this.button_CancelUpdate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // GroupAddStudentTextBox
            // 
            this.GroupAddStudentTextBox.Location = new System.Drawing.Point(1320, 694);
            this.GroupAddStudentTextBox.Name = "GroupAddStudentTextBox";
            this.GroupAddStudentTextBox.Size = new System.Drawing.Size(529, 31);
            this.GroupAddStudentTextBox.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1315, 446);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(166, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Специальность";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1315, 621);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "Группа";
            // 
            // button_Save
            // 
            this.button_Save.Location = new System.Drawing.Point(1320, 790);
            this.button_Save.Name = "button_Save";
            this.button_Save.Size = new System.Drawing.Size(234, 69);
            this.button_Save.TabIndex = 6;
            this.button_Save.Text = "Сохранить";
            this.button_Save.UseVisualStyleBackColor = true;
            this.button_Save.Click += new System.EventHandler(this.button_Save_Click);
            // 
            // button_CleanForm
            // 
            this.button_CleanForm.Location = new System.Drawing.Point(1640, 790);
            this.button_CleanForm.Name = "button_CleanForm";
            this.button_CleanForm.Size = new System.Drawing.Size(208, 69);
            this.button_CleanForm.TabIndex = 7;
            this.button_CleanForm.Text = "Очистить форму";
            this.button_CleanForm.UseVisualStyleBackColor = true;
            this.button_CleanForm.Click += new System.EventHandler(this.button_CleanForm_Click);
            // 
            // chart1
            // 
            chartArea3.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chart1.Legends.Add(legend3);
            this.chart1.Location = new System.Drawing.Point(52, 80);
            this.chart1.Name = "chart1";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chart1.Series.Add(series3);
            this.chart1.Size = new System.Drawing.Size(1086, 510);
            this.chart1.TabIndex = 8;
            this.chart1.Text = "chart1";
            // 
            // listViewStudents
            // 
            this.listViewStudents.HideSelection = false;
            this.listViewStudents.Location = new System.Drawing.Point(52, 645);
            this.listViewStudents.Name = "listViewStudents";
            this.listViewStudents.Size = new System.Drawing.Size(1086, 389);
            this.listViewStudents.TabIndex = 9;
            this.listViewStudents.UseCompatibleStateImageBehavior = false;
            // 
            // button_Delete
            // 
            this.button_Delete.Location = new System.Drawing.Point(52, 1080);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(1086, 69);
            this.button_Delete.TabIndex = 10;
            this.button_Delete.Text = "Удалить";
            this.button_Delete.UseVisualStyleBackColor = true;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // button_Update
            // 
            this.button_Update.Location = new System.Drawing.Point(1320, 890);
            this.button_Update.Name = "button_Update";
            this.button_Update.Size = new System.Drawing.Size(529, 69);
            this.button_Update.TabIndex = 11;
            this.button_Update.Text = "Редактировать";
            this.button_Update.UseVisualStyleBackColor = true;
            this.button_Update.Click += new System.EventHandler(this.button_Update_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(1320, 532);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(528, 33);
            this.comboBox1.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1315, 237);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "ФИО";
            // 
            // NameAddStudentTextBox
            // 
            this.NameAddStudentTextBox.Location = new System.Drawing.Point(1320, 290);
            this.NameAddStudentTextBox.Name = "NameAddStudentTextBox";
            this.NameAddStudentTextBox.Size = new System.Drawing.Size(529, 31);
            this.NameAddStudentTextBox.TabIndex = 0;
            // 
            // button_SaveUpdate
            // 
            this.button_SaveUpdate.Location = new System.Drawing.Point(1320, 790);
            this.button_SaveUpdate.Name = "button_SaveUpdate";
            this.button_SaveUpdate.Size = new System.Drawing.Size(234, 69);
            this.button_SaveUpdate.TabIndex = 13;
            this.button_SaveUpdate.Text = "Сохранить изменения";
            this.button_SaveUpdate.UseVisualStyleBackColor = true;
            this.button_SaveUpdate.Click += new System.EventHandler(this.button_SaveUpdate_Click);
            // 
            // button_CancelUpdate
            // 
            this.button_CancelUpdate.Location = new System.Drawing.Point(1640, 790);
            this.button_CancelUpdate.Name = "button_CancelUpdate";
            this.button_CancelUpdate.Size = new System.Drawing.Size(209, 69);
            this.button_CancelUpdate.TabIndex = 14;
            this.button_CancelUpdate.Text = "Отменить изменения";
            this.button_CancelUpdate.UseVisualStyleBackColor = true;
            this.button_CancelUpdate.Click += new System.EventHandler(this.button_CancelUpdate_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1996, 1200);
            this.Controls.Add(this.button_CancelUpdate);
            this.Controls.Add(this.button_SaveUpdate);
            this.Controls.Add(this.comboBox1);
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
            this.Controls.Add(this.NameAddStudentTextBox);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox GroupAddStudentTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_Save;
        private System.Windows.Forms.Button button_CleanForm;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.ListView listViewStudents;
        private System.Windows.Forms.Button button_Delete;
        private System.Windows.Forms.Button button_Update;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox NameAddStudentTextBox;
        private System.Windows.Forms.Button button_SaveUpdate;
        private System.Windows.Forms.Button button_CancelUpdate;
    }
}
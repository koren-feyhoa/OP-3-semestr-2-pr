using BusinessLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DecanatPRO.Start;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DecanatPRO
{
    public partial class Form2: Form
    {
        public Logic _logic;
        public Form2(Logic logic)
        {
            InitializeComponent();
            _logic = logic;

            _logic.FileChanged += Logic_StudentsChanged;

            listViewStudents.View = View.Details;
            listViewStudents.FullRowSelect = true;
            listViewStudents.GridLines = true;

            if (listViewStudents.Columns.Count == 0)
            {
                listViewStudents.Columns.Add("ФИО", 150);
                listViewStudents.Columns.Add("Специальность", 150);
                listViewStudents.Columns.Add("Группа", 50);
            }
            var information = _logic.StudentsView();
            RefreshStudentsList();
            

        }

        private void Logic_StudentsChanged(object sender, EventArgs e)
        {
            // Просто обновляем список, не вызывая LoadStudentsFromFile
            if (this.InvokeRequired)
            {
                this.Invoke(new MethodInvoker(RefreshStudentsList));
            }
            else
            {
                RefreshStudentsList();
            }
        }



        private void RefreshStudentsList()
        {
            listViewStudents.Items.Clear();
            var studentsData = _logic.StudentsView();

            foreach (var student in studentsData)
            {
                var item = new ListViewItem(student[0]);
                item.SubItems.Add(student[1]);
                item.SubItems.Add(student[2]);
                listViewStudents.Items.Add(item);
            }
        }
        public void UpdateStudents()
        {
            RefreshStudentsList();
        }
       

        

        private void deliteStudentForm2Button_Click(object sender, EventArgs e)
        {
            if (listViewStudents.SelectedItems.Count == 1)
            {
                var selectedStudent = listViewStudents.SelectedItems[0];
                _logic.DeleteStudent(selectedStudent.SubItems[0].Text, selectedStudent.SubItems[1].Text, selectedStudent.SubItems[2].Text);
                UpdateStudents();
                
            }
            
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Отписываемся от события при закрытии формы
            _logic.FileChanged -= Logic_StudentsChanged;
        }



    }
}

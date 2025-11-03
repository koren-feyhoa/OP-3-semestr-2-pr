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

namespace DecanatPRO
{
    public partial class AddNewStudentForm: Form
    {
        private Logic _logic;
        public AddNewStudentForm(Logic logic)
        {
            InitializeComponent();
            _logic = logic;
        }
        private void saveAddStudentButton_Click(object sender, EventArgs e)
        {
                       
            if (NameAddStudentTextBox.Text.Equals(String.Empty) || 
                SpecialityAddStudentTextBox.Text.Equals(String.Empty) ||
                GroupAddStudentTextBox.Text.Equals(String.Empty))
                    MessageBox.Show("Заполните все поля!");
            
            else
            {

                _logic.AddStudent(NameAddStudentTextBox.Text, SpecialityAddStudentTextBox.Text, GroupAddStudentTextBox.Text);
                saveAddStudentButton.Enabled = false;
                cleanAddStudentButton.Click += (s, args) =>
                {
                    saveAddStudentButton.Enabled = true;
                };
                if (NameAddStudentTextBox.Text.Equals(String.Empty) ||
                SpecialityAddStudentTextBox.Text.Equals(String.Empty) ||
                GroupAddStudentTextBox.Text.Equals(String.Empty))
                    saveAddStudentButton.Enabled = true;
                EventAggregator.NotifyStudentsChanged();
                MessageBox.Show("Студент добавлен в список!");

            }
        }

        private void cleanAddStudentButton_Click(object sender, EventArgs e)
        {
            NameAddStudentTextBox.Clear();
            SpecialityAddStudentTextBox.Clear();
            GroupAddStudentTextBox.Clear();
        }

        
    }
}

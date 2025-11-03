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

namespace DecanatPRO
{
    
    public static class EventAggregator
    {
        public static event Action StudentsChanged;

        public static void NotifyStudentsChanged()
        {
            StudentsChanged?.Invoke();
        }
    }
    public partial class Start : Form
    {
        private Logic _logic;
        public  Start()
        {
            InitializeComponent();
            _logic = new Logic();
        }



        private void addNewStudent_Click(object sender, EventArgs e)
        {
            addNewStudent.Enabled = false;
            AddNewStudentForm addForm = new AddNewStudentForm(_logic);
            addForm.Show();

            addForm.FormClosed += (s, args) =>
            {
                addNewStudent.Enabled = true;
            };
        }

        private void listAllStudents_Click(object sender, EventArgs e)
        {
            listAllStudents.Enabled = false;
            Form2 listStudentsForm = new Form2(_logic);
            listStudentsForm.Show();
            listStudentsForm.FormClosed += (s, args) =>
            {
                listAllStudents.Enabled = true;
            };

        }
        private void showGistogramma_Click(object sender, EventArgs e)
        {
            showGistogramma.Enabled = false;
            Form3 form3 = new Form3(_logic);
            form3.Show();
            form3.FormClosed += (s, args) =>
            {
                showGistogramma.Enabled = true;
            };
        }
    }
}

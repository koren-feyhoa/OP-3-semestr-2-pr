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
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Ninject;
namespace DecanatPRO
{
    public partial class Form1 : Form
    {
        private Logic _logic;
        public Form1()
        {
            InitializeComponent();
            listViewStudents.SelectedIndexChanged += listView1_SelectedIndexChanged;
            IKernel kernel = new StandardKernel(new EntityRepositoryModule());

            _logic = kernel.Get<Logic>();

            _logic.FileChanged += Logic_StudentsChanged;
            listViewStudents.View = View.Details;
            listViewStudents.FullRowSelect = true;
            listViewStudents.GridLines = true;

            if (listViewStudents.Columns.Count == 0)
            {
                listViewStudents.Columns.Add("ID", 70);
                listViewStudents.Columns.Add("ФИО", 150);
                listViewStudents.Columns.Add("Специальность", 150);
                listViewStudents.Columns.Add("Группа", 70);

            }
            var information = _logic.StudentsView();
            RefreshStudentsList();

            this.AutoScaleMode = AutoScaleMode.None;
            this.Size = new Size(1000, 500);
            InitializeHistogram();


            RefreshHistogram();
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "Id";
            comboBox1.DataSource= _logic.SpecialitiesReadAll().Select(s => new
            {
                Id = s[0],
                Name = s[1]
            }).ToList();
            button_SaveUpdate.Visible = false;
            button_CancelUpdate.Visible = false;

        }
        private void UnlockFields()
        {
            NameAddStudentTextBox.ReadOnly = false;
            comboBox1.Enabled = true;
            GroupAddStudentTextBox.ReadOnly = false;
        }
        private void LockFields()
        {
            NameAddStudentTextBox.ReadOnly = true;
            comboBox1.Enabled = false;
            GroupAddStudentTextBox.ReadOnly = true;
        }

        private void Logic_StudentsChanged(object sender, EventArgs e)
        {
            RefreshHistogram();
            RefreshStudentsList();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewStudents.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listViewStudents.SelectedItems[0];

                NameAddStudentTextBox.Text = selectedItem.SubItems[1].Text; // Имя
                comboBox1.Text = selectedItem.SubItems[2].Text; // Группа
                GroupAddStudentTextBox.Text = selectedItem.SubItems[3].Text; // Специальность
            }
            LockFields();
        }


        private void InitializeHistogram()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Legends.Clear();

            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.AxisX.Title = "Специальность";
            chartArea.AxisY.Title = "Количество студентов";
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.LabelStyle.Angle = -45;

            chartArea.AxisY.Interval = 1;
            chartArea.AxisY.MajorGrid.Interval = 1;
            chartArea.AxisY.MinorGrid.Interval = 1;

            chart1.ChartAreas.Add(chartArea);

            Series series = new Series("speciality");
            series.ChartType = SeriesChartType.Column;
            series.ChartArea = "MainArea";
            series.Color = Color.SteelBlue;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "0";
            chart1.Series.Add(series);

            Legend legend = new Legend();
            chart1.Legends.Add(legend);
        }

        private void RefreshHistogram()
        {
            try
            {
                if (_logic == null || chart1 == null) return;


                var specialityCounts = _logic.UpdateHistogram();


                Series series = chart1.Series["speciality"];
                if (series == null) return;


                series.Points.Clear();


                foreach (var pair in specialityCounts)
                {
                    if (!string.IsNullOrEmpty(pair.Key))
                    {
                        DataPoint point = new DataPoint();
                        point.SetValueXY(pair.Key, pair.Value);
                        point.Label = pair.Value.ToString();
                        series.Points.Add(point);
                    }
                }

                chart1.Invalidate();
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Ошибка обновления гистограммы: {ex.Message}");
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
                item.SubItems.Add(student[3]);
                listViewStudents.Items.Add(item);
            }
        }
        private void button_Save_Click(object sender, EventArgs e)
        {
            if (NameAddStudentTextBox.Text.Equals(String.Empty) ||
                
                GroupAddStudentTextBox.Text.Equals(String.Empty))
                MessageBox.Show("Заполните все поля!");

            else
            {

                _logic.AddStudent(NameAddStudentTextBox.Text, int.Parse(comboBox1.SelectedValue.ToString()), GroupAddStudentTextBox.Text);
                button_Save.Enabled = false;
                button_CleanForm.Click += (s, args) =>
                {
                    button_Save.Enabled = true;
                };
                if (NameAddStudentTextBox.Text.Equals(String.Empty) ||
                GroupAddStudentTextBox.Text.Equals(String.Empty))
                    button_Save.Enabled = true;
                //EventAggregator.NotifyStudentsChanged();
                MessageBox.Show("Студент добавлен в список!");
                LockFields();
            }
        }
       
        private void button_CleanForm_Click(object sender, EventArgs e)
        {
            NameAddStudentTextBox.Clear();
            GroupAddStudentTextBox.Clear();
            button_Save.Enabled = true;
            UnlockFields();
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            if (listViewStudents.SelectedItems.Count == 1)
            {
                var selectedStudent = listViewStudents.SelectedItems[0];
                string studentId = selectedStudent.Text;
                _logic.DeleteStudent(int.Parse(studentId));
                
            }
        }

        private void button_Update_Click(object sender, EventArgs e)
        {
            if (listViewStudents.SelectedItems.Count > 0)
            {
                UnlockFields();
                button_Update.Enabled = false;
                button_Save.Visible = false;
                button_CleanForm.Visible = false;
                button_CancelUpdate.Visible = true;
                button_SaveUpdate.Visible = true;
            }
            else
            {
                MessageBox.Show("Выберете студента из таблицы");
            }
        }

        private void button_SaveUpdate_Click(object sender, EventArgs e)
        {
            var selectedItem = listViewStudents.SelectedItems[0];
            _logic.UpdateStudent(int.Parse(selectedItem.Text), NameAddStudentTextBox.Text, int.Parse(comboBox1.SelectedValue.ToString()), GroupAddStudentTextBox.Text);
            button_Update.Enabled = true;
            button_Save.Visible = true;
            button_CleanForm.Visible = true;
            button_CancelUpdate.Visible = false;
            button_SaveUpdate.Visible = false;
            RefreshHistogram();
            RefreshStudentsList();
            MessageBox.Show("Изменения сохранены");
            button_CleanForm_Click(sender, e);
        }

        private void button_CancelUpdate_Click(object sender, EventArgs e)
        {
            ListViewItem selectedItem = listViewStudents.SelectedItems[0];

            NameAddStudentTextBox.Text = selectedItem.SubItems[1].Text;
            comboBox1.Text = selectedItem.SubItems[2].Text;
            GroupAddStudentTextBox.Text = selectedItem.SubItems[3].Text;

            button_Update.Enabled = true;
            button_Save.Visible = true;
            button_CleanForm.Visible = true;
            button_CancelUpdate.Visible = false;
            button_SaveUpdate.Visible = false;
        }
    }
}

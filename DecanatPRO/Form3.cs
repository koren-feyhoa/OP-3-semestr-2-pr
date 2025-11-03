using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace DecanatPRO
{
    public partial class Form3 : Form
    {
        private Logic _logic;

        public Form3(Logic logic)
        {
            InitializeComponent();
            _logic = logic;

            InitializeHistogram();

            _logic.FileChanged += Logic_StudentsChanged;

            RefreshHistogram();
        }

       

        private void Logic_StudentsChanged(object sender, EventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new MethodInvoker(RefreshHistogram));
            }
            else
            {
                RefreshHistogram();
            }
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

        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
           
            if (_logic != null)
            {
                _logic.FileChanged -= Logic_StudentsChanged;
            }
        }
    }
}
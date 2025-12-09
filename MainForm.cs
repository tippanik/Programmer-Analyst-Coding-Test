
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace CsvGridViewer
{
    public partial class MainForm : Form
    {
        private string logFilePath;

        public MainForm()
        {
            InitializeComponent();
            logFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "AppErrors.log");

            LoadCsvData();
        }

        private void LoadCsvData()
        {
            try
            {
                string[] lines = File.ReadAllLines("data.csv");
                DataTable table = new DataTable();

                int columnCount = lines[0].Split(',').Length;
                for (int i = 0; i < columnCount; i++)
                    table.Columns.Add($"Col {i + 1}");

                foreach (string line in lines)
                    table.Rows.Add(line.Split(','));

                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                LogError(ex);
                MessageBox.Show("Failed to load CSV.");
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var value = dataGridView1.Rows[e.RowIndex]
                                            .Cells[e.ColumnIndex].Value.ToString();

                DetailForm form = new DetailForm(value);
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                LogError(ex);
            }
        }

        private void LogError(Exception ex)
        {
            File.AppendAllText(logFilePath,
                $"{DateTime.Now} - {ex.Message}\n");
        }
    }
}

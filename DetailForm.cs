
using System;
using System.Windows.Forms;

namespace CsvGridViewer
{
    public partial class DetailForm : Form
    {
        public DetailForm(string value)
        {
            InitializeComponent();
            label1.Text = value;
        }
    }
}

using CarService.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarService
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void OpenCarsControl()
        {
            this.Controls.Clear();
            CarsControl carsControl = new CarsControl();
            this.Controls.Add(carsControl);
        }

        private void ToolStripMenuItemCars_Click(object sender, EventArgs e)
        {
            OpenCarsControl();
        }
    }
}

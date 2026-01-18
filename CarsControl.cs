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
    public partial class CarsControl : UserControl
    {

        private CarServiceContext dbcon;

        public CarsControl()
        {
            InitializeComponent();
            dbcon = new CarServiceContext();
            LoadCarTypes();
            LoadCars();
        }

        private void LoadCarTypes()
        {
            cmb_type.DataSource = dbcon.CarTypes.ToList();
            cmb_type.DisplayMember = "TypeName";
            cmb_type.ValueMember = "CarTypeId";
        }

        private void LoadCars()
        {
            dataGridView1.DataSource = dbcon.Cars
                .Select(c => new
                {
                    c.CarId,
                    c.Model,
                    c.Year,
                    c.PlateNumber,
                    Type = c.CarType.TypeName
                })
                .ToList();
        }

        private void ClearFields()
        {
            txt_model.Clear();
            txt_year.Clear();
            txt_plate.Clear();
            cmb_type.SelectedIndex = -1;
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            Car car = new Car
            {
                Model = txt_model.Text,
                Year = int.Parse(txt_year.Text),
                PlateNumber = txt_plate.Text,
                CarTypeId = (int)cmb_type.SelectedValue
            };
            dbcon.Cars.Add(car);
            dbcon.SaveChanges();
            LoadCars();
            ClearFields();
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int carId = (int)dataGridView1.CurrentRow.Cells["CarId"].Value;
                var car = dbcon.Cars.Find(carId);
                car.Model = txt_model.Text;
                car.Year = int.Parse(txt_year.Text);
                car.PlateNumber = txt_plate.Text;
                car.CarTypeId = (int)cmb_type.SelectedValue;

                dbcon.SaveChanges();
                LoadCars();
                ClearFields();
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int carId = (int)dataGridView1.CurrentRow.Cells["CarId"].Value;
                var car = dbcon.Cars.Find(carId);
                dbcon.Cars.Remove(car);
                dbcon.SaveChanges();
                LoadCars();
                ClearFields();
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dataGridView1_SelectionChanged(object sender, DataGridViewCellEventArgs e)
        {
            //if (dataGridView1.CurrentRow != null)
            //{
            //    txt_model.Text = dataGridView1.CurrentRow.Cells["Model"].Value.ToString();
            //    txt_year.Text = dataGridView1.CurrentRow.Cells["Year"].Value.ToString();
            //    txt_plate.Text = dataGridView1.CurrentRow.Cells["PlateNumber"].Value.ToString();
            //    cmb_type.SelectedValue = dbcon.Cars.Find((int)dataGridView1.CurrentRow.Cells["CarId"].Value).CarTypeId;
            //}
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txt_model.Text = dataGridView1.CurrentRow.Cells["Model"].Value.ToString();
                txt_year.Text = dataGridView1.CurrentRow.Cells["Year"].Value.ToString();
                txt_plate.Text = dataGridView1.CurrentRow.Cells["PlateNumber"].Value.ToString();
                cmb_type.SelectedValue = dbcon.Cars.Find((int)dataGridView1.CurrentRow.Cells["CarId"].Value).CarTypeId;
            }
        }
    }
}

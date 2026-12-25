using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kolok
{
    public partial class Form1 : Form
    {
        private List<Car> cars = new List<Car>();
        private int revenue = 0;
        private const int HourPrice = 100;

        public Form1()
        {
            InitializeComponent();

            btnBack.Click += btnBack_Click;
            btnEntry.Click += btnEntry_Click;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnEntry_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void lblEntryColor_Click(object sender, EventArgs e)
        {

        }

        private void listBoxCars_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

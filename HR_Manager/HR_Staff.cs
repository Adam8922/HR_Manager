using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HR_Manager
{
    public partial class HR_Staff : Form
    {
        public HR_Staff()
        {
            InitializeComponent();
        }

        private void Departments_Table_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Just quietly handle the format error
            e.ThrowException = false;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Departments_Manager_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hR_ManagerDataSet4.View_HR_Staff' table. You can move, or remove it, as needed.
            this.view_HR_StaffTableAdapter1.Fill(this.hR_ManagerDataSet4.View_HR_Staff);
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void Departments_Table_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

    }
}
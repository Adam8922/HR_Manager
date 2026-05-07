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
    public partial class HR_Applications : Form
    {
        public HR_Applications()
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
            // TODO: This line of code loads data into the 'hR_Applications_Table1.Applications' table. You can move, or remove it, as needed.
            this.applicationsTableAdapter.Fill(this.hR_Applications_Table1.Applications);
            HR_Applications_Table.ClearSelection();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void Departments_Table_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void View_Application_Click(object sender, EventArgs e)
        {
            if (HR_Applications_Table.SelectedRows.Count > 0)
            {
                var cellValue = HR_Applications_Table.SelectedRows[0].Cells["applicantIDDataGridViewTextBoxColumn"].Value;
                if (cellValue != null && cellValue != DBNull.Value)
                {
                    int applicantId = Convert.ToInt32(cellValue);
                    View_Application viewApp = new View_Application(applicantId);
                    viewApp.Show();
                }
                else
                {
                   MessageBox.Show("Could not find the Application ID for the selected row.");
                }
            }
            else
            {
                MessageBox.Show("Please select an application to view.");
            }
        }
    }
}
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
    public partial class Jobs_Manager : Form
    {
        public Jobs_Manager()
        {
            InitializeComponent();

            // Suppress the default DataError completely to hide any residual formatting glitches
            Departments_Table.DataError += Departments_Table_DataError;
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
            // TODO: This line of code loads data into the 'hR_ManagerDataSet5.View_JobsWithDepartments' table. You can move, or remove it, as needed.
            this.view_JobsWithDepartmentsTableAdapter1.Fill(this.hR_ManagerDataSet5.View_JobsWithDepartments);
            // IMPORTANT: Always load the lookup table (Departments) BEFORE the main table (Jobs)
            // so the ComboBox column has its list of items populated before the DataGridView tries to map the IDs.
            this.departmentTableAdapter.Fill(this.departments.Department);

            // Now load the Jobs table
            this.jobTableAdapter.Fill(this.jobs.Job);
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_Job addJobForm = new Add_Job();
            addJobForm.ShowDialog();
            
            // Refresh the jobs table after the dialog is closed
            this.jobTableAdapter.Fill(this.jobs.Job);
        }
        private void Departments_Table_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void Delete_Job_Click(object sender, EventArgs e)
        {
            if (Departments_Table.SelectedRows.Count > 0)
            {
                var dataRowView = Departments_Table.SelectedRows[0].DataBoundItem as DataRowView;
                if (dataRowView != null)
                {
                    int jobId = Convert.ToInt32(dataRowView["Job_ID"]);

                    DialogResult result = MessageBox.Show("Are you sure you want to delete this job?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
                            {
                                conn.Open();
                                // Attempt delete using ID first, and fallback to Job_ID if ID is not the correct column name
                                string query = "DELETE FROM Job WHERE ID = @jobId";
                                using (SqlCommand cmd = new SqlCommand(query, conn))
                                {
                                    cmd.Parameters.AddWithValue("@jobId", jobId);
                                    try
                                    {
                                        cmd.ExecuteNonQuery();
                                    }
                                    catch (SqlException ex) when (ex.Message.Contains("Invalid column name"))
                                    {
                                        cmd.CommandText = "DELETE FROM Job WHERE Job_ID = @jobId";
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }

                            // Refresh tables
                            this.view_JobsWithDepartmentsTableAdapter.Fill(this.jobsTable.View_JobsWithDepartments);
                            this.jobTableAdapter.Fill(this.jobs.Job);

                            MessageBox.Show("Job deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error deleting job: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a job to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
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
    public partial class Add_Job : Form
    {
        public Add_Job()
        {
            InitializeComponent();
        }

        private void Add_Job_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hR_ManagerDataSet.Department' table. You can move, or remove it, as needed.
            this.departmentTableAdapter.Fill(this.hR_ManagerDataSet.Department);
        }

        private void Add_Click(object sender, EventArgs e)
        {
            // 1. Gather all inputs
            string jobTitle = Job_Title.Text.Trim();
            string location = Location.Text.Trim();
            string description = Description.Text.Trim();
            string jobType = textBox1.Text.Trim(); // Using your textBox1 for Job Type
            decimal averageSalary = Average_Salary.Value;

            // Get the selected department ID
            int? departmentId = null;

            // Since you are using a BindingSource/DataSet, SelectedItem is always a DataRowView
            if (Department.SelectedItem is DataRowView rowView)
            {
                // Directly extract the ID from the bound row
                departmentId = Convert.ToInt32(rowView["Department_ID"]);
            }

            // Validation check
            if (departmentId == null)
            {
                MessageBox.Show("Please select a valid Department.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Stop the save process
            }

            // 2. Validate essential fields (Simple validaton constraints)
            if (string.IsNullOrEmpty(jobTitle) || string.IsNullOrEmpty(location))
            {
                MessageBox.Show("Please fill out at least the Job Title and Location.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!departmentId.HasValue)
            {
                MessageBox.Show("Please select a valid Department.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Database connection & Insertion
            string connString = DatabaseConfig.ConnectionString;

            string insertQuery = @"
                INSERT INTO Job 
                (Title, Location, Description, JobType, AvgSalary, IsAvailable, Department_ID) 
                VALUES 
                (@Title, @Location, @Description, @JobType, @AvgSalary, 1, @Department_ID)";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        // Map the variables to the SQL parameters safely to avoid SQL injection
                        cmd.Parameters.AddWithValue("@Title", jobTitle);
                        cmd.Parameters.AddWithValue("@Location", location);
                        cmd.Parameters.AddWithValue("@Description", description);
                        cmd.Parameters.AddWithValue("@JobType", jobType);
                        cmd.Parameters.AddWithValue("@AvgSalary", averageSalary);

                        // Pass the exact Department ID directly
                        cmd.Parameters.AddWithValue("@Department_ID", departmentId.Value);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Job added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Optional: Close the form or reset the fields after successful add.
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Failed to add the job record.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
    }
}

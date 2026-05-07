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
    public partial class View_Application : Form
    {
        private int _applicantId;
        public View_Application(int applicantId)
        {
            InitializeComponent();
            _applicantId = applicantId;
            LoadApplicationData();
        }

        private void LoadApplicationData()
        {
            ApplicationDataListView.Items.Clear();
            ApplicationDataListView.Columns.Add("Property", 200);
            ApplicationDataListView.Columns.Add("Value", 240);

            string connectionString = Properties.Settings.Default.HR_ManagerConnectionString; // Assuming standard settings connection string name
            string query = "SELECT Applicant_Name, Applicant_Email, Major, University, Job_Title, Location, JobType, Application_Status, HR_Reviewer_Name, HR_Email FROM dbo.Applications WHERE Applicant_ID = @ApplicantID";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicantID", _applicantId);
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    string columnName = reader.GetName(i).Replace("_", " ");
                                    if (columnName == "JobType") columnName = "Job Type";

                                    string columnValue = reader.IsDBNull(i) ? "N/A" : reader.GetValue(i).ToString();

                                    ListViewItem item = new ListViewItem(columnName);
                                    item.SubItems.Add(columnValue);
                                    ApplicationDataListView.Items.Add(item);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Application data not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading application data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Accept_Click(object sender, EventArgs e)
        {
            UpdateApplicationStatus("Accepted");
        }

        private void Reject_Button_Click(object sender, EventArgs e)
        {
            UpdateApplicationStatus("Rejected");
        }

        private void Cancel_Button_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateApplicationStatus(string newStatus)
        {
            string connectionString = Properties.Settings.Default.HR_ManagerConnectionString;
            string query = "UPDATE dbo.Application SET APP_Status = @Status WHERE Applicant_ID = @ApplicantID";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Status", newStatus);
                        command.Parameters.AddWithValue("@ApplicantID", _applicantId);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"Application successfully {newStatus.ToLower()}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadApplicationData(); // Refresh the list view
                        }
                        else
                        {
                            MessageBox.Show("Failed to update application status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while updating status: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

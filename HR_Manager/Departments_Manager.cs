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
    public partial class Departments_Manager : Form
    {
        private int hoveredRow = -1;
        private Font buttonFont; // Cached to prevent memory leaks during painting

        public Departments_Manager()
        {
            InitializeComponent();

            // Remove borders from DataGridView to make Flat buttons look clean
            Departments_Table.CellPainting += Departments_Table_CellPainting;
            Departments_Table.CellMouseMove += Departments_Table_CellMouseMove;
            Departments_Table.CellMouseLeave += Departments_Table_CellMouseLeave;
        }

        private void Departments_Table_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex >= 0 && Departments_Table.Columns[e.ColumnIndex].Name == "deleteColumn" && e.RowIndex >= 0)
            {
                if (hoveredRow != e.RowIndex)
                {
                    hoveredRow = e.RowIndex;
                    Departments_Table.InvalidateCell(e.ColumnIndex, e.RowIndex);
                }
            }
        }

        private void Departments_Table_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (hoveredRow >= 0 && e.ColumnIndex >= 0 && Departments_Table.Columns[e.ColumnIndex].Name == "deleteColumn")
            {
                int prevHoveredRow = hoveredRow;
                hoveredRow = -1;
                Departments_Table.InvalidateCell(e.ColumnIndex, prevHoveredRow);
            }
        }

        private void Departments_Table_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Target only the button column
            if (e.ColumnIndex == Departments_Table.Columns["deleteColumn"].Index)
            {
                // First, completely erase the cell background using the grid's standard background color
                e.Graphics.FillRectangle(new SolidBrush(Departments_Table.BackgroundColor), e.CellBounds);

                // Define padding to make the button smaller than the cell
                int padding = 4;

                // Calculate the actual button rectangle
                Rectangle btnBounds = new Rectangle(
                    e.CellBounds.X + padding,
                    e.CellBounds.Y + padding,
                    e.CellBounds.Width - (padding * 2),
                    e.CellBounds.Height - (padding * 2)
                );

                // Determine colors based on hover state
                Color btnColor = (e.RowIndex == hoveredRow) ? Color.DarkRed : Color.Red;

                // Draw the custom red button background
                e.Graphics.FillRectangle(new SolidBrush(btnColor), btnBounds);

                // Determine text color and font
                TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;

                // Draw the "Delete" text in white using cached font
                TextRenderer.DrawText(e.Graphics, "Delete", buttonFont ?? e.CellStyle.Font, btnBounds, Color.White, flags);

                // Prevent default painting since we handled it all
                e.Handled = true;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Departments_Manager_Load(object sender, EventArgs e)
        {
            // Initialize cached font
            buttonFont = new Font(Departments_Table.Font.FontFamily, 9f, FontStyle.Bold);

            // TODO: This line of code loads data into the 'departments.Department' table. You can move, or remove it, as needed.
            this.departmentTableAdapter.Fill(this.departments.Department);

            // Dynamically add the Delete button column after the data source is bound
            if (!Departments_Table.Columns.Contains("deleteColumn"))
            {
                DataGridViewButtonColumn deleteButtonCol = new DataGridViewButtonColumn();
                deleteButtonCol.Name = "deleteColumn";
                deleteButtonCol.HeaderText = "Delete";
                deleteButtonCol.Text = "Delete";
                deleteButtonCol.UseColumnTextForButtonValue = true;

                // Styling the button
                // We're letting the CellPainting event handle most of the visuals now
                deleteButtonCol.DefaultCellStyle.SelectionBackColor = Departments_Table.DefaultCellStyle.SelectionBackColor; 
                deleteButtonCol.DefaultCellStyle.Padding = new Padding(0); // Handled by graphics drawing

                deleteButtonCol.FlatStyle = FlatStyle.Flat;
                deleteButtonCol.Width = 70; // narrower now that we manually paint

                Departments_Table.Columns.Add(deleteButtonCol);
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string newDepartmentName = Department_Name_Field.Text.Trim();

            if (string.IsNullOrEmpty(newDepartmentName))
            {
                MessageBox.Show("Please enter a department name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connString = DatabaseConfig.ConnectionString;

            // Combine exists check and insert to prevent a double database round-trip
            string query = @"
                IF NOT EXISTS (SELECT 1 FROM Department WHERE Name = @Name)
                BEGIN
                    INSERT INTO Department (Name) VALUES (@Name);
                END";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", newDepartmentName);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Department added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear the text field
                            Department_Name_Field.Clear();

                            // Refresh the DataGridView to show the newly added department
                            this.departmentTableAdapter.Fill(this.departments.Department);
                        }
                        else
                        {
                            // If rowsAffected is 0, the IF NOT EXISTS was false, meaning it already existed.
                            MessageBox.Show("This department already exists.", "Duplicate Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void Departments_Table_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the clicked cell is in the delete column
            if (e.ColumnIndex == Departments_Table.Columns["deleteColumn"].Index && e.RowIndex >= 0)
            {
                // Get the department name from the row
                string departmentName = Departments_Table.Rows[e.RowIndex].Cells["nameDataGridViewTextBoxColumn"].Value.ToString();

                // Confirm deletion
                DialogResult result = MessageBox.Show($"Are you sure you want to delete the department '{departmentName}'?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string connString = DatabaseConfig.ConnectionString;
                    string deleteQuery = "DELETE FROM Department WHERE Name = @Name";

                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        try
                        {
                            conn.Open();
                            using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                            {
                                deleteCmd.Parameters.AddWithValue("@Name", departmentName);
                                int rowsAffected = deleteCmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    // Refresh the DataGridView
                                    this.departmentTableAdapter.Fill(this.departments.Department);
                                }
                                else
                                {
                                    MessageBox.Show("Failed to delete department. It may have already been removed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
    }
}

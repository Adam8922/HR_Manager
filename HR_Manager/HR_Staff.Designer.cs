namespace HR_Manager
{
    partial class HR_Staff
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HR_Staff));
            this.HR_Staff_Table = new System.Windows.Forms.DataGridView();
            this.viewHRStaffBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hR_ManagerDataSet1 = new HR_Manager.HR_ManagerDataSet1();
            this.viewJobsWithDepartmentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.jobsTable = new HR_Manager.JobsTable();
            this.departmentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.departments = new HR_Manager.Departments();
            this.jobBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.jobs = new HR_Manager.Jobs();
            this.departmentTableAdapter = new HR_Manager.DepartmentsTableAdapters.DepartmentTableAdapter();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.jobTableAdapter = new HR_Manager.JobsTableAdapters.JobTableAdapter();
            this.view_JobsWithDepartmentsTableAdapter = new HR_Manager.JobsTableTableAdapters.View_JobsWithDepartmentsTableAdapter();
            this.view_HR_StaffTableAdapter = new HR_Manager.HR_ManagerDataSet1TableAdapters.View_HR_StaffTableAdapter();
            this.hR_ManagerDataSet4 = new HR_Manager.HR_ManagerDataSet4();
            this.viewHRStaffBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.view_HR_StaffTableAdapter1 = new HR_Manager.HR_ManagerDataSet4TableAdapters.View_HR_StaffTableAdapter();
            this.fullNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.manageDepartmentDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.HR_Staff_Table)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewHRStaffBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewJobsWithDepartmentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobsTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departmentBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobs)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewHRStaffBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // HR_Staff_Table
            // 
            this.HR_Staff_Table.AllowUserToAddRows = false;
            this.HR_Staff_Table.AllowUserToDeleteRows = false;
            this.HR_Staff_Table.AllowUserToResizeColumns = false;
            this.HR_Staff_Table.AllowUserToResizeRows = false;
            this.HR_Staff_Table.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.HR_Staff_Table.AutoGenerateColumns = false;
            this.HR_Staff_Table.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.HR_Staff_Table.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.HR_Staff_Table.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.HR_Staff_Table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.HR_Staff_Table.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.HR_Staff_Table.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Alata", 11F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.HR_Staff_Table.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.HR_Staff_Table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.HR_Staff_Table.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fullNameDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.manageDepartmentDataGridViewTextBoxColumn});
            this.HR_Staff_Table.DataSource = this.viewHRStaffBindingSource1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Alata", 11F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 0, 30, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.HR_Staff_Table.DefaultCellStyle = dataGridViewCellStyle2;
            this.HR_Staff_Table.EnableHeadersVisualStyles = false;
            this.HR_Staff_Table.GridColor = System.Drawing.SystemColors.ButtonFace;
            this.HR_Staff_Table.Location = new System.Drawing.Point(175, 143);
            this.HR_Staff_Table.Margin = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.HR_Staff_Table.MultiSelect = false;
            this.HR_Staff_Table.Name = "HR_Staff_Table";
            this.HR_Staff_Table.ReadOnly = true;
            this.HR_Staff_Table.RowHeadersVisible = false;
            this.HR_Staff_Table.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.HR_Staff_Table.RowTemplate.Height = 24;
            this.HR_Staff_Table.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.HR_Staff_Table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.HR_Staff_Table.Size = new System.Drawing.Size(694, 330);
            this.HR_Staff_Table.TabIndex = 2;
            this.HR_Staff_Table.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Departments_Table_CellContentClick);
            // 
            // viewHRStaffBindingSource
            // 
            this.viewHRStaffBindingSource.DataMember = "View_HR_Staff";
            this.viewHRStaffBindingSource.DataSource = this.hR_ManagerDataSet1;
            // 
            // hR_ManagerDataSet1
            // 
            this.hR_ManagerDataSet1.DataSetName = "HR_ManagerDataSet1";
            this.hR_ManagerDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // viewJobsWithDepartmentsBindingSource
            // 
            this.viewJobsWithDepartmentsBindingSource.DataMember = "View_JobsWithDepartments";
            this.viewJobsWithDepartmentsBindingSource.DataSource = this.jobsTable;
            // 
            // jobsTable
            // 
            this.jobsTable.DataSetName = "JobsTable";
            this.jobsTable.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // departmentBindingSource
            // 
            this.departmentBindingSource.DataMember = "Department";
            this.departmentBindingSource.DataSource = this.departments;
            // 
            // departments
            // 
            this.departments.DataSetName = "Departments";
            this.departments.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // jobBindingSource
            // 
            this.jobBindingSource.DataMember = "Job";
            this.jobBindingSource.DataSource = this.jobs;
            // 
            // jobs
            // 
            this.jobs.DataSetName = "Jobs";
            this.jobs.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // departmentTableAdapter
            // 
            this.departmentTableAdapter.ClearBeforeFill = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1044F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.HR_Staff_Table, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 123F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 369F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1044, 626);
            this.tableLayoutPanel1.TabIndex = 3;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1038, 117);
            this.panel1.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Alata", 16F);
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(482, 73);
            this.label3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 44);
            this.label3.TabIndex = 2;
            this.label3.Text = "Staff";
            // 
            // jobTableAdapter
            // 
            this.jobTableAdapter.ClearBeforeFill = true;
            // 
            // view_JobsWithDepartmentsTableAdapter
            // 
            this.view_JobsWithDepartmentsTableAdapter.ClearBeforeFill = true;
            // 
            // view_HR_StaffTableAdapter
            // 
            this.view_HR_StaffTableAdapter.ClearBeforeFill = true;
            // 
            // hR_ManagerDataSet4
            // 
            this.hR_ManagerDataSet4.DataSetName = "HR_ManagerDataSet4";
            this.hR_ManagerDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // viewHRStaffBindingSource1
            // 
            this.viewHRStaffBindingSource1.DataMember = "View_HR_Staff";
            this.viewHRStaffBindingSource1.DataSource = this.hR_ManagerDataSet4;
            // 
            // view_HR_StaffTableAdapter1
            // 
            this.view_HR_StaffTableAdapter1.ClearBeforeFill = true;
            // 
            // fullNameDataGridViewTextBoxColumn
            // 
            this.fullNameDataGridViewTextBoxColumn.DataPropertyName = "Full_Name";
            this.fullNameDataGridViewTextBoxColumn.HeaderText = "Full Name";
            this.fullNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.fullNameDataGridViewTextBoxColumn.Name = "fullNameDataGridViewTextBoxColumn";
            this.fullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.fullNameDataGridViewTextBoxColumn.Width = 157;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "Email";
            this.emailDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            this.emailDataGridViewTextBoxColumn.ReadOnly = true;
            this.emailDataGridViewTextBoxColumn.Width = 119;
            // 
            // manageDepartmentDataGridViewTextBoxColumn
            // 
            this.manageDepartmentDataGridViewTextBoxColumn.DataPropertyName = "Manage_Department";
            this.manageDepartmentDataGridViewTextBoxColumn.HeaderText = "Manages Department";
            this.manageDepartmentDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.manageDepartmentDataGridViewTextBoxColumn.Name = "manageDepartmentDataGridViewTextBoxColumn";
            this.manageDepartmentDataGridViewTextBoxColumn.ReadOnly = true;
            this.manageDepartmentDataGridViewTextBoxColumn.Width = 265;
            // 
            // HR_Staff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 626);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "HR_Staff";
            this.Text = "HR Staff";
            this.Load += new System.EventHandler(this.Departments_Manager_Load);
            ((System.ComponentModel.ISupportInitialize)(this.HR_Staff_Table)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewHRStaffBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewJobsWithDepartmentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobsTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.departmentBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.departments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobs)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewHRStaffBindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView HR_Staff_Table;
        private Departments departments;
        private System.Windows.Forms.BindingSource departmentBindingSource;
        private DepartmentsTableAdapters.DepartmentTableAdapter departmentTableAdapter;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Jobs jobs;
        private System.Windows.Forms.BindingSource jobBindingSource;
        private JobsTableAdapters.JobTableAdapter jobTableAdapter;
        private JobsTable jobsTable;
        private System.Windows.Forms.BindingSource viewJobsWithDepartmentsBindingSource;
        private JobsTableTableAdapters.View_JobsWithDepartmentsTableAdapter view_JobsWithDepartmentsTableAdapter;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private HR_ManagerDataSet1 hR_ManagerDataSet1;
        private System.Windows.Forms.BindingSource viewHRStaffBindingSource;
        private HR_ManagerDataSet1TableAdapters.View_HR_StaffTableAdapter view_HR_StaffTableAdapter;
        private HR_ManagerDataSet4 hR_ManagerDataSet4;
        private System.Windows.Forms.BindingSource viewHRStaffBindingSource1;
        private HR_ManagerDataSet4TableAdapters.View_HR_StaffTableAdapter view_HR_StaffTableAdapter1;
        private System.Windows.Forms.DataGridViewTextBoxColumn fullNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn manageDepartmentDataGridViewTextBoxColumn;
    }
}
namespace HR_Manager
{
    partial class Jobs_Manager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Jobs_Manager));
            this.Departments_Table = new System.Windows.Forms.DataGridView();
            this.viewJobsWithDepartmentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.jobsTable = new HR_Manager.JobsTable();
            this.departmentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.departments = new HR_Manager.Departments();
            this.jobBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.jobs = new HR_Manager.Jobs();
            this.Add_Department_Button = new System.Windows.Forms.Button();
            this.departmentTableAdapter = new HR_Manager.DepartmentsTableAdapters.DepartmentTableAdapter();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Delete_Job = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.jobTableAdapter = new HR_Manager.JobsTableAdapters.JobTableAdapter();
            this.view_JobsWithDepartmentsTableAdapter = new HR_Manager.JobsTableTableAdapters.View_JobsWithDepartmentsTableAdapter();
            this.jobsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hR_ManagerDataSet5 = new HR_Manager.HR_ManagerDataSet5();
            this.viewJobsWithDepartmentsBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.view_JobsWithDepartmentsTableAdapter1 = new HR_Manager.HR_ManagerDataSet5TableAdapters.View_JobsWithDepartmentsTableAdapter();
            this.jobIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.titleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.locationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jobTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.avgSalaryDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.Departments_Table)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewJobsWithDepartmentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobsTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departmentBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobs)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.jobsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewJobsWithDepartmentsBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // Departments_Table
            // 
            this.Departments_Table.AllowUserToAddRows = false;
            this.Departments_Table.AllowUserToDeleteRows = false;
            this.Departments_Table.AllowUserToResizeColumns = false;
            this.Departments_Table.AllowUserToResizeRows = false;
            this.Departments_Table.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Departments_Table.AutoGenerateColumns = false;
            this.Departments_Table.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.Departments_Table.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.Departments_Table.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.Departments_Table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Departments_Table.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.Departments_Table.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Alata", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Departments_Table.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.Departments_Table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Departments_Table.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.jobIDDataGridViewTextBoxColumn,
            this.titleDataGridViewTextBoxColumn,
            this.locationDataGridViewTextBoxColumn,
            this.descriptionDataGridViewTextBoxColumn,
            this.jobTypeDataGridViewTextBoxColumn,
            this.avgSalaryDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn});
            this.Departments_Table.DataSource = this.viewJobsWithDepartmentsBindingSource1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Alata", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.Departments_Table.DefaultCellStyle = dataGridViewCellStyle2;
            this.Departments_Table.EnableHeadersVisualStyles = false;
            this.Departments_Table.GridColor = System.Drawing.SystemColors.ButtonFace;
            this.Departments_Table.Location = new System.Drawing.Point(75, 143);
            this.Departments_Table.Margin = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.Departments_Table.MultiSelect = false;
            this.Departments_Table.Name = "Departments_Table";
            this.Departments_Table.ReadOnly = true;
            this.Departments_Table.RowHeadersVisible = false;
            this.Departments_Table.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.Departments_Table.RowTemplate.Height = 24;
            this.Departments_Table.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.Departments_Table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Departments_Table.Size = new System.Drawing.Size(893, 330);
            this.Departments_Table.TabIndex = 2;
            this.Departments_Table.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Departments_Table_CellContentClick);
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
            // Add_Department_Button
            // 
            this.Add_Department_Button.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Add_Department_Button.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.Add_Department_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Add_Department_Button.Font = new System.Drawing.Font("Alata", 9F, System.Drawing.FontStyle.Bold);
            this.Add_Department_Button.ForeColor = System.Drawing.Color.White;
            this.Add_Department_Button.Location = new System.Drawing.Point(460, 495);
            this.Add_Department_Button.Name = "Add_Department_Button";
            this.Add_Department_Button.Size = new System.Drawing.Size(123, 42);
            this.Add_Department_Button.TabIndex = 3;
            this.Add_Department_Button.Text = "Add";
            this.Add_Department_Button.UseVisualStyleBackColor = false;
            this.Add_Department_Button.Click += new System.EventHandler(this.button1_Click);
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
            this.tableLayoutPanel1.Controls.Add(this.Departments_Table, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.Add_Department_Button, 0, 2);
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
            this.panel1.Controls.Add(this.Delete_Job);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1038, 117);
            this.panel1.TabIndex = 4;
            // 
            // Delete_Job
            // 
            this.Delete_Job.BackColor = System.Drawing.Color.Red;
            this.Delete_Job.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Delete_Job.Font = new System.Drawing.Font("Alata", 9F);
            this.Delete_Job.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Delete_Job.Location = new System.Drawing.Point(905, 57);
            this.Delete_Job.Name = "Delete_Job";
            this.Delete_Job.Size = new System.Drawing.Size(114, 41);
            this.Delete_Job.TabIndex = 4;
            this.Delete_Job.Text = "Delete Job";
            this.Delete_Job.UseVisualStyleBackColor = false;
            this.Delete_Job.Click += new System.EventHandler(this.Delete_Job_Click);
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
            this.label3.Size = new System.Drawing.Size(74, 44);
            this.label3.TabIndex = 2;
            this.label3.Text = "Jobs";
            // 
            // jobTableAdapter
            // 
            this.jobTableAdapter.ClearBeforeFill = true;
            // 
            // view_JobsWithDepartmentsTableAdapter
            // 
            this.view_JobsWithDepartmentsTableAdapter.ClearBeforeFill = true;
            // 
            // jobsBindingSource
            // 
            this.jobsBindingSource.DataSource = this.jobs;
            this.jobsBindingSource.Position = 0;
            // 
            // hR_ManagerDataSet5
            // 
            this.hR_ManagerDataSet5.DataSetName = "HR_ManagerDataSet5";
            this.hR_ManagerDataSet5.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // viewJobsWithDepartmentsBindingSource1
            // 
            this.viewJobsWithDepartmentsBindingSource1.DataMember = "View_JobsWithDepartments";
            this.viewJobsWithDepartmentsBindingSource1.DataSource = this.hR_ManagerDataSet5;
            // 
            // view_JobsWithDepartmentsTableAdapter1
            // 
            this.view_JobsWithDepartmentsTableAdapter1.ClearBeforeFill = true;
            // 
            // jobIDDataGridViewTextBoxColumn
            // 
            this.jobIDDataGridViewTextBoxColumn.DataPropertyName = "Job_ID";
            this.jobIDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.jobIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.jobIDDataGridViewTextBoxColumn.Name = "jobIDDataGridViewTextBoxColumn";
            this.jobIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.jobIDDataGridViewTextBoxColumn.Width = 51;
            // 
            // titleDataGridViewTextBoxColumn
            // 
            this.titleDataGridViewTextBoxColumn.DataPropertyName = "Title";
            this.titleDataGridViewTextBoxColumn.HeaderText = "Title";
            this.titleDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.titleDataGridViewTextBoxColumn.Name = "titleDataGridViewTextBoxColumn";
            this.titleDataGridViewTextBoxColumn.ReadOnly = true;
            this.titleDataGridViewTextBoxColumn.Width = 65;
            // 
            // locationDataGridViewTextBoxColumn
            // 
            this.locationDataGridViewTextBoxColumn.DataPropertyName = "Location";
            this.locationDataGridViewTextBoxColumn.HeaderText = "Location";
            this.locationDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.locationDataGridViewTextBoxColumn.Name = "locationDataGridViewTextBoxColumn";
            this.locationDataGridViewTextBoxColumn.ReadOnly = true;
            this.locationDataGridViewTextBoxColumn.Width = 94;
            // 
            // descriptionDataGridViewTextBoxColumn
            // 
            this.descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            this.descriptionDataGridViewTextBoxColumn.HeaderText = "Description";
            this.descriptionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            this.descriptionDataGridViewTextBoxColumn.ReadOnly = true;
            this.descriptionDataGridViewTextBoxColumn.Width = 114;
            // 
            // jobTypeDataGridViewTextBoxColumn
            // 
            this.jobTypeDataGridViewTextBoxColumn.DataPropertyName = "JobType";
            this.jobTypeDataGridViewTextBoxColumn.HeaderText = "Job Type";
            this.jobTypeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.jobTypeDataGridViewTextBoxColumn.Name = "jobTypeDataGridViewTextBoxColumn";
            this.jobTypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.jobTypeDataGridViewTextBoxColumn.Width = 96;
            // 
            // avgSalaryDataGridViewTextBoxColumn
            // 
            this.avgSalaryDataGridViewTextBoxColumn.DataPropertyName = "AvgSalary";
            this.avgSalaryDataGridViewTextBoxColumn.HeaderText = "Avarege Salary";
            this.avgSalaryDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.avgSalaryDataGridViewTextBoxColumn.Name = "avgSalaryDataGridViewTextBoxColumn";
            this.avgSalaryDataGridViewTextBoxColumn.ReadOnly = true;
            this.avgSalaryDataGridViewTextBoxColumn.Width = 139;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.ReadOnly = true;
            this.nameDataGridViewTextBoxColumn.Width = 78;
            // 
            // Jobs_Manager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 626);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Jobs_Manager";
            this.Text = "Departments_Manager";
            this.Load += new System.EventHandler(this.Departments_Manager_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Departments_Table)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewJobsWithDepartmentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobsTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.departmentBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.departments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobs)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.jobsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewJobsWithDepartmentsBindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Add_Department_Button;
        private System.Windows.Forms.DataGridView Departments_Table;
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
        private System.Windows.Forms.Button Delete_Job;
        private System.Windows.Forms.BindingSource jobsBindingSource;
        private HR_ManagerDataSet5 hR_ManagerDataSet5;
        private System.Windows.Forms.BindingSource viewJobsWithDepartmentsBindingSource1;
        private HR_ManagerDataSet5TableAdapters.View_JobsWithDepartmentsTableAdapter view_JobsWithDepartmentsTableAdapter1;
        private System.Windows.Forms.DataGridViewTextBoxColumn jobIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn titleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn locationDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jobTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn avgSalaryDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
    }
}
namespace HR_Manager
{
    partial class HR_Applications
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HR_Applications));
            this.HR_Applications_Table = new System.Windows.Forms.DataGridView();
            this.applicantIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicantNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicantEmailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jobTitleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicationStatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hRReviewerNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicationsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hR_Applications_Table1 = new HR_Manager.HR_Applications_Table();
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
            this.View_Application = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.jobTableAdapter = new HR_Manager.JobsTableAdapters.JobTableAdapter();
            this.view_JobsWithDepartmentsTableAdapter = new HR_Manager.JobsTableTableAdapters.View_JobsWithDepartmentsTableAdapter();
            this.applicationsTableAdapter = new HR_Manager.HR_Applications_TableTableAdapters.ApplicationsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.HR_Applications_Table)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.applicationsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hR_Applications_Table1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewJobsWithDepartmentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobsTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departmentBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobs)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // HR_Applications_Table
            // 
            this.HR_Applications_Table.AllowUserToAddRows = false;
            this.HR_Applications_Table.AllowUserToDeleteRows = false;
            this.HR_Applications_Table.AllowUserToResizeColumns = false;
            this.HR_Applications_Table.AllowUserToResizeRows = false;
            this.HR_Applications_Table.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.HR_Applications_Table.AutoGenerateColumns = false;
            this.HR_Applications_Table.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.HR_Applications_Table.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.HR_Applications_Table.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.HR_Applications_Table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.HR_Applications_Table.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.HR_Applications_Table.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Alata", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.HR_Applications_Table.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.HR_Applications_Table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.HR_Applications_Table.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.applicantIDDataGridViewTextBoxColumn,
            this.applicantNameDataGridViewTextBoxColumn,
            this.applicantEmailDataGridViewTextBoxColumn,
            this.jobTitleDataGridViewTextBoxColumn,
            this.applicationStatusDataGridViewTextBoxColumn,
            this.hRReviewerNameDataGridViewTextBoxColumn});
            this.HR_Applications_Table.DataSource = this.applicationsBindingSource;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Alata", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 0, 30, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.HR_Applications_Table.DefaultCellStyle = dataGridViewCellStyle2;
            this.HR_Applications_Table.EnableHeadersVisualStyles = false;
            this.HR_Applications_Table.GridColor = System.Drawing.SystemColors.ButtonFace;
            this.HR_Applications_Table.Location = new System.Drawing.Point(71, 143);
            this.HR_Applications_Table.Margin = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.HR_Applications_Table.MultiSelect = false;
            this.HR_Applications_Table.Name = "HR_Applications_Table";
            this.HR_Applications_Table.ReadOnly = true;
            this.HR_Applications_Table.RowHeadersVisible = false;
            this.HR_Applications_Table.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.HR_Applications_Table.RowTemplate.Height = 24;
            this.HR_Applications_Table.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.HR_Applications_Table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.HR_Applications_Table.Size = new System.Drawing.Size(990, 330);
            this.HR_Applications_Table.TabIndex = 2;
            this.HR_Applications_Table.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Departments_Table_CellContentClick);
            // 
            // applicantIDDataGridViewTextBoxColumn
            // 
            this.applicantIDDataGridViewTextBoxColumn.DataPropertyName = "Applicant_ID";
            this.applicantIDDataGridViewTextBoxColumn.HeaderText = "Applicant ID";
            this.applicantIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.applicantIDDataGridViewTextBoxColumn.Name = "applicantIDDataGridViewTextBoxColumn";
            this.applicantIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.applicantIDDataGridViewTextBoxColumn.Visible = false;
            this.applicantIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // applicantNameDataGridViewTextBoxColumn
            // 
            this.applicantNameDataGridViewTextBoxColumn.DataPropertyName = "Applicant_Name";
            this.applicantNameDataGridViewTextBoxColumn.HeaderText = "Applicant Name";
            this.applicantNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.applicantNameDataGridViewTextBoxColumn.Name = "applicantNameDataGridViewTextBoxColumn";
            this.applicantNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.applicantNameDataGridViewTextBoxColumn.Width = 178;
            // 
            // applicantEmailDataGridViewTextBoxColumn
            // 
            this.applicantEmailDataGridViewTextBoxColumn.DataPropertyName = "Applicant_Email";
            this.applicantEmailDataGridViewTextBoxColumn.HeaderText = "Applicant Email";
            this.applicantEmailDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.applicantEmailDataGridViewTextBoxColumn.Name = "applicantEmailDataGridViewTextBoxColumn";
            this.applicantEmailDataGridViewTextBoxColumn.ReadOnly = true;
            this.applicantEmailDataGridViewTextBoxColumn.Width = 174;
            // 
            // jobTitleDataGridViewTextBoxColumn
            // 
            this.jobTitleDataGridViewTextBoxColumn.DataPropertyName = "Job_Title";
            this.jobTitleDataGridViewTextBoxColumn.HeaderText = "Job Title";
            this.jobTitleDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.jobTitleDataGridViewTextBoxColumn.Name = "jobTitleDataGridViewTextBoxColumn";
            this.jobTitleDataGridViewTextBoxColumn.ReadOnly = true;
            this.jobTitleDataGridViewTextBoxColumn.Width = 124;
            // 
            // applicationStatusDataGridViewTextBoxColumn
            // 
            this.applicationStatusDataGridViewTextBoxColumn.DataPropertyName = "Application_Status";
            this.applicationStatusDataGridViewTextBoxColumn.HeaderText = "Application Status";
            this.applicationStatusDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.applicationStatusDataGridViewTextBoxColumn.Name = "applicationStatusDataGridViewTextBoxColumn";
            this.applicationStatusDataGridViewTextBoxColumn.ReadOnly = true;
            this.applicationStatusDataGridViewTextBoxColumn.Width = 192;
            // 
            // hRReviewerNameDataGridViewTextBoxColumn
            // 
            this.hRReviewerNameDataGridViewTextBoxColumn.DataPropertyName = "HR_Reviewer_Name";
            this.hRReviewerNameDataGridViewTextBoxColumn.HeaderText = "HR Reviewer Name";
            this.hRReviewerNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.hRReviewerNameDataGridViewTextBoxColumn.Name = "hRReviewerNameDataGridViewTextBoxColumn";
            this.hRReviewerNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.hRReviewerNameDataGridViewTextBoxColumn.Width = 195;
            // 
            // applicationsBindingSource
            // 
            this.applicationsBindingSource.DataMember = "Applications";
            this.applicationsBindingSource.DataSource = this.hR_Applications_Table1;
            // 
            // hR_Applications_Table1
            // 
            this.hR_Applications_Table1.DataSetName = "HR_Applications_Table";
            this.hR_Applications_Table1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.HR_Applications_Table, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 123F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 369F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1132, 626);
            this.tableLayoutPanel1.TabIndex = 3;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.View_Application);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1126, 117);
            this.panel1.TabIndex = 4;
            // 
            // View_Application
            // 
            this.View_Application.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.View_Application.BackColor = System.Drawing.SystemColors.ControlDark;
            this.View_Application.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.View_Application.Font = new System.Drawing.Font("Alata", 9F);
            this.View_Application.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.View_Application.Location = new System.Drawing.Point(981, 73);
            this.View_Application.Name = "View_Application";
            this.View_Application.Size = new System.Drawing.Size(89, 41);
            this.View_Application.TabIndex = 4;
            this.View_Application.Text = "View";
            this.View_Application.UseVisualStyleBackColor = false;
            this.View_Application.Click += new System.EventHandler(this.View_Application_Click);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Alata", 16F);
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(526, 73);
            this.label3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(172, 44);
            this.label3.TabIndex = 2;
            this.label3.Text = "Applications";
            // 
            // jobTableAdapter
            // 
            this.jobTableAdapter.ClearBeforeFill = true;
            // 
            // view_JobsWithDepartmentsTableAdapter
            // 
            this.view_JobsWithDepartmentsTableAdapter.ClearBeforeFill = true;
            // 
            // applicationsTableAdapter
            // 
            this.applicationsTableAdapter.ClearBeforeFill = true;
            // 
            // HR_Applications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1132, 626);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "HR_Applications";
            this.Text = "Applications Manager";
            this.Load += new System.EventHandler(this.Departments_Manager_Load);
            ((System.ComponentModel.ISupportInitialize)(this.HR_Applications_Table)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.applicationsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hR_Applications_Table1)).EndInit();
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
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView HR_Applications_Table;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn fullNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn manageDepartmentDataGridViewTextBoxColumn;
        private HR_Applications_Table hR_Applications_Table1;
        private System.Windows.Forms.BindingSource applicationsBindingSource;
        private HR_Applications_TableTableAdapters.ApplicationsTableAdapter applicationsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicantIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicantNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicantEmailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jobTitleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationStatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn hRReviewerNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button View_Application;
    }
}
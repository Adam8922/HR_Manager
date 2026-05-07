namespace HR_Manager
{
    partial class HR_Interviews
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HR_Interviews));
            this.HR_Interviews_Table = new System.Windows.Forms.DataGridView();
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
            this.hR_ManagerDataSet2 = new HR_Manager.HR_ManagerDataSet2();
            this.hRInterviewsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hR_InterviewsTableAdapter = new HR_Manager.HR_ManagerDataSet2TableAdapters.HR_InterviewsTableAdapter();
            this.applicantNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jobTitleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.interviewerNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iVStatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.resultDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.interviewDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.HR_Interviews_Table)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewJobsWithDepartmentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobsTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departmentBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobs)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hRInterviewsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // HR_Interviews_Table
            // 
            this.HR_Interviews_Table.AllowUserToAddRows = false;
            this.HR_Interviews_Table.AllowUserToDeleteRows = false;
            this.HR_Interviews_Table.AllowUserToResizeColumns = false;
            this.HR_Interviews_Table.AllowUserToResizeRows = false;
            this.HR_Interviews_Table.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.HR_Interviews_Table.AutoGenerateColumns = false;
            this.HR_Interviews_Table.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.HR_Interviews_Table.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.HR_Interviews_Table.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.HR_Interviews_Table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.HR_Interviews_Table.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.HR_Interviews_Table.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Alata", 7F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.HR_Interviews_Table.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.HR_Interviews_Table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.HR_Interviews_Table.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.applicantNameDataGridViewTextBoxColumn,
            this.jobTitleDataGridViewTextBoxColumn,
            this.interviewerNameDataGridViewTextBoxColumn,
            this.feedbackDataGridViewTextBoxColumn,
            this.iVStatusDataGridViewTextBoxColumn,
            this.resultDataGridViewTextBoxColumn,
            this.interviewDateDataGridViewTextBoxColumn});
            this.HR_Interviews_Table.DataSource = this.hRInterviewsBindingSource;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Alata", 7F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 0, 30, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.HR_Interviews_Table.DefaultCellStyle = dataGridViewCellStyle2;
            this.HR_Interviews_Table.EnableHeadersVisualStyles = false;
            this.HR_Interviews_Table.GridColor = System.Drawing.SystemColors.ButtonFace;
            this.HR_Interviews_Table.Location = new System.Drawing.Point(6, 143);
            this.HR_Interviews_Table.Margin = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.HR_Interviews_Table.MultiSelect = false;
            this.HR_Interviews_Table.Name = "HR_Interviews_Table";
            this.HR_Interviews_Table.ReadOnly = true;
            this.HR_Interviews_Table.RowHeadersVisible = false;
            this.HR_Interviews_Table.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.HR_Interviews_Table.RowTemplate.Height = 24;
            this.HR_Interviews_Table.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.HR_Interviews_Table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.HR_Interviews_Table.Size = new System.Drawing.Size(1119, 330);
            this.HR_Interviews_Table.TabIndex = 2;
            this.HR_Interviews_Table.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Departments_Table_CellContentClick);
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
            this.tableLayoutPanel1.Controls.Add(this.HR_Interviews_Table, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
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
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1126, 117);
            this.panel1.TabIndex = 4;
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
            this.label3.Size = new System.Drawing.Size(140, 44);
            this.label3.TabIndex = 2;
            this.label3.Text = "Interviews";
            // 
            // jobTableAdapter
            // 
            this.jobTableAdapter.ClearBeforeFill = true;
            // 
            // view_JobsWithDepartmentsTableAdapter
            // 
            this.view_JobsWithDepartmentsTableAdapter.ClearBeforeFill = true;
            // 
            // hR_ManagerDataSet2
            // 
            this.hR_ManagerDataSet2.DataSetName = "HR_ManagerDataSet2";
            this.hR_ManagerDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // hRInterviewsBindingSource
            // 
            this.hRInterviewsBindingSource.DataMember = "HR_Interviews";
            this.hRInterviewsBindingSource.DataSource = this.hR_ManagerDataSet2;
            // 
            // hR_InterviewsTableAdapter
            // 
            this.hR_InterviewsTableAdapter.ClearBeforeFill = true;
            // 
            // applicantNameDataGridViewTextBoxColumn
            // 
            this.applicantNameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.applicantNameDataGridViewTextBoxColumn.DataPropertyName = "Applicant_Name";
            this.applicantNameDataGridViewTextBoxColumn.HeaderText = "Applicant Name";
            this.applicantNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.applicantNameDataGridViewTextBoxColumn.Name = "applicantNameDataGridViewTextBoxColumn";
            this.applicantNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.applicantNameDataGridViewTextBoxColumn.Width = 154;
            // 
            // jobTitleDataGridViewTextBoxColumn
            // 
            this.jobTitleDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.jobTitleDataGridViewTextBoxColumn.DataPropertyName = "Job_Title";
            this.jobTitleDataGridViewTextBoxColumn.HeaderText = "Job Title";
            this.jobTitleDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.jobTitleDataGridViewTextBoxColumn.Name = "jobTitleDataGridViewTextBoxColumn";
            this.jobTitleDataGridViewTextBoxColumn.ReadOnly = true;
            this.jobTitleDataGridViewTextBoxColumn.Width = 111;
            // 
            // interviewerNameDataGridViewTextBoxColumn
            // 
            this.interviewerNameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.interviewerNameDataGridViewTextBoxColumn.DataPropertyName = "Interviewer_Name";
            this.interviewerNameDataGridViewTextBoxColumn.HeaderText = "Interviewer Name";
            this.interviewerNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.interviewerNameDataGridViewTextBoxColumn.Name = "interviewerNameDataGridViewTextBoxColumn";
            this.interviewerNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.interviewerNameDataGridViewTextBoxColumn.Width = 160;
            // 
            // feedbackDataGridViewTextBoxColumn
            // 
            this.feedbackDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.feedbackDataGridViewTextBoxColumn.DataPropertyName = "Feedback";
            this.feedbackDataGridViewTextBoxColumn.HeaderText = "Feedback";
            this.feedbackDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.feedbackDataGridViewTextBoxColumn.Name = "feedbackDataGridViewTextBoxColumn";
            this.feedbackDataGridViewTextBoxColumn.ReadOnly = true;
            this.feedbackDataGridViewTextBoxColumn.Width = 116;
            // 
            // iVStatusDataGridViewTextBoxColumn
            // 
            this.iVStatusDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.iVStatusDataGridViewTextBoxColumn.DataPropertyName = "IV_Status";
            this.iVStatusDataGridViewTextBoxColumn.HeaderText = "IV Status";
            this.iVStatusDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iVStatusDataGridViewTextBoxColumn.Name = "iVStatusDataGridViewTextBoxColumn";
            this.iVStatusDataGridViewTextBoxColumn.ReadOnly = true;
            this.iVStatusDataGridViewTextBoxColumn.Width = 114;
            // 
            // resultDataGridViewTextBoxColumn
            // 
            this.resultDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.resultDataGridViewTextBoxColumn.DataPropertyName = "Result";
            this.resultDataGridViewTextBoxColumn.HeaderText = "Result";
            this.resultDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.resultDataGridViewTextBoxColumn.Name = "resultDataGridViewTextBoxColumn";
            this.resultDataGridViewTextBoxColumn.ReadOnly = true;
            this.resultDataGridViewTextBoxColumn.Width = 98;
            // 
            // interviewDateDataGridViewTextBoxColumn
            // 
            this.interviewDateDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.interviewDateDataGridViewTextBoxColumn.DataPropertyName = "Interview_Date";
            this.interviewDateDataGridViewTextBoxColumn.HeaderText = "Interview Date";
            this.interviewDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.interviewDateDataGridViewTextBoxColumn.Name = "interviewDateDataGridViewTextBoxColumn";
            this.interviewDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.interviewDateDataGridViewTextBoxColumn.Width = 142;
            // 
            // HR_Interviews
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1132, 626);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "HR_Interviews";
            this.Text = "HR Interviews";
            this.Load += new System.EventHandler(this.Departments_Manager_Load);
            ((System.ComponentModel.ISupportInitialize)(this.HR_Interviews_Table)).EndInit();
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
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hRInterviewsBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView HR_Interviews_Table;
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
        private HR_ManagerDataSet2 hR_ManagerDataSet2;
        private System.Windows.Forms.BindingSource hRInterviewsBindingSource;
        private HR_ManagerDataSet2TableAdapters.HR_InterviewsTableAdapter hR_InterviewsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicantNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jobTitleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn interviewerNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn feedbackDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iVStatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn resultDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn interviewDateDataGridViewTextBoxColumn;
    }
}
namespace HR_Manager
{
    partial class Departments_Manager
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Departments_Manager));
            this.Departments_Table = new System.Windows.Forms.DataGridView();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.departmentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.departments = new HR_Manager.Departments();
            this.label3 = new System.Windows.Forms.Label();
            this.Add_Department_Button = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Department_Name_Field = new System.Windows.Forms.TextBox();
            this.departmentTableAdapter = new HR_Manager.DepartmentsTableAdapters.DepartmentTableAdapter();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.deleteColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.Departments_Table)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departmentBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departments)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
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
            this.Departments_Table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Departments_Table.ColumnHeadersVisible = false;
            this.Departments_Table.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nameDataGridViewTextBoxColumn});
            this.Departments_Table.DataSource = this.departmentBindingSource;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Alata", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.Departments_Table.DefaultCellStyle = dataGridViewCellStyle2;
            this.Departments_Table.GridColor = System.Drawing.SystemColors.ButtonFace;
            this.Departments_Table.Location = new System.Drawing.Point(329, 123);
            this.Departments_Table.Margin = new System.Windows.Forms.Padding(0);
            this.Departments_Table.MultiSelect = false;
            this.Departments_Table.Name = "Departments_Table";
            this.Departments_Table.RowHeadersVisible = false;
            this.Departments_Table.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.Departments_Table.RowTemplate.Height = 24;
            this.Departments_Table.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.Departments_Table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Departments_Table.Size = new System.Drawing.Size(385, 235);
            this.Departments_Table.TabIndex = 2;
            this.Departments_Table.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Departments_Table_CellContentClick);
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Alata", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.nameDataGridViewTextBoxColumn.Width = 6;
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
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Alata", 16F);
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(433, 59);
            this.label3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(178, 44);
            this.label3.TabIndex = 1;
            this.label3.Text = "Departments";
            // 
            // Add_Department_Button
            // 
            this.Add_Department_Button.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Add_Department_Button.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.Add_Department_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Add_Department_Button.Font = new System.Drawing.Font("Alata", 9F, System.Drawing.FontStyle.Bold);
            this.Add_Department_Button.ForeColor = System.Drawing.Color.White;
            this.Add_Department_Button.Location = new System.Drawing.Point(461, 495);
            this.Add_Department_Button.Name = "Add_Department_Button";
            this.Add_Department_Button.Size = new System.Drawing.Size(121, 38);
            this.Add_Department_Button.TabIndex = 3;
            this.Add_Department_Button.Text = "Add";
            this.Add_Department_Button.UseVisualStyleBackColor = false;
            this.Add_Department_Button.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Alata", 12F);
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(415, 375);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(213, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "Add New Department";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Alata", 9.5F);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(448, 424);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(148, 27);
            this.label2.TabIndex = 2;
            this.label2.Text = "Department Name";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // Department_Name_Field
            // 
            this.Department_Name_Field.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Department_Name_Field.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Department_Name_Field.Location = new System.Drawing.Point(362, 456);
            this.Department_Name_Field.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.Department_Name_Field.Name = "Department_Name_Field";
            this.Department_Name_Field.Size = new System.Drawing.Size(320, 28);
            this.Department_Name_Field.TabIndex = 1;
            // 
            // departmentTableAdapter
            // 
            this.departmentTableAdapter.ClearBeforeFill = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.Departments_Table, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.Add_Department_Button, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.Department_Name_Field, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 123F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 235F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1044, 626);
            this.tableLayoutPanel1.TabIndex = 3;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // deleteColumn
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Red;
            this.deleteColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.deleteColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteColumn.HeaderText = "Delete";
            this.deleteColumn.MinimumWidth = 6;
            this.deleteColumn.Name = "deleteColumn";
            this.deleteColumn.Text = "Delete";
            this.deleteColumn.UseColumnTextForButtonValue = true;
            this.deleteColumn.Width = 70;
            // 
            // Departments_Manager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 626);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Departments_Manager";
            this.Text = "Departments_Manager";
            this.Load += new System.EventHandler(this.Departments_Manager_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Departments_Table)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.departmentBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.departments)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Department_Name_Field;
        private System.Windows.Forms.Button Add_Department_Button;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView Departments_Table;
        private Departments departments;
        private System.Windows.Forms.BindingSource departmentBindingSource;
        private DepartmentsTableAdapters.DepartmentTableAdapter departmentTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataGridViewButtonColumn deleteColumn;
    }
}
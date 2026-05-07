namespace HR_Manager
{
    partial class Add_Job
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Add_Job));
            this.label2 = new System.Windows.Forms.Label();
            this.Location = new System.Windows.Forms.TextBox();
            this.Password_Label = new System.Windows.Forms.Label();
            this.Job_Title = new System.Windows.Forms.TextBox();
            this.Email_Label = new System.Windows.Forms.Label();
            this.Add = new System.Windows.Forms.Button();
            this.Description = new System.Windows.Forms.RichTextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.Department = new System.Windows.Forms.ComboBox();
            this.departmentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hR_ManagerDataSet = new HR_Manager.HR_ManagerDataSet();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Average_Salary = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.departmentTableAdapter = new HR_Manager.HR_ManagerDataSetTableAdapters.DepartmentTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.departmentBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Average_Salary)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Alata", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(173, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(187, 46);
            this.label2.TabIndex = 6;
            this.label2.Text = "Add New Job";
            // 
            // Location
            // 
            this.Location.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Location.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Location.Location = new System.Drawing.Point(135, 172);
            this.Location.Name = "Location";
            this.Location.Size = new System.Drawing.Size(267, 30);
            this.Location.TabIndex = 12;
            // 
            // Password_Label
            // 
            this.Password_Label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Password_Label.AutoSize = true;
            this.Password_Label.Font = new System.Drawing.Font("Alata", 10F);
            this.Password_Label.Location = new System.Drawing.Point(130, 141);
            this.Password_Label.Name = "Password_Label";
            this.Password_Label.Size = new System.Drawing.Size(77, 28);
            this.Password_Label.TabIndex = 11;
            this.Password_Label.Text = "Location";
            // 
            // Job_Title
            // 
            this.Job_Title.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Job_Title.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Job_Title.Location = new System.Drawing.Point(135, 108);
            this.Job_Title.Name = "Job_Title";
            this.Job_Title.Size = new System.Drawing.Size(267, 30);
            this.Job_Title.TabIndex = 10;
            // 
            // Email_Label
            // 
            this.Email_Label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Email_Label.AutoSize = true;
            this.Email_Label.Font = new System.Drawing.Font("Alata", 10F);
            this.Email_Label.Location = new System.Drawing.Point(130, 77);
            this.Email_Label.Name = "Email_Label";
            this.Email_Label.Size = new System.Drawing.Size(77, 28);
            this.Email_Label.TabIndex = 9;
            this.Email_Label.Text = "Job Title";
            // 
            // Add
            // 
            this.Add.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Add.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.Add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Add.Font = new System.Drawing.Font("Alata", 11F);
            this.Add.ForeColor = System.Drawing.Color.White;
            this.Add.Location = new System.Drawing.Point(188, 532);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(157, 49);
            this.Add.TabIndex = 8;
            this.Add.Text = "Add";
            this.Add.UseVisualStyleBackColor = false;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // Description
            // 
            this.Description.Location = new System.Drawing.Point(135, 236);
            this.Description.Name = "Description";
            this.Description.Size = new System.Drawing.Size(267, 96);
            this.Description.TabIndex = 13;
            this.Description.Text = "";
            // 
            // textBox1
            // 
            this.textBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(135, 365);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(267, 30);
            this.textBox1.TabIndex = 14;
            // 
            // Department
            // 
            this.Department.DataSource = this.departmentBindingSource;
            this.Department.DisplayMember = "Name";
            this.Department.FormattingEnabled = true;
            this.Department.Location = new System.Drawing.Point(135, 485);
            this.Department.Name = "Department";
            this.Department.Size = new System.Drawing.Size(267, 24);
            this.Department.TabIndex = 16;
            this.Department.ValueMember = "Department_ID";
            // 
            // departmentBindingSource
            // 
            this.departmentBindingSource.DataMember = "Department";
            this.departmentBindingSource.DataSource = this.hR_ManagerDataSet;
            // 
            // hR_ManagerDataSet
            // 
            this.hR_ManagerDataSet.DataSetName = "HR_ManagerDataSet";
            this.hR_ManagerDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Alata", 10F);
            this.label1.Location = new System.Drawing.Point(130, 205);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 28);
            this.label1.TabIndex = 17;
            this.label1.Text = "Description";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Alata", 10F);
            this.label3.Location = new System.Drawing.Point(130, 334);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 28);
            this.label3.TabIndex = 18;
            this.label3.Text = "Job Type";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Alata", 10F);
            this.label4.Location = new System.Drawing.Point(130, 398);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(128, 28);
            this.label4.TabIndex = 19;
            this.label4.Text = "Average Salary";
            // 
            // Average_Salary
            // 
            this.Average_Salary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Average_Salary.Increment = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.Average_Salary.Location = new System.Drawing.Point(135, 429);
            this.Average_Salary.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.Average_Salary.Name = "Average_Salary";
            this.Average_Salary.Size = new System.Drawing.Size(267, 22);
            this.Average_Salary.TabIndex = 20;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Alata", 10F);
            this.label5.Location = new System.Drawing.Point(130, 454);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 28);
            this.label5.TabIndex = 21;
            this.label5.Text = "Department";
            // 
            // departmentTableAdapter
            // 
            this.departmentTableAdapter.ClearBeforeFill = true;
            // 
            // Add_Job
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(532, 603);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Average_Salary);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Department);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.Description);
            this.Controls.Add(this.Location);
            this.Controls.Add(this.Password_Label);
            this.Controls.Add(this.Job_Title);
            this.Controls.Add(this.Email_Label);
            this.Controls.Add(this.Add);
            this.Controls.Add(this.label2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Add_Job";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Job";
            this.Load += new System.EventHandler(this.Add_Job_Load);
            ((System.ComponentModel.ISupportInitialize)(this.departmentBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hR_ManagerDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Average_Salary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Location;
        private System.Windows.Forms.Label Password_Label;
        private System.Windows.Forms.TextBox Job_Title;
        private System.Windows.Forms.Label Email_Label;
        private System.Windows.Forms.Button Add;
        private System.Windows.Forms.RichTextBox Description;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox Department;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown Average_Salary;
        private System.Windows.Forms.Label label5;
        private HR_ManagerDataSet hR_ManagerDataSet;
        private System.Windows.Forms.BindingSource departmentBindingSource;
        private HR_ManagerDataSetTableAdapters.DepartmentTableAdapter departmentTableAdapter;
    }
}
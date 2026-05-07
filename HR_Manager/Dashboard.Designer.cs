namespace HR_Manager
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.Dashboard_Panel = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.Dashboard_Label = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.Departments_Button = new System.Windows.Forms.Button();
            this.Jobs_Button = new System.Windows.Forms.Button();
            this.Applications_Button = new System.Windows.Forms.Button();
            this.Interviews_Buttons = new System.Windows.Forms.Button();
            this.HR_Staff_Button = new System.Windows.Forms.Button();
            this.Logout = new System.Windows.Forms.Button();
            this.Content_Panel = new System.Windows.Forms.Panel();
            this.Sidebar_logo = new System.Windows.Forms.PictureBox();
            this.Dashboard_Panel.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Sidebar_logo)).BeginInit();
            this.SuspendLayout();
            // 
            // Dashboard_Panel
            // 
            this.Dashboard_Panel.ColumnCount = 2;
            this.Dashboard_Panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.2602F));
            this.Dashboard_Panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 84.7398F));
            this.Dashboard_Panel.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.Dashboard_Panel.Controls.Add(this.Content_Panel, 1, 0);
            this.Dashboard_Panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Dashboard_Panel.Location = new System.Drawing.Point(0, 0);
            this.Dashboard_Panel.Name = "Dashboard_Panel";
            this.Dashboard_Panel.RowCount = 1;
            this.Dashboard_Panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Dashboard_Panel.Size = new System.Drawing.Size(1422, 673);
            this.Dashboard_Panel.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tableLayoutPanel2.BackColor = System.Drawing.Color.DodgerBlue;
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.Sidebar_logo, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.Dashboard_Label, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.flowLayoutPanel1, 0, 2);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 117F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 272F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(206, 667);
            this.tableLayoutPanel2.TabIndex = 1;
            this.tableLayoutPanel2.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel2_Paint);
            // 
            // Dashboard_Label
            // 
            this.Dashboard_Label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Dashboard_Label.AutoSize = true;
            this.Dashboard_Label.Font = new System.Drawing.Font("Alata", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dashboard_Label.ForeColor = System.Drawing.Color.White;
            this.Dashboard_Label.Location = new System.Drawing.Point(45, 118);
            this.Dashboard_Label.Name = "Dashboard_Label";
            this.Dashboard_Label.Size = new System.Drawing.Size(116, 33);
            this.Dashboard_Label.TabIndex = 2;
            this.Dashboard_Label.Text = "Dashboard";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.Departments_Button);
            this.flowLayoutPanel1.Controls.Add(this.Jobs_Button);
            this.flowLayoutPanel1.Controls.Add(this.Applications_Button);
            this.flowLayoutPanel1.Controls.Add(this.Interviews_Buttons);
            this.flowLayoutPanel1.Controls.Add(this.HR_Staff_Button);
            this.flowLayoutPanel1.Controls.Add(this.Logout);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(30, 182);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(30);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(146, 455);
            this.flowLayoutPanel1.TabIndex = 3;
            // 
            // Departments_Button
            // 
            this.Departments_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Departments_Button.BackColor = System.Drawing.Color.White;
            this.Departments_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Departments_Button.Font = new System.Drawing.Font("Alata", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Departments_Button.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Departments_Button.Location = new System.Drawing.Point(0, 0);
            this.Departments_Button.Margin = new System.Windows.Forms.Padding(0);
            this.Departments_Button.Name = "Departments_Button";
            this.Departments_Button.Size = new System.Drawing.Size(146, 39);
            this.Departments_Button.TabIndex = 1;
            this.Departments_Button.Text = "Departments";
            this.Departments_Button.UseVisualStyleBackColor = false;
            this.Departments_Button.Click += new System.EventHandler(this.button2_Click);
            // 
            // Jobs_Button
            // 
            this.Jobs_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Jobs_Button.BackColor = System.Drawing.Color.White;
            this.Jobs_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Jobs_Button.Font = new System.Drawing.Font("Alata", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Jobs_Button.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Jobs_Button.Location = new System.Drawing.Point(0, 49);
            this.Jobs_Button.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.Jobs_Button.Name = "Jobs_Button";
            this.Jobs_Button.Size = new System.Drawing.Size(146, 39);
            this.Jobs_Button.TabIndex = 2;
            this.Jobs_Button.Text = "Jobs";
            this.Jobs_Button.UseVisualStyleBackColor = false;
            this.Jobs_Button.Click += new System.EventHandler(this.Jobs_Button_Click);
            // 
            // Applications_Button
            // 
            this.Applications_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Applications_Button.BackColor = System.Drawing.Color.White;
            this.Applications_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Applications_Button.Font = new System.Drawing.Font("Alata", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Applications_Button.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Applications_Button.Location = new System.Drawing.Point(0, 98);
            this.Applications_Button.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.Applications_Button.Name = "Applications_Button";
            this.Applications_Button.Size = new System.Drawing.Size(146, 39);
            this.Applications_Button.TabIndex = 3;
            this.Applications_Button.Text = "Applications";
            this.Applications_Button.UseVisualStyleBackColor = false;
            this.Applications_Button.Click += new System.EventHandler(this.Applications_Button_Click);
            // 
            // Interviews_Buttons
            // 
            this.Interviews_Buttons.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Interviews_Buttons.BackColor = System.Drawing.Color.White;
            this.Interviews_Buttons.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Interviews_Buttons.Font = new System.Drawing.Font("Alata", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Interviews_Buttons.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Interviews_Buttons.Location = new System.Drawing.Point(0, 147);
            this.Interviews_Buttons.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.Interviews_Buttons.Name = "Interviews_Buttons";
            this.Interviews_Buttons.Size = new System.Drawing.Size(146, 39);
            this.Interviews_Buttons.TabIndex = 4;
            this.Interviews_Buttons.Text = "Interviews";
            this.Interviews_Buttons.UseVisualStyleBackColor = false;
            this.Interviews_Buttons.Click += new System.EventHandler(this.Interviews_Buttons_Click);
            // 
            // HR_Staff_Button
            // 
            this.HR_Staff_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.HR_Staff_Button.BackColor = System.Drawing.Color.White;
            this.HR_Staff_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HR_Staff_Button.Font = new System.Drawing.Font("Alata", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HR_Staff_Button.ForeColor = System.Drawing.Color.DodgerBlue;
            this.HR_Staff_Button.Location = new System.Drawing.Point(0, 196);
            this.HR_Staff_Button.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.HR_Staff_Button.Name = "HR_Staff_Button";
            this.HR_Staff_Button.Size = new System.Drawing.Size(146, 39);
            this.HR_Staff_Button.TabIndex = 5;
            this.HR_Staff_Button.Text = "HR Staff";
            this.HR_Staff_Button.UseVisualStyleBackColor = false;
            this.HR_Staff_Button.Click += new System.EventHandler(this.HR_Staff_Button_Click);
            // 
            // Logout
            // 
            this.Logout.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Logout.BackColor = System.Drawing.Color.White;
            this.Logout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Logout.Font = new System.Drawing.Font("Alata", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Logout.ForeColor = System.Drawing.Color.Red;
            this.Logout.Location = new System.Drawing.Point(0, 385);
            this.Logout.Margin = new System.Windows.Forms.Padding(0, 150, 0, 0);
            this.Logout.Name = "Logout";
            this.Logout.Size = new System.Drawing.Size(146, 39);
            this.Logout.TabIndex = 6;
            this.Logout.Text = "Logout";
            this.Logout.UseVisualStyleBackColor = false;
            this.Logout.Click += new System.EventHandler(this.Logout_Click);
            // 
            // Content_Panel
            // 
            this.Content_Panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Content_Panel.Location = new System.Drawing.Point(220, 3);
            this.Content_Panel.Name = "Content_Panel";
            this.Content_Panel.Size = new System.Drawing.Size(1199, 667);
            this.Content_Panel.TabIndex = 2;
            // 
            // Sidebar_logo
            // 
            this.Sidebar_logo.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.Sidebar_logo.Image = global::HR_Manager.Properties.Resources.laptop__1_;
            this.Sidebar_logo.Location = new System.Drawing.Point(40, 59);
            this.Sidebar_logo.Margin = new System.Windows.Forms.Padding(0);
            this.Sidebar_logo.Name = "Sidebar_logo";
            this.Sidebar_logo.Size = new System.Drawing.Size(125, 58);
            this.Sidebar_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Sidebar_logo.TabIndex = 0;
            this.Sidebar_logo.TabStop = false;
            this.Sidebar_logo.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1422, 673);
            this.Controls.Add(this.Dashboard_Panel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Dashboard_FormClosed);
            this.Dashboard_Panel.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Sidebar_logo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel Dashboard_Panel;
        private System.Windows.Forms.PictureBox Sidebar_logo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label Dashboard_Label;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button Departments_Button;
        private System.Windows.Forms.Button Jobs_Button;
        private System.Windows.Forms.Button Applications_Button;
        private System.Windows.Forms.Button Interviews_Buttons;
        private System.Windows.Forms.Button HR_Staff_Button;
        private System.Windows.Forms.Panel Content_Panel;
        private System.Windows.Forms.Button Logout;
    }
}
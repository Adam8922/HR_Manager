namespace HR_Manager
{
    partial class View_Application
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(View_Application));
            this.ApplicationDataListView = new System.Windows.Forms.ListView();
            this.Reject_Button = new System.Windows.Forms.Button();
            this.Cancel_Button = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.Accept = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ApplicationDataListView
            // 
            this.ApplicationDataListView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ApplicationDataListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ApplicationDataListView.Font = new System.Drawing.Font("Alata", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ApplicationDataListView.ForeColor = System.Drawing.Color.MidnightBlue;
            this.ApplicationDataListView.HideSelection = false;
            this.ApplicationDataListView.Location = new System.Drawing.Point(0, 0);
            this.ApplicationDataListView.Name = "ApplicationDataListView";
            this.ApplicationDataListView.Size = new System.Drawing.Size(594, 529);
            this.ApplicationDataListView.TabIndex = 0;
            this.ApplicationDataListView.UseCompatibleStateImageBehavior = false;
            this.ApplicationDataListView.View = System.Windows.Forms.View.Details;
            // 
            // Reject_Button
            // 
            this.Reject_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Reject_Button.BackColor = System.Drawing.Color.Red;
            this.Reject_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Reject_Button.Font = new System.Drawing.Font("Alata", 9F);
            this.Reject_Button.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Reject_Button.Location = new System.Drawing.Point(240, 25);
            this.Reject_Button.Name = "Reject_Button";
            this.Reject_Button.Size = new System.Drawing.Size(114, 41);
            this.Reject_Button.TabIndex = 6;
            this.Reject_Button.Text = "Reject";
            this.Reject_Button.UseVisualStyleBackColor = false;
            this.Reject_Button.Click += new System.EventHandler(this.Reject_Button_Click);
            // 
            // Cancel_Button
            // 
            this.Cancel_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Cancel_Button.BackColor = System.Drawing.SystemColors.ControlDark;
            this.Cancel_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Cancel_Button.Font = new System.Drawing.Font("Alata", 9F);
            this.Cancel_Button.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Cancel_Button.Location = new System.Drawing.Point(54, 25);
            this.Cancel_Button.Name = "Cancel_Button";
            this.Cancel_Button.Size = new System.Drawing.Size(89, 41);
            this.Cancel_Button.TabIndex = 5;
            this.Cancel_Button.Text = "Cancel";
            this.Cancel_Button.UseVisualStyleBackColor = false;
            this.Cancel_Button.Click += new System.EventHandler(this.Cancel_Button_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer1.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel2_Paint);
            this.splitContainer1.Size = new System.Drawing.Size(594, 625);
            this.splitContainer1.SplitterDistance = 529;
            this.splitContainer1.TabIndex = 7;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.ApplicationDataListView);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(594, 529);
            this.panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.40265F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.40264F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.19471F));
            this.tableLayoutPanel1.Controls.Add(this.Accept, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.Reject_Button, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.Cancel_Button, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(594, 92);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // Accept
            // 
            this.Accept.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Accept.BackColor = System.Drawing.Color.Green;
            this.Accept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Accept.Font = new System.Drawing.Font("Alata", 9F);
            this.Accept.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Accept.Location = new System.Drawing.Point(438, 25);
            this.Accept.Name = "Accept";
            this.Accept.Size = new System.Drawing.Size(114, 41);
            this.Accept.TabIndex = 7;
            this.Accept.Text = "Accept";
            this.Accept.UseVisualStyleBackColor = false;
            this.Accept.Click += new System.EventHandler(this.Accept_Click);
            // 
            // View_Application
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(594, 625);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "View_Application";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Application";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListView ApplicationDataListView;

        private System.Windows.Forms.Button Reject_Button;
        private System.Windows.Forms.Button Cancel_Button;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button Accept;
        private System.Windows.Forms.Panel panel1;
    }
}
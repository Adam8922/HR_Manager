using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HR_Manager
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        public void LoadFormIntoPanel(Form childForm)
        {
            Content_Panel.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            Content_Panel.Controls.Add(childForm);
            childForm.Show();
        }

        // Then your button click becomes just one line:
        private void btnJobs_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new Departments_Manager());
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Jobs_Button_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new Jobs_Manager());
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            Login_Form loginForm = new Login_Form();
            loginForm.Show();
            this.Hide();
        }

        private void HR_Staff_Button_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new HR_Staff());
        }

        private void Interviews_Buttons_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new HR_Interviews());
        }

        private void Applications_Button_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new HR_Applications());
        }
    }
}

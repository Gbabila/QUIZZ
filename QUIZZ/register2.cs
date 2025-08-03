using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUIZZ
{
    public partial class register2 : Form
    {
        private bool isPasswordVisible;
        // Replace the declaration of cmbUserType and update its usage

        // Change this line:
        // private object cmbUserType;

        // To this:
        private ComboBox cmbUserType;

        public register2()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Use the ComboBox and TextBox controls as defined in your designer
            string userType = cmbUserType.SelectedItem?.ToString();
            string username = Emailtext.Text.Trim();

            if (string.IsNullOrEmpty(userType))
            {
                MessageBox.Show("Please select a user type.");
                return;
            }

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter your username.");
                return;
            }

            if (userType == "Admin")
            {
                admin adminForm = new admin(username);
                adminForm.Show();
                this.Hide();
            }
            else if (userType == "Student1")
            {
                student1 teacherForm = new student1(username);
                teacherForm.Show();
                this.Hide();
            }
        }

        private void buttnshow_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtPassword.PasswordChar = isPasswordVisible ? '\0' : '*';
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Data;
using System.Windows.Forms;

namespace Movie_Theater_Management_System
{
    public partial class Login : Form
    {
        DataAccess Da = new DataAccess();

        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            try
            {
                string query = "SELECT * FROM [User] WHERE UserName = '"
                               + txtUserName.Text + "' AND Password = '"
                               + txtPassword.Text + "';";

                DataTable dt = Da.ExecuteQuery(query);

                if (dt != null && dt.Rows.Count == 1)
                {
                    string role = dt.Rows[0]["Role"].ToString();

                    MessageBox.Show("Login Successful!");

                    this.Hide();

                    if (role == "Admin")
                    {
                        new Admin_Dashboard().Show();
                    }
                    else if (role == "Audience")
                    {
                        new CustomerDashboard().Show();
                    }
                    else
                    {
                        MessageBox.Show("Role not found!");
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        


        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        

        private void btnX_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
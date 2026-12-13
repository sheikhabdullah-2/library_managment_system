using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace library_managment_system
{
    public partial class Login : Form
    {
        string cs = @"Data Source=DESKTOP-HF7QLOB;Initial Catalog=LibraryDB;Integrated Security=True;Encrypt=False";
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            String user = tbusername.Text;
            String pass = tbpassword.Text;

            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "SELECT COUNT(*) FROM Admin WHERE Username=@username AND Password=@password";
               

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@username", tbusername.Text);
                cmd.Parameters.AddWithValue("@password", tbpassword.Text);

                conn.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 1)
                {
                    MessageBox.Show("Login Successful!");

                    Dashboard db = new Dashboard();
                    db.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password!");
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            tbusername.Text = "";
            tbpassword.Text = "";
        }

        private void tbusername_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void tbpassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

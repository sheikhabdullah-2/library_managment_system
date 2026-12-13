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
    public partial class Members : Form
    {
        SqlConnection conn;
        string cs = @"Data Source=SHEIKH1122;Initial Catalog= LibraryDB;Integrated Security=True;Encrypt=False";

        public Members()
        {
            InitializeComponent();
            conn = new SqlConnection(cs);

            LoadMembers();
        }

        private void LoadMembers()
        {
            try
            {
                string query = "SELECT * FROM Member";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearFields()
        {
            tbmemberid.Clear();
            tbname.Clear();
            tbemail.Clear();
            tbphone.Clear();
            tbaddress.Clear();
            tbsearch.Clear();

            tbmemberid.Focus();
        }
        private void Members_Load(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Dashboard db = new Dashboard();
            db.Show();
            this.Hide();

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO Member
                (Member_ID, Name, Email, Phone, Address)
                VALUES
                (@ID, @Name, @Email, @Phone, @Address)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(tbmemberid.Text));
                cmd.Parameters.AddWithValue("@Name", tbname.Text);
                cmd.Parameters.AddWithValue("@Email", tbemail.Text);
                cmd.Parameters.AddWithValue("@Phone", tbphone.Text);
                cmd.Parameters.AddWithValue("@Address", tbaddress.Text);

                conn.Open();

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Member Added Successfully!");

                LoadMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {

            try
            {
                string query = @"UPDATE Member SET
                Name = @Name,
                Email = @Email,
                Phone = @Phone,
                Address = @Address
                WHERE Member_ID = @ID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(tbmemberid.Text));
                cmd.Parameters.AddWithValue("@Name", tbname.Text);
                cmd.Parameters.AddWithValue("@Email", tbemail.Text);
                cmd.Parameters.AddWithValue("@Phone", tbphone.Text);
                cmd.Parameters.AddWithValue("@Address", tbaddress.Text);

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Member Updated Successfully!");

                    LoadMembers();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Member ID Not Found!");
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "DELETE FROM Member WHERE Member_ID = @ID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(tbmemberid.Text));

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Member Deleted Successfully!");

                    LoadMembers();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Member ID Not Found!");
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT * FROM Member
                WHERE Name LIKE @Search
                OR Email LIKE @Search
                OR Phone LIKE @Search";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Search", "%" + tbsearch.Text + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                tbmemberid.Text = row.Cells["Member_ID"].Value.ToString();
                tbname.Text = row.Cells["Name"].Value.ToString();
                tbemail.Text = row.Cells["Email"].Value.ToString();
                tbphone.Text = row.Cells["Phone"].Value.ToString();
                tbaddress.Text = row.Cells["Address"].Value.ToString();
            }
        }
    }
}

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
    public partial class Return_books : Form
    {
        SqlConnection conn;
        string cs = @"Data Source=SHEIKH1122;Initial Catalog= LibraryDB;Integrated Security=True;Encrypt=False";

        public Return_books()
        {
            InitializeComponent();
            conn = new SqlConnection(cs);
        }

        private void ClearFields()
        {
            tbreturnid.Clear();

            cbissueid.SelectedIndex = -1;

            dtpreturndate.Value = DateTime.Today;

            tbreturnid.Focus();
        }
        private void LoadIssueIDs()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Issue_ID FROM Issue", conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cbissueid.DataSource = dt;
                cbissueid.DisplayMember = "Issue_ID";
                cbissueid.ValueMember = "Issue_ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnback_Click(object sender, EventArgs e)
        {
            Dashboard db = new Dashboard();
            db.Show();
            this.Hide();

        }

        private void btnreturn_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO [Return]
                (Return_ID, Issue_ID, Return_Date)
                VALUES
                (@ReturnID, @IssueID, @ReturnDate)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ReturnID",
                    Convert.ToInt32(tbreturnid.Text));

                cmd.Parameters.AddWithValue("@IssueID",
                    Convert.ToInt32(cbissueid.SelectedValue));

                cmd.Parameters.AddWithValue("@ReturnDate",
                    dtpreturndate.Value.Date);

                conn.Open();

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Book Returned Successfully!");

                ClearFields();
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
    }
}

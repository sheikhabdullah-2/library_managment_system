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
    public partial class Issue_books : Form
    {
        SqlConnection conn;
        string cs = @"Data Source=SHEIKH1122;Initial Catalog= LibraryDB;Integrated Security=True;Encrypt=False";

        public Issue_books()
        {
            InitializeComponent();
            conn = new SqlConnection(cs);

            LoadBookIDs();
            LoadMemberIDs();
        }


        private void LoadBookIDs()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Book_ID FROM Book", conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cbbookid.DataSource = dt;
                cbbookid.DisplayMember = "Book_ID";
                cbbookid.ValueMember = "Book_ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        
        private void LoadMemberIDs()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Member_ID FROM Member", conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cbmemberid.DataSource = dt;
                cbmemberid.DisplayMember = "Member_ID";
                cbmemberid.ValueMember = "Member_ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearFields()
        {
            tbissueid.Clear();

            cbbookid.SelectedIndex = -1;
            cbmemberid.SelectedIndex = -1;

            dtpissuedate.Value = DateTime.Today;
            dtpduedate.Value = DateTime.Today;

            tbissueid.Focus();
        }
        private void btnback_Click(object sender, EventArgs e)
        {
            Dashboard db = new Dashboard();
            db.Show();
            this.Hide();

        }

        private void btnissue_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO Issue
                (Issue_ID, Book_ID, Member_ID, Issue_Date, Due_Date)
                VALUES
                (@IssueID, @BookID, @MemberID, @IssueDate, @DueDate)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IssueID",
                    Convert.ToInt32(tbissueid.Text));

                cmd.Parameters.AddWithValue("@BookID",
                    Convert.ToInt32(cbbookid.SelectedValue));

                cmd.Parameters.AddWithValue("@MemberID",
                    Convert.ToInt32(cbmemberid.SelectedValue));

                cmd.Parameters.AddWithValue("@IssueDate",
                    dtpissuedate.Value.Date);

                cmd.Parameters.AddWithValue("@DueDate",
                    dtpduedate.Value.Date);

                conn.Open();

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Book Issued Successfully!");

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

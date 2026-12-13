using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace library_managment_system
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void btnbook_Click(object sender, EventArgs e)
        {
            Books b = new Books();
            b.Show();
            this.Hide();

        }

        private void btnmember_Click(object sender, EventArgs e)
        {
            Members m = new Members();
            m.Show();
            this.Hide();

        }

        private void btnissuebook_Click(object sender, EventArgs e)
        {
            Issue_books ib = new Issue_books();
            ib.Show();
            this.Hide();

        }

        private void btnreturnbook_Click(object sender, EventArgs e)
        {
            Return_books rb = new Return_books();
            rb.Show();
            this.Hide();

        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            l.Show();
            this.Hide();

        }
    }
}

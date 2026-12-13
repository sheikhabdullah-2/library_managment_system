namespace library_managment_system
{
    partial class Books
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnback = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblbookid = new System.Windows.Forms.Label();
            this.lblisbn = new System.Windows.Forms.Label();
            this.lbladminid = new System.Windows.Forms.Label();
            this.lbltitle = new System.Windows.Forms.Label();
            this.lblauthor = new System.Windows.Forms.Label();
            this.lblcategory = new System.Windows.Forms.Label();
            this.lblquantity = new System.Windows.Forms.Label();
            this.lblsearch = new System.Windows.Forms.Label();
            this.tbisbn = new System.Windows.Forms.TextBox();
            this.tbadminid = new System.Windows.Forms.TextBox();
            this.tbtitle = new System.Windows.Forms.TextBox();
            this.tbauthor = new System.Windows.Forms.TextBox();
            this.tbcategory = new System.Windows.Forms.TextBox();
            this.tbquantity = new System.Windows.Forms.TextBox();
            this.tbsearch = new System.Windows.Forms.TextBox();
            this.tbbookid = new System.Windows.Forms.TextBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel1.Controls.Add(this.btnback);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-8, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1134, 97);
            this.panel1.TabIndex = 5;
            // 
            // btnback
            // 
            this.btnback.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnback.Location = new System.Drawing.Point(41, 21);
            this.btnback.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(112, 66);
            this.btnback.TabIndex = 28;
            this.btnback.Text = "BACK";
            this.btnback.UseVisualStyleBackColor = true;
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(266, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(587, 64);
            this.label1.TabIndex = 0;
            this.label1.Text = "BOOKS MANAGEMENT";
            // 
            // lblbookid
            // 
            this.lblbookid.AutoSize = true;
            this.lblbookid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbookid.Location = new System.Drawing.Point(162, 140);
            this.lblbookid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblbookid.Name = "lblbookid";
            this.lblbookid.Size = new System.Drawing.Size(69, 20);
            this.lblbookid.TabIndex = 6;
            this.lblbookid.Text = "BookID";
            // 
            // lblisbn
            // 
            this.lblisbn.AutoSize = true;
            this.lblisbn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblisbn.Location = new System.Drawing.Point(162, 186);
            this.lblisbn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblisbn.Name = "lblisbn";
            this.lblisbn.Size = new System.Drawing.Size(51, 20);
            this.lblisbn.TabIndex = 7;
            this.lblisbn.Text = "ISBN";
            // 
            // lbladminid
            // 
            this.lbladminid.AutoSize = true;
            this.lbladminid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbladminid.Location = new System.Drawing.Point(162, 225);
            this.lbladminid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbladminid.Name = "lbladminid";
            this.lbladminid.Size = new System.Drawing.Size(78, 20);
            this.lbladminid.TabIndex = 8;
            this.lbladminid.Text = "AdminID";
            // 
            // lbltitle
            // 
            this.lbltitle.AutoSize = true;
            this.lbltitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.Location = new System.Drawing.Point(162, 265);
            this.lbltitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(43, 20);
            this.lbltitle.TabIndex = 9;
            this.lbltitle.Text = "Title";
            // 
            // lblauthor
            // 
            this.lblauthor.AutoSize = true;
            this.lblauthor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblauthor.Location = new System.Drawing.Point(162, 308);
            this.lblauthor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblauthor.Name = "lblauthor";
            this.lblauthor.Size = new System.Drawing.Size(63, 20);
            this.lblauthor.TabIndex = 10;
            this.lblauthor.Text = "Author";
            // 
            // lblcategory
            // 
            this.lblcategory.AutoSize = true;
            this.lblcategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcategory.Location = new System.Drawing.Point(162, 357);
            this.lblcategory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblcategory.Name = "lblcategory";
            this.lblcategory.Size = new System.Drawing.Size(81, 20);
            this.lblcategory.TabIndex = 11;
            this.lblcategory.Text = "Category";
            // 
            // lblquantity
            // 
            this.lblquantity.AutoSize = true;
            this.lblquantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblquantity.Location = new System.Drawing.Point(162, 403);
            this.lblquantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblquantity.Name = "lblquantity";
            this.lblquantity.Size = new System.Drawing.Size(76, 20);
            this.lblquantity.TabIndex = 12;
            this.lblquantity.Text = "Quantity";
            // 
            // lblsearch
            // 
            this.lblsearch.AutoSize = true;
            this.lblsearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsearch.Location = new System.Drawing.Point(162, 453);
            this.lblsearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblsearch.Name = "lblsearch";
            this.lblsearch.Size = new System.Drawing.Size(66, 20);
            this.lblsearch.TabIndex = 13;
            this.lblsearch.Text = "Search";
            // 
            // tbisbn
            // 
            this.tbisbn.Location = new System.Drawing.Point(278, 175);
            this.tbisbn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbisbn.Name = "tbisbn";
            this.tbisbn.Size = new System.Drawing.Size(148, 26);
            this.tbisbn.TabIndex = 14;
            // 
            // tbadminid
            // 
            this.tbadminid.Location = new System.Drawing.Point(278, 214);
            this.tbadminid.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbadminid.Name = "tbadminid";
            this.tbadminid.Size = new System.Drawing.Size(148, 26);
            this.tbadminid.TabIndex = 15;
            // 
            // tbtitle
            // 
            this.tbtitle.Location = new System.Drawing.Point(278, 254);
            this.tbtitle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbtitle.Name = "tbtitle";
            this.tbtitle.Size = new System.Drawing.Size(148, 26);
            this.tbtitle.TabIndex = 16;
            // 
            // tbauthor
            // 
            this.tbauthor.Location = new System.Drawing.Point(278, 297);
            this.tbauthor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbauthor.Name = "tbauthor";
            this.tbauthor.Size = new System.Drawing.Size(148, 26);
            this.tbauthor.TabIndex = 17;
            // 
            // tbcategory
            // 
            this.tbcategory.Location = new System.Drawing.Point(278, 346);
            this.tbcategory.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbcategory.Name = "tbcategory";
            this.tbcategory.Size = new System.Drawing.Size(148, 26);
            this.tbcategory.TabIndex = 18;
            // 
            // tbquantity
            // 
            this.tbquantity.Location = new System.Drawing.Point(278, 392);
            this.tbquantity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbquantity.Name = "tbquantity";
            this.tbquantity.Size = new System.Drawing.Size(148, 26);
            this.tbquantity.TabIndex = 19;
            // 
            // tbsearch
            // 
            this.tbsearch.Location = new System.Drawing.Point(278, 447);
            this.tbsearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbsearch.Name = "tbsearch";
            this.tbsearch.Size = new System.Drawing.Size(307, 26);
            this.tbsearch.TabIndex = 20;
            // 
            // tbbookid
            // 
            this.tbbookid.Location = new System.Drawing.Point(278, 129);
            this.tbbookid.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbbookid.Name = "tbbookid";
            this.tbbookid.Size = new System.Drawing.Size(148, 26);
            this.tbbookid.TabIndex = 21;
            // 
            // btnsearch
            // 
            this.btnsearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.Location = new System.Drawing.Point(615, 438);
            this.btnsearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(112, 35);
            this.btnsearch.TabIndex = 22;
            this.btnsearch.Text = "SEARCH";
            this.btnsearch.UseVisualStyleBackColor = true;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // btnadd
            // 
            this.btnadd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadd.Location = new System.Drawing.Point(853, 115);
            this.btnadd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(136, 66);
            this.btnadd.TabIndex = 23;
            this.btnadd.Text = "ADD";
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.Location = new System.Drawing.Point(853, 193);
            this.btnupdate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(136, 66);
            this.btnupdate.TabIndex = 24;
            this.btnupdate.Text = "UPDATE";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btndelete
            // 
            this.btndelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.Location = new System.Drawing.Point(853, 275);
            this.btndelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(136, 66);
            this.btndelete.TabIndex = 25;
            this.btndelete.Text = "DELETE";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnclear
            // 
            this.btnclear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.Location = new System.Drawing.Point(853, 357);
            this.btnclear.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(136, 66);
            this.btnclear.TabIndex = 26;
            this.btnclear.Text = "CLEAR";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(-8, 506);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.Size = new System.Drawing.Size(1134, 231);
            this.dataGridView1.TabIndex = 27;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Books
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1116, 717);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.btnsearch);
            this.Controls.Add(this.tbbookid);
            this.Controls.Add(this.tbsearch);
            this.Controls.Add(this.tbquantity);
            this.Controls.Add(this.tbcategory);
            this.Controls.Add(this.tbauthor);
            this.Controls.Add(this.tbtitle);
            this.Controls.Add(this.tbadminid);
            this.Controls.Add(this.tbisbn);
            this.Controls.Add(this.lblsearch);
            this.Controls.Add(this.lblquantity);
            this.Controls.Add(this.lblcategory);
            this.Controls.Add(this.lblauthor);
            this.Controls.Add(this.lbltitle);
            this.Controls.Add(this.lbladminid);
            this.Controls.Add(this.lblisbn);
            this.Controls.Add(this.lblbookid);
            this.Controls.Add(this.panel1);
            this.Name = "Books";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblbookid;
        private System.Windows.Forms.Label lblisbn;
        private System.Windows.Forms.Label lbladminid;
        private System.Windows.Forms.Label lbltitle;
        private System.Windows.Forms.Label lblauthor;
        private System.Windows.Forms.Label lblcategory;
        private System.Windows.Forms.Label lblquantity;
        private System.Windows.Forms.Label lblsearch;
        private System.Windows.Forms.TextBox tbisbn;
        private System.Windows.Forms.TextBox tbadminid;
        private System.Windows.Forms.TextBox tbtitle;
        private System.Windows.Forms.TextBox tbauthor;
        private System.Windows.Forms.TextBox tbcategory;
        private System.Windows.Forms.TextBox tbquantity;
        private System.Windows.Forms.TextBox tbsearch;
        private System.Windows.Forms.TextBox tbbookid;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnback;
    }
}
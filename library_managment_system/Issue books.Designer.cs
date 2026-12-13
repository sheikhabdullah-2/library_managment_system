namespace library_managment_system
{
    partial class Issue_books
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
            this.btnclear = new System.Windows.Forms.Button();
            this.btnissue = new System.Windows.Forms.Button();
            this.tbissueid = new System.Windows.Forms.TextBox();
            this.lblissueid = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnback = new System.Windows.Forms.Button();
            this.lblduedate = new System.Windows.Forms.Label();
            this.lblissuedate = new System.Windows.Forms.Label();
            this.lblmemberid = new System.Windows.Forms.Label();
            this.lblbookid = new System.Windows.Forms.Label();
            this.cbmemberid = new System.Windows.Forms.ComboBox();
            this.cbbookid = new System.Windows.Forms.ComboBox();
            this.dtpissuedate = new System.Windows.Forms.DateTimePicker();
            this.dtpduedate = new System.Windows.Forms.DateTimePicker();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnclear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.Location = new System.Drawing.Point(724, 267);
            this.btnclear.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(132, 53);
            this.btnclear.TabIndex = 47;
            this.btnclear.Text = "CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnissue
            // 
            this.btnissue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnissue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnissue.Location = new System.Drawing.Point(724, 175);
            this.btnissue.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnissue.Name = "btnissue";
            this.btnissue.Size = new System.Drawing.Size(132, 53);
            this.btnissue.TabIndex = 46;
            this.btnissue.Text = "ISSUE";
            this.btnissue.UseVisualStyleBackColor = false;
            this.btnissue.Click += new System.EventHandler(this.btnissue_Click);
            // 
            // tbissueid
            // 
            this.tbissueid.Location = new System.Drawing.Point(237, 102);
            this.tbissueid.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbissueid.Name = "tbissueid";
            this.tbissueid.Size = new System.Drawing.Size(170, 22);
            this.tbissueid.TabIndex = 44;
            // 
            // lblissueid
            // 
            this.lblissueid.AutoSize = true;
            this.lblissueid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblissueid.Location = new System.Drawing.Point(117, 107);
            this.lblissueid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblissueid.Name = "lblissueid";
            this.lblissueid.Size = new System.Drawing.Size(61, 17);
            this.lblissueid.TabIndex = 29;
            this.lblissueid.Text = "IssueID";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(275, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(461, 52);
            this.label1.TabIndex = 0;
            this.label1.Text = "ISSUE MANAGEMENT";
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-9, -2);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 78);
            this.panel1.TabIndex = 28;
            // 
            // btnback
            // 
            this.btnback.BackColor = System.Drawing.Color.LightGray;
            this.btnback.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnback.Location = new System.Drawing.Point(108, 444);
            this.btnback.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(132, 53);
            this.btnback.TabIndex = 59;
            this.btnback.Text = "BACK";
            this.btnback.UseVisualStyleBackColor = false;
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // lblduedate
            // 
            this.lblduedate.AutoSize = true;
            this.lblduedate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblduedate.Location = new System.Drawing.Point(117, 341);
            this.lblduedate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblduedate.Name = "lblduedate";
            this.lblduedate.Size = new System.Drawing.Size(76, 17);
            this.lblduedate.TabIndex = 51;
            this.lblduedate.Text = "Due Date";
            // 
            // lblissuedate
            // 
            this.lblissuedate.AutoSize = true;
            this.lblissuedate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblissuedate.Location = new System.Drawing.Point(117, 286);
            this.lblissuedate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblissuedate.Name = "lblissuedate";
            this.lblissuedate.Size = new System.Drawing.Size(85, 17);
            this.lblissuedate.TabIndex = 52;
            this.lblissuedate.Text = "Issue Date";
            // 
            // lblmemberid
            // 
            this.lblmemberid.AutoSize = true;
            this.lblmemberid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmemberid.Location = new System.Drawing.Point(117, 226);
            this.lblmemberid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblmemberid.Name = "lblmemberid";
            this.lblmemberid.Size = new System.Drawing.Size(80, 17);
            this.lblmemberid.TabIndex = 53;
            this.lblmemberid.Text = "MemberID";
            // 
            // lblbookid
            // 
            this.lblbookid.AutoSize = true;
            this.lblbookid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbookid.Location = new System.Drawing.Point(117, 166);
            this.lblbookid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblbookid.Name = "lblbookid";
            this.lblbookid.Size = new System.Drawing.Size(59, 17);
            this.lblbookid.TabIndex = 54;
            this.lblbookid.Text = "BookID";
            // 
            // cbmemberid
            // 
            this.cbmemberid.FormattingEnabled = true;
            this.cbmemberid.Location = new System.Drawing.Point(237, 220);
            this.cbmemberid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbmemberid.Name = "cbmemberid";
            this.cbmemberid.Size = new System.Drawing.Size(170, 24);
            this.cbmemberid.TabIndex = 55;
            // 
            // cbbookid
            // 
            this.cbbookid.FormattingEnabled = true;
            this.cbbookid.Location = new System.Drawing.Point(237, 160);
            this.cbbookid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbbookid.Name = "cbbookid";
            this.cbbookid.Size = new System.Drawing.Size(170, 24);
            this.cbbookid.TabIndex = 56;
            // 
            // dtpissuedate
            // 
            this.dtpissuedate.Location = new System.Drawing.Point(237, 282);
            this.dtpissuedate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpissuedate.Name = "dtpissuedate";
            this.dtpissuedate.Size = new System.Drawing.Size(276, 22);
            this.dtpissuedate.TabIndex = 57;
            // 
            // dtpduedate
            // 
            this.dtpduedate.Location = new System.Drawing.Point(237, 336);
            this.dtpduedate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpduedate.Name = "dtpduedate";
            this.dtpduedate.Size = new System.Drawing.Size(276, 22);
            this.dtpduedate.TabIndex = 58;
            // 
            // Issue_books
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 537);
            this.Controls.Add(this.btnback);
            this.Controls.Add(this.dtpduedate);
            this.Controls.Add(this.dtpissuedate);
            this.Controls.Add(this.cbbookid);
            this.Controls.Add(this.cbmemberid);
            this.Controls.Add(this.lblbookid);
            this.Controls.Add(this.lblmemberid);
            this.Controls.Add(this.lblissuedate);
            this.Controls.Add(this.lblduedate);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btnissue);
            this.Controls.Add(this.tbissueid);
            this.Controls.Add(this.lblissueid);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Issue_books";
            this.Text = "Issue_books";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnissue;
        private System.Windows.Forms.TextBox tbissueid;
        private System.Windows.Forms.Label lblissueid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblduedate;
        private System.Windows.Forms.Label lblissuedate;
        private System.Windows.Forms.Label lblmemberid;
        private System.Windows.Forms.Label lblbookid;
        private System.Windows.Forms.ComboBox cbmemberid;
        private System.Windows.Forms.ComboBox cbbookid;
        private System.Windows.Forms.DateTimePicker dtpissuedate;
        private System.Windows.Forms.DateTimePicker dtpduedate;
        private System.Windows.Forms.Button btnback;
    }
}
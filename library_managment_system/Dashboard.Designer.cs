namespace library_managment_system
{
    partial class Dashboard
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnbook = new System.Windows.Forms.Button();
            this.btnmember = new System.Windows.Forms.Button();
            this.btnissuebook = new System.Windows.Forms.Button();
            this.btnreturnbook = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1067, 78);
            this.panel1.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(366, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(291, 52);
            this.label1.TabIndex = 0;
            this.label1.Text = "DASHBOARD";
            // 
            // btnbook
            // 
            this.btnbook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnbook.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbook.Location = new System.Drawing.Point(200, 130);
            this.btnbook.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnbook.Name = "btnbook";
            this.btnbook.Size = new System.Drawing.Size(268, 154);
            this.btnbook.TabIndex = 5;
            this.btnbook.Text = "BOOK";
            this.btnbook.UseVisualStyleBackColor = false;
            this.btnbook.Click += new System.EventHandler(this.btnbook_Click);
            // 
            // btnmember
            // 
            this.btnmember.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnmember.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.btnmember.Location = new System.Drawing.Point(585, 130);
            this.btnmember.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnmember.Name = "btnmember";
            this.btnmember.Size = new System.Drawing.Size(268, 154);
            this.btnmember.TabIndex = 6;
            this.btnmember.Text = "MEMBER";
            this.btnmember.UseVisualStyleBackColor = false;
            this.btnmember.Click += new System.EventHandler(this.btnmember_Click);
            // 
            // btnissuebook
            // 
            this.btnissuebook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnissuebook.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.btnissuebook.Location = new System.Drawing.Point(200, 322);
            this.btnissuebook.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnissuebook.Name = "btnissuebook";
            this.btnissuebook.Size = new System.Drawing.Size(268, 154);
            this.btnissuebook.TabIndex = 7;
            this.btnissuebook.Text = "ISSUE BOOK";
            this.btnissuebook.UseVisualStyleBackColor = false;
            this.btnissuebook.Click += new System.EventHandler(this.btnissuebook_Click);
            // 
            // btnreturnbook
            // 
            this.btnreturnbook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnreturnbook.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.btnreturnbook.Location = new System.Drawing.Point(585, 322);
            this.btnreturnbook.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnreturnbook.Name = "btnreturnbook";
            this.btnreturnbook.Size = new System.Drawing.Size(268, 154);
            this.btnreturnbook.TabIndex = 8;
            this.btnreturnbook.Text = "RETURN BOOK";
            this.btnreturnbook.UseVisualStyleBackColor = false;
            this.btnreturnbook.Click += new System.EventHandler(this.btnreturnbook_Click);
            // 
            // btnlogout
            // 
            this.btnlogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.Location = new System.Drawing.Point(200, 510);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(159, 28);
            this.btnlogout.TabIndex = 9;
            this.btnlogout.Text = "LOGOUT";
            this.btnlogout.UseVisualStyleBackColor = true;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.btnreturnbook);
            this.Controls.Add(this.btnissuebook);
            this.Controls.Add(this.btnmember);
            this.Controls.Add(this.btnbook);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Dashboard";
            this.Text = "Dashboard";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnbook;
        private System.Windows.Forms.Button btnmember;
        private System.Windows.Forms.Button btnissuebook;
        private System.Windows.Forms.Button btnreturnbook;
        private System.Windows.Forms.Button btnlogout;
    }
}
namespace SerwerNotatek
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblUsers;
        public System.Windows.Forms.ListBox lstUsers;
        private System.Windows.Forms.Label lblNotes;
        public System.Windows.Forms.ListBox lstNotes;
        private System.Windows.Forms.Label lblContent;
        public System.Windows.Forms.TextBox txtContent;
        private System.Windows.Forms.Label lblPassword;
        public System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnDecrypt;
        private System.Windows.Forms.Label lblSearch;
        public System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnRefresh;
        public System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUsers = new Label();
            lstUsers = new ListBox();
            lblNotes = new Label();
            lstNotes = new ListBox();
            lblContent = new Label();
            txtContent = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnDecrypt = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnSave = new Button();
            btnRefresh = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblUsers
            // 
            lblUsers.AutoSize = true;
            lblUsers.Location = new Point(12, 12);
            lblUsers.Margin = new Padding(4, 0, 4, 0);
            lblUsers.Name = "lblUsers";
            lblUsers.Size = new Size(77, 15);
            lblUsers.TabIndex = 0;
            lblUsers.Text = "Użytkownicy:";
            // 
            // lstUsers
            // 
            lstUsers.FormattingEnabled = true;
            lstUsers.ItemHeight = 15;
            lstUsers.Location = new Point(12, 35);
            lstUsers.Margin = new Padding(4, 3, 4, 3);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(291, 334);
            lstUsers.TabIndex = 1;
            lstUsers.SelectedIndexChanged += lstUsers_SelectedIndexChanged;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(327, 12);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(49, 15);
            lblNotes.TabIndex = 2;
            lblNotes.Text = "Notatki:";
            // 
            // lstNotes
            // 
            lstNotes.FormattingEnabled = true;
            lstNotes.ItemHeight = 15;
            lstNotes.Location = new Point(327, 35);
            lstNotes.Margin = new Padding(4, 3, 4, 3);
            lstNotes.Name = "lstNotes";
            lstNotes.Size = new Size(408, 184);
            lstNotes.TabIndex = 3;
            lstNotes.SelectedIndexChanged += lstNotes_SelectedIndexChanged;
            // 
            // lblContent
            // 
            lblContent.AutoSize = true;
            lblContent.Location = new Point(327, 231);
            lblContent.Margin = new Padding(4, 0, 4, 0);
            lblContent.Name = "lblContent";
            lblContent.Size = new Size(64, 15);
            lblContent.TabIndex = 4;
            lblContent.Text = "Zawartość:";
            // 
            // txtContent
            // 
            txtContent.Location = new Point(327, 254);
            txtContent.Margin = new Padding(4, 3, 4, 3);
            txtContent.Multiline = true;
            txtContent.Name = "txtContent";
            txtContent.ReadOnly = true;
            txtContent.ScrollBars = ScrollBars.Vertical;
            txtContent.Size = new Size(408, 115);
            txtContent.TabIndex = 5;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(327, 381);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(40, 15);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Hasło:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(385, 381);
            txtPassword.Margin = new Padding(4, 3, 4, 3);
            txtPassword.Name = "txtPassword";
            txtPassword.ReadOnly = true;
            txtPassword.Size = new Size(174, 23);
            txtPassword.TabIndex = 7;
            // 
            // btnDecrypt
            // 
            btnDecrypt.Location = new Point(572, 381);
            btnDecrypt.Margin = new Padding(4, 3, 4, 3);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(93, 27);
            btnDecrypt.TabIndex = 8;
            btnDecrypt.Text = "Odszyfruj";
            btnDecrypt.UseVisualStyleBackColor = true;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 404);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(43, 15);
            lblSearch.TabIndex = 9;
            lblSearch.Text = "Szukaj:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(58, 404);
            txtSearch.Margin = new Padding(4, 3, 4, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(174, 23);
            txtSearch.TabIndex = 10;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(245, 404);
            btnSearch.Margin = new Padding(4, 3, 4, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(82, 27);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Szukaj";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(12, 450);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(117, 35);
            btnSave.TabIndex = 12;
            btnSave.Text = "Zapisz XML";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(140, 450);
            btnRefresh.Margin = new Padding(4, 3, 4, 3);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(117, 35);
            btnRefresh.TabIndex = 13;
            btnRefresh.Text = "Odśwież";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += RefreshBtn_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(327, 438);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 15);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "Status:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(770, 496);
            Controls.Add(lblStatus);
            Controls.Add(btnRefresh);
            Controls.Add(btnSave);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnDecrypt);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtContent);
            Controls.Add(lblContent);
            Controls.Add(lstNotes);
            Controls.Add(lblNotes);
            Controls.Add(lstUsers);
            Controls.Add(lblUsers);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Serwer Notatek";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
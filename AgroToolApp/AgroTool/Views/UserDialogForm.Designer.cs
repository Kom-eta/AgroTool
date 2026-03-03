namespace AgroTool.Views
{
    partial class UserDialogForm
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
            txtUsername = new TextBox();
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            txtPosition = new TextBox();
            txtPhone = new TextBox();
            txtPassword = new TextBox();
            btnGenerate = new Button();
            btnOk = new Button();
            btnCancel = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblUsername = new Label();
            lblFullName = new Label();
            lblEmail = new Label();
            lblPosition = new Label();
            lblPhone = new Label();
            lblRole = new Label();
            lblPassword = new Label();
            cmbRole = new ComboBox();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Cursor = Cursors.IBeam;
            txtUsername.Location = new Point(212, 3);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(461, 27);
            txtUsername.TabIndex = 0;
            // 
            // txtFullName
            // 
            txtFullName.Cursor = Cursors.IBeam;
            txtFullName.Location = new Point(212, 40);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(461, 27);
            txtFullName.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Cursor = Cursors.IBeam;
            txtEmail.Location = new Point(212, 75);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(461, 27);
            txtEmail.TabIndex = 2;
            // 
            // txtPosition
            // 
            txtPosition.Cursor = Cursors.IBeam;
            txtPosition.Location = new Point(212, 111);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(461, 27);
            txtPosition.TabIndex = 3;
            // 
            // txtPhone
            // 
            txtPhone.Cursor = Cursors.IBeam;
            txtPhone.Location = new Point(212, 146);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(461, 27);
            txtPhone.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.Cursor = Cursors.IBeam;
            txtPassword.Location = new Point(212, 239);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(461, 27);
            txtPassword.TabIndex = 5;
            // 
            // btnGenerate
            // 
            btnGenerate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatAppearance.BorderColor = Color.Black;
            btnGenerate.FlatAppearance.BorderSize = 2;
            btnGenerate.Font = new Font("Bahnschrift SemiCondensed", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnGenerate.Location = new Point(470, 274);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(205, 36);
            btnGenerate.TabIndex = 7;
            btnGenerate.Text = "Сгенерировать пароль";
            btnGenerate.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.FromArgb(192, 255, 192);
            btnOk.Cursor = Cursors.Hand;
            btnOk.Font = new Font("Bahnschrift SemiBold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnOk.Location = new Point(3, 365);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(146, 56);
            btnOk.TabIndex = 8;
            btnOk.Text = "ОК";
            btnOk.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BackColor = Color.FromArgb(255, 192, 192);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Font = new Font("Bahnschrift SemiBold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.Location = new Point(527, 365);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(148, 56);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30.8259583F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 69.17404F));
            tableLayoutPanel1.Controls.Add(txtUsername, 1, 0);
            tableLayoutPanel1.Controls.Add(txtEmail, 1, 2);
            tableLayoutPanel1.Controls.Add(txtFullName, 1, 1);
            tableLayoutPanel1.Controls.Add(txtPosition, 1, 3);
            tableLayoutPanel1.Controls.Add(lblUsername, 0, 0);
            tableLayoutPanel1.Controls.Add(lblFullName, 0, 1);
            tableLayoutPanel1.Controls.Add(lblEmail, 0, 2);
            tableLayoutPanel1.Controls.Add(lblPosition, 0, 3);
            tableLayoutPanel1.Controls.Add(txtPhone, 1, 4);
            tableLayoutPanel1.Controls.Add(lblPhone, 0, 4);
            tableLayoutPanel1.Controls.Add(btnOk, 0, 8);
            tableLayoutPanel1.Controls.Add(btnCancel, 1, 8);
            tableLayoutPanel1.Controls.Add(lblRole, 0, 5);
            tableLayoutPanel1.Controls.Add(lblPassword, 0, 6);
            tableLayoutPanel1.Controls.Add(txtPassword, 1, 6);
            tableLayoutPanel1.Controls.Add(cmbRole, 1, 5);
            tableLayoutPanel1.Controls.Add(btnGenerate, 1, 7);
            tableLayoutPanel1.Location = new Point(15, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 9;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 51.38889F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 48.61111F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 91F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tableLayoutPanel1.Size = new Size(678, 426);
            tableLayoutPanel1.TabIndex = 10;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Bahnschrift", 10.2F);
            lblUsername.Location = new Point(3, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(58, 21);
            lblUsername.TabIndex = 11;
            lblUsername.Text = "Логин";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Bahnschrift", 10.2F);
            lblFullName.Location = new Point(3, 37);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(46, 21);
            lblFullName.TabIndex = 12;
            lblFullName.Text = "ФИО";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Bahnschrift", 10.2F);
            lblEmail.Location = new Point(3, 72);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(53, 21);
            lblEmail.TabIndex = 13;
            lblEmail.Text = "Email";
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Font = new Font("Bahnschrift", 10.2F);
            lblPosition.Location = new Point(3, 108);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(97, 21);
            lblPosition.TabIndex = 14;
            lblPosition.Text = "Должность";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Bahnschrift", 10.2F);
            lblPhone.Location = new Point(3, 143);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(76, 21);
            lblPhone.TabIndex = 15;
            lblPhone.Text = "Телефон";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Bahnschrift", 10.2F);
            lblRole.Location = new Point(3, 180);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(48, 21);
            lblRole.TabIndex = 17;
            lblRole.Text = "Роль";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Bahnschrift", 10.2F);
            lblPassword.Location = new Point(3, 236);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(68, 21);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "Пароль";
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(212, 183);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(463, 28);
            cmbRole.TabIndex = 16;
            // 
            // UserDialogForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(705, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "UserDialogForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UserDialogForm";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPosition;
        private TextBox txtPhone;
        private TextBox txtPassword;
        private Button btnGenerate;
        private Button btnOk;
        private Button btnCancel;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblPassword;
        private Label lblUsername;
        private Label lblFullName;
        private Label lblEmail;
        private Label lblPosition;
        private Label lblPhone;
        private ComboBox cmbRole;
        private Label lblRole;
    }
}
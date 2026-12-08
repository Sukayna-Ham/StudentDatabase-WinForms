#nullable enable

namespace WinFormsApp10
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            panel3 = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panel2 = new Panel();
            lblDetailsHint = new Label();
            lblDetailsTitle = new Label();
            txtStudentID = new TextBox();
            txtPhone = new MaskedTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtStudentName = new TextBox();
            txtEmail = new TextBox();
            dtpDOB = new DateTimePicker();
            btnRegister = new Button();
            errorProvider1 = new ErrorProvider(components);
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 0, 64);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(57, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(966, 612);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(lblSubtitle);
            panel3.Controls.Add(lblTitle);
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(966, 125);
            panel3.TabIndex = 8;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(207, 219, 236);
            lblSubtitle.Location = new Point(31, 77);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(335, 23);
            lblSubtitle.TabIndex = 8;
            lblSubtitle.Text = "Enter the student's information to register.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(22, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(513, 50);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Student Registration System";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblDetailsHint);
            panel2.Controls.Add(lblDetailsTitle);
            panel2.Controls.Add(txtStudentID);
            panel2.Controls.Add(txtPhone);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txtStudentName);
            panel2.Controls.Add(txtEmail);
            panel2.Controls.Add(dtpDOB);
            panel2.Controls.Add(btnRegister);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(960, 606);
            panel2.TabIndex = 8;
            panel2.Paint += panel2_Paint;
            // 
            // lblDetailsHint
            // 
            lblDetailsHint.AutoSize = true;
            lblDetailsHint.Font = new Font("Segoe UI", 9.5F);
            lblDetailsHint.ForeColor = Color.FromArgb(112, 130, 154);
            lblDetailsHint.Location = new Point(30, 179);
            lblDetailsHint.Name = "lblDetailsHint";
            lblDetailsHint.Size = new Size(292, 21);
            lblDetailsHint.TabIndex = 9;
            lblDetailsHint.Text = "Complete each field, then select Register.";
            // 
            // lblDetailsTitle
            // 
            lblDetailsTitle.AutoSize = true;
            lblDetailsTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblDetailsTitle.ForeColor = Color.FromArgb(34, 54, 81);
            lblDetailsTitle.Location = new Point(27, 144);
            lblDetailsTitle.Name = "lblDetailsTitle";
            lblDetailsTitle.Size = new Size(191, 35);
            lblDetailsTitle.TabIndex = 8;
            lblDetailsTitle.Text = "Student details";
            // 
            // txtStudentID
            // 
            txtStudentID.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtStudentID.BorderStyle = BorderStyle.FixedSingle;
            txtStudentID.Font = new Font("Segoe UI", 10F);
            txtStudentID.Location = new Point(490, 251);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.PlaceholderText = "Digits only";
            txtStudentID.Size = new Size(427, 30);
            txtStudentID.TabIndex = 7;
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.HidePromptOnLeave = true;
            txtPhone.Location = new Point(490, 325);
            txtPhone.Mask = "(964) 000-000-0000";
            txtPhone.Name = "txtPhone";
            txtPhone.PromptChar = ' ';
            txtPhone.Size = new Size(421, 30);
            txtPhone.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F);
            label1.ForeColor = Color.FromArgb(35, 57, 84);
            label1.Location = new Point(28, 227);
            label1.Name = "label1";
            label1.Size = new Size(109, 21);
            label1.TabIndex = 2;
            label1.Text = "Student Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(35, 57, 84);
            label2.Location = new Point(490, 227);
            label2.Name = "label2";
            label2.Size = new Size(82, 21);
            label2.TabIndex = 3;
            label2.Text = "Student ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(35, 57, 84);
            label3.Location = new Point(30, 299);
            label3.Name = "label3";
            label3.Size = new Size(108, 21);
            label3.TabIndex = 4;
            label3.Text = "Email Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F);
            label4.ForeColor = Color.FromArgb(35, 57, 84);
            label4.Location = new Point(490, 299);
            label4.Name = "label4";
            label4.Size = new Size(116, 21);
            label4.TabIndex = 5;
            label4.Text = "Phone Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F);
            label5.ForeColor = Color.FromArgb(35, 57, 84);
            label5.Location = new Point(30, 380);
            label5.Name = "label5";
            label5.Size = new Size(97, 21);
            label5.TabIndex = 6;
            label5.Text = "Date of Birth";
            // 
            // txtStudentName
            // 
            txtStudentName.BorderStyle = BorderStyle.FixedSingle;
            txtStudentName.Font = new Font("Segoe UI", 10F);
            txtStudentName.Location = new Point(30, 251);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.PlaceholderText = "Enter full name";
            txtStudentName.Size = new Size(420, 30);
            txtStudentName.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(30, 325);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "name@example.com";
            txtEmail.Size = new Size(420, 30);
            txtEmail.TabIndex = 2;
            // 
            // dtpDOB
            // 
            dtpDOB.Font = new Font("Segoe UI", 10F);
            dtpDOB.Format = DateTimePickerFormat.Short;
            dtpDOB.Location = new Point(30, 404);
            dtpDOB.MaxDate = new DateTime(2026, 11, 21, 0, 0, 0, 0);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(420, 30);
            dtpDOB.TabIndex = 4;
            dtpDOB.Value = new DateTime(2008, 11, 21, 0, 0, 0, 0);
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(43, 108, 198);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 91, 171);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(27, 477);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(188, 44);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 243, 251);
            ClientSize = new Size(1100, 800);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(920, 740);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Registration System";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtStudentName;
        private TextBox txtEmail;
        private MaskedTextBox txtPhone;
        private DateTimePicker dtpDOB;
        private Button btnRegister;
        private TextBox txtStudentID;
        private Panel panel3;
        private Label lblSubtitle;
        private Label lblTitle;
        private Label lblDetailsTitle;
        private Label lblDetailsHint;
        private ErrorProvider errorProvider1;
    }
}

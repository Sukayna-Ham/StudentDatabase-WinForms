using System.Net.Mail;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace WinFormsApp10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void btnRegister_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtStudentName.Text) ||

                !Regex.IsMatch(txtStudentName.Text, @"^[a-zA-Z\s]+$"))

            {

                errorProvider1.SetError(txtStudentName, "Please enter a valid student name.");

                txtStudentName.Focus();

                return;

            }

            if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||

                !Regex.IsMatch(txtStudentID.Text, @"^[0-9]+$"))

            {

                errorProvider1.SetError(txtStudentID, "Please enter a valid Student ID.");

                txtStudentID.Focus();

                return;

            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||

                !Regex.IsMatch(txtEmail.Text, @"^[a-zA-Z0-9]+@(gmai)\.com$"))

            {

                errorProvider1.SetError(txtEmail, "Please enter a valid Email.");

                txtEmail.Focus();

                return;

            }

            if (txtPhone.Text.Length != 10 ||!txtPhone.Text.StartsWith("07"))

            {

                errorProvider1.SetError(txtPhone, "Enter a valid phone number.");

                txtPhone.Focus();

                return;

            }

            if (dtpDOB.Value.Date > DateTime.Today)

            {

                errorProvider1.SetError(dtpDOB, "Date of Birth cannot be in the future.");

                dtpDOB.Focus();

                return;

            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }

}   

  



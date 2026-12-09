using GymSystem.Data;
using GymSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymSystem.Forms
{
    public partial class LoginForm : Form
    {
        public Member? LoggedInMember { get; private set; }
        public LoginForm()
        {
            InitializeComponent();
        }


        private void Login_btn_Click(object sender, EventArgs e)
        {
            string email = Email_txt.Text.Trim();
            string password = Password_txt.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both email and password.", "Missing Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Member? member = MemberRepository.Authenticate(email, password);

            if (member == null)
            {
                MessageBox.Show("Invalid email or password. Try again or create a new account.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Password_txt.Clear();
                Password_txt.Focus();
                return;
            }

            LoggedInMember = member;
            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        private void Back_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

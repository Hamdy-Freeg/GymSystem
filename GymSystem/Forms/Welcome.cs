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
    public partial class Welcome : Form
    {
        public Member? LoggedInMember { get; private set; }
        public Welcome()
        {
            InitializeComponent();
        }

        private void signUp_btn_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (SignUpForm signUpForm = new SignUpForm())
            {
                signUpForm.ShowDialog();
            }

            this.Show();
        }

        private void login_btn_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    LoggedInMember = loginForm.LoggedInMember;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }
            }

            this.Show();
        }
    }
}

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
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void CreateAccount_btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstName_txt.Text) ||
                string.IsNullOrWhiteSpace(LastName_txt.Text) ||
                string.IsNullOrWhiteSpace(Email_txt.Text) ||
                string.IsNullOrWhiteSpace(Password_txt.Text) ||
                string.IsNullOrWhiteSpace(Phone_txt.Text) ||
                string.IsNullOrWhiteSpace(Street_txt.Text) ||
                string.IsNullOrWhiteSpace(City_txt.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string email = Email_txt.Text.Trim();

            if (MemberRepository.EmailExists(email))
            {
                MessageBox.Show("This email is already registered.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Member newMember = new Member
            {
                FirstName = FirstName_txt.Text.Trim(),
                LastName = LastName_txt.Text.Trim(),
                Email = email,
                Password = Password_txt.Text,
                DateOfBirth = DateOfBirth.Value.Date,
                PhoneNumber = Phone_txt.Text.Trim(),
                Street = Street_txt.Text.Trim(),
                City = City_txt.Text.Trim()
            };

            MemberRepository.AddMember(newMember);

            MessageBox.Show("Account created successfully! Please login.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }

        private void Back_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}

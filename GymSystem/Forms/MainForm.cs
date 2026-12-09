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
    public partial class MainForm : Form
    {
        private readonly Member _currentMember;
        public MainForm(Member member)
        {
            InitializeComponent();
            _currentMember = member;
            Welcome_label.Text = $"Welcome, {_currentMember.FirstName} {_currentMember.LastName}!";
        }


    }
}

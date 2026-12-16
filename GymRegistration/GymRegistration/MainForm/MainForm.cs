using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GymRegistration
{
    public class MainForm : Form
    {
        private TextBox nameTextBox;
        private TextBox idTextBox;
        private ComboBox membershipComboBox;
        private ListBox membersListBox;
        private Label countLabel;
        private FileManager fileManager;
        private bool isInfoLoaded;

        public MainForm()
        {
            Text = "Gym Registration - File Processing";
            ClientSize = new Size(660, 520);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(245, 247, 250);
            AutoScaleMode = AutoScaleMode.Font;

            BuildHeader();
            BuildAddCard();
            BuildManageCard();
            BuildListSection();

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "members.txt");
            fileManager = new FileManager(path);
        }

        private void BuildHeader()
        {
            Panel header = new Panel();
            header.SetBounds(0, 0, 660, 72);
            header.BackColor = Color.FromArgb(30, 41, 59);
            Controls.Add(header);

            Label titleLabel = new Label();
            titleLabel.Text = "Gym Registration";
            titleLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.SetBounds(22, 10, 400, 34);
            header.Controls.Add(titleLabel);

            Label subtitleLabel = new Label();
            subtitleLabel.Text = "File Processing System  (members.txt)";
            subtitleLabel.Font = new Font("Segoe UI", 9);
            subtitleLabel.ForeColor = Color.FromArgb(148, 163, 184);
            subtitleLabel.SetBounds(24, 44, 400, 20);
            header.Controls.Add(subtitleLabel);
        }

        private void BuildAddCard()
        {
            Panel addCard = new Panel();
            addCard.SetBounds(20, 88, 620, 114);
            addCard.BackColor = Color.White;
            addCard.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(addCard);

            Label nameLabel = new Label();
            nameLabel.Text = "Member Name";
            nameLabel.ForeColor = Color.FromArgb(51, 65, 85);
            nameLabel.SetBounds(18, 14, 200, 22);
            addCard.Controls.Add(nameLabel);

            nameTextBox = new TextBox();
            nameTextBox.SetBounds(18, 38, 240, 30);
            nameTextBox.TabIndex = 0;
            addCard.Controls.Add(nameTextBox);

            Label membershipLabel = new Label();
            membershipLabel.Text = "Membership";
            membershipLabel.ForeColor = Color.FromArgb(51, 65, 85);
            membershipLabel.SetBounds(274, 14, 160, 22);
            addCard.Controls.Add(membershipLabel);

            membershipComboBox = new ComboBox();
            membershipComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            membershipComboBox.Items.Add("Monthly");
            membershipComboBox.Items.Add("Yearly");
            membershipComboBox.SelectedIndex = 0;
            membershipComboBox.SetBounds(274, 38, 174, 30);
            membershipComboBox.TabIndex = 1;
            addCard.Controls.Add(membershipComboBox);

            Button addButton = CreateButton("+ Add User", 464, 36, 136, 32,
                Color.FromArgb(37, 99, 235), AddButton_Click);
            addButton.TabIndex = 2;
            addCard.Controls.Add(addButton);
            AcceptButton = addButton;

            Label priceHintLabel = new Label();
            priceHintLabel.Text = "ID is generated automatically   |   Monthly: 300 EGP   |   Yearly: 3000 EGP";
            priceHintLabel.Font = new Font("Segoe UI", 8.5f);
            priceHintLabel.ForeColor = Color.FromArgb(100, 116, 139);
            priceHintLabel.SetBounds(18, 80, 580, 20);
            addCard.Controls.Add(priceHintLabel);
        }

        private void BuildManageCard()
        {
            Panel manageCard = new Panel();
            manageCard.SetBounds(20, 214, 620, 76);
            manageCard.BackColor = Color.White;
            manageCard.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(manageCard);

            Label idLabel = new Label();
            idLabel.Text = "User ID";
            idLabel.ForeColor = Color.FromArgb(51, 65, 85);
            idLabel.SetBounds(18, 10, 90, 20);
            manageCard.Controls.Add(idLabel);

            idTextBox = new TextBox();
            idTextBox.SetBounds(18, 34, 90, 28);
            idTextBox.TabIndex = 3;
            manageCard.Controls.Add(idTextBox);

            Button searchButton = CreateButton("Search", 122, 32, 92, 32,
                Color.FromArgb(71, 85, 105), SearchButton_Click);
            searchButton.TabIndex = 4;
            manageCard.Controls.Add(searchButton);

            Button updateButton = CreateButton("Update", 224, 32, 92, 32,
                Color.FromArgb(217, 119, 6), UpdateButton_Click);
            updateButton.TabIndex = 5;
            manageCard.Controls.Add(updateButton);

            Button deleteButton = CreateButton("Delete User", 326, 32, 122, 32,
                Color.FromArgb(220, 38, 38), DeleteButton_Click);
            deleteButton.TabIndex = 6;
            manageCard.Controls.Add(deleteButton);

            Button infoButton = CreateButton("Info", 458, 32, 142, 32,
                Color.FromArgb(5, 150, 105), InfoButton_Click);
            infoButton.TabIndex = 7;
            manageCard.Controls.Add(infoButton);
        }

        private void BuildListSection()
        {
            Label membersLabel = new Label();
            membersLabel.Text = "System Users";
            membersLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            membersLabel.ForeColor = Color.FromArgb(30, 41, 59);
            membersLabel.SetBounds(20, 304, 200, 24);
            Controls.Add(membersLabel);

            countLabel = new Label();
            countLabel.Text = "Click Info to load users";
            countLabel.Font = new Font("Segoe UI", 9);
            countLabel.ForeColor = Color.FromArgb(100, 116, 139);
            countLabel.TextAlign = ContentAlignment.MiddleRight;
            countLabel.SetBounds(320, 304, 320, 24);
            Controls.Add(countLabel);

            membersListBox = new ListBox();
            membersListBox.SetBounds(20, 332, 620, 168);
            membersListBox.BorderStyle = BorderStyle.FixedSingle;
            membersListBox.BackColor = Color.White;
            membersListBox.HorizontalScrollbar = true;
            membersListBox.TabIndex = 8;
            membersListBox.SelectedIndexChanged += MembersListBox_SelectedIndexChanged;
            Controls.Add(membersListBox);
        }

        private Button CreateButton(string text, int x, int y, int w, int h, Color bgColor, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.SetBounds(x, y, w, h);
            btn.BackColor = bgColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Click += onClick;
            return btn;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string name;
            if (!TryGetValidName(out name))
                return;

            Member added = fileManager.AddMember(name, GetSelectedMembership());
            MessageBox.Show("User added successfully!\nAssigned ID: " + added.Id,
                "Added", MessageBoxButtons.OK, MessageBoxIcon.Information);

            nameTextBox.Clear();
            nameTextBox.Focus();
            RefreshIfLoaded();
        }

        private void InfoButton_Click(object sender, EventArgs e)
        {
            isInfoLoaded = true;
            LoadMembersList();
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            int id;
            if (!TryGetValidId(out id))
                return;

            Member member = fileManager.SearchById(id);
            if (member == null)
            {
                MessageBox.Show("No user found with ID " + id + ".",
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            nameTextBox.Text = member.Name;
            membershipComboBox.SelectedItem = member.Membership.Name;
            MessageBox.Show("User found:\n" + member.GetDetails(),
                "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            int id;
            if (!TryGetValidId(out id))
                return;

            string name;
            if (!TryGetValidName(out name))
                return;

            bool updated = fileManager.UpdateMember(id, name, GetSelectedMembership());
            if (!updated)
            {
                MessageBox.Show("No user found with ID " + id + ".",
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("User ID " + id + " updated successfully.",
                "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshIfLoaded();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            int id;
            if (!TryGetValidId(out id))
                return;

            bool deleted = fileManager.DeleteById(id);
            if (!deleted)
            {
                MessageBox.Show("No user found with ID " + id + ".",
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("User ID " + id + " deleted successfully.",
                "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            idTextBox.Clear();
            nameTextBox.Clear();
            RefreshIfLoaded();
        }

        private void MembersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (membersListBox.SelectedItem == null)
                return;

            string selected = membersListBox.SelectedItem.ToString();
            int pipeIndex = selected.IndexOf('|');
            if (selected.StartsWith("ID: ") && pipeIndex > 4)
            {
                idTextBox.Text = selected.Substring(4, pipeIndex - 4).Trim();
            }
        }

        private void RefreshIfLoaded()
        {
            if (isInfoLoaded)
                LoadMembersList();
        }

        private void LoadMembersList()
        {
            membersListBox.Items.Clear();
            List<Member> members = fileManager.GetAllMembers();

            foreach (Member member in members)
            {
                membersListBox.Items.Add(member.GetDetails());
            }

            countLabel.Text = "Total: " + members.Count + " user(s)";
        }

        private Membership GetSelectedMembership()
        {
            if (membershipComboBox.SelectedIndex == 0)
                return new MonthlyMembership();

            return new YearlyMembership();
        }

        private bool TryGetValidName(out string name)
        {
            name = nameTextBox.Text.Trim();
            if (name == "" || name.Contains(","))
            {
                MessageBox.Show("Please enter a valid name without commas (,).",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                return false;
            }

            return true;
        }

        private bool TryGetValidId(out int id)
        {
            if (!int.TryParse(idTextBox.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show("Please enter a valid positive numeric User ID.",
                    "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                idTextBox.Focus();
                return false;
            }

            return true;
        }
    }
}

namespace GymSystem.Forms
{
    partial class SignUpForm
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
            FirstName_txt = new TextBox();
            LastName_txt = new TextBox();
            Email_txt = new TextBox();
            Password_txt = new TextBox();
            Phone_txt = new TextBox();
            DateOfBirth = new DateTimePicker();
            Street_txt = new TextBox();
            City_txt = new TextBox();
            CreateAccount_btn = new Button();
            Back_btn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            SuspendLayout();
            // 
            // FirstName_txt
            // 
            FirstName_txt.Location = new Point(57, 88);
            FirstName_txt.Name = "FirstName_txt";
            FirstName_txt.Size = new Size(245, 27);
            FirstName_txt.TabIndex = 0;
            // 
            // LastName_txt
            // 
            LastName_txt.Location = new Point(366, 88);
            LastName_txt.Name = "LastName_txt";
            LastName_txt.Size = new Size(245, 27);
            LastName_txt.TabIndex = 1;
            // 
            // Email_txt
            // 
            Email_txt.Location = new Point(57, 182);
            Email_txt.Name = "Email_txt";
            Email_txt.Size = new Size(245, 27);
            Email_txt.TabIndex = 2;
            // 
            // Password_txt
            // 
            Password_txt.Location = new Point(366, 182);
            Password_txt.Name = "Password_txt";
            Password_txt.Size = new Size(245, 27);
            Password_txt.TabIndex = 3;
            Password_txt.UseSystemPasswordChar = true;
            // 
            // Phone_txt
            // 
            Phone_txt.Location = new Point(57, 272);
            Phone_txt.Name = "Phone_txt";
            Phone_txt.Size = new Size(245, 27);
            Phone_txt.TabIndex = 4;
            // 
            // DateOfBirth
            // 
            DateOfBirth.Format = DateTimePickerFormat.Short;
            DateOfBirth.Location = new Point(366, 270);
            DateOfBirth.Name = "DateOfBirth";
            DateOfBirth.RightToLeft = RightToLeft.No;
            DateOfBirth.Size = new Size(245, 27);
            DateOfBirth.TabIndex = 5;
            // 
            // Street_txt
            // 
            Street_txt.Location = new Point(57, 366);
            Street_txt.Name = "Street_txt";
            Street_txt.Size = new Size(245, 27);
            Street_txt.TabIndex = 6;
            // 
            // City_txt
            // 
            City_txt.Location = new Point(366, 366);
            City_txt.Name = "City_txt";
            City_txt.Size = new Size(245, 27);
            City_txt.TabIndex = 7;
            // 
            // CreateAccount_btn
            // 
            CreateAccount_btn.Location = new Point(484, 485);
            CreateAccount_btn.Name = "CreateAccount_btn";
            CreateAccount_btn.Size = new Size(127, 46);
            CreateAccount_btn.TabIndex = 8;
            CreateAccount_btn.Text = "Sign Up";
            CreateAccount_btn.UseVisualStyleBackColor = true;
            CreateAccount_btn.Click += CreateAccount_btn_Click;
            // 
            // Back_btn
            // 
            Back_btn.Location = new Point(324, 485);
            Back_btn.Name = "Back_btn";
            Back_btn.Size = new Size(127, 46);
            Back_btn.TabIndex = 9;
            Back_btn.Text = "Back";
            Back_btn.UseVisualStyleBackColor = true;
            Back_btn.Click += Back_btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(57, 60);
            label1.Name = "label1";
            label1.Size = new Size(102, 25);
            label1.TabIndex = 10;
            label1.Text = "First Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(366, 60);
            label2.Name = "label2";
            label2.Size = new Size(100, 25);
            label2.TabIndex = 11;
            label2.Text = "Last Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(57, 154);
            label3.Name = "label3";
            label3.Size = new Size(67, 25);
            label3.TabIndex = 12;
            label3.Text = "E-Mail";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(366, 154);
            label4.Name = "label4";
            label4.Size = new Size(91, 25);
            label4.TabIndex = 13;
            label4.Text = "Password";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(57, 244);
            label5.Name = "label5";
            label5.Size = new Size(140, 25);
            label5.TabIndex = 14;
            label5.Text = "Phone Number";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(366, 244);
            label6.Name = "label6";
            label6.Size = new Size(118, 25);
            label6.TabIndex = 15;
            label6.Text = "Date of Birth";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F);
            label7.Location = new Point(57, 338);
            label7.Name = "label7";
            label7.Size = new Size(60, 25);
            label7.TabIndex = 16;
            label7.Text = "Street";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F);
            label8.Location = new Point(366, 338);
            label8.Name = "label8";
            label8.Size = new Size(44, 25);
            label8.TabIndex = 17;
            label8.Text = "City";
            // 
            // SignUpForm
            // 
            AcceptButton = CreateAccount_btn;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = Back_btn;
            ClientSize = new Size(661, 559);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Back_btn);
            Controls.Add(CreateAccount_btn);
            Controls.Add(City_txt);
            Controls.Add(Street_txt);
            Controls.Add(DateOfBirth);
            Controls.Add(Phone_txt);
            Controls.Add(Password_txt);
            Controls.Add(Email_txt);
            Controls.Add(LastName_txt);
            Controls.Add(FirstName_txt);
            Name = "SignUpForm";
            Text = "SignUpForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox FirstName_txt;
        private TextBox LastName_txt;
        private TextBox Email_txt;
        private TextBox Password_txt;
        private TextBox Phone_txt;
        private DateTimePicker DateOfBirth;
        private TextBox Street_txt;
        private TextBox City_txt;
        private Button CreateAccount_btn;
        private Button Back_btn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}
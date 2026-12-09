namespace GymSystem.Forms
{
    partial class LoginForm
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
            Email_txt = new TextBox();
            Password_txt = new TextBox();
            Login_btn = new Button();
            Back_btn = new Button();
            label1 = new Label();
            Password_lbl = new Label();
            SuspendLayout();
            // 
            // Email_txt
            // 
            Email_txt.Location = new Point(147, 152);
            Email_txt.Name = "Email_txt";
            Email_txt.Size = new Size(300, 27);
            Email_txt.TabIndex = 0;
            // 
            // Password_txt
            // 
            Password_txt.Location = new Point(147, 244);
            Password_txt.Name = "Password_txt";
            Password_txt.Size = new Size(300, 27);
            Password_txt.TabIndex = 1;
            Password_txt.UseSystemPasswordChar = true;
            // 
            // Login_btn
            // 
            Login_btn.Location = new Point(311, 359);
            Login_btn.Name = "Login_btn";
            Login_btn.Size = new Size(136, 48);
            Login_btn.TabIndex = 3;
            Login_btn.Text = "Login";
            Login_btn.UseVisualStyleBackColor = true;
            Login_btn.Click += Login_btn_Click;
            // 
            // Back_btn
            // 
            Back_btn.Location = new Point(147, 359);
            Back_btn.Name = "Back_btn";
            Back_btn.Size = new Size(136, 48);
            Back_btn.TabIndex = 4;
            Back_btn.Text = "Back";
            Back_btn.UseVisualStyleBackColor = true;
            Back_btn.Click += Back_btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(147, 124);
            label1.Name = "label1";
            label1.Size = new Size(67, 25);
            label1.TabIndex = 5;
            label1.Text = "E-Mail";
            // 
            // Password_lbl
            // 
            Password_lbl.AutoSize = true;
            Password_lbl.Font = new Font("Segoe UI", 11F);
            Password_lbl.Location = new Point(147, 215);
            Password_lbl.Name = "Password_lbl";
            Password_lbl.Size = new Size(91, 25);
            Password_lbl.TabIndex = 6;
            Password_lbl.Text = "Password";
            // 
            // LoginForm
            // 
            AcceptButton = Login_btn;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = Back_btn;
            ClientSize = new Size(602, 532);
            Controls.Add(Password_lbl);
            Controls.Add(label1);
            Controls.Add(Back_btn);
            Controls.Add(Login_btn);
            Controls.Add(Password_txt);
            Controls.Add(Email_txt);
            Name = "LoginForm";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Email_txt;
        private TextBox Password_txt;
        private Button Login_btn;
        private Button Back_btn;
        private Label label1;
        private Label Password_lbl;
    }
}
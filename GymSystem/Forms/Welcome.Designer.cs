namespace GymSystem.Forms
{
    partial class Welcome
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
            login_btn = new Button();
            signUp_btn = new Button();
            SuspendLayout();
            // 
            // login_btn
            // 
            login_btn.Location = new Point(185, 229);
            login_btn.Name = "login_btn";
            login_btn.Size = new Size(154, 59);
            login_btn.TabIndex = 0;
            login_btn.Text = "Login";
            login_btn.UseVisualStyleBackColor = true;
            login_btn.Click += login_btn_Click;
            // 
            // signUp_btn
            // 
            signUp_btn.Location = new Point(421, 229);
            signUp_btn.Name = "signUp_btn";
            signUp_btn.Size = new Size(153, 59);
            signUp_btn.TabIndex = 1;
            signUp_btn.Text = "SignUp";
            signUp_btn.UseVisualStyleBackColor = true;
            signUp_btn.Click += signUp_btn_Click;
            // 
            // Welcome
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(signUp_btn);
            Controls.Add(login_btn);
            Name = "Welcome";
            Text = "Welcome";
            ResumeLayout(false);
        }

        #endregion

        private Button login_btn;
        private Button signUp_btn;
    }
}
namespace GymSystem.Forms
{
    partial class MainForm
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
            Welcome_label = new Label();
            SuspendLayout();
            // 
            // Welcome_label
            // 
            Welcome_label.AutoSize = true;
            Welcome_label.Location = new Point(347, 124);
            Welcome_label.Name = "Welcome_label";
            Welcome_label.RightToLeft = RightToLeft.No;
            Welcome_label.Size = new Size(33, 20);
            Welcome_label.TabIndex = 0;
            Welcome_label.Text = "test";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Welcome_label);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Welcome_label;
    }
}
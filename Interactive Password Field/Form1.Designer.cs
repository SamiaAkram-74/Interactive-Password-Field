namespace Interactive_Password_Field
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblPassword = new Label();
            txtPassword = new TextBox();
            panel1 = new Panel();
            lblFeatures = new Label();
            lblStatus = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(103, 33);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(411, 45);
            lblPassword.TabIndex = 0;
            lblPassword.Text = "Interactive Password Field";
            lblPassword.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(52, 56);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(416, 31);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Click += txtPassword_Click;
            txtPassword.TextChanged += txtPassword_TextChanged;
            txtPassword.DoubleClick += txtPassword_DoubleClick;
            txtPassword.MouseDown += txtPassword_MouseDown;
            txtPassword.MouseEnter += txtPassword_MouseEnter;
            txtPassword.MouseLeave += txtPassword_MouseLeave;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(txtPassword);
            panel1.Location = new Point(34, 120);
            panel1.Name = "panel1";
            panel1.Size = new Size(534, 135);
            panel1.TabIndex = 2;
            // 
            // lblFeatures
            // 
            lblFeatures.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblFeatures.AutoSize = true;
            lblFeatures.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFeatures.Location = new Point(34, 282);
            lblFeatures.Name = "lblFeatures";
            lblFeatures.Size = new Size(414, 180);
            lblFeatures.TabIndex = 3;
            lblFeatures.Text = "Interactive Features:\r\n Hover - Reveal password\r\n Right-click - Generate Random password\r\n Left-click - Copy to clipboard\r\n Double-click - Clear password\r\n\r\n";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = SystemColors.ActiveCaption;
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(227, 490);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(161, 32);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status : Ready";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 565);
            Controls.Add(lblStatus);
            Controls.Add(lblFeatures);
            Controls.Add(panel1);
            Controls.Add(lblPassword);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPassword;
        private TextBox txtPassword;
        private Panel panel1;
        private Label lblFeatures;
        private Label lblStatus;
    }
}

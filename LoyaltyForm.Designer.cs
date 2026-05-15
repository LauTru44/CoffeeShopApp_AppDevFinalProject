namespace SweetBeanHomeScreen
{
    partial class LoyaltyForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoyaltyForm));
            this.titleLabel = new System.Windows.Forms.Label();
            this.outputLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.birthdayLabel = new System.Windows.Forms.Label();
            this.birthdayCalendar = new System.Windows.Forms.MonthCalendar();
            this.joinButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            resources.ApplyResources(this.titleLabel, "titleLabel");
            this.titleLabel.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.titleLabel.Name = "titleLabel";
            // 
            // outputLabel
            // 
            resources.ApplyResources(this.outputLabel, "outputLabel");
            this.outputLabel.Name = "outputLabel";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // birthdayLabel
            // 
            resources.ApplyResources(this.birthdayLabel, "birthdayLabel");
            this.birthdayLabel.Name = "birthdayLabel";
            // 
            // birthdayCalendar
            // 
            resources.ApplyResources(this.birthdayCalendar, "birthdayCalendar");
            this.birthdayCalendar.MaxDate = new System.DateTime(2008, 12, 31, 0, 0, 0, 0);
            this.birthdayCalendar.MinDate = new System.DateTime(1930, 1, 1, 0, 0, 0, 0);
            this.birthdayCalendar.Name = "birthdayCalendar";
            this.birthdayCalendar.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.birthdayCalendar_DateChanged);
            // 
            // joinButton
            // 
            resources.ApplyResources(this.joinButton, "joinButton");
            this.joinButton.BackColor = System.Drawing.Color.RosyBrown;
            this.joinButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.joinButton.Name = "joinButton";
            this.joinButton.UseVisualStyleBackColor = false;
            this.joinButton.Click += new System.EventHandler(this.joinButton_Click);
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Image = global::SweetBeanHomeScreen.Properties.Resources.CoffeShopLogo;
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // LoyaltyForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.Controls.Add(this.joinButton);
            this.Controls.Add(this.birthdayCalendar);
            this.Controls.Add(this.birthdayLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.outputLabel);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.titleLabel);
            this.Name = "LoyaltyForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label outputLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label birthdayLabel;
        private System.Windows.Forms.MonthCalendar birthdayCalendar;
        private System.Windows.Forms.Button joinButton;
    }
}
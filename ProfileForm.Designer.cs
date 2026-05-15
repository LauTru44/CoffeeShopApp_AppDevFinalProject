namespace SweetBeanHomeScreen
{
    partial class ProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProfileForm));
            this.lblName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblPoints = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnViewOrders = new System.Windows.Forms.Button();
            this.lblBack = new System.Windows.Forms.Label();
            this.labelPointsTitle = new System.Windows.Forms.Label();
            this.labelPhoneTitle = new System.Windows.Forms.Label();
            this.labelEmailTitle = new System.Windows.Forms.Label();
            this.labelNameTitle = new System.Windows.Forms.Label();
            this.btnViewRewards = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.PictureBox();
            this.pfp = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.back)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pfp)).BeginInit();
            this.SuspendLayout();
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.lblName.Name = "lblName";
            // 
            // lblEmail
            // 
            resources.ApplyResources(this.lblEmail, "lblEmail");
            this.lblEmail.Name = "lblEmail";
            // 
            // lblPhone
            // 
            resources.ApplyResources(this.lblPhone, "lblPhone");
            this.lblPhone.Name = "lblPhone";
            // 
            // lblPoints
            // 
            resources.ApplyResources(this.lblPoints, "lblPoints");
            this.lblPoints.Name = "lblPoints";
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.BackColor = System.Drawing.Color.MistyRose;
            this.lblTitle.Name = "lblTitle";
            // 
            // btnViewOrders
            // 
            resources.ApplyResources(this.btnViewOrders, "btnViewOrders");
            this.btnViewOrders.BackColor = System.Drawing.Color.RosyBrown;
            this.btnViewOrders.Name = "btnViewOrders";
            this.btnViewOrders.UseVisualStyleBackColor = false;
            this.btnViewOrders.Click += new System.EventHandler(this.btnViewOrders_Click);
            // 
            // lblBack
            // 
            resources.ApplyResources(this.lblBack, "lblBack");
            this.lblBack.Name = "lblBack";
            // 
            // labelPointsTitle
            // 
            resources.ApplyResources(this.labelPointsTitle, "labelPointsTitle");
            this.labelPointsTitle.Name = "labelPointsTitle";
            // 
            // labelPhoneTitle
            // 
            resources.ApplyResources(this.labelPhoneTitle, "labelPhoneTitle");
            this.labelPhoneTitle.Name = "labelPhoneTitle";
            // 
            // labelEmailTitle
            // 
            resources.ApplyResources(this.labelEmailTitle, "labelEmailTitle");
            this.labelEmailTitle.Name = "labelEmailTitle";
            // 
            // labelNameTitle
            // 
            resources.ApplyResources(this.labelNameTitle, "labelNameTitle");
            this.labelNameTitle.Name = "labelNameTitle";
            // 
            // btnViewRewards
            // 
            resources.ApplyResources(this.btnViewRewards, "btnViewRewards");
            this.btnViewRewards.BackColor = System.Drawing.Color.RosyBrown;
            this.btnViewRewards.Name = "btnViewRewards";
            this.btnViewRewards.UseVisualStyleBackColor = false;
            this.btnViewRewards.Click += new System.EventHandler(this.btnViewRewards_Click);
            // 
            // back
            // 
            resources.ApplyResources(this.back, "back");
            this.back.BackColor = System.Drawing.Color.MistyRose;
            this.back.Image = global::SweetBeanHomeScreen.Properties.Resources.CoffeShopLogo;
            this.back.Name = "back";
            this.back.TabStop = false;
            this.back.Click += new System.EventHandler(this.back_Click);
            // 
            // pfp
            // 
            resources.ApplyResources(this.pfp, "pfp");
            this.pfp.BackColor = System.Drawing.Color.MistyRose;
            this.pfp.Image = global::SweetBeanHomeScreen.Properties.Resources.catPfp;
            this.pfp.Name = "pfp";
            this.pfp.TabStop = false;
            // 
            // ProfileForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.Controls.Add(this.btnViewRewards);
            this.Controls.Add(this.labelPointsTitle);
            this.Controls.Add(this.labelPhoneTitle);
            this.Controls.Add(this.labelEmailTitle);
            this.Controls.Add(this.labelNameTitle);
            this.Controls.Add(this.lblBack);
            this.Controls.Add(this.back);
            this.Controls.Add(this.btnViewOrders);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPoints);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pfp);
            this.Name = "ProfileForm";
            ((System.ComponentModel.ISupportInitialize)(this.back)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pfp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblPoints;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnViewOrders;
        private System.Windows.Forms.PictureBox back;
        private System.Windows.Forms.Label lblBack;
        private System.Windows.Forms.PictureBox pfp;
        private System.Windows.Forms.Label labelPointsTitle;
        private System.Windows.Forms.Label labelPhoneTitle;
        private System.Windows.Forms.Label labelEmailTitle;
        private System.Windows.Forms.Label labelNameTitle;
        private System.Windows.Forms.Button btnViewRewards;
    }
}
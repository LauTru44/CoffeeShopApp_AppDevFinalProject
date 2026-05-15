namespace SweetBeanHomeScreen
{
    partial class RewardsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RewardsForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.progressBarRewards = new System.Windows.Forms.ProgressBar();
            this.lblPoints = new System.Windows.Forms.Label();
            this.btnFreeDrink = new System.Windows.Forms.Button();
            this.btnFreeDessert = new System.Windows.Forms.Button();
            this.btnFreeSandwich = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblBack = new System.Windows.Forms.Label();
            this.back = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.back)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.BackColor = System.Drawing.Color.MistyRose;
            this.lblTitle.Name = "lblTitle";
            // 
            // progressBarRewards
            // 
            resources.ApplyResources(this.progressBarRewards, "progressBarRewards");
            this.progressBarRewards.BackColor = System.Drawing.Color.Sienna;
            this.progressBarRewards.Name = "progressBarRewards";
            // 
            // lblPoints
            // 
            resources.ApplyResources(this.lblPoints, "lblPoints");
            this.lblPoints.Name = "lblPoints";
            // 
            // btnFreeDrink
            // 
            resources.ApplyResources(this.btnFreeDrink, "btnFreeDrink");
            this.btnFreeDrink.BackColor = System.Drawing.Color.RosyBrown;
            this.btnFreeDrink.Name = "btnFreeDrink";
            this.btnFreeDrink.UseVisualStyleBackColor = false;
            this.btnFreeDrink.Click += new System.EventHandler(this.btnFreeDrink_Click);
            // 
            // btnFreeDessert
            // 
            resources.ApplyResources(this.btnFreeDessert, "btnFreeDessert");
            this.btnFreeDessert.BackColor = System.Drawing.Color.RosyBrown;
            this.btnFreeDessert.Name = "btnFreeDessert";
            this.btnFreeDessert.UseVisualStyleBackColor = false;
            this.btnFreeDessert.Click += new System.EventHandler(this.btnFreeDessert_Click);
            // 
            // btnFreeSandwich
            // 
            resources.ApplyResources(this.btnFreeSandwich, "btnFreeSandwich");
            this.btnFreeSandwich.BackColor = System.Drawing.Color.RosyBrown;
            this.btnFreeSandwich.Name = "btnFreeSandwich";
            this.btnFreeSandwich.UseVisualStyleBackColor = false;
            this.btnFreeSandwich.Click += new System.EventHandler(this.btnFreeSandwich_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // lblBack
            // 
            resources.ApplyResources(this.lblBack, "lblBack");
            this.lblBack.Name = "lblBack";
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
            // RewardsForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.Controls.Add(this.lblBack);
            this.Controls.Add(this.back);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnFreeSandwich);
            this.Controls.Add(this.btnFreeDessert);
            this.Controls.Add(this.btnFreeDrink);
            this.Controls.Add(this.lblPoints);
            this.Controls.Add(this.progressBarRewards);
            this.Controls.Add(this.lblTitle);
            this.Name = "RewardsForm";
            ((System.ComponentModel.ISupportInitialize)(this.back)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ProgressBar progressBarRewards;
        private System.Windows.Forms.Label lblPoints;
        private System.Windows.Forms.Button btnFreeDrink;
        private System.Windows.Forms.Button btnFreeDessert;
        private System.Windows.Forms.Button btnFreeSandwich;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblBack;
        private System.Windows.Forms.PictureBox back;
    }
}
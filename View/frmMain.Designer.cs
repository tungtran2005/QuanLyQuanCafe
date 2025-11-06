namespace QuanLyCafe.View
{
    partial class frmMain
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
            this.mstAdmin = new System.Windows.Forms.MenuStrip();
            this.adminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mstAdmin.SuspendLayout();
            this.SuspendLayout();
            // 
            // mstAdmin
            // 
            this.mstAdmin.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mstAdmin.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adminToolStripMenuItem});
            this.mstAdmin.Location = new System.Drawing.Point(0, 0);
            this.mstAdmin.Name = "mstAdmin";
            this.mstAdmin.Size = new System.Drawing.Size(800, 28);
            this.mstAdmin.TabIndex = 0;
            this.mstAdmin.Text = "menuStrip1";
            // 
            // adminToolStripMenuItem
            // 
            this.adminToolStripMenuItem.Name = "adminToolStripMenuItem";
            this.adminToolStripMenuItem.Size = new System.Drawing.Size(67, 24);
            this.adminToolStripMenuItem.Text = "Admin";
            this.adminToolStripMenuItem.Click += new System.EventHandler(this.adminToolStripMenuItem_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mstAdmin);
            this.MainMenuStrip = this.mstAdmin;
            this.Name = "frmMain";
            this.Text = "Bán hàng";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.mstAdmin.ResumeLayout(false);
            this.mstAdmin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mstAdmin;
        private System.Windows.Forms.ToolStripMenuItem adminToolStripMenuItem;
    }
}
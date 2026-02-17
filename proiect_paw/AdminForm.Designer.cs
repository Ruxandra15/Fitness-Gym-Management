namespace proiect_paw
{
    partial class AdminForm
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
            this.AdminflowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.listaRezervariButton = new System.Windows.Forms.Button();
            this.listaClientiButton = new System.Windows.Forms.Button();
            this.listaAntrenoriButton = new System.Windows.Forms.Button();
            this.adminLogoutButton = new System.Windows.Forms.Button();
            this.AdminflowLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // AdminflowLayoutPanel
            // 
            this.AdminflowLayoutPanel.Controls.Add(this.listaRezervariButton);
            this.AdminflowLayoutPanel.Controls.Add(this.listaClientiButton);
            this.AdminflowLayoutPanel.Controls.Add(this.listaAntrenoriButton);
            this.AdminflowLayoutPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.AdminflowLayoutPanel.Location = new System.Drawing.Point(261, 131);
            this.AdminflowLayoutPanel.Name = "AdminflowLayoutPanel";
            this.AdminflowLayoutPanel.Size = new System.Drawing.Size(195, 216);
            this.AdminflowLayoutPanel.TabIndex = 0;
            // 
            // listaRezervariButton
            // 
            this.listaRezervariButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listaRezervariButton.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.listaRezervariButton.Location = new System.Drawing.Point(3, 3);
            this.listaRezervariButton.Name = "listaRezervariButton";
            this.listaRezervariButton.Size = new System.Drawing.Size(192, 58);
            this.listaRezervariButton.TabIndex = 2;
            this.listaRezervariButton.Text = "Afiseaza rezervari";
            this.listaRezervariButton.UseVisualStyleBackColor = true;
            this.listaRezervariButton.Click += new System.EventHandler(this.listaRezervariButton_Click);
            // 
            // listaClientiButton
            // 
            this.listaClientiButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listaClientiButton.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.listaClientiButton.Location = new System.Drawing.Point(3, 67);
            this.listaClientiButton.Name = "listaClientiButton";
            this.listaClientiButton.Size = new System.Drawing.Size(192, 62);
            this.listaClientiButton.TabIndex = 0;
            this.listaClientiButton.Text = "Afiseaza clienti";
            this.listaClientiButton.UseVisualStyleBackColor = true;
            this.listaClientiButton.Click += new System.EventHandler(this.listaClientiButton_Click);
            // 
            // listaAntrenoriButton
            // 
            this.listaAntrenoriButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listaAntrenoriButton.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.listaAntrenoriButton.Location = new System.Drawing.Point(3, 135);
            this.listaAntrenoriButton.Name = "listaAntrenoriButton";
            this.listaAntrenoriButton.Size = new System.Drawing.Size(192, 60);
            this.listaAntrenoriButton.TabIndex = 1;
            this.listaAntrenoriButton.Text = "Afiseaza antrenori";
            this.listaAntrenoriButton.UseVisualStyleBackColor = true;
            this.listaAntrenoriButton.Click += new System.EventHandler(this.listaAntrenoriButton_Click);
            // 
            // adminLogoutButton
            // 
            this.adminLogoutButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.adminLogoutButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminLogoutButton.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.adminLogoutButton.Location = new System.Drawing.Point(600, 13);
            this.adminLogoutButton.Name = "adminLogoutButton";
            this.adminLogoutButton.Size = new System.Drawing.Size(151, 42);
            this.adminLogoutButton.TabIndex = 1;
            this.adminLogoutButton.Text = "Log out";
            this.adminLogoutButton.UseVisualStyleBackColor = false;
            this.adminLogoutButton.Click += new System.EventHandler(this.adminLogoutButton_Click);
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.adminLogoutButton);
            this.Controls.Add(this.AdminflowLayoutPanel);
            this.Name = "AdminForm";
            this.Text = "Administrator";
            this.AdminflowLayoutPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel AdminflowLayoutPanel;
        private System.Windows.Forms.Button listaClientiButton;
        private System.Windows.Forms.Button listaAntrenoriButton;
        private System.Windows.Forms.Button listaRezervariButton;
        private System.Windows.Forms.Button adminLogoutButton;
    }
}
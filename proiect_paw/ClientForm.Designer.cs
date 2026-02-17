namespace proiect_paw
{
    partial class ClientForm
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
            this.welcomeClientLabel = new System.Windows.Forms.Label();
            this.RezervariClientDataGridView = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.adaugaRezervareClientToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rezervariClientToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adaugaRezervareToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logOutClientButton = new System.Windows.Forms.Button();
            this.parolaClientButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.RezervariClientDataGridView)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // welcomeClientLabel
            // 
            this.welcomeClientLabel.AutoSize = true;
            this.welcomeClientLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.welcomeClientLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomeClientLabel.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.welcomeClientLabel.Location = new System.Drawing.Point(322, 24);
            this.welcomeClientLabel.Name = "welcomeClientLabel";
            this.welcomeClientLabel.Size = new System.Drawing.Size(143, 29);
            this.welcomeClientLabel.TabIndex = 1;
            this.welcomeClientLabel.Text = "Bine ai venit";
            // 
            // RezervariClientDataGridView
            // 
            this.RezervariClientDataGridView.AllowUserToAddRows = false;
            this.RezervariClientDataGridView.AllowUserToDeleteRows = false;
            this.RezervariClientDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.RezervariClientDataGridView.Location = new System.Drawing.Point(19, 102);
            this.RezervariClientDataGridView.Name = "RezervariClientDataGridView";
            this.RezervariClientDataGridView.ReadOnly = true;
            this.RezervariClientDataGridView.RowHeadersWidth = 62;
            this.RezervariClientDataGridView.RowTemplate.Height = 28;
            this.RezervariClientDataGridView.Size = new System.Drawing.Size(769, 283);
            this.RezervariClientDataGridView.TabIndex = 2;
            this.RezervariClientDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.RezervariClientDataGridView_CellContentClick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaRezervareClientToolStripMenuItem,
            this.rezervariClientToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 33);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // adaugaRezervareClientToolStripMenuItem
            // 
            this.adaugaRezervareClientToolStripMenuItem.Name = "adaugaRezervareClientToolStripMenuItem";
            this.adaugaRezervareClientToolStripMenuItem.Size = new System.Drawing.Size(16, 29);
            // 
            // rezervariClientToolStripMenuItem
            // 
            this.rezervariClientToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaRezervareToolStripMenuItem});
            this.rezervariClientToolStripMenuItem.Name = "rezervariClientToolStripMenuItem";
            this.rezervariClientToolStripMenuItem.Size = new System.Drawing.Size(98, 29);
            this.rezervariClientToolStripMenuItem.Text = "Rezervari";
            this.rezervariClientToolStripMenuItem.Click += new System.EventHandler(this.rezervariClientToolStripMenuItem_Click);
            // 
            // adaugaRezervareToolStripMenuItem
            // 
            this.adaugaRezervareToolStripMenuItem.Name = "adaugaRezervareToolStripMenuItem";
            this.adaugaRezervareToolStripMenuItem.Size = new System.Drawing.Size(252, 34);
            this.adaugaRezervareToolStripMenuItem.Text = "Adauga rezervare";
            // 
            // logOutClientButton
            // 
            this.logOutClientButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.logOutClientButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logOutClientButton.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.logOutClientButton.Location = new System.Drawing.Point(630, 408);
            this.logOutClientButton.Name = "logOutClientButton";
            this.logOutClientButton.Size = new System.Drawing.Size(158, 45);
            this.logOutClientButton.TabIndex = 4;
            this.logOutClientButton.Text = "Log out";
            this.logOutClientButton.UseVisualStyleBackColor = false;
            this.logOutClientButton.Click += new System.EventHandler(this.logOutClientButton_Click);
            // 
            // parolaClientButton
            // 
            this.parolaClientButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.parolaClientButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parolaClientButton.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.parolaClientButton.Location = new System.Drawing.Point(19, 408);
            this.parolaClientButton.Name = "parolaClientButton";
            this.parolaClientButton.Size = new System.Drawing.Size(159, 45);
            this.parolaClientButton.TabIndex = 5;
            this.parolaClientButton.Text = "Schimba parola";
            this.parolaClientButton.UseVisualStyleBackColor = false;
            this.parolaClientButton.Click += new System.EventHandler(this.parolaClientButton_Click);
            // 
            // ClientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 465);
            this.Controls.Add(this.parolaClientButton);
            this.Controls.Add(this.logOutClientButton);
            this.Controls.Add(this.RezervariClientDataGridView);
            this.Controls.Add(this.welcomeClientLabel);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "ClientForm";
            this.Text = "ClientForm";
            ((System.ComponentModel.ISupportInitialize)(this.RezervariClientDataGridView)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label welcomeClientLabel;
        private System.Windows.Forms.DataGridView RezervariClientDataGridView;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem adaugaRezervareClientToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rezervariClientToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugaRezervareToolStripMenuItem;
        private System.Windows.Forms.Button logOutClientButton;
        private System.Windows.Forms.Button parolaClientButton;
    }
}
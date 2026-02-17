namespace proiect_paw
{
    partial class ClientListForm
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
            this.clientListDataGridView = new System.Windows.Forms.DataGridView();
            this.adaugaClientMenuStrip = new System.Windows.Forms.MenuStrip();
            this.adaugaClientToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adaugaClientToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.clientListDataGridView)).BeginInit();
            this.adaugaClientMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // clientListDataGridView
            // 
            this.clientListDataGridView.AllowUserToAddRows = false;
            this.clientListDataGridView.AllowUserToDeleteRows = false;
            this.clientListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.clientListDataGridView.Location = new System.Drawing.Point(15, 79);
            this.clientListDataGridView.Name = "clientListDataGridView";
            this.clientListDataGridView.ReadOnly = true;
            this.clientListDataGridView.RowHeadersWidth = 62;
            this.clientListDataGridView.RowTemplate.Height = 28;
            this.clientListDataGridView.Size = new System.Drawing.Size(772, 316);
            this.clientListDataGridView.TabIndex = 0;
            this.clientListDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.clientListDataGridView_CellContentClick);
            // 
            // adaugaClientMenuStrip
            // 
            this.adaugaClientMenuStrip.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.adaugaClientMenuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.adaugaClientMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaClientToolStripMenuItem});
            this.adaugaClientMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.adaugaClientMenuStrip.Name = "adaugaClientMenuStrip";
            this.adaugaClientMenuStrip.Size = new System.Drawing.Size(800, 33);
            this.adaugaClientMenuStrip.TabIndex = 1;
            this.adaugaClientMenuStrip.Text = "Clienti";
            // 
            // adaugaClientToolStripMenuItem
            // 
            this.adaugaClientToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaClientToolStripMenuItem1});
            this.adaugaClientToolStripMenuItem.Name = "adaugaClientToolStripMenuItem";
            this.adaugaClientToolStripMenuItem.Size = new System.Drawing.Size(76, 29);
            this.adaugaClientToolStripMenuItem.Text = "Clienti";
            // 
            // adaugaClientToolStripMenuItem1
            // 
            this.adaugaClientToolStripMenuItem1.Name = "adaugaClientToolStripMenuItem1";
            this.adaugaClientToolStripMenuItem1.Size = new System.Drawing.Size(222, 34);
            this.adaugaClientToolStripMenuItem1.Text = "Adauga client";
            this.adaugaClientToolStripMenuItem1.Click += new System.EventHandler(this.adaugaClientToolStripMenuItem1_Click);
            // 
            // ClientListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.clientListDataGridView);
            this.Controls.Add(this.adaugaClientMenuStrip);
            this.MainMenuStrip = this.adaugaClientMenuStrip;
            this.Name = "ClientListForm";
            this.Text = "Clienti";
            ((System.ComponentModel.ISupportInitialize)(this.clientListDataGridView)).EndInit();
            this.adaugaClientMenuStrip.ResumeLayout(false);
            this.adaugaClientMenuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView clientListDataGridView;
        private System.Windows.Forms.MenuStrip adaugaClientMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem adaugaClientToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugaClientToolStripMenuItem1;
    }
}
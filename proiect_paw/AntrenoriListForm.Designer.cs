namespace proiect_paw
{
    partial class AntrenoriListForm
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
            this.antrenoriListDataGridView = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.addAntrenorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adaugaAntrenorToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.antrenoriListDataGridView)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // antrenoriListDataGridView
            // 
            this.antrenoriListDataGridView.AllowUserToAddRows = false;
            this.antrenoriListDataGridView.AllowUserToDeleteRows = false;
            this.antrenoriListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.antrenoriListDataGridView.Location = new System.Drawing.Point(12, 83);
            this.antrenoriListDataGridView.Name = "antrenoriListDataGridView";
            this.antrenoriListDataGridView.ReadOnly = true;
            this.antrenoriListDataGridView.RowHeadersWidth = 62;
            this.antrenoriListDataGridView.RowTemplate.Height = 28;
            this.antrenoriListDataGridView.Size = new System.Drawing.Size(753, 331);
            this.antrenoriListDataGridView.TabIndex = 0;
            this.antrenoriListDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.antrenoriListDataGridView_CellContentClick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addAntrenorToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(782, 33);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // addAntrenorToolStripMenuItem
            // 
            this.addAntrenorToolStripMenuItem.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.addAntrenorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaAntrenorToolStripMenuItem1});
            this.addAntrenorToolStripMenuItem.Name = "addAntrenorToolStripMenuItem";
            this.addAntrenorToolStripMenuItem.Size = new System.Drawing.Size(102, 29);
            this.addAntrenorToolStripMenuItem.Text = "Antrenori";
            // 
            // adaugaAntrenorToolStripMenuItem1
            // 
            this.adaugaAntrenorToolStripMenuItem1.Name = "adaugaAntrenorToolStripMenuItem1";
            this.adaugaAntrenorToolStripMenuItem1.Size = new System.Drawing.Size(248, 34);
            this.adaugaAntrenorToolStripMenuItem1.Text = "Adauga antrenor";
            this.adaugaAntrenorToolStripMenuItem1.Click += new System.EventHandler(this.adaugaAntrenorToolStripMenuItem1_Click);
            // 
            // AntrenoriListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 426);
            this.Controls.Add(this.antrenoriListDataGridView);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "AntrenoriListForm";
            this.Text = "Antrenori";
            ((System.ComponentModel.ISupportInitialize)(this.antrenoriListDataGridView)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView antrenoriListDataGridView;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem addAntrenorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugaAntrenorToolStripMenuItem1;
    }
}
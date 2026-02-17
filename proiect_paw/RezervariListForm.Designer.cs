namespace proiect_paw
{
    partial class RezervariListForm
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
            this.rezervariListDataGridView = new System.Windows.Forms.DataGridView();
            this.RezervariListLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.rezervariListDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // rezervariListDataGridView
            // 
            this.rezervariListDataGridView.AllowUserToAddRows = false;
            this.rezervariListDataGridView.AllowUserToDeleteRows = false;
            this.rezervariListDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.rezervariListDataGridView.Location = new System.Drawing.Point(58, 100);
            this.rezervariListDataGridView.Name = "rezervariListDataGridView";
            this.rezervariListDataGridView.ReadOnly = true;
            this.rezervariListDataGridView.RowHeadersWidth = 62;
            this.rezervariListDataGridView.RowTemplate.Height = 28;
            this.rezervariListDataGridView.Size = new System.Drawing.Size(695, 278);
            this.rezervariListDataGridView.TabIndex = 0;
            // 
            // RezervariListLabel
            // 
            this.RezervariListLabel.AutoSize = true;
            this.RezervariListLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.RezervariListLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RezervariListLabel.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.RezervariListLabel.Location = new System.Drawing.Point(301, 29);
            this.RezervariListLabel.Name = "RezervariListLabel";
            this.RezervariListLabel.Size = new System.Drawing.Size(194, 22);
            this.RezervariListLabel.TabIndex = 1;
            this.RezervariListLabel.Text = "Rezervari confirmate";
            // 
            // RezervariListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.RezervariListLabel);
            this.Controls.Add(this.rezervariListDataGridView);
            this.Name = "RezervariListForm";
            this.Text = "Rezervari";
            ((System.ComponentModel.ISupportInitialize)(this.rezervariListDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView rezervariListDataGridView;
        private System.Windows.Forms.Label RezervariListLabel;
    }
}
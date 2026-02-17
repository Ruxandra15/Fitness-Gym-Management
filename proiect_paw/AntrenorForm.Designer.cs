namespace proiect_paw
{
    partial class AntrenorForm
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
            this.rezervariAntrenorLabel = new System.Windows.Forms.Label();
            this.rezervariAntrenorDataGridView = new System.Windows.Forms.DataGridView();
            this.logOutAntrenorbutton = new System.Windows.Forms.Button();
            this.parolaAntrenorButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.rezervariAntrenorDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // rezervariAntrenorLabel
            // 
            this.rezervariAntrenorLabel.AutoSize = true;
            this.rezervariAntrenorLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.rezervariAntrenorLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rezervariAntrenorLabel.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.rezervariAntrenorLabel.Location = new System.Drawing.Point(56, 42);
            this.rezervariAntrenorLabel.Name = "rezervariAntrenorLabel";
            this.rezervariAntrenorLabel.Size = new System.Drawing.Size(151, 22);
            this.rezervariAntrenorLabel.TabIndex = 0;
            this.rezervariAntrenorLabel.Text = "Rezervari curente";
            // 
            // rezervariAntrenorDataGridView
            // 
            this.rezervariAntrenorDataGridView.AllowUserToAddRows = false;
            this.rezervariAntrenorDataGridView.AllowUserToDeleteRows = false;
            this.rezervariAntrenorDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.rezervariAntrenorDataGridView.Location = new System.Drawing.Point(25, 105);
            this.rezervariAntrenorDataGridView.Name = "rezervariAntrenorDataGridView";
            this.rezervariAntrenorDataGridView.ReadOnly = true;
            this.rezervariAntrenorDataGridView.RowHeadersWidth = 62;
            this.rezervariAntrenorDataGridView.RowTemplate.Height = 28;
            this.rezervariAntrenorDataGridView.Size = new System.Drawing.Size(747, 319);
            this.rezervariAntrenorDataGridView.TabIndex = 1;
            // 
            // logOutAntrenorbutton
            // 
            this.logOutAntrenorbutton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.logOutAntrenorbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logOutAntrenorbutton.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.logOutAntrenorbutton.Location = new System.Drawing.Point(630, 12);
            this.logOutAntrenorbutton.Name = "logOutAntrenorbutton";
            this.logOutAntrenorbutton.Size = new System.Drawing.Size(158, 40);
            this.logOutAntrenorbutton.TabIndex = 2;
            this.logOutAntrenorbutton.Text = "Log out";
            this.logOutAntrenorbutton.UseVisualStyleBackColor = false;
            this.logOutAntrenorbutton.Click += new System.EventHandler(this.logOutAntrenorbutton_Click);
            // 
            // parolaAntrenorButton
            // 
            this.parolaAntrenorButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.parolaAntrenorButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parolaAntrenorButton.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.parolaAntrenorButton.Location = new System.Drawing.Point(18, 463);
            this.parolaAntrenorButton.Name = "parolaAntrenorButton";
            this.parolaAntrenorButton.Size = new System.Drawing.Size(177, 35);
            this.parolaAntrenorButton.TabIndex = 3;
            this.parolaAntrenorButton.Text = "Schimba parola";
            this.parolaAntrenorButton.UseVisualStyleBackColor = false;
            this.parolaAntrenorButton.Click += new System.EventHandler(this.parolaAntrenorButton_Click);
            // 
            // AntrenorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 512);
            this.Controls.Add(this.parolaAntrenorButton);
            this.Controls.Add(this.logOutAntrenorbutton);
            this.Controls.Add(this.rezervariAntrenorDataGridView);
            this.Controls.Add(this.rezervariAntrenorLabel);
            this.Name = "AntrenorForm";
            this.Text = "AntrenorForm";
            ((System.ComponentModel.ISupportInitialize)(this.rezervariAntrenorDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label rezervariAntrenorLabel;
        private System.Windows.Forms.DataGridView rezervariAntrenorDataGridView;
        private System.Windows.Forms.Button logOutAntrenorbutton;
        private System.Windows.Forms.Button parolaAntrenorButton;
    }
}
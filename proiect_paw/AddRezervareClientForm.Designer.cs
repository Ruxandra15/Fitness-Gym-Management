namespace proiect_paw
{
    partial class AddRezervareClientForm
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
            this.dataRezervareLabel = new System.Windows.Forms.Label();
            this.oraRezervareLabel = new System.Windows.Forms.Label();
            this.NumeAntrenorRezervareLabel = new System.Windows.Forms.Label();
            this.rezervareDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.NumeAntrenorRezervarecomboBox = new System.Windows.Forms.ComboBox();
            this.salvareRezervareButton = new System.Windows.Forms.Button();
            this.cancelRezervareButton = new System.Windows.Forms.Button();
            this.oraRezervaredateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // dataRezervareLabel
            // 
            this.dataRezervareLabel.AutoSize = true;
            this.dataRezervareLabel.Location = new System.Drawing.Point(43, 35);
            this.dataRezervareLabel.Name = "dataRezervareLabel";
            this.dataRezervareLabel.Size = new System.Drawing.Size(44, 20);
            this.dataRezervareLabel.TabIndex = 1;
            this.dataRezervareLabel.Text = "Data";
            // 
            // oraRezervareLabel
            // 
            this.oraRezervareLabel.AutoSize = true;
            this.oraRezervareLabel.Location = new System.Drawing.Point(43, 74);
            this.oraRezervareLabel.Name = "oraRezervareLabel";
            this.oraRezervareLabel.Size = new System.Drawing.Size(35, 20);
            this.oraRezervareLabel.TabIndex = 2;
            this.oraRezervareLabel.Text = "Ora";
            // 
            // NumeAntrenorRezervareLabel
            // 
            this.NumeAntrenorRezervareLabel.AutoSize = true;
            this.NumeAntrenorRezervareLabel.Location = new System.Drawing.Point(23, 117);
            this.NumeAntrenorRezervareLabel.Name = "NumeAntrenorRezervareLabel";
            this.NumeAntrenorRezervareLabel.Size = new System.Drawing.Size(117, 20);
            this.NumeAntrenorRezervareLabel.TabIndex = 3;
            this.NumeAntrenorRezervareLabel.Text = "Nume Antrenor";
            // 
            // rezervareDateTimePicker
            // 
            this.rezervareDateTimePicker.Location = new System.Drawing.Point(142, 30);
            this.rezervareDateTimePicker.Name = "rezervareDateTimePicker";
            this.rezervareDateTimePicker.Size = new System.Drawing.Size(136, 26);
            this.rezervareDateTimePicker.TabIndex = 8;
            // 
            // NumeAntrenorRezervarecomboBox
            // 
            this.NumeAntrenorRezervarecomboBox.FormattingEnabled = true;
            this.NumeAntrenorRezervarecomboBox.Location = new System.Drawing.Point(146, 114);
            this.NumeAntrenorRezervarecomboBox.Name = "NumeAntrenorRezervarecomboBox";
            this.NumeAntrenorRezervarecomboBox.Size = new System.Drawing.Size(132, 28);
            this.NumeAntrenorRezervarecomboBox.TabIndex = 9;
            // 
            // salvareRezervareButton
            // 
            this.salvareRezervareButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.salvareRezervareButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salvareRezervareButton.ForeColor = System.Drawing.SystemColors.Highlight;
            this.salvareRezervareButton.Location = new System.Drawing.Point(100, 176);
            this.salvareRezervareButton.Name = "salvareRezervareButton";
            this.salvareRezervareButton.Size = new System.Drawing.Size(178, 53);
            this.salvareRezervareButton.TabIndex = 10;
            this.salvareRezervareButton.Text = "Salveaza rezervarea";
            this.salvareRezervareButton.UseVisualStyleBackColor = false;
            this.salvareRezervareButton.Click += new System.EventHandler(this.salvareRezervareButton_Click);
            // 
            // cancelRezervareButton
            // 
            this.cancelRezervareButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.cancelRezervareButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelRezervareButton.Location = new System.Drawing.Point(118, 259);
            this.cancelRezervareButton.Name = "cancelRezervareButton";
            this.cancelRezervareButton.Size = new System.Drawing.Size(160, 36);
            this.cancelRezervareButton.TabIndex = 11;
            this.cancelRezervareButton.Text = "Renunta";
            this.cancelRezervareButton.UseVisualStyleBackColor = false;
            this.cancelRezervareButton.Click += new System.EventHandler(this.cancelRezervareButton_Click);
            // 
            // oraRezervaredateTimePicker
            // 
            this.oraRezervaredateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.oraRezervaredateTimePicker.Location = new System.Drawing.Point(142, 69);
            this.oraRezervaredateTimePicker.Name = "oraRezervaredateTimePicker";
            this.oraRezervaredateTimePicker.ShowUpDown = true;
            this.oraRezervaredateTimePicker.Size = new System.Drawing.Size(136, 26);
            this.oraRezervaredateTimePicker.TabIndex = 12;
            // 
            // AddRezervareClientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(493, 350);
            this.Controls.Add(this.oraRezervaredateTimePicker);
            this.Controls.Add(this.cancelRezervareButton);
            this.Controls.Add(this.salvareRezervareButton);
            this.Controls.Add(this.NumeAntrenorRezervarecomboBox);
            this.Controls.Add(this.rezervareDateTimePicker);
            this.Controls.Add(this.NumeAntrenorRezervareLabel);
            this.Controls.Add(this.oraRezervareLabel);
            this.Controls.Add(this.dataRezervareLabel);
            this.Name = "AddRezervareClientForm";
            this.Text = "Adauga Rezervare";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label dataRezervareLabel;
        private System.Windows.Forms.Label oraRezervareLabel;
        private System.Windows.Forms.Label NumeAntrenorRezervareLabel;
        private System.Windows.Forms.DateTimePicker rezervareDateTimePicker;
        private System.Windows.Forms.ComboBox NumeAntrenorRezervarecomboBox;
        private System.Windows.Forms.Button salvareRezervareButton;
        private System.Windows.Forms.Button cancelRezervareButton;
        private System.Windows.Forms.DateTimePicker oraRezervaredateTimePicker;
    }
}
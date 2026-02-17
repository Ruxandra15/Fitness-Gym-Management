namespace proiect_paw
{
    partial class ParolaForm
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
            this.parolaVecheLabel = new System.Windows.Forms.Label();
            this.parolaNouaLabel = new System.Windows.Forms.Label();
            this.confirmaParolaNouaLabel = new System.Windows.Forms.Label();
            this.parolaVecheTextBox = new System.Windows.Forms.TextBox();
            this.parolaNouaTextBox = new System.Windows.Forms.TextBox();
            this.confirmaParolaNouaTextBox = new System.Windows.Forms.TextBox();
            this.salvareParolaButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // parolaVecheLabel
            // 
            this.parolaVecheLabel.AutoSize = true;
            this.parolaVecheLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parolaVecheLabel.Location = new System.Drawing.Point(62, 75);
            this.parolaVecheLabel.Name = "parolaVecheLabel";
            this.parolaVecheLabel.Size = new System.Drawing.Size(115, 22);
            this.parolaVecheLabel.TabIndex = 0;
            this.parolaVecheLabel.Text = "Parola veche";
            // 
            // parolaNouaLabel
            // 
            this.parolaNouaLabel.AutoSize = true;
            this.parolaNouaLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parolaNouaLabel.Location = new System.Drawing.Point(62, 141);
            this.parolaNouaLabel.Name = "parolaNouaLabel";
            this.parolaNouaLabel.Size = new System.Drawing.Size(107, 22);
            this.parolaNouaLabel.TabIndex = 1;
            this.parolaNouaLabel.Text = "Parola noua";
            // 
            // confirmaParolaNouaLabel
            // 
            this.confirmaParolaNouaLabel.AutoSize = true;
            this.confirmaParolaNouaLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.confirmaParolaNouaLabel.Location = new System.Drawing.Point(62, 205);
            this.confirmaParolaNouaLabel.Name = "confirmaParolaNouaLabel";
            this.confirmaParolaNouaLabel.Size = new System.Drawing.Size(137, 22);
            this.confirmaParolaNouaLabel.TabIndex = 2;
            this.confirmaParolaNouaLabel.Text = "Confirma parola";
            // 
            // parolaVecheTextBox
            // 
            this.parolaVecheTextBox.Location = new System.Drawing.Point(196, 75);
            this.parolaVecheTextBox.Name = "parolaVecheTextBox";
            this.parolaVecheTextBox.Size = new System.Drawing.Size(208, 26);
            this.parolaVecheTextBox.TabIndex = 3;
            // 
            // parolaNouaTextBox
            // 
            this.parolaNouaTextBox.Location = new System.Drawing.Point(196, 137);
            this.parolaNouaTextBox.Name = "parolaNouaTextBox";
            this.parolaNouaTextBox.Size = new System.Drawing.Size(207, 26);
            this.parolaNouaTextBox.TabIndex = 4;
            // 
            // confirmaParolaNouaTextBox
            // 
            this.confirmaParolaNouaTextBox.Location = new System.Drawing.Point(196, 202);
            this.confirmaParolaNouaTextBox.Name = "confirmaParolaNouaTextBox";
            this.confirmaParolaNouaTextBox.Size = new System.Drawing.Size(207, 26);
            this.confirmaParolaNouaTextBox.TabIndex = 5;
            // 
            // salvareParolaButton
            // 
            this.salvareParolaButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.salvareParolaButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salvareParolaButton.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.salvareParolaButton.Location = new System.Drawing.Point(154, 268);
            this.salvareParolaButton.Name = "salvareParolaButton";
            this.salvareParolaButton.Size = new System.Drawing.Size(166, 35);
            this.salvareParolaButton.TabIndex = 6;
            this.salvareParolaButton.Text = "Salveaza parola";
            this.salvareParolaButton.UseVisualStyleBackColor = false;
            this.salvareParolaButton.Click += new System.EventHandler(this.salvareParolaButton_Click);
            // 
            // ParolaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(477, 450);
            this.Controls.Add(this.salvareParolaButton);
            this.Controls.Add(this.confirmaParolaNouaTextBox);
            this.Controls.Add(this.parolaNouaTextBox);
            this.Controls.Add(this.parolaVecheTextBox);
            this.Controls.Add(this.confirmaParolaNouaLabel);
            this.Controls.Add(this.parolaNouaLabel);
            this.Controls.Add(this.parolaVecheLabel);
            this.Name = "ParolaForm";
            this.Text = "Schimba parola";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label parolaVecheLabel;
        private System.Windows.Forms.Label parolaNouaLabel;
        private System.Windows.Forms.Label confirmaParolaNouaLabel;
        private System.Windows.Forms.TextBox parolaVecheTextBox;
        private System.Windows.Forms.TextBox parolaNouaTextBox;
        private System.Windows.Forms.TextBox confirmaParolaNouaTextBox;
        private System.Windows.Forms.Button salvareParolaButton;
    }
}
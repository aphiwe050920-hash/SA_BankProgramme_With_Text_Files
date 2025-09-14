namespace SA_BankProgramme_With_Text_Files
{
    partial class frmBackUpDetails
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
            this.lstBackUpOutput = new System.Windows.Forms.ListBox();
            this.btnBackUpDetails = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstBackUpOutput
            // 
            this.lstBackUpOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lstBackUpOutput.FormattingEnabled = true;
            this.lstBackUpOutput.Location = new System.Drawing.Point(22, 14);
            this.lstBackUpOutput.Name = "lstBackUpOutput";
            this.lstBackUpOutput.Size = new System.Drawing.Size(432, 420);
            this.lstBackUpOutput.TabIndex = 0;
            // 
            // btnBackUpDetails
            // 
            this.btnBackUpDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnBackUpDetails.Location = new System.Drawing.Point(491, 185);
            this.btnBackUpDetails.Name = "btnBackUpDetails";
            this.btnBackUpDetails.Size = new System.Drawing.Size(182, 53);
            this.btnBackUpDetails.TabIndex = 1;
            this.btnBackUpDetails.Text = "Back Up Details";
            this.btnBackUpDetails.UseVisualStyleBackColor = false;
            this.btnBackUpDetails.Click += new System.EventHandler(this.btnBackUpDetails_Click);
            // 
            // frmBackUpDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(755, 450);
            this.Controls.Add(this.btnBackUpDetails);
            this.Controls.Add(this.lstBackUpOutput);
            this.Font = new System.Drawing.Font("Cooper Black", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmBackUpDetails";
            this.Text = "Back Up Details";
            this.Load += new System.EventHandler(this.frmBackUpDetails_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lstBackUpOutput;
        private System.Windows.Forms.Button btnBackUpDetails;
    }
}
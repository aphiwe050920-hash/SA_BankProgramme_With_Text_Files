namespace SA_BankProgramme_With_Text_Files
{
    partial class frmBankProgramme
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnValidation = new System.Windows.Forms.Button();
            this.btnPerformTransactions = new System.Windows.Forms.Button();
            this.btnAccountDetails = new System.Windows.Forms.Button();
            this.btnBackUp = new System.Windows.Forms.Button();
            this.btnReadBackUp = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label1.Font = new System.Drawing.Font("Cooper Black", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(215, 40);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(368, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Welcome to SA Bank Website";
            // 
            // btnValidation
            // 
            this.btnValidation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnValidation.Font = new System.Drawing.Font("Cooper Black", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnValidation.Location = new System.Drawing.Point(254, 132);
            this.btnValidation.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnValidation.Name = "btnValidation";
            this.btnValidation.Size = new System.Drawing.Size(289, 80);
            this.btnValidation.TabIndex = 1;
            this.btnValidation.Text = "Validation Check";
            this.btnValidation.UseVisualStyleBackColor = false;
            this.btnValidation.Click += new System.EventHandler(this.btnValidation_Click);
            // 
            // btnPerformTransactions
            // 
            this.btnPerformTransactions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnPerformTransactions.Font = new System.Drawing.Font("Cooper Black", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPerformTransactions.Location = new System.Drawing.Point(254, 256);
            this.btnPerformTransactions.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnPerformTransactions.Name = "btnPerformTransactions";
            this.btnPerformTransactions.Size = new System.Drawing.Size(289, 78);
            this.btnPerformTransactions.TabIndex = 2;
            this.btnPerformTransactions.Text = "Perfom Transactions";
            this.btnPerformTransactions.UseVisualStyleBackColor = false;
            this.btnPerformTransactions.Click += new System.EventHandler(this.btnPerformTransactions_Click);
            // 
            // btnAccountDetails
            // 
            this.btnAccountDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnAccountDetails.Font = new System.Drawing.Font("Cooper Black", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAccountDetails.Location = new System.Drawing.Point(254, 374);
            this.btnAccountDetails.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnAccountDetails.Name = "btnAccountDetails";
            this.btnAccountDetails.Size = new System.Drawing.Size(289, 69);
            this.btnAccountDetails.TabIndex = 3;
            this.btnAccountDetails.Text = "Account Details";
            this.btnAccountDetails.UseVisualStyleBackColor = false;
            this.btnAccountDetails.Click += new System.EventHandler(this.btnAccountDetails_Click);
            // 
            // btnBackUp
            // 
            this.btnBackUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnBackUp.Font = new System.Drawing.Font("Cooper Black", 10.25F);
            this.btnBackUp.Location = new System.Drawing.Point(556, 214);
            this.btnBackUp.Name = "btnBackUp";
            this.btnBackUp.Size = new System.Drawing.Size(219, 41);
            this.btnBackUp.TabIndex = 4;
            this.btnBackUp.Text = "Create BackUp Text File";
            this.btnBackUp.UseVisualStyleBackColor = false;
            this.btnBackUp.Click += new System.EventHandler(this.btnBackUp_Click);
            // 
            // btnReadBackUp
            // 
            this.btnReadBackUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnReadBackUp.Font = new System.Drawing.Font("Cooper Black", 10.25F);
            this.btnReadBackUp.Location = new System.Drawing.Point(556, 333);
            this.btnReadBackUp.Name = "btnReadBackUp";
            this.btnReadBackUp.Size = new System.Drawing.Size(219, 41);
            this.btnReadBackUp.TabIndex = 6;
            this.btnReadBackUp.Text = "Read From BackUp Text File";
            this.btnReadBackUp.UseVisualStyleBackColor = false;
            this.btnReadBackUp.Click += new System.EventHandler(this.btnReadBackUp_Click);
            // 
            // frmBankProgramme
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(787, 489);
            this.Controls.Add(this.btnReadBackUp);
            this.Controls.Add(this.btnBackUp);
            this.Controls.Add(this.btnAccountDetails);
            this.Controls.Add(this.btnPerformTransactions);
            this.Controls.Add(this.btnValidation);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Cooper Black", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "frmBankProgramme";
            this.Text = "SA Bank Programme";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnValidation;
        private System.Windows.Forms.Button btnPerformTransactions;
        private System.Windows.Forms.Button btnAccountDetails;
        private System.Windows.Forms.Button btnBackUp;
        private System.Windows.Forms.Button btnReadBackUp;
    }
}


namespace IPGMarker.Forms
{
    partial class Form1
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
            this.Pitch = new System.Windows.Forms.Label();
            this.btnPitchPlus = new System.Windows.Forms.Button();
            this.btnPitchMinus = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Pitch
            // 
            this.Pitch.AutoSize = true;
            this.Pitch.Location = new System.Drawing.Point(193, 116);
            this.Pitch.Name = "Pitch";
            this.Pitch.Size = new System.Drawing.Size(35, 13);
            this.Pitch.TabIndex = 0;
            this.Pitch.Text = "label1";
            // 
            // btnPitchPlus
            // 
            this.btnPitchPlus.Location = new System.Drawing.Point(105, 173);
            this.btnPitchPlus.Name = "btnPitchPlus";
            this.btnPitchPlus.Size = new System.Drawing.Size(80, 80);
            this.btnPitchPlus.TabIndex = 2;
            this.btnPitchPlus.Text = "+";
            this.btnPitchPlus.UseVisualStyleBackColor = true;
            this.btnPitchPlus.Click += new System.EventHandler(this.btnPitchPlus_Click);
            // 
            // btnPitchMinus
            // 
            this.btnPitchMinus.Location = new System.Drawing.Point(235, 173);
            this.btnPitchMinus.Name = "btnPitchMinus";
            this.btnPitchMinus.Size = new System.Drawing.Size(80, 80);
            this.btnPitchMinus.TabIndex = 3;
            this.btnPitchMinus.Text = "-";
            this.btnPitchMinus.UseVisualStyleBackColor = true;
            this.btnPitchMinus.Click += new System.EventHandler(this.btnPitchMinus_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPitchMinus);
            this.Controls.Add(this.btnPitchPlus);
            this.Controls.Add(this.Pitch);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Pitch;
        private System.Windows.Forms.Button btnPitchPlus;
        private System.Windows.Forms.Button btnPitchMinus;
    }
}
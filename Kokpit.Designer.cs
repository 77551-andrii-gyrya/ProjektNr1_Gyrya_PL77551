namespace ProjektNr1_Gyrya_PL77551
{
    partial class Kokpit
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
            this.ttAnimatorLaboratoryjny = new System.Windows.Forms.Button();
            this.btnAnimatorIndywidualny = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ttAnimatorLaboratoryjny
            // 
            this.ttAnimatorLaboratoryjny.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ttAnimatorLaboratoryjny.Location = new System.Drawing.Point(106, 172);
            this.ttAnimatorLaboratoryjny.Name = "ttAnimatorLaboratoryjny";
            this.ttAnimatorLaboratoryjny.Size = new System.Drawing.Size(204, 75);
            this.ttAnimatorLaboratoryjny.TabIndex = 0;
            this.ttAnimatorLaboratoryjny.Text = "ANIMATOR LABORATORYJNY";
            this.ttAnimatorLaboratoryjny.UseVisualStyleBackColor = true;
            this.ttAnimatorLaboratoryjny.Click += new System.EventHandler(this.ttAnimatorLaboratoryjny_Click);
            // 
            // btnAnimatorIndywidualny
            // 
            this.btnAnimatorIndywidualny.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnAnimatorIndywidualny.Location = new System.Drawing.Point(475, 172);
            this.btnAnimatorIndywidualny.Name = "btnAnimatorIndywidualny";
            this.btnAnimatorIndywidualny.Size = new System.Drawing.Size(212, 75);
            this.btnAnimatorIndywidualny.TabIndex = 1;
            this.btnAnimatorIndywidualny.Text = "ANIMATOR INDYWIDUALNY";
            this.btnAnimatorIndywidualny.UseVisualStyleBackColor = true;
            this.btnAnimatorIndywidualny.Click += new System.EventHandler(this.btnAnimatorIndywidualny_Click);
            // 
            // Kokpit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAnimatorIndywidualny);
            this.Controls.Add(this.ttAnimatorLaboratoryjny);
            this.Name = "Kokpit";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button ttAnimatorLaboratoryjny;
        private System.Windows.Forms.Button btnAnimatorIndywidualny;
    }
}


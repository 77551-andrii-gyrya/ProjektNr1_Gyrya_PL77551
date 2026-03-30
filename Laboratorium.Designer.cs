namespace ProjektNr1_Gyrya_PL77551
{
    partial class Laboratorium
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Laboratorium));
            this.pbRysownica = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.txtXd = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtXg = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txth = new System.Windows.Forms.TextBox();
            this.btnWizualizacjaTabelarycznaSzeregu = new System.Windows.Forms.Button();
            this.btnWizualizacjaGraficznaSzeregu = new System.Windows.Forms.Button();
            this.btnAnimacjaKomputerowa = new System.Windows.Forms.Button();
            this.btnResetuj = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvTablicaWartości = new System.Windows.Forms.DataGridView();
            this.clnWartośćZmianejNiezależnejX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnWartośćSzereguPotęgowegoSx = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnZmieńkolorliniitoru = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbRysownica)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTablicaWartości)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pbRysownica
            // 
            this.pbRysownica.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pbRysownica.Location = new System.Drawing.Point(113, 84);
            this.pbRysownica.Name = "pbRysownica";
            this.pbRysownica.Size = new System.Drawing.Size(521, 400);
            this.pbRysownica.TabIndex = 0;
            this.pbRysownica.TabStop = false;
            this.pbRysownica.Visible = false;
            this.pbRysownica.Paint += new System.Windows.Forms.PaintEventHandler(this.pbRysownica_Paint);
            // 
            // timer1
            // 
            this.timer1.Interval = 30;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Przedział wartości x dla linii toru\r\n";
            // 
            // txtXd
            // 
            this.txtXd.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtXd.Location = new System.Drawing.Point(281, 6);
            this.txtXd.Name = "txtXd";
            this.txtXd.Size = new System.Drawing.Size(31, 22);
            this.txtXd.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.Location = new System.Drawing.Point(333, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Xg:";
            // 
            // txtXg
            // 
            this.txtXg.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtXg.Location = new System.Drawing.Point(366, 6);
            this.txtXg.Name = "txtXg";
            this.txtXg.Size = new System.Drawing.Size(31, 22);
            this.txtXg.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label3.Location = new System.Drawing.Point(440, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "h:";
            // 
            // txth
            // 
            this.txth.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txth.Location = new System.Drawing.Point(464, 6);
            this.txth.Name = "txth";
            this.txth.Size = new System.Drawing.Size(31, 22);
            this.txth.TabIndex = 6;
            // 
            // btnWizualizacjaTabelarycznaSzeregu
            // 
            this.btnWizualizacjaTabelarycznaSzeregu.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnWizualizacjaTabelarycznaSzeregu.Location = new System.Drawing.Point(680, 154);
            this.btnWizualizacjaTabelarycznaSzeregu.Name = "btnWizualizacjaTabelarycznaSzeregu";
            this.btnWizualizacjaTabelarycznaSzeregu.Size = new System.Drawing.Size(97, 60);
            this.btnWizualizacjaTabelarycznaSzeregu.TabIndex = 7;
            this.btnWizualizacjaTabelarycznaSzeregu.Text = "Wizualizacja Tabelaryczna Szeregu";
            this.btnWizualizacjaTabelarycznaSzeregu.UseVisualStyleBackColor = true;
            this.btnWizualizacjaTabelarycznaSzeregu.Click += new System.EventHandler(this.btnWizualizacjaTabelarycznaSzeregu_Click);
            // 
            // btnWizualizacjaGraficznaSzeregu
            // 
            this.btnWizualizacjaGraficznaSzeregu.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnWizualizacjaGraficznaSzeregu.Location = new System.Drawing.Point(680, 220);
            this.btnWizualizacjaGraficznaSzeregu.Name = "btnWizualizacjaGraficznaSzeregu";
            this.btnWizualizacjaGraficznaSzeregu.Size = new System.Drawing.Size(97, 60);
            this.btnWizualizacjaGraficznaSzeregu.TabIndex = 8;
            this.btnWizualizacjaGraficznaSzeregu.Text = "Wizualizacja Graficzna Szeregu";
            this.btnWizualizacjaGraficznaSzeregu.UseVisualStyleBackColor = true;
            this.btnWizualizacjaGraficznaSzeregu.Click += new System.EventHandler(this.btnWizualizacjaGraficznaSzeregu_Click);
            // 
            // btnAnimacjaKomputerowa
            // 
            this.btnAnimacjaKomputerowa.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnAnimacjaKomputerowa.Location = new System.Drawing.Point(680, 286);
            this.btnAnimacjaKomputerowa.Name = "btnAnimacjaKomputerowa";
            this.btnAnimacjaKomputerowa.Size = new System.Drawing.Size(97, 60);
            this.btnAnimacjaKomputerowa.TabIndex = 9;
            this.btnAnimacjaKomputerowa.Text = "Animacja Komputerowa";
            this.btnAnimacjaKomputerowa.UseVisualStyleBackColor = true;
            this.btnAnimacjaKomputerowa.Click += new System.EventHandler(this.btnAnimacjaKomputerowa_Click);
            // 
            // btnResetuj
            // 
            this.btnResetuj.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnResetuj.Location = new System.Drawing.Point(680, 352);
            this.btnResetuj.Name = "btnResetuj";
            this.btnResetuj.Size = new System.Drawing.Size(97, 60);
            this.btnResetuj.TabIndex = 10;
            this.btnResetuj.Text = "Resetuj";
            this.btnResetuj.UseVisualStyleBackColor = true;
            this.btnResetuj.Click += new System.EventHandler(this.btnResetuj_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label4.Location = new System.Drawing.Point(248, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 15);
            this.label4.TabIndex = 11;
            this.label4.Text = "Xd:";
            // 
            // dgvTablicaWartości
            // 
            this.dgvTablicaWartości.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTablicaWartości.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clnWartośćZmianejNiezależnejX,
            this.clnWartośćSzereguPotęgowegoSx});
            this.dgvTablicaWartości.Location = new System.Drawing.Point(303, 96);
            this.dgvTablicaWartości.Name = "dgvTablicaWartości";
            this.dgvTablicaWartości.Size = new System.Drawing.Size(242, 388);
            this.dgvTablicaWartości.TabIndex = 12;
            this.dgvTablicaWartości.Visible = false;
            // 
            // clnWartośćZmianejNiezależnejX
            // 
            this.clnWartośćZmianejNiezależnejX.HeaderText = "Wartość zmianej niezależnej X";
            this.clnWartośćZmianejNiezależnejX.Name = "clnWartośćZmianejNiezależnejX";
            // 
            // clnWartośćSzereguPotęgowegoSx
            // 
            this.clnWartośćSzereguPotęgowegoSx.HeaderText = "Wartość szeregu potęgowego S(x)";
            this.clnWartośćSzereguPotęgowegoSx.Name = "clnWartośćSzereguPotęgowegoSx";
            // 
            // btnZmieńkolorliniitoru
            // 
            this.btnZmieńkolorliniitoru.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnZmieńkolorliniitoru.Location = new System.Drawing.Point(680, 84);
            this.btnZmieńkolorliniitoru.Name = "btnZmieńkolorliniitoru";
            this.btnZmieńkolorliniitoru.Size = new System.Drawing.Size(97, 60);
            this.btnZmieńkolorliniitoru.TabIndex = 13;
            this.btnZmieńkolorliniitoru.Text = "Zmień kolor linii toru animacji";
            this.btnZmieńkolorliniitoru.UseVisualStyleBackColor = true;
            this.btnZmieńkolorliniitoru.Click += new System.EventHandler(this.btnZmieńkolorliniitoru_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(293, 220);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(252, 77);
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // Indywidyalny
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 530);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnZmieńkolorliniitoru);
            this.Controls.Add(this.dgvTablicaWartości);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnResetuj);
            this.Controls.Add(this.btnAnimacjaKomputerowa);
            this.Controls.Add(this.btnWizualizacjaGraficznaSzeregu);
            this.Controls.Add(this.btnWizualizacjaTabelarycznaSzeregu);
            this.Controls.Add(this.txth);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtXg);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtXd);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbRysownica);
            this.Name = "Indywidyalny";
            this.Text = "AnimatorLab";
            ((System.ComponentModel.ISupportInitialize)(this.pbRysownica)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTablicaWartości)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbRysownica;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtXg;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtXd;
        private System.Windows.Forms.Button btnWizualizacjaGraficznaSzeregu;
        private System.Windows.Forms.Button btnWizualizacjaTabelarycznaSzeregu;
        private System.Windows.Forms.TextBox txth;
        private System.Windows.Forms.Button btnResetuj;
        private System.Windows.Forms.Button btnAnimacjaKomputerowa;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvTablicaWartości;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnWartośćZmianejNiezależnejX;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnWartośćSzereguPotęgowegoSx;
        private System.Windows.Forms.Button btnZmieńkolorliniitoru;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
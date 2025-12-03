namespace Ilona_kolokwium
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtImie = new System.Windows.Forms.TextBox();
            this.txtNazwa = new System.Windows.Forms.TextBox();
            this.txtCena = new System.Windows.Forms.TextBox();
            this.btnDodaj = new System.Windows.Forms.Button();
            this.listBoxPrezenty = new System.Windows.Forms.ListBox();
            this.lblIlosc = new System.Windows.Forms.Label();
            this.lblSuma = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtImie
            // 
            this.txtImie.Location = new System.Drawing.Point(12, 25);
            this.txtImie.Name = "txtImie";
            this.txtImie.PlaceholderText = "Imię osoby";
            this.txtImie.Size = new System.Drawing.Size(200, 23);
            this.txtImie.TabIndex = 0;
            // 
            // txtNazwa
            // 
            this.txtNazwa.Location = new System.Drawing.Point(12, 65);
            this.txtNazwa.Name = "txtNazwa";
            this.txtNazwa.PlaceholderText = "Nazwa prezentu";
            this.txtNazwa.Size = new System.Drawing.Size(200, 23);
            this.txtNazwa.TabIndex = 1;
            // 
            // txtCena
            // 
            this.txtCena.Location = new System.Drawing.Point(12, 105);
            this.txtCena.Name = "txtCena";
            this.txtCena.PlaceholderText = "Cena (np. 49.99)";
            this.txtCena.Size = new System.Drawing.Size(200, 23);
            this.txtCena.TabIndex = 2;
            // 
            // btnDodaj
            // 
            this.btnDodaj.Location = new System.Drawing.Point(12, 145);
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Size = new System.Drawing.Size(200, 30);
            this.btnDodaj.TabIndex = 3;
            this.btnDodaj.Text = "Dodaj prezent";
            this.btnDodaj.UseVisualStyleBackColor = true;
            this.btnDodaj.Click += new System.EventHandler(this.btnDodaj_Click);
            // 
            // listBoxPrezenty
            // 
            this.listBoxPrezenty.FormattingEnabled = true;
            this.listBoxPrezenty.ItemHeight = 15;
            this.listBoxPrezenty.Location = new System.Drawing.Point(230, 25);
            this.listBoxPrezenty.Name = "listBoxPrezenty";
            this.listBoxPrezenty.Size = new System.Drawing.Size(350, 289);
            this.listBoxPrezenty.TabIndex = 4;
            // 
            // lblIlosc
            // 
            this.lblIlosc.AutoSize = true;
            this.lblIlosc.Location = new System.Drawing.Point(230, 330);
            this.lblIlosc.Name = "lblIlosc";
            this.lblIlosc.Size = new System.Drawing.Size(89, 15);
            this.lblIlosc.TabIndex = 5;
            this.lblIlosc.Text = "Ilość prezentów: 0";
            // 
            // lblSuma
            // 
            this.lblSuma.AutoSize = true;
            this.lblSuma.Location = new System.Drawing.Point(230, 355);
            this.lblSuma.Name = "lblSuma";
            this.lblSuma.Size = new System.Drawing.Size(106, 15);
            this.lblSuma.TabIndex = 6;
            this.lblSuma.Text = "Łączny koszt: 0 zł";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.lblSuma);
            this.Controls.Add(this.lblIlosc);
            this.Controls.Add(this.listBoxPrezenty);
            this.Controls.Add(this.btnDodaj);
            this.Controls.Add(this.txtCena);
            this.Controls.Add(this.txtNazwa);
            this.Controls.Add(this.txtImie);
            this.Name = "Form1";
            this.Text = "Lista prezentów";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtImie;
        private System.Windows.Forms.TextBox txtNazwa;
        private System.Windows.Forms.TextBox txtCena;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.ListBox listBoxPrezenty;
        private System.Windows.Forms.Label lblIlosc;
        private System.Windows.Forms.Label lblSuma;
    }
}

namespace conversion
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Contrôles déclarés ici, stylisés dans Form1.cs
        private System.Windows.Forms.ComboBox cmbConversion;
        private System.Windows.Forms.TextBox txtValeur;
        private System.Windows.Forms.Label lblResultat;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbConversion = new System.Windows.Forms.ComboBox();
            this.txtValeur = new System.Windows.Forms.TextBox();
            this.lblResultat = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // Noms seulement — positions et style gérés dans Form1.cs > ConstruireUI()
            this.cmbConversion.Name = "cmbConversion";
            this.cmbConversion.TabIndex = 0;

            this.txtValeur.Name = "txtValeur";
            this.txtValeur.TabIndex = 1;

            this.lblResultat.Name = "lblResultat";
            this.lblResultat.TabIndex = 2;
            this.lblResultat.Text = "";   // vide — Form1.cs met "—"

            this.button1.Name = "button1";
            this.button1.TabIndex = 3;
            // ✅ PAS de button1.Click ici — câblé dans ConstruireUI()

            this.label1.Name = "label1";
            this.label1.TabIndex = 4;

            // ── NE PAS ajouter les contrôles à this.Controls ici ──
            // Ils sont repositionnés dans les cartes via .Parent = carte dans Form1.cs
            // Seul label1 n'est pas utilisé visuellement (héritage)

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 880);
            this.Name = "Form1";
            this.Text = "Convertisseur Universel";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.ResumeLayout(false);
        }
    }
}
namespace Program_Algorytmy_FORMS
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.rtb = new System.Windows.Forms.RichTextBox();
            this.bt_oblicz = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.bt_import = new System.Windows.Forms.Button();
            this.label_wynik = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // rtb
            // 
            this.rtb.Location = new System.Drawing.Point(38, 89);
            this.rtb.Name = "rtb";
            this.rtb.Size = new System.Drawing.Size(733, 243);
            this.rtb.TabIndex = 0;
            this.rtb.Text = "";
            // 
            // bt_oblicz
            // 
            this.bt_oblicz.Location = new System.Drawing.Point(521, 348);
            this.bt_oblicz.Name = "bt_oblicz";
            this.bt_oblicz.Size = new System.Drawing.Size(250, 79);
            this.bt_oblicz.TabIndex = 1;
            this.bt_oblicz.Text = "Oblicz liczbe znaków oraz słów";
            this.bt_oblicz.UseVisualStyleBackColor = true;
            this.bt_oblicz.Click += new System.EventHandler(this.bt_oblicz_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(166, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(418, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Wybierz tekst w wybranym języku do przeanalizowania lub wklej tekst ";
            // 
            // bt_import
            // 
            this.bt_import.Location = new System.Drawing.Point(337, 43);
            this.bt_import.Name = "bt_import";
            this.bt_import.Size = new System.Drawing.Size(75, 23);
            this.bt_import.TabIndex = 3;
            this.bt_import.Text = "Wybierz";
            this.bt_import.UseVisualStyleBackColor = true;
            this.bt_import.Click += new System.EventHandler(this.bt_import_Click);
            // 
            // label_wynik
            // 
            this.label_wynik.AutoSize = true;
            this.label_wynik.Location = new System.Drawing.Point(51, 368);
            this.label_wynik.Name = "label_wynik";
            this.label_wynik.Size = new System.Drawing.Size(0, 16);
            this.label_wynik.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label_wynik);
            this.Controls.Add(this.bt_import);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bt_oblicz);
            this.Controls.Add(this.rtb);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtb;
        private System.Windows.Forms.Button bt_oblicz;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button bt_import;
        private System.Windows.Forms.Label label_wynik;
    }
}


namespace PilaPalabraInvertida
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtPalabra = new TextBox();
            btnInvertir = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(94, 66);
            label1.Name = "label1";
            label1.Size = new Size(232, 25);
            label1.TabIndex = 0;
            label1.Text = "ESCRIBE UNA PALABRA";
            // 
            // txtPalabra
            // 
            txtPalabra.BackColor = SystemColors.InactiveCaption;
            txtPalabra.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPalabra.Location = new Point(126, 128);
            txtPalabra.Name = "txtPalabra";
            txtPalabra.Size = new Size(167, 29);
            txtPalabra.TabIndex = 1;
            // 
            // btnInvertir
            // 
            btnInvertir.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInvertir.Location = new Point(152, 210);
            btnInvertir.Name = "btnInvertir";
            btnInvertir.Size = new Size(126, 41);
            btnInvertir.TabIndex = 2;
            btnInvertir.Text = "INVERTIR";
            btnInvertir.UseVisualStyleBackColor = true;
            btnInvertir.Click += btnInvertir_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(0, 9);
            label2.Name = "label2";
            label2.Size = new Size(429, 19);
            label2.TabIndex = 3;
            label2.Text = "Puedes escribir una palabra, al apretar el botón se invertirá ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 340);
            Controls.Add(label2);
            Controls.Add(btnInvertir);
            Controls.Add(txtPalabra);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Cadena Invertida";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtPalabra;
        private Button btnInvertir;
        private Label label2;
    }
}

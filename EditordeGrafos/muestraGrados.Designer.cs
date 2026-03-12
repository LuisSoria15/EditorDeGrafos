namespace EditordeGrafos
{
    partial class muestraGrados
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.muestraGradosIn = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.muestraGradosSalida = new System.Windows.Forms.TextBox();
            this.gradoTotalG = new System.Windows.Forms.TextBox();
            this.muestraNodosEspeciales = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.MuestraKn = new System.Windows.Forms.TextBox();
            this.MuestraCn = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(111, 20);
            this.textBox1.TabIndex = 5;
            this.textBox1.Text = "Grados de entrada: ";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // muestraGradosIn
            // 
            this.muestraGradosIn.Location = new System.Drawing.Point(12, 38);
            this.muestraGradosIn.Multiline = true;
            this.muestraGradosIn.Name = "muestraGradosIn";
            this.muestraGradosIn.Size = new System.Drawing.Size(111, 160);
            this.muestraGradosIn.TabIndex = 6;
            this.muestraGradosIn.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(152, 12);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(106, 20);
            this.textBox3.TabIndex = 7;
            this.textBox3.Text = "Grados de salida: ";
            this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox3.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // muestraGradosSalida
            // 
            this.muestraGradosSalida.Location = new System.Drawing.Point(152, 38);
            this.muestraGradosSalida.Multiline = true;
            this.muestraGradosSalida.Name = "muestraGradosSalida";
            this.muestraGradosSalida.Size = new System.Drawing.Size(106, 160);
            this.muestraGradosSalida.TabIndex = 8;
            this.muestraGradosSalida.TextChanged += new System.EventHandler(this.muestraGradosSalida_TextChanged);
            // 
            // gradoTotalG
            // 
            this.gradoTotalG.Location = new System.Drawing.Point(10, 214);
            this.gradoTotalG.Name = "gradoTotalG";
            this.gradoTotalG.Size = new System.Drawing.Size(133, 20);
            this.gradoTotalG.TabIndex = 9;
            this.gradoTotalG.Text = "Grado Total del grafo: ";
            this.gradoTotalG.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gradoTotalG.TextChanged += new System.EventHandler(this.gradoTotalG_TextChanged);
            // 
            // muestraNodosEspeciales
            // 
            this.muestraNodosEspeciales.Location = new System.Drawing.Point(344, 38);
            this.muestraNodosEspeciales.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.muestraNodosEspeciales.Multiline = true;
            this.muestraNodosEspeciales.Name = "muestraNodosEspeciales";
            this.muestraNodosEspeciales.Size = new System.Drawing.Size(118, 133);
            this.muestraNodosEspeciales.TabIndex = 11;
            this.muestraNodosEspeciales.TextChanged += new System.EventHandler(this.muestraNodosEspeciales_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(280, 14);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(308, 19);
            this.label1.TabIndex = 12;
            this.label1.Text = "Nodos Especiales en grafos no dirigidos:";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Location = new System.Drawing.Point(550, 50);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 15);
            this.label2.TabIndex = 13;
            this.label2.Text = "Es Kn?:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.Location = new System.Drawing.Point(550, 183);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 15);
            this.label3.TabIndex = 14;
            this.label3.Text = "Es Cn?:";
            // 
            // MuestraKn
            // 
            this.MuestraKn.Location = new System.Drawing.Point(614, 50);
            this.MuestraKn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MuestraKn.Multiline = true;
            this.MuestraKn.Name = "MuestraKn";
            this.MuestraKn.Size = new System.Drawing.Size(161, 121);
            this.MuestraKn.TabIndex = 15;
            this.MuestraKn.TextChanged += new System.EventHandler(this.MuestraKn_TextChanged);
            // 
            // MuestraCn
            // 
            this.MuestraCn.Location = new System.Drawing.Point(614, 175);
            this.MuestraCn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MuestraCn.Multiline = true;
            this.MuestraCn.Name = "MuestraCn";
            this.MuestraCn.Size = new System.Drawing.Size(161, 134);
            this.MuestraCn.TabIndex = 16;
            this.MuestraCn.TextChanged += new System.EventHandler(this.MuestraCn_TextChanged);
            // 
            // muestraGrados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.MuestraCn);
            this.Controls.Add(this.MuestraKn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.muestraNodosEspeciales);
            this.Controls.Add(this.gradoTotalG);
            this.Controls.Add(this.muestraGradosSalida);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.muestraGradosIn);
            this.Controls.Add(this.textBox1);
            this.Name = "muestraGrados";
            this.Text = "muestraGrados";
            this.Load += new System.EventHandler(this.muestraGrados_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox muestraGradosIn;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox muestraGradosSalida;
        private System.Windows.Forms.TextBox gradoTotalG;
        private System.Windows.Forms.TextBox muestraNodosEspeciales;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox MuestraKn;
        private System.Windows.Forms.TextBox MuestraCn;
    }
}
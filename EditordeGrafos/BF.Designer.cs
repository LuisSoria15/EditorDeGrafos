namespace EditordeGrafos
{
    partial class BF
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
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.MuestraListaA = new System.Windows.Forms.TextBox();
            this.CalculaRaiz = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.Location = new System.Drawing.Point(92, 180);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 18);
            this.label3.TabIndex = 13;
            this.label3.Text = "Selecciona Raiz:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Location = new System.Drawing.Point(589, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 18);
            this.label2.TabIndex = 12;
            this.label2.Text = "Recorrido";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Location = new System.Drawing.Point(300, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 18);
            this.label1.TabIndex = 11;
            this.label1.Text = "Lista de Adyacencia";
            // 
            // textBox2
            // 
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Location = new System.Drawing.Point(479, 102);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(284, 241);
            this.textBox2.TabIndex = 10;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // MuestraListaA
            // 
            this.MuestraListaA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.MuestraListaA.Location = new System.Drawing.Point(283, 102);
            this.MuestraListaA.Multiline = true;
            this.MuestraListaA.Name = "MuestraListaA";
            this.MuestraListaA.Size = new System.Drawing.Size(162, 241);
            this.MuestraListaA.TabIndex = 9;
            this.MuestraListaA.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // CalculaRaiz
            // 
            this.CalculaRaiz.Location = new System.Drawing.Point(83, 264);
            this.CalculaRaiz.Name = "CalculaRaiz";
            this.CalculaRaiz.Size = new System.Drawing.Size(130, 28);
            this.CalculaRaiz.TabIndex = 8;
            this.CalculaRaiz.Text = "Calcula Recorrido";
            this.CalculaRaiz.UseVisualStyleBackColor = true;
            this.CalculaRaiz.Click += new System.EventHandler(this.CalculaRaiz_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(92, 202);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 24);
            this.comboBox1.TabIndex = 7;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // BF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.MuestraListaA);
            this.Controls.Add(this.CalculaRaiz);
            this.Controls.Add(this.comboBox1);
            this.Name = "BF";
            this.Text = "BF";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox MuestraListaA;
        private System.Windows.Forms.Button CalculaRaiz;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}
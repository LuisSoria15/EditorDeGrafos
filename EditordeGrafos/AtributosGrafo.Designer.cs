namespace EditordeGrafos
{
    partial class AtributosGrafo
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
            this.lblNodos = new System.Windows.Forms.Label();
            this.grpBoxAtriNodo = new System.Windows.Forms.GroupBox();
            this.grpBoxAtriArista = new System.Windows.Forms.GroupBox();
            this.lblAristas = new System.Windows.Forms.Label();
            this.grpBoxAtriNodo.SuspendLayout();
            this.grpBoxAtriArista.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblNodos
            // 
            this.lblNodos.Location = new System.Drawing.Point(8, 20);
            this.lblNodos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNodos.Name = "lblNodos";
            this.lblNodos.Size = new System.Drawing.Size(300, 367);
            this.lblNodos.TabIndex = 0;
            // 
            // grpBoxAtriNodo
            // 
            this.grpBoxAtriNodo.Controls.Add(this.lblNodos);
            this.grpBoxAtriNodo.Location = new System.Drawing.Point(16, 15);
            this.grpBoxAtriNodo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBoxAtriNodo.Name = "grpBoxAtriNodo";
            this.grpBoxAtriNodo.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBoxAtriNodo.Size = new System.Drawing.Size(316, 390);
            this.grpBoxAtriNodo.TabIndex = 1;
            this.grpBoxAtriNodo.TabStop = false;
            this.grpBoxAtriNodo.Text = "Nodos";
            // 
            // grpBoxAtriArista
            // 
            this.grpBoxAtriArista.Controls.Add(this.lblAristas);
            this.grpBoxAtriArista.Location = new System.Drawing.Point(340, 15);
            this.grpBoxAtriArista.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBoxAtriArista.Name = "grpBoxAtriArista";
            this.grpBoxAtriArista.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBoxAtriArista.Size = new System.Drawing.Size(316, 390);
            this.grpBoxAtriArista.TabIndex = 2;
            this.grpBoxAtriArista.TabStop = false;
            this.grpBoxAtriArista.Text = "Aristas";
            // 
            // lblAristas
            // 
            this.lblAristas.Location = new System.Drawing.Point(8, 20);
            this.lblAristas.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAristas.Name = "lblAristas";
            this.lblAristas.Size = new System.Drawing.Size(300, 367);
            this.lblAristas.TabIndex = 0;
            // 
            // AtributosGrafo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(672, 420);
            this.Controls.Add(this.grpBoxAtriArista);
            this.Controls.Add(this.grpBoxAtriNodo);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "AtributosGrafo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Atributos";
            this.grpBoxAtriNodo.ResumeLayout(false);
            this.grpBoxAtriArista.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblNodos;
        private System.Windows.Forms.GroupBox grpBoxAtriNodo;
        private System.Windows.Forms.GroupBox grpBoxAtriArista;
        private System.Windows.Forms.Label lblAristas;
    }
}
namespace EF
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
			this.btnEjecutor = new System.Windows.Forms.Button();
			this.txtNodoInicio = new System.Windows.Forms.TextBox();
			this.listBoxResultados = new System.Windows.Forms.ListBox();
			this.lblRutaDestino = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnEjecutor
			// 
			this.btnEjecutor.Location = new System.Drawing.Point(201, 12);
			this.btnEjecutor.Name = "btnEjecutor";
			this.btnEjecutor.Size = new System.Drawing.Size(75, 23);
			this.btnEjecutor.TabIndex = 0;
			this.btnEjecutor.Text = "BUSCAR";
			this.btnEjecutor.UseVisualStyleBackColor = true;
			this.btnEjecutor.Click += new System.EventHandler(this.btnEjecutor_Click);
			// 
			// txtNodoInicio
			// 
			this.txtNodoInicio.Location = new System.Drawing.Point(95, 12);
			this.txtNodoInicio.Name = "txtNodoInicio";
			this.txtNodoInicio.Size = new System.Drawing.Size(100, 20);
			this.txtNodoInicio.TabIndex = 1;
			// 
			// listBoxResultados
			// 
			this.listBoxResultados.FormattingEnabled = true;
			this.listBoxResultados.Location = new System.Drawing.Point(12, 116);
			this.listBoxResultados.Name = "listBoxResultados";
			this.listBoxResultados.Size = new System.Drawing.Size(214, 212);
			this.listBoxResultados.TabIndex = 2;
			// 
			// lblRutaDestino
			// 
			this.lblRutaDestino.AutoSize = true;
			this.lblRutaDestino.Location = new System.Drawing.Point(89, 60);
			this.lblRutaDestino.Name = "lblRutaDestino";
			this.lblRutaDestino.Size = new System.Drawing.Size(0, 13);
			this.lblRutaDestino.TabIndex = 3;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(12, 15);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(77, 13);
			this.label1.TabIndex = 4;
			this.label1.Text = "NODO INICIO:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(9, 60);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(79, 13);
			this.label2.TabIndex = 5;
			this.label2.Text = "RESULTADO: ";
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.InactiveCaption;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.lblRutaDestino);
			this.Controls.Add(this.listBoxResultados);
			this.Controls.Add(this.txtNodoInicio);
			this.Controls.Add(this.btnEjecutor);
			this.Name = "Form1";
			this.Text = "Form1";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEjecutor;
        private System.Windows.Forms.TextBox txtNodoInicio;
        private System.Windows.Forms.ListBox listBoxResultados;
        private System.Windows.Forms.Label lblRutaDestino;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}


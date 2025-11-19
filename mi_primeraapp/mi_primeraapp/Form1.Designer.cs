namespace mi_primeraapp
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
            this.txtnom = new System.Windows.Forms.TextBox();
            this.Lblnombre = new System.Windows.Forms.Label();
            this.txtap = new System.Windows.Forms.TextBox();
            this.Lblapellido = new System.Windows.Forms.Label();
            this.txtesp = new System.Windows.Forms.TextBox();
            this.Lblespecialidad = new System.Windows.Forms.Label();
            this.btnmostrar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtnom
            // 
            this.txtnom.Location = new System.Drawing.Point(224, 56);
            this.txtnom.Name = "txtnom";
            this.txtnom.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtnom.Size = new System.Drawing.Size(266, 20);
            this.txtnom.TabIndex = 0;
            this.txtnom.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Lblnombre
            // 
            this.Lblnombre.AutoSize = true;
            this.Lblnombre.Location = new System.Drawing.Point(149, 63);
            this.Lblnombre.Name = "Lblnombre";
            this.Lblnombre.Size = new System.Drawing.Size(42, 13);
            this.Lblnombre.TabIndex = 1;
            this.Lblnombre.Text = "nombre";
            // 
            // txtap
            // 
            this.txtap.Location = new System.Drawing.Point(224, 82);
            this.txtap.Name = "txtap";
            this.txtap.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtap.Size = new System.Drawing.Size(266, 20);
            this.txtap.TabIndex = 0;
            this.txtap.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Lblapellido
            // 
            this.Lblapellido.AutoSize = true;
            this.Lblapellido.Location = new System.Drawing.Point(149, 89);
            this.Lblapellido.Name = "Lblapellido";
            this.Lblapellido.Size = new System.Drawing.Size(43, 13);
            this.Lblapellido.TabIndex = 1;
            this.Lblapellido.Text = "apellido";
            // 
            // txtesp
            // 
            this.txtesp.Location = new System.Drawing.Point(224, 115);
            this.txtesp.Name = "txtesp";
            this.txtesp.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtesp.Size = new System.Drawing.Size(266, 20);
            this.txtesp.TabIndex = 0;
            this.txtesp.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Lblespecialidad
            // 
            this.Lblespecialidad.AutoSize = true;
            this.Lblespecialidad.Location = new System.Drawing.Point(126, 115);
            this.Lblespecialidad.Name = "Lblespecialidad";
            this.Lblespecialidad.Size = new System.Drawing.Size(66, 13);
            this.Lblespecialidad.TabIndex = 1;
            this.Lblespecialidad.Text = "especialidad";
            // 
            // btnmostrar
            // 
            this.btnmostrar.Location = new System.Drawing.Point(300, 185);
            this.btnmostrar.Name = "btnmostrar";
            this.btnmostrar.Size = new System.Drawing.Size(75, 24);
            this.btnmostrar.TabIndex = 2;
            this.btnmostrar.Text = "guardar";
            this.btnmostrar.UseVisualStyleBackColor = true;
            this.btnmostrar.Click += new System.EventHandler(this.btnmostrar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 384);
            this.Controls.Add(this.btnmostrar);
            this.Controls.Add(this.Lblespecialidad);
            this.Controls.Add(this.Lblapellido);
            this.Controls.Add(this.Lblnombre);
            this.Controls.Add(this.txtesp);
            this.Controls.Add(this.txtap);
            this.Controls.Add(this.txtnom);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtnom;
        private System.Windows.Forms.Label Lblnombre;
        private System.Windows.Forms.TextBox txtap;
        private System.Windows.Forms.Label Lblapellido;
        private System.Windows.Forms.TextBox txtesp;
        private System.Windows.Forms.Label Lblespecialidad;
        private System.Windows.Forms.Button btnmostrar;
    }
}


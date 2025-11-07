namespace ArbolBinario
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados deben desecharse; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.Button btnInsertar;
        private System.Windows.Forms.Button btnEnOrden;
        private System.Windows.Forms.TextBox txtRecorrido;
        private System.Windows.Forms.Panel panelDibujo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblValor;

        /// <summary>
        /// Método necesario para admitir el Diseñador.
        /// No se puede modificar su contenido con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtValor = new System.Windows.Forms.TextBox();
            this.btnInsertar = new System.Windows.Forms.Button();
            this.btnEnOrden = new System.Windows.Forms.Button();
            this.txtRecorrido = new System.Windows.Forms.TextBox();
            this.panelDibujo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblValor = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtValor
            // 
            this.txtValor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtValor.Location = new System.Drawing.Point(180, 96);
            this.txtValor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtValor.Name = "txtValor";
            this.txtValor.Size = new System.Drawing.Size(90, 34);
            this.txtValor.TabIndex = 2;
            // 
            // btnInsertar
            // 
            this.btnInsertar.BackColor = System.Drawing.Color.MediumOrchid;
            this.btnInsertar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnInsertar.ForeColor = System.Drawing.Color.White;
            this.btnInsertar.Location = new System.Drawing.Point(282, 96);
            this.btnInsertar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnInsertar.Name = "btnInsertar";
            this.btnInsertar.Size = new System.Drawing.Size(145, 50);
            this.btnInsertar.TabIndex = 3;
            this.btnInsertar.Text = "Insertar Nodo";
            this.btnInsertar.UseVisualStyleBackColor = false;
            this.btnInsertar.Click += new System.EventHandler(this.BtnInsertar_Click);
            // 
            // btnEnOrden
            // 
            this.btnEnOrden.BackColor = System.Drawing.Color.DeepPink;
            this.btnEnOrden.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnOrden.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnOrden.ForeColor = System.Drawing.Color.White;
            this.btnEnOrden.Location = new System.Drawing.Point(433, 96);
            this.btnEnOrden.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnEnOrden.Name = "btnEnOrden";
            this.btnEnOrden.Size = new System.Drawing.Size(183, 50);
            this.btnEnOrden.TabIndex = 4;
            this.btnEnOrden.Text = "Mostrar En Orden";
            this.btnEnOrden.UseVisualStyleBackColor = false;
            this.btnEnOrden.Click += new System.EventHandler(this.BtnEnOrden_Click);
            // 
            // txtRecorrido
            // 
            this.txtRecorrido.BackColor = System.Drawing.Color.LavenderBlush;
            this.txtRecorrido.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.txtRecorrido.ForeColor = System.Drawing.Color.DarkViolet;
            this.txtRecorrido.Location = new System.Drawing.Point(50, 203);
            this.txtRecorrido.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRecorrido.Multiline = true;
            this.txtRecorrido.Name = "txtRecorrido";
            this.txtRecorrido.ReadOnly = true;
            this.txtRecorrido.Size = new System.Drawing.Size(787, 49);
            this.txtRecorrido.TabIndex = 5;
            // 
            // panelDibujo
            // 
            this.panelDibujo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelDibujo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDibujo.Location = new System.Drawing.Point(50, 260);
            this.panelDibujo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelDibujo.Name = "panelDibujo";
            this.panelDibujo.Size = new System.Drawing.Size(787, 437);
            this.panelDibujo.TabIndex = 6;
            this.panelDibujo.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelDibujo_Paint);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.lblTitulo.Location = new System.Drawing.Point(202, 25);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(561, 38);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Simulación de Árbol Binario de Búsqueda";
            // 
            // lblValor
            // 
            this.lblValor.AutoSize = true;
            this.lblValor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblValor.ForeColor = System.Drawing.Color.DarkMagenta;
            this.lblValor.Location = new System.Drawing.Point(45, 100);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(128, 28);
            this.lblValor.TabIndex = 1;
            this.lblValor.Text = "Ingrese valor:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(220)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1191, 750);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblValor);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.btnInsertar);
            this.Controls.Add(this.btnEnOrden);
            this.Controls.Add(this.txtRecorrido);
            this.Controls.Add(this.panelDibujo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Árbol Binario de Búsqueda";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}


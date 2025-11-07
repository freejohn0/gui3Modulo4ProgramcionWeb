namespace Arbol_AVL
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Liberar recursos.
        /// </summary>
        /// <param name="disposing">true si se deben liberar los recursos administrados.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.panelDibujo = new System.Windows.Forms.Panel();
            this.groupBoxOpciones = new System.Windows.Forms.GroupBox();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.btnInsertar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.groupBoxRecorridos = new System.Windows.Forms.GroupBox();
            this.rbPreOrden = new System.Windows.Forms.RadioButton();
            this.rbEnOrden = new System.Windows.Forms.RadioButton();
            this.rbPostOrden = new System.Windows.Forms.RadioButton();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.lblAltura = new System.Windows.Forms.Label();
            this.lblAlturaValor = new System.Windows.Forms.Label();
            this.groupBoxOpciones.SuspendLayout();
            this.groupBoxRecorridos.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelDibujo
            // 
            this.panelDibujo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelDibujo.AutoScroll = true;
            this.panelDibujo.BackColor = System.Drawing.Color.Honeydew;
            this.panelDibujo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDibujo.Location = new System.Drawing.Point(15, 16);
            this.panelDibujo.Margin = new System.Windows.Forms.Padding(4);
            this.panelDibujo.Name = "panelDibujo";
            this.panelDibujo.Size = new System.Drawing.Size(1105, 506);
            this.panelDibujo.TabIndex = 0;
            // 
            // groupBoxOpciones
            // 
            this.groupBoxOpciones.AutoSize = true;
            this.groupBoxOpciones.BackColor = System.Drawing.Color.Honeydew;
            this.groupBoxOpciones.Controls.Add(this.txtValor);
            this.groupBoxOpciones.Controls.Add(this.btnInsertar);
            this.groupBoxOpciones.Controls.Add(this.btnBuscar);
            this.groupBoxOpciones.Controls.Add(this.btnEliminar);
            this.groupBoxOpciones.Controls.Add(this.btnSalir);
            this.groupBoxOpciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxOpciones.ForeColor = System.Drawing.Color.DarkGreen;
            this.groupBoxOpciones.Location = new System.Drawing.Point(1144, 80);
            this.groupBoxOpciones.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxOpciones.Name = "groupBoxOpciones";
            this.groupBoxOpciones.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxOpciones.Size = new System.Drawing.Size(233, 319);
            this.groupBoxOpciones.TabIndex = 1;
            this.groupBoxOpciones.TabStop = false;
            this.groupBoxOpciones.Text = "Opciones";
            // 
            // txtValor
            // 
            this.txtValor.Location = new System.Drawing.Point(26, 40);
            this.txtValor.Margin = new System.Windows.Forms.Padding(4);
            this.txtValor.Name = "txtValor";
            this.txtValor.Size = new System.Drawing.Size(179, 31);
            this.txtValor.TabIndex = 0;
            // 
            // btnInsertar
            // 
            this.btnInsertar.BackColor = System.Drawing.Color.LightGreen;
            this.btnInsertar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertar.Location = new System.Drawing.Point(26, 87);
            this.btnInsertar.Margin = new System.Windows.Forms.Padding(4);
            this.btnInsertar.Name = "btnInsertar";
            this.btnInsertar.Size = new System.Drawing.Size(180, 40);
            this.btnInsertar.TabIndex = 1;
            this.btnInsertar.Text = "Agregar Dato";
            this.btnInsertar.UseVisualStyleBackColor = false;
            this.btnInsertar.Click += new System.EventHandler(this.btnInsertar_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.LightGreen;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Location = new System.Drawing.Point(26, 140);
            this.btnBuscar.Margin = new System.Windows.Forms.Padding(4);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(180, 40);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar Dato";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.LightGreen;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Location = new System.Drawing.Point(26, 193);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(4);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(180, 40);
            this.btnEliminar.TabIndex = 3;
            this.btnEliminar.Text = "Eliminar Dato";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.PaleGreen;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Location = new System.Drawing.Point(26, 247);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(4);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(180, 40);
            this.btnSalir.TabIndex = 4;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            // 
            // groupBoxRecorridos
            // 
            this.groupBoxRecorridos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxRecorridos.BackColor = System.Drawing.Color.Honeydew;
            this.groupBoxRecorridos.Controls.Add(this.rbPreOrden);
            this.groupBoxRecorridos.Controls.Add(this.rbEnOrden);
            this.groupBoxRecorridos.Controls.Add(this.rbPostOrden);
            this.groupBoxRecorridos.Controls.Add(this.txtResultado);
            this.groupBoxRecorridos.ForeColor = System.Drawing.Color.DarkGreen;
            this.groupBoxRecorridos.Location = new System.Drawing.Point(15, 547);
            this.groupBoxRecorridos.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxRecorridos.Name = "groupBoxRecorridos";
            this.groupBoxRecorridos.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxRecorridos.Size = new System.Drawing.Size(1106, 120);
            this.groupBoxRecorridos.TabIndex = 2;
            this.groupBoxRecorridos.TabStop = false;
            this.groupBoxRecorridos.Text = "Recorridos del Árbol";
            // 
            // rbPreOrden
            // 
            this.rbPreOrden.AutoSize = true;
            this.rbPreOrden.Location = new System.Drawing.Point(26, 33);
            this.rbPreOrden.Margin = new System.Windows.Forms.Padding(4);
            this.rbPreOrden.Name = "rbPreOrden";
            this.rbPreOrden.Size = new System.Drawing.Size(106, 24);
            this.rbPreOrden.TabIndex = 0;
            this.rbPreOrden.TabStop = true;
            this.rbPreOrden.Text = "Pre Orden";
            this.rbPreOrden.UseVisualStyleBackColor = true;
            // 
            // rbEnOrden
            // 
            this.rbEnOrden.AutoSize = true;
            this.rbEnOrden.Location = new System.Drawing.Point(180, 33);
            this.rbEnOrden.Margin = new System.Windows.Forms.Padding(4);
            this.rbEnOrden.Name = "rbEnOrden";
            this.rbEnOrden.Size = new System.Drawing.Size(102, 24);
            this.rbEnOrden.TabIndex = 1;
            this.rbEnOrden.TabStop = true;
            this.rbEnOrden.Text = "En Orden";
            this.rbEnOrden.UseVisualStyleBackColor = true;
            // 
            // rbPostOrden
            // 
            this.rbPostOrden.AutoSize = true;
            this.rbPostOrden.Location = new System.Drawing.Point(334, 33);
            this.rbPostOrden.Margin = new System.Windows.Forms.Padding(4);
            this.rbPostOrden.Name = "rbPostOrden";
            this.rbPostOrden.Size = new System.Drawing.Size(114, 24);
            this.rbPostOrden.TabIndex = 2;
            this.rbPostOrden.TabStop = true;
            this.rbPostOrden.Text = "Post Orden";
            this.rbPostOrden.UseVisualStyleBackColor = true;
            // 
            // txtResultado
            // 
            this.txtResultado.Location = new System.Drawing.Point(26, 73);
            this.txtResultado.Margin = new System.Windows.Forms.Padding(4);
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.ReadOnly = true;
            this.txtResultado.Size = new System.Drawing.Size(1053, 26);
            this.txtResultado.TabIndex = 3;
            // 
            // lblAltura
            // 
            this.lblAltura.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAltura.AutoSize = true;
            this.lblAltura.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblAltura.Location = new System.Drawing.Point(1144, 27);
            this.lblAltura.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAltura.Name = "lblAltura";
            this.lblAltura.Size = new System.Drawing.Size(121, 20);
            this.lblAltura.TabIndex = 3;
            this.lblAltura.Text = "Altura del Árbol:";
            // 
            // lblAlturaValor
            // 
            this.lblAlturaValor.AutoSize = true;
            this.lblAlturaValor.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblAlturaValor.Location = new System.Drawing.Point(1273, 27);
            this.lblAlturaValor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAlturaValor.Name = "lblAlturaValor";
            this.lblAlturaValor.Size = new System.Drawing.Size(18, 20);
            this.lblAlturaValor.TabIndex = 4;
            this.lblAlturaValor.Text = "#";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(1474, 681);
            this.Controls.Add(this.lblAlturaValor);
            this.Controls.Add(this.lblAltura);
            this.Controls.Add(this.groupBoxRecorridos);
            this.Controls.Add(this.groupBoxOpciones);
            this.Controls.Add(this.panelDibujo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Árbol AVL - Balanceado";
            this.groupBoxOpciones.ResumeLayout(false);
            this.groupBoxOpciones.PerformLayout();
            this.groupBoxRecorridos.ResumeLayout(false);
            this.groupBoxRecorridos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelDibujo;
        private System.Windows.Forms.GroupBox groupBoxOpciones;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.Button btnInsertar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox groupBoxRecorridos;
        private System.Windows.Forms.RadioButton rbPreOrden;
        private System.Windows.Forms.RadioButton rbEnOrden;
        private System.Windows.Forms.RadioButton rbPostOrden;
        private System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.Label lblAltura;
        private System.Windows.Forms.Label lblAlturaValor;
    }
}



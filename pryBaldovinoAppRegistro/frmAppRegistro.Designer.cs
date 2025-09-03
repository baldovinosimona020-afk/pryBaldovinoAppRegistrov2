namespace pryBaldovinoAppRegistro
{
    partial class frmAppRegistro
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
            lblFecha = new Label();
            lblPrecioUnit = new Label();
            lblCantidad = new Label();
            lblProducto = new Label();
            dtpFecha = new DateTimePicker();
            cboProducto = new ComboBox();
            numCantidad = new NumericUpDown();
            txtPrecio = new MaskedTextBox();
            btnRegistrar = new Button();
            btnCancelar = new Button();
            lblResultado = new Label();
            lblNuevoR = new Label();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFecha.Location = new Point(20, 28);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(56, 21);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha:";
            // 
            // lblPrecioUnit
            // 
            lblPrecioUnit.AutoSize = true;
            lblPrecioUnit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrecioUnit.Location = new Point(20, 183);
            lblPrecioUnit.Name = "lblPrecioUnit";
            lblPrecioUnit.Size = new Size(120, 21);
            lblPrecioUnit.TabIndex = 2;
            lblPrecioUnit.Text = "Precio unitario:";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidad.Location = new Point(20, 134);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(79, 21);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad:";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProducto.Location = new Point(20, 85);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(82, 21);
            lblProducto.TabIndex = 4;
            lblProducto.Text = "Producto:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(150, 26);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(223, 23);
            dtpFecha.TabIndex = 10;
            // 
            // cboProducto
            // 
            cboProducto.FormattingEnabled = true;
            cboProducto.Items.AddRange(new object[] { "Producto A", "Producto B", "Producto B" });
            cboProducto.Location = new Point(150, 85);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(223, 23);
            cboProducto.TabIndex = 11;
            cboProducto.TextChanged += cboProducto_TextChanged;
            // 
            // numCantidad
            // 
            numCantidad.Enabled = false;
            numCantidad.Location = new Point(150, 137);
            numCantidad.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numCantidad.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(110, 23);
            numCantidad.TabIndex = 12;
            numCantidad.Value = new decimal(new int[] { 5, 0, 0, 0 });
            numCantidad.ValueChanged += numCantidad_ValueChanged;
            // 
            // txtPrecio
            // 
            txtPrecio.Enabled = false;
            txtPrecio.Location = new Point(150, 185);
            txtPrecio.Mask = "000000";
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(110, 23);
            txtPrecio.TabIndex = 13;
            txtPrecio.TextChanged += txtPrecio_TextChanged;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(329, 235);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(112, 25);
            btnRegistrar.TabIndex = 14;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(211, 235);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(112, 25);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.BorderStyle = BorderStyle.Fixed3D;
            lblResultado.Location = new Point(114, 295);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(2, 17);
            lblResultado.TabIndex = 16;
            // 
            // lblNuevoR
            // 
            lblNuevoR.AutoSize = true;
            lblNuevoR.Location = new Point(20, 295);
            lblNuevoR.Name = "lblNuevoR";
            lblNuevoR.Size = new Size(88, 15);
            lblNuevoR.TabIndex = 17;
            lblNuevoR.Text = "Nuevo registro:";
            // 
            // frmAppRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(498, 335);
            Controls.Add(lblNuevoR);
            Controls.Add(lblResultado);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtPrecio);
            Controls.Add(numCantidad);
            Controls.Add(cboProducto);
            Controls.Add(dtpFecha);
            Controls.Add(lblProducto);
            Controls.Add(lblCantidad);
            Controls.Add(lblPrecioUnit);
            Controls.Add(lblFecha);
            Name = "frmAppRegistro";
            Text = "Registro compras";
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFecha;
        private Label lblPrecioUnit;
        private Label lblCantidad;
        private Label lblProducto;
        private DateTimePicker dtpFecha;
        private ComboBox cboProducto;
        private NumericUpDown numCantidad;
        private MaskedTextBox txtPrecio;
        private Button btnRegistrar;
        private Button btnCancelar;
        private Label lblResultado;
        private Label lblNuevoR;
    }
}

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAppRegistro));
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
            lblFecha.Location = new Point(23, 37);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(69, 28);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha:";
            // 
            // lblPrecioUnit
            // 
            lblPrecioUnit.AutoSize = true;
            lblPrecioUnit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrecioUnit.Location = new Point(23, 244);
            lblPrecioUnit.Name = "lblPrecioUnit";
            lblPrecioUnit.Size = new Size(149, 28);
            lblPrecioUnit.TabIndex = 2;
            lblPrecioUnit.Text = "Precio unitario:";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidad.Location = new Point(23, 179);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(97, 28);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad:";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProducto.Location = new Point(23, 113);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(100, 28);
            lblProducto.TabIndex = 4;
            lblProducto.Text = "Producto:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(171, 35);
            dtpFecha.Margin = new Padding(3, 4, 3, 4);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(254, 27);
            dtpFecha.TabIndex = 10;
            // 
            // cboProducto
            // 
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.FormattingEnabled = true;
            cboProducto.Items.AddRange(new object[] { "Producto A", "Producto B", "Producto B" });
            cboProducto.Location = new Point(171, 113);
            cboProducto.Margin = new Padding(3, 4, 3, 4);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(254, 28);
            cboProducto.TabIndex = 11;
            cboProducto.TextChanged += cboProducto_TextChanged;
            // 
            // numCantidad
            // 
            numCantidad.Enabled = false;
            numCantidad.Location = new Point(171, 183);
            numCantidad.Margin = new Padding(3, 4, 3, 4);
            numCantidad.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numCantidad.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(126, 27);
            numCantidad.TabIndex = 12;
            numCantidad.Value = new decimal(new int[] { 5, 0, 0, 0 });
            numCantidad.ValueChanged += numCantidad_ValueChanged;
            // 
            // txtPrecio
            // 
            txtPrecio.Enabled = false;
            txtPrecio.Location = new Point(171, 247);
            txtPrecio.Margin = new Padding(3, 4, 3, 4);
            txtPrecio.Mask = "000000";
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 27);
            txtPrecio.TabIndex = 13;
            txtPrecio.TextChanged += txtPrecio_TextChanged;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(376, 313);
            btnRegistrar.Margin = new Padding(3, 4, 3, 4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(128, 33);
            btnRegistrar.TabIndex = 14;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(241, 313);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(128, 33);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.BorderStyle = BorderStyle.Fixed3D;
            lblResultado.Location = new Point(130, 393);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(2, 22);
            lblResultado.TabIndex = 16;
            // 
            // lblNuevoR
            // 
            lblNuevoR.AutoSize = true;
            lblNuevoR.Location = new Point(23, 393);
            lblNuevoR.Name = "lblNuevoR";
            lblNuevoR.Size = new Size(110, 20);
            lblNuevoR.TabIndex = 17;
            lblNuevoR.Text = "Nuevo registro:";
            // 
            // frmAppRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(569, 447);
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
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "frmAppRegistro";
            StartPosition = FormStartPosition.CenterScreen;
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

namespace pry_Soria_RegistroDeVenta
{
    partial class frmRegistroVenta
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
            lblProducto = new Label();
            lblCantidad = new Label();
            lblPrecioUnitario = new Label();
            cmbProducto = new ComboBox();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            nmcCantidad = new NumericUpDown();
            dtpFecha = new DateTimePicker();
            txtPrecioUnitario = new MaskedTextBox();
            lblResultado = new Label();
            ((System.ComponentModel.ISupportInitialize)nmcCantidad).BeginInit();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(16, 52);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(38, 15);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(12, 95);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(56, 15);
            lblProducto.TabIndex = 1;
            lblProducto.Text = "Producto";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(12, 142);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Cantidad";
            // 
            // lblPrecioUnitario
            // 
            lblPrecioUnitario.AutoSize = true;
            lblPrecioUnitario.Location = new Point(16, 186);
            lblPrecioUnitario.Name = "lblPrecioUnitario";
            lblPrecioUnitario.Size = new Size(85, 15);
            lblPrecioUnitario.TabIndex = 3;
            lblPrecioUnitario.Text = "Precio Unitario";
            // 
            // cmbProducto
            // 
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Items.AddRange(new object[] { "RAM", "GABINETE" });
            cmbProducto.Location = new Point(141, 87);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(188, 23);
            cmbProducto.TabIndex = 4;
            cmbProducto.SelectedIndexChanged += cmbProducto_SelectedIndexChanged;
            cmbProducto.TextChanged += cmbProducto_TextChanged;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(45, 257);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(126, 23);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(267, 257);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(126, 23);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // nmcCantidad
            // 
            nmcCantidad.Location = new Point(141, 140);
            nmcCantidad.Name = "nmcCantidad";
            nmcCantidad.Size = new Size(188, 23);
            nmcCantidad.TabIndex = 10;
            nmcCantidad.KeyUp += nmcCantidad_KeyUp;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(141, 44);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(188, 23);
            dtpFecha.TabIndex = 11;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // txtPrecioUnitario
            // 
            txtPrecioUnitario.Location = new Point(141, 183);
            txtPrecioUnitario.Name = "txtPrecioUnitario";
            txtPrecioUnitario.Size = new Size(188, 23);
            txtPrecioUnitario.TabIndex = 12;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(111, 342);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(222, 15);
            lblResultado.TabIndex = 14;
            lblResultado.Text = "-------------------------------------------";
            // 
            // frmRegistroVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(476, 440);
            Controls.Add(lblResultado);
            Controls.Add(txtPrecioUnitario);
            Controls.Add(dtpFecha);
            Controls.Add(nmcCantidad);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegistrar);
            Controls.Add(cmbProducto);
            Controls.Add(lblPrecioUnitario);
            Controls.Add(lblCantidad);
            Controls.Add(lblProducto);
            Controls.Add(lblFecha);
            Name = "frmRegistroVenta";
            Text = "Registro de Venta";
            ((System.ComponentModel.ISupportInitialize)nmcCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFecha;
        private Label lblProducto;
        private Label lblCantidad;
        private Label lblPrecioUnitario;
        private ComboBox cmbProducto;
        private Button btnRegistrar;
        private Button btnLimpiar;
        private NumericUpDown nmcCantidad;
        private DateTimePicker dtpFecha;
        private MaskedTextBox txtPrecioUnitario;
        private Label lblResultado;
    }
}

namespace SistemaVentas
{
    partial class Form1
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
            groupCliente = new GroupBox();
            comboTipoCliente = new ComboBox();
            label2 = new Label();
            textCliente = new TextBox();
            label1 = new Label();
            groupProducto = new GroupBox();
            textCantidad = new TextBox();
            label4 = new Label();
            comboProducto = new ComboBox();
            label3 = new Label();
            groupPago = new GroupBox();
            comboMetodoPago = new ComboBox();
            label5 = new Label();
            groupEnvio = new GroupBox();
            textEnvio = new TextBox();
            textAgencia = new TextBox();
            label7 = new Label();
            label6 = new Label();
            groupTotales = new GroupBox();
            textTotal = new TextBox();
            label9 = new Label();
            textSubtotal = new TextBox();
            label8 = new Label();
            dataGridViewVentas = new DataGridView();
            ColCliente = new DataGridViewTextBoxColumn();
            ColTipo = new DataGridViewTextBoxColumn();
            ColProducto = new DataGridViewTextBoxColumn();
            ColCantidad = new DataGridViewTextBoxColumn();
            ColPago = new DataGridViewTextBoxColumn();
            ColAgencia = new DataGridViewTextBoxColumn();
            ColTotal = new DataGridViewTextBoxColumn();
            buttonRegistrar = new Button();
            buttonCalcular = new Button();
            buttonGuardar = new Button();
            buttonLimpiar = new Button();
            buttonSalir = new Button();
            buttonSimular = new Button();
            buttonEliminar = new Button();
            buttonEliminarUno = new Button();
            groupCliente.SuspendLayout();
            groupProducto.SuspendLayout();
            groupPago.SuspendLayout();
            groupEnvio.SuspendLayout();
            groupTotales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVentas).BeginInit();
            SuspendLayout();
            // 
            // groupCliente
            // 
            groupCliente.Controls.Add(comboTipoCliente);
            groupCliente.Controls.Add(label2);
            groupCliente.Controls.Add(textCliente);
            groupCliente.Controls.Add(label1);
            groupCliente.Location = new Point(12, 12);
            groupCliente.Name = "groupCliente";
            groupCliente.Size = new Size(259, 102);
            groupCliente.TabIndex = 0;
            groupCliente.TabStop = false;
            groupCliente.Text = "Datos del cliente";
            // 
            // comboTipoCliente
            // 
            comboTipoCliente.FormattingEnabled = true;
            comboTipoCliente.Items.AddRange(new object[] { "Grande", "Pequeño" });
            comboTipoCliente.Location = new Point(103, 47);
            comboTipoCliente.Name = "comboTipoCliente";
            comboTipoCliente.Size = new Size(121, 23);
            comboTipoCliente.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 49);
            label2.Name = "label2";
            label2.Size = new Size(91, 17);
            label2.TabIndex = 3;
            label2.Text = "Tipo Cliente: ";
            // 
            // textCliente
            // 
            textCliente.Location = new Point(146, 18);
            textCliente.Name = "textCliente";
            textCliente.Size = new Size(100, 23);
            textCliente.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(134, 17);
            label1.TabIndex = 0;
            label1.Text = "Nombre del cliente: ";
            // 
            // groupProducto
            // 
            groupProducto.Controls.Add(textCantidad);
            groupProducto.Controls.Add(label4);
            groupProducto.Controls.Add(comboProducto);
            groupProducto.Controls.Add(label3);
            groupProducto.Location = new Point(277, 12);
            groupProducto.Name = "groupProducto";
            groupProducto.Size = new Size(242, 116);
            groupProducto.TabIndex = 1;
            groupProducto.TabStop = false;
            groupProducto.Text = "Datos del Producto";
            // 
            // textCantidad
            // 
            textCantidad.Location = new Point(123, 51);
            textCantidad.Name = "textCantidad";
            textCantidad.Size = new Size(100, 23);
            textCantidad.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 57);
            label4.Name = "label4";
            label4.Size = new Size(102, 17);
            label4.TabIndex = 2;
            label4.Text = "Cantidad (KG): ";
            // 
            // comboProducto
            // 
            comboProducto.FormattingEnabled = true;
            comboProducto.Items.AddRange(new object[] { "Mozarella Barra", "Mozarella Bola", "Mantequilla Sin Sal", "Mantequilla Con Sal", "Mantecoso" });
            comboProducto.Location = new Point(102, 22);
            comboProducto.Name = "comboProducto";
            comboProducto.Size = new Size(121, 23);
            comboProducto.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 19);
            label3.Name = "label3";
            label3.Size = new Size(72, 17);
            label3.TabIndex = 0;
            label3.Text = "Producto: ";
            // 
            // groupPago
            // 
            groupPago.Controls.Add(comboMetodoPago);
            groupPago.Controls.Add(label5);
            groupPago.Location = new Point(525, 15);
            groupPago.Name = "groupPago";
            groupPago.Size = new Size(265, 63);
            groupPago.TabIndex = 2;
            groupPago.TabStop = false;
            groupPago.Text = "Metodo de Pago: ";
            // 
            // comboMetodoPago
            // 
            comboMetodoPago.FormattingEnabled = true;
            comboMetodoPago.Items.AddRange(new object[] { "Yape", "Transferencia" });
            comboMetodoPago.Location = new Point(128, 22);
            comboMetodoPago.Name = "comboMetodoPago";
            comboMetodoPago.Size = new Size(121, 23);
            comboMetodoPago.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(4, 19);
            label5.Name = "label5";
            label5.Size = new Size(118, 17);
            label5.TabIndex = 0;
            label5.Text = "Metodo de Pago: ";
            // 
            // groupEnvio
            // 
            groupEnvio.Controls.Add(textEnvio);
            groupEnvio.Controls.Add(textAgencia);
            groupEnvio.Controls.Add(label7);
            groupEnvio.Controls.Add(label6);
            groupEnvio.Location = new Point(12, 120);
            groupEnvio.Name = "groupEnvio";
            groupEnvio.Size = new Size(267, 112);
            groupEnvio.TabIndex = 3;
            groupEnvio.TabStop = false;
            groupEnvio.Text = "Datos de envio ";
            // 
            // textEnvio
            // 
            textEnvio.Location = new Point(87, 48);
            textEnvio.Name = "textEnvio";
            textEnvio.ReadOnly = true;
            textEnvio.Size = new Size(100, 23);
            textEnvio.TabIndex = 3;
            textEnvio.Text = "50";
            // 
            // textAgencia
            // 
            textAgencia.Location = new Point(77, 19);
            textAgencia.Name = "textAgencia";
            textAgencia.Size = new Size(100, 23);
            textAgencia.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(6, 51);
            label7.Name = "label7";
            label7.Size = new Size(88, 17);
            label7.TabIndex = 1;
            label7.Text = "Coste Envio: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(6, 22);
            label6.Name = "label6";
            label6.Size = new Size(65, 17);
            label6.TabIndex = 0;
            label6.Text = "Agencia: ";
            // 
            // groupTotales
            // 
            groupTotales.Controls.Add(textTotal);
            groupTotales.Controls.Add(label9);
            groupTotales.Controls.Add(textSubtotal);
            groupTotales.Controls.Add(label8);
            groupTotales.Location = new Point(12, 253);
            groupTotales.Name = "groupTotales";
            groupTotales.Size = new Size(243, 124);
            groupTotales.TabIndex = 4;
            groupTotales.TabStop = false;
            groupTotales.Text = "Totales";
            groupTotales.Enter += groupTotales_Enter;
            // 
            // textTotal
            // 
            textTotal.Location = new Point(83, 50);
            textTotal.Name = "textTotal";
            textTotal.ReadOnly = true;
            textTotal.Size = new Size(100, 23);
            textTotal.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(30, 56);
            label9.Name = "label9";
            label9.Size = new Size(47, 17);
            label9.TabIndex = 2;
            label9.Text = "Total: ";
            // 
            // textSubtotal
            // 
            textSubtotal.Location = new Point(83, 17);
            textSubtotal.Name = "textSubtotal";
            textSubtotal.ReadOnly = true;
            textSubtotal.Size = new Size(100, 23);
            textSubtotal.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(16, 23);
            label8.Name = "label8";
            label8.Size = new Size(68, 17);
            label8.TabIndex = 0;
            label8.Text = "Subtotal: ";
            // 
            // dataGridViewVentas
            // 
            dataGridViewVentas.AllowUserToAddRows = false;
            dataGridViewVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVentas.Columns.AddRange(new DataGridViewColumn[] { ColCliente, ColTipo, ColProducto, ColCantidad, ColPago, ColAgencia, ColTotal });
            dataGridViewVentas.Location = new Point(314, 191);
            dataGridViewVentas.Name = "dataGridViewVentas";
            dataGridViewVentas.ReadOnly = true;
            dataGridViewVentas.Size = new Size(510, 268);
            dataGridViewVentas.TabIndex = 5;
            // 
            // ColCliente
            // 
            ColCliente.HeaderText = "Cliente";
            ColCliente.Name = "ColCliente";
            ColCliente.ReadOnly = true;
            // 
            // ColTipo
            // 
            ColTipo.HeaderText = "Tipo Cliente";
            ColTipo.Name = "ColTipo";
            ColTipo.ReadOnly = true;
            // 
            // ColProducto
            // 
            ColProducto.HeaderText = "Producto";
            ColProducto.Name = "ColProducto";
            ColProducto.ReadOnly = true;
            // 
            // ColCantidad
            // 
            ColCantidad.HeaderText = "Cantidad";
            ColCantidad.Name = "ColCantidad";
            ColCantidad.ReadOnly = true;
            // 
            // ColPago
            // 
            ColPago.HeaderText = "Metodo de pago";
            ColPago.Name = "ColPago";
            ColPago.ReadOnly = true;
            // 
            // ColAgencia
            // 
            ColAgencia.HeaderText = "Agencia";
            ColAgencia.Name = "ColAgencia";
            ColAgencia.ReadOnly = true;
            // 
            // ColTotal
            // 
            ColTotal.HeaderText = "Total";
            ColTotal.Name = "ColTotal";
            ColTotal.ReadOnly = true;
            // 
            // buttonRegistrar
            // 
            buttonRegistrar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRegistrar.Location = new Point(314, 139);
            buttonRegistrar.Name = "buttonRegistrar";
            buttonRegistrar.Size = new Size(75, 45);
            buttonRegistrar.TabIndex = 6;
            buttonRegistrar.Text = "Registrar venta";
            buttonRegistrar.UseVisualStyleBackColor = true;
            buttonRegistrar.Click += buttonRegistrar_Click;
            // 
            // buttonCalcular
            // 
            buttonCalcular.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCalcular.Location = new Point(395, 139);
            buttonCalcular.Name = "buttonCalcular";
            buttonCalcular.Size = new Size(75, 43);
            buttonCalcular.TabIndex = 7;
            buttonCalcular.Text = "Calcular total";
            buttonCalcular.UseVisualStyleBackColor = true;
            buttonCalcular.Click += buttonCalcular_Click;
            // 
            // buttonGuardar
            // 
            buttonGuardar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGuardar.Location = new Point(476, 139);
            buttonGuardar.Name = "buttonGuardar";
            buttonGuardar.Size = new Size(75, 43);
            buttonGuardar.TabIndex = 8;
            buttonGuardar.Text = "Guardar";
            buttonGuardar.UseVisualStyleBackColor = true;
            buttonGuardar.Click += buttonGuardar_Click;
            // 
            // buttonLimpiar
            // 
            buttonLimpiar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLimpiar.Location = new Point(557, 138);
            buttonLimpiar.Name = "buttonLimpiar";
            buttonLimpiar.Size = new Size(75, 43);
            buttonLimpiar.TabIndex = 9;
            buttonLimpiar.Text = "Limpiar";
            buttonLimpiar.UseVisualStyleBackColor = true;
            buttonLimpiar.Click += buttonLimpiar_Click;
            // 
            // buttonSalir
            // 
            buttonSalir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSalir.Location = new Point(715, 138);
            buttonSalir.Name = "buttonSalir";
            buttonSalir.Size = new Size(75, 40);
            buttonSalir.TabIndex = 10;
            buttonSalir.Text = "Salir";
            buttonSalir.UseVisualStyleBackColor = true;
            buttonSalir.Click += buttonSalir_Click;
            // 
            // buttonSimular
            // 
            buttonSimular.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSimular.Location = new Point(830, 203);
            buttonSimular.Name = "buttonSimular";
            buttonSimular.Size = new Size(75, 65);
            buttonSimular.TabIndex = 11;
            buttonSimular.Text = "Generar 50 registros";
            buttonSimular.UseVisualStyleBackColor = true;
            buttonSimular.Click += buttonSimular_Click;
            // 
            // buttonEliminar
            // 
            buttonEliminar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEliminar.Location = new Point(830, 270);
            buttonEliminar.Name = "buttonEliminar";
            buttonEliminar.Size = new Size(75, 53);
            buttonEliminar.TabIndex = 12;
            buttonEliminar.Text = "Eliminar registros";
            buttonEliminar.UseVisualStyleBackColor = true;
            buttonEliminar.Click += buttonEliminar_Click;
            // 
            // buttonEliminarUno
            // 
            buttonEliminarUno.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEliminarUno.Location = new Point(634, 128);
            buttonEliminarUno.Name = "buttonEliminarUno";
            buttonEliminarUno.Size = new Size(75, 53);
            buttonEliminarUno.TabIndex = 13;
            buttonEliminarUno.Text = "Eliminar registro";
            buttonEliminarUno.UseVisualStyleBackColor = true;
            buttonEliminarUno.Click += buttonEliminarUno_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(954, 471);
            Controls.Add(buttonEliminarUno);
            Controls.Add(buttonEliminar);
            Controls.Add(buttonSimular);
            Controls.Add(buttonSalir);
            Controls.Add(buttonLimpiar);
            Controls.Add(buttonGuardar);
            Controls.Add(buttonCalcular);
            Controls.Add(buttonRegistrar);
            Controls.Add(dataGridViewVentas);
            Controls.Add(groupTotales);
            Controls.Add(groupEnvio);
            Controls.Add(groupPago);
            Controls.Add(groupProducto);
            Controls.Add(groupCliente);
            Name = "Form1";
            Text = "3";
            Load += Form1_Load;
            groupCliente.ResumeLayout(false);
            groupCliente.PerformLayout();
            groupProducto.ResumeLayout(false);
            groupProducto.PerformLayout();
            groupPago.ResumeLayout(false);
            groupPago.PerformLayout();
            groupEnvio.ResumeLayout(false);
            groupEnvio.PerformLayout();
            groupTotales.ResumeLayout(false);
            groupTotales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVentas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupCliente;
        private ComboBox comboTipoCliente;
        private Label label2;
        private TextBox textCliente;
        private Label label1;
        private GroupBox groupProducto;
        private Label label3;
        private TextBox textCantidad;
        private Label label4;
        private ComboBox comboProducto;
        private GroupBox groupPago;
        private ComboBox comboMetodoPago;
        private Label label5;
        private GroupBox groupEnvio;
        private TextBox textEnvio;
        private TextBox textAgencia;
        private Label label7;
        private Label label6;
        private GroupBox groupTotales;
        private TextBox textTotal;
        private Label label9;
        private TextBox textSubtotal;
        private Label label8;
        private DataGridView dataGridViewVentas;
        private DataGridViewTextBoxColumn ColCliente;
        private DataGridViewTextBoxColumn ColTipo;
        private DataGridViewTextBoxColumn ColProducto;
        private DataGridViewTextBoxColumn ColCantidad;
        private DataGridViewTextBoxColumn ColPago;
        private DataGridViewTextBoxColumn ColAgencia;
        private DataGridViewTextBoxColumn ColTotal;
        private Button buttonRegistrar;
        private Button buttonCalcular;
        private Button buttonGuardar;
        private Button buttonLimpiar;
        private Button buttonSalir;
        private Button buttonSimular;
        private Button buttonEliminar;
        private Button buttonEliminarUno;
    }
}

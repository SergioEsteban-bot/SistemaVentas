namespace SistemaVentas
{
    using System;
    using System.IO;
    using System.Windows.Forms;

    public partial class Form1 : Form

    {
        // Arreglos para almacenar hasta 50 ventas
        string[] clientes = new string[50];
        string[] tiposCliente = new string[50];
        string[] productos = new string[50];
        double[] cantidades = new double[50];
        string[] pagos = new string[50];
        string[] agencias = new string[50];
        double[] totales = new double[50];

        int contador = 0;
        //==========================================================
        // ARREGLOS AUXILIARES
        // Contienen datos para generar registros simulados.
        //==========================================================
        Random aleatorio = new Random();

        string[] nombres =
        {
    "VICTOR ESTRADA HUALLCA",
    "ALEX CARBAJAL CUBILLAS",
    "ELIAS AGUIRRE",
    "ILCIAS ALDEMAR MESTANZA CELIZ",
    "NILSER PALMA LAMOCTANTA",
    "VELAZCO POZO JHON WILLIAM",
    "HAROL CHAVEZ VIDAL"
};

        string[] tipos =
        {
    "Grande",
    "Pequeño"
};

        string[] productosLista =
        {
    "Mozarella Barra",
    "Mozarella Bola",
    "Mantequilla Sin Sal",
    "Mantequilla Con Sal",
    "Mantecoso"
};

        string[] pagosLista =
        {
    "Yape",
    "Transferencia"
};

        string[] agenciasLista =
        {
    "Olva Courier",
    "Shalom",
    "Marvisur"
};
        public Form1()
        {
            InitializeComponent();
        }

        private void groupTotales_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textEnvio.Text = "50";
        }
        //==========================================================
        // BOTÓN CALCULAR
        // Obtiene el precio,
        // calcula subtotal,
        // suma el costo de envío
        // y muestra el total.
        //==========================================================
        private void buttonCalcular_Click(object sender, EventArgs e)
        {
            if (textCantidad.Text == "")
            {
                MessageBox.Show("Ingrese cantidad");
                textCantidad.Focus();
                return;
            }
            if (!Funciones.ValidarCantidad(textCantidad.Text))
            {
                MessageBox.Show("Ingrese una cantidad válida mayor que cero.");
                textCantidad.Focus();
                return;
            }
            double cantidad;
            if (!double.TryParse(textCantidad.Text, out cantidad))
            {
                MessageBox.Show("Cantidad inválida");
                textCantidad.Focus();
                return;
            }
            string producto = comboProducto.Text;
            double precio = Funciones.ObtenerPrecio(producto);
            double subtotal =
                Funciones.CalcularSubtotal(cantidad, precio);
            double total =
                Funciones.CalcularTotal(subtotal);

            textSubtotal.Text = subtotal.ToString("0.00");
            textTotal.Text = total.ToString("0.00");
        }
        //==========================================================
        // BOTÓN REGISTRAR
        // Valida la información,
        // almacena la venta en arreglos
        // y la muestra en el DataGridView.
        //==========================================================
        private void buttonRegistrar_Click(object sender, EventArgs e)
        {
            if (contador >= 50)
            {
                MessageBox.Show("Se alcanzó el límite de registros");
                return;
            }
            // Validar nombre del cliente
            if (textCliente.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del cliente");
                textCliente.Focus();
                return;
            }
            if (!Funciones.ValidarNombre(textCliente.Text))
            {
                MessageBox.Show("El nombre solo debe contener letras y espacios.");
                textCliente.Focus();
                return;
            }
            // Validar tipo de cliente
            if (comboTipoCliente.Text == "")
            {
                MessageBox.Show("Seleccione tipo cliente");
                return;
            }
            // Validar producto
            if (comboProducto.Text == "")
            {
                MessageBox.Show("Seleccione producto");
                return;
            }
            // Validar método de pago
            if (comboMetodoPago.Text == "")
            {
                MessageBox.Show("Seleccione método de pago");
                return;
            }
            // Validar agencia
            if (textAgencia.Text == "")
            {
                MessageBox.Show("Ingrese la agencia");
                textAgencia.Focus();
                return;
            }
            if (!Funciones.ValidarAgencia(textAgencia.Text))
            {
                MessageBox.Show("La agencia solo debe contener letras y espacios.");
                textAgencia.Focus();
                return;
            }
            // Guardar datos en memoria
            clientes[contador] = textCliente.Text;
            tiposCliente[contador] = comboTipoCliente.Text;
            productos[contador] = comboProducto.Text;
            cantidades[contador] =
                Convert.ToDouble(textCantidad.Text);

            pagos[contador] =
                comboMetodoPago.Text;
            agencias[contador] =
                textAgencia.Text;
            totales[contador] =
                Convert.ToDouble(textTotal.Text);

            // Mostrar la venta registrada
            dataGridViewVentas.Rows.Add(
                clientes[contador],
                tiposCliente[contador],
                productos[contador],
                cantidades[contador],
                pagos[contador],
                agencias[contador],
                totales[contador]
            );
            // Incrementar el contador
            contador++;
            MessageBox.Show("Venta registrada");
        }
        //==========================================================
        // BOTÓN GUARDAR
        // Guarda la venta en un archivo de texto.
        //==========================================================
        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            // Crear o abrir el archivo de ventas
            StreamWriter archivo = new StreamWriter("ventas.txt", true);

            archivo.WriteLine("==============================================");
            archivo.WriteLine("        CAJAMARCALAC E.I.R.L.");
            archivo.WriteLine("        COMPROBANTE DE VENTA");
            archivo.WriteLine("==============================================");
            archivo.WriteLine("Fecha      : " + DateTime.Now.ToShortDateString());
            archivo.WriteLine("Hora       : " + DateTime.Now.ToLongTimeString());
            archivo.WriteLine("----------------------------------------------");
            archivo.WriteLine("Cliente    : " + textCliente.Text);
            archivo.WriteLine("Tipo       : " + comboTipoCliente.Text);
            archivo.WriteLine("Producto   : " + comboProducto.Text);
            archivo.WriteLine("Cantidad   : " + textCantidad.Text + " Kg");
            archivo.WriteLine("Precio/Kg  : S/ " + Funciones.ObtenerPrecio(comboProducto.Text).ToString("0.00"));
            archivo.WriteLine("Método Pago: " + comboMetodoPago.Text);
            archivo.WriteLine("Agencia    : " + textAgencia.Text);
            archivo.WriteLine("----------------------------------------------");
            archivo.WriteLine("Subtotal   : S/ " + textSubtotal.Text);
            archivo.WriteLine("Envío      : S/ " + textEnvio.Text);
            archivo.WriteLine("TOTAL      : S/ " + textTotal.Text);
            archivo.WriteLine("==============================================");
            archivo.WriteLine("Gracias por su compra.");
            archivo.WriteLine();
            archivo.WriteLine();

            // Cerrar el archivo
            archivo.Close();

            MessageBox.Show("Comprobante guardado correctamente.");
        }
        //==========================================================
        // BOTÓN LIMPIAR
        // Borra todos los controles para una nueva venta.
        //==========================================================
        private void buttonLimpiar_Click(object sender, EventArgs e)
        {
            textCliente.Clear();
            textCantidad.Clear();
            textAgencia.Clear();

            textSubtotal.Clear();
            textTotal.Clear();

            comboProducto.SelectedIndex = -1;
            comboTipoCliente.SelectedIndex = -1;
            comboMetodoPago.SelectedIndex = -1;

            textCliente.Focus();
        }
        //==========================================================
        // BOTÓN SALIR
        // Finaliza la ejecución del sistema.
        //==========================================================
        private void buttonSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        //==========================================================
        // BOTÓN SIMULAR
        // Genera automáticamente 50 ventas,
        // las muestra en la tabla
        // y crea un archivo TXT.
        //==========================================================
        private void buttonSimular_Click(object sender, EventArgs e)
        {
            dataGridViewVentas.Rows.Clear();

            contador = 0;

            StreamWriter archivo = new StreamWriter("ventas.txt", false);

            archivo.WriteLine("==============================================");
            archivo.WriteLine("      CAJAMARCALAC E.I.R.L.");
            archivo.WriteLine("      REPORTE DE VENTAS");
            archivo.WriteLine("==============================================");
            archivo.WriteLine();

            // Generar 50 registros
            for (int i = 0; i < 50; i++)
            {
                // Seleccionar datos aleatorios
                string cliente =
                    nombres[aleatorio.Next(nombres.Length)];

                string tipo =
                    tipos[aleatorio.Next(tipos.Length)];

                string producto =
                    productosLista[aleatorio.Next(productosLista.Length)];

                string pago =
                    pagosLista[aleatorio.Next(pagosLista.Length)];

                string agencia =
                    agenciasLista[aleatorio.Next(agenciasLista.Length)];

                double cantidad =
                    aleatorio.Next(5, 51);

                double precio =
                    Funciones.ObtenerPrecio(producto);

                double subtotal =
                    Funciones.CalcularSubtotal(cantidad, precio);

                double total =
                    Funciones.CalcularTotal(subtotal);

                clientes[i] = cliente;
                tiposCliente[i] = tipo;
                productos[i] = producto;
                cantidades[i] = cantidad;
                pagos[i] = pago;
                agencias[i] = agencia;
                totales[i] = total;

                dataGridViewVentas.Rows.Add(
                    cliente,
                    tipo,
                    producto,
                    cantidad,
                    pago,
                    agencia,
                    total
                );

                archivo.WriteLine("=======================================");
                archivo.WriteLine("CLIENTE : " + cliente);
                archivo.WriteLine("TIPO    : " + tipo);
                archivo.WriteLine("PRODUCTO: " + producto);
                archivo.WriteLine("CANTIDAD: " + cantidad + " kg");
                archivo.WriteLine("PAGO    : " + pago);
                archivo.WriteLine("AGENCIA : " + agencia);
                archivo.WriteLine("SUBTOTAL: S/ " + subtotal.ToString("0.00"));
                archivo.WriteLine("ENVIO   : S/ 50.00");
                archivo.WriteLine("TOTAL   : S/ " + total.ToString("0.00"));
                archivo.WriteLine("=======================================");
                archivo.WriteLine();
            }

            archivo.Close();

            contador = 50;

            MessageBox.Show("Se generaron correctamente 50 registros.");
        }
        //==========================================================
        // BOTÓN ELIMINAR TODOS
        // Borra todos los registros del sistema,
        // limpia los arreglos y reinicia el contador.
        //==========================================================
        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta;

            respuesta = MessageBox.Show(
                "¿Desea eliminar todos los registros?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                // Limpiar DataGridView
                dataGridViewVentas.Rows.Clear();

                // Vaciar arreglos
                Array.Clear(clientes, 0, clientes.Length);
                Array.Clear(tiposCliente, 0, tiposCliente.Length);
                Array.Clear(productos, 0, productos.Length);
                Array.Clear(cantidades, 0, cantidades.Length);
                Array.Clear(pagos, 0, pagos.Length);
                Array.Clear(agencias, 0, agencias.Length);
                Array.Clear(totales, 0, totales.Length);

                // Reiniciar contador
                contador = 0;

                // Limpiar controles
                textCliente.Clear();
                textCantidad.Clear();
                textAgencia.Clear();

                textSubtotal.Clear();
                textTotal.Clear();

                comboProducto.SelectedIndex = -1;
                comboTipoCliente.SelectedIndex = -1;
                comboMetodoPago.SelectedIndex = -1;

                textCliente.Focus();

                MessageBox.Show(
                    "Todos los registros fueron eliminados correctamente.",
                    "Sistema",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        //==========================================================
        // BOTÓN ELIMINAR REGISTRO
        // Elimina únicamente la fila seleccionada del DataGridView.
        //==========================================================
        private void buttonEliminarUno_Click(object sender, EventArgs e)
        {
            if (dataGridViewVentas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un registro para eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea eliminar el registro seleccionado?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                dataGridViewVentas.Rows.RemoveAt(dataGridViewVentas.SelectedRows[0].Index);

                MessageBox.Show("Registro eliminado correctamente.");
            }
        }
    }
}

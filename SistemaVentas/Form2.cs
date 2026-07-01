using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaVentas
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        //==========================================================
        // BOTÓN INGRESAR
        // Verifica las credenciales del usuario.
        //==========================================================
        private void buttonIngresar_Click(object sender, EventArgs e)
        {
            string usuario = "Administrador";
            string clave = "123456";
            // Validar usuario
            if (textUsuario.Text == "")
            {
                MessageBox.Show("Ingrese el usuario");
                textUsuario.Focus();
                return;
            }
            // Validar contraseña
            if (textClave.Text == "")
            {
                MessageBox.Show("Ingrese la contraseña");
                textClave.Focus();
                return;
            }
            // Verificar credenciales
            if (textUsuario.Text == usuario && textClave.Text == clave)
            {
                Form1 frm = new Form1();
                frm.Show();
                this.Hide();
            }
            else
            {
                // Mostrar mensaje de error
                MessageBox.Show("Usuario o contraseña incorrectos");
                textClave.Clear();
                textClave.Focus();
            }
        }
    }
}


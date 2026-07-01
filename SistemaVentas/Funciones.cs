using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
namespace SistemaVentas
{
    public class Funciones
    {
        //==========================================================
        // OBTENER PRECIO
        // Devuelve el precio correspondiente al producto.
        //==========================================================
        public static double ObtenerPrecio(string producto)
        {
            switch (producto)
            {
                case "Mozarella Barra":
                    return 19.50;

                case "Mozarella Bola":
                    return 21.00;

                case "Mantequilla Sin Sal":
                    return 22.50;

                case "Mantequilla Con Sal":
                    return 19.00;

                case "Mantecoso":
                    return 19.00;

                default:
                    return 0;
            }
        }
        //==========================================================
        // CALCULAR SUBTOTAL
        // Multiplica cantidad por precio.
        //==========================================================
        public static double CalcularSubtotal(double cantidad, double precio)
        {
            return cantidad * precio;
        }
        //==========================================================
        // CALCULAR TOTAL
        // Suma el costo fijo del envío.
        //==========================================================
        public static double CalcularTotal(double subtotal)
        {
            return subtotal + 50;
        }

        //==========================================================
        // VALIDAR NOMBRE
        // Verifica que solo contenga letras y espacios.
        //==========================================================
        public static bool ValidarNombre(string nombre)
        {
            return Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]+$");
        }
        //==========================================================
        // VALIDAR AGENCIA
        // Verifica que solo contenga letras y espacios.
        //==========================================================
        public static bool ValidarAgencia(string agencia)
        {
            return Regex.IsMatch(agencia, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]+$");
        }
        //==========================================================
        // VALIDAR CANTIDAD
        // Comprueba que el dato sea numérico y mayor que cero.
        //==========================================================
        public static bool ValidarCantidad(string cantidad)
        {
            double numero;
            if (double.TryParse(cantidad, out numero))
            {
                return numero > 0;
            }
            return false;
        }
    }
}

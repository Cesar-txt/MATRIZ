using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Matriz
{
    internal class MATRIZ
    {
        public decimal[,] Datos  = new decimal[3, 3];

        public MATRIZ(string[] valoresTexto)
        {
            if (valoresTexto == null || valoresTexto.Length != 9)
                throw new ArgumentException("Debe proporcionar exactamente 9 valores numéricos.");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int indice = i * 3 + j;
                    if (!decimal.TryParse(valoresTexto[indice], out decimal valor))
                    {
                        throw new FormatoNumeroInvalidoException(
                            $"El valor en la posición ({i + 1}, {j + 1}) no es un número válido. Solo se permiten números enteros o decimales.");
                    }
                    Datos[i, j] = valor;
                }
            }
        }
        public decimal CalcularSuma()
        {
            decimal suma = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    suma += Datos[i, j];
                }
            }
            return suma;
        }
        public string FormatearParaMostrar()
        {
            StringBuilder sb = new StringBuilder();
            decimal suma = CalcularSuma();
            int anchoMax = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    string str = Datos[i, j].ToString("0.##");
                    if (str.Length > anchoMax) anchoMax = str.Length;
                }
            }
            anchoMax++;

            for (int i = 0; i < 3; i++)
            {
                sb.Append("| ");
                for (int j = 0; j < 3; j++)
                {
                    string valorStr = Datos[i, j].ToString("0.##");
                    sb.Append(valorStr.PadRight(anchoMax));
                }

                if (i == 1) 
                    sb.Append("|  = " + suma.ToString("0.##"));
                else
                    sb.Append("|");

                sb.AppendLine();
            }

            return sb.ToString();
        }
        public class FormatoNumeroInvalidoException : Exception
        {
            public FormatoNumeroInvalidoException() { }
            public FormatoNumeroInvalidoException(string message) : base(message) { }
            public FormatoNumeroInvalidoException(string message, Exception innerException)
                : base(message, innerException) { }
        }
    }
}


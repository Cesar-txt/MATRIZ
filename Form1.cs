using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Matriz.MATRIZ;

namespace Matriz
{
    public partial class Form1 : Form
    {
        private TextBox[,] cajasTexto;
        public Form1()
        {
            InitializeComponent();
            InicializarCajasTexto();
        }
        private void InicializarCajasTexto()
        {
            cajasTexto = new TextBox[3, 3]
            {
                { textBox1, textBox2, textBox3 },
                { textBox4, textBox5, textBox6 },
                { textBox7, textBox8, textBox9 }
            };
        }

        private void button1_Click(object sender, EventArgs e)
        { 
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string[] valoresTexto = new string[9];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    valoresTexto[i * 3 + j] = cajasTexto[i, j].Text.Trim();
                }
            }

            try
            {
                MATRIZ matriz = new MATRIZ(valoresTexto);
                label3.Text = matriz.FormatearParaMostrar();
            }
            catch (FormatoNumeroInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

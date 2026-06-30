using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diseño_de_app
{
    public partial class Form5 : Form
    {
        public string CorreoValido { get; set; }
        public string ContraseñaValida { get; set; }

        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // Opcional: llena las cajas automáticamente si pasas parámetros desde el Form1
            this.textBox5.Text = CorreoValido;
            this.textBox6.Text = ContraseñaValida;
        }

        // --- BOTÓN: ACEPTAR (Validación Obligatoria) ---
        private void button3_Click_1(object sender, EventArgs e)
        {
            // 1. Verificamos si la caja de Correo (textBox5) o Contraseña (textBox6) están vacías
            if (string.IsNullOrWhiteSpace(this.textBox5.Text) || string.IsNullOrWhiteSpace(this.textBox6.Text))
            {
                // Si falta algún dato, mostramos una alerta y detenemos la ejecución con el return
                MessageBox.Show("Por favor, rellene todos los parámetros antes de continuar al sistema.",
                                "Campos Requeridos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // 2. Si las cajas SÍ tienen texto, el programa continúa aquí abajo y abre el Form3
            FormularioPrincipal formulario3 = new FormularioPrincipal();
            formulario3.NombreUsuario = "Usuario Verificado";

            formulario3.Show();
            this.Hide();
        }

        // --- BOTÓN: CANCELAR ---
        private void button4_Click(object sender, EventArgs e)
        {
            Base pantallaBase = new Base();
            pantallaBase.Show();
            this.Hide();
        }

        // Métodos de resguardo necesarios para mantener en orden tu Diseñador gráfico
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void btnContinuar_Click(object sender, EventArgs e) { }

        private void Form5_Load_1(object sender, EventArgs e)
        {

        }
    }
}
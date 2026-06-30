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
    public partial class Base : Form
    {
        public Base()
        {
            InitializeComponent();
        }

        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                this.SelectNextControl((Control)sender, true, true, true, true);
                e.Handled = true;
            }
        }

        // --- BOTÓN REGISTRARSE ---
        private void button1_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                FormularioPrincipal nuevaPagina = new FormularioPrincipal();
                nuevaPagina.NombreUsuario = this.textBox1.Text;
                nuevaPagina.Show();
                this.Hide();
            }
        }

        // --- BOTÓN INICIAR SESIÓN ---
        // --- BOTÓN INICIAR SESIÓN (button2) ---
        private void button2_Click(object sender, EventArgs e)
        {
            // Creamos una instancia del Form5 en lugar del Form4
            Form5 pantallaLoginRapido = new Form5();

            // Pasamos los datos actuales de las cajas (aunque estén vacíos) al Form5
            pantallaLoginRapido.CorreoValido = this.textBox3.Text;       // Correo Institucional
            pantallaLoginRapido.ContraseñaValida = this.textBox2.Text;   // Contraseña

            // Mostramos el Form5 y ocultamos la pantalla actual
            pantallaLoginRapido.Show();
            this.Hide();
        }

        // --- LINK ¿OLVIDÓ SU CONTRASEÑA? ---
        private void label8_Click(object sender, EventArgs e)
        {
            Form2 recuperar = new Form2();
            recuperar.CorreoUsuarioOriginal = this.textBox3.Text;
            recuperar.Show();
            this.Hide();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(this.textBox1.Text) ||
                string.IsNullOrWhiteSpace(this.textBox3.Text) ||
                string.IsNullOrWhiteSpace(this.textBox2.Text))
            {
                MessageBox.Show("Por favor, rellene todos los parámetros antes de continuar.",
                                "Campos Requeridos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged_1(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void Base_Load(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void panel2_Paint_1(object sender, PaintEventArgs e) { }
    }
}
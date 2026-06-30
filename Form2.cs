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
    public partial class Form2 : Form
    {
        public string CorreoUsuarioOriginal { get; set; }

        public Form2()
        {
            InitializeComponent();
        }

        // --- BOTÓN CANCELAR ---
        private void button4_Click(object sender, EventArgs e)
        {
            Base primeraPantalla = new Base();
            primeraPantalla.Show();
            this.Hide();
        }

        // --- BOTÓN GUARDAR ---
        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.textBox5.Text) || string.IsNullOrWhiteSpace(this.textBox6.Text))
            {
                MessageBox.Show("Por favor, rellene ambos campos.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (this.textBox5.Text != this.textBox6.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Contraseña registrada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form4 pantallaLogin = new Form4();
            pantallaLogin.CorreoValido = this.CorreoUsuarioOriginal;
            pantallaLogin.ContraseñaValida = this.textBox6.Text;
            pantallaLogin.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e) { }

        // MÉTODOS DE RESGUARDO OBLIGATORIOS PARA EL DISEÑADOR
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }

        private void Form2_Load_1(object sender, EventArgs e)
        {

        }
    }
}
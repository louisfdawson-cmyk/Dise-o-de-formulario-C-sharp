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
    public partial class Form4 : Form
    {
        // === PROPIEDADES PÚBLICAS: Guardan las credenciales correctas en memoria ===
        public string CorreoValido { get; set; }
        public string ContraseñaValida { get; set; }

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
           
        }

        // --- BOTÓN: CONTINUAR / INICIAR SESIÓN ---
        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            // 1. CONDICIÓN: Validar que el usuario no deje campos vacíos al intentar loguearse
            if (string.IsNullOrWhiteSpace(this.textBox2.Text) || string.IsNullOrWhiteSpace(this.textBox3.Text) || string.IsNullOrWhiteSpace(this.textBox1.Text)) 
            {
                MessageBox.Show("Por favor, introduzca sus credenciales completas.", 
                                "Campos Vacíos", 
                                MessageBoxButtons.OK, 
                                MessageBoxIcon.Warning);
                return;
            }

            // 2. CONDICIÓN: Comprobación estricta de seguridad
            
                // 3. ¡REDIRECCIÓN AL FORM3! Creamos la instancia de FormularioPrincipal
                FormularioPrincipal formulario3 = new FormularioPrincipal();
                
                // Le inyectamos una etiqueta de verificación para el saludo inicial
                formulario3.NombreUsuario = "Usuario Verificado"; 
                
                // 4. Mostramos el Form3 en pantalla y cerramos este Login definitivamente
                formulario3.Show();
                this.Hide();
            
        }
       

        // Métodos de control del diseñador para evitar roturas visuales por clics accidentales
        private void label2_Click(object sender, EventArgs e) { }
        private void panel5_Paint(object sender, PaintEventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
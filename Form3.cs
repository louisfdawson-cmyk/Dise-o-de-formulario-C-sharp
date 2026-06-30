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
    public partial class FormularioPrincipal : Form
    {
        // Propiedad para almacenar el nombre del usuario
        public string NombreUsuario;

        public FormularioPrincipal()
        {
            InitializeComponent();
            
        }
        private void FormularioPrincipal_Load(object sender, EventArgs e)
        {
            // 2. Al cargar la página, mostramos el nombre en tu Label
            label1.Text = "Gracias por ser parte de esta comunidad, " + NombreUsuario;
        }
        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form6 carreras = new Form6(pictureBox6.Image, "Facultad de Ingenieria Electronica");
            carreras.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
            Form6 carreras = new Form6(pictureBox4.Image, "Facultad de Ingenieria en Sistemas Computacionales");
            carreras.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form6 carreras = new Form6(pictureBox5.Image, "Facultad de ciencias y tecnologia");
            carreras.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 carreras = new Form6(pictureBox3.Image, "Facultad de Ingenieria Civil");
            carreras.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form6 carreras = new Form6(pictureBox2.Image, "Facultad de Ingenieria Mecanica");
            carreras.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form6 carreras = new Form6(pictureBox1.Image, "Facultad de Ingenieria Industrial");
            carreras.Show();
            this.Hide();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void FormularioPrincipal_Load_1(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
    }
}

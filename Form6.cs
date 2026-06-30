using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Diseño_de_app
{
    public partial class Form6 : Form
    {
        string Facus= "";

        public Form6(Image imagen, string nombreFacultad)
        {
            InitializeComponent();
            pictureBox2.Image = imagen;
            Facus = nombreFacultad;
        }

        static string[] nombres = new string[6] 
        { 
            "Facultad de Ingenieria Industrial", 
            "Facultad de Ingenieria Mecanica",
            "Facultad de Ingenieria Civil",
            "Facultad de Ingenieria en Sistemas Computacionales",
            "Facultad de ciencias y tecnologia", 
            "Facultad de Ingenieria Electronica"
        };

        static string[] carreras = new string[26]
        {
         "Licenciatura en Ingeniería Civil (3 años)",
         "Licenciatura en Ingeniería Marítima y Portuaria (2 años)",
         "Licenciatura en Operaciones Marítimas y Portuarias (completa)",
         "Licenciatura en Edificaciones (completa)",
         "Licenciatura en Topografía (completa)",
         "Licenciatura en Ingeniería Eléctrica y Electrónica (3 años)",
         "Licenciatura en Ingeniería Electromecánica (3 años)",
         "Licenciatura en Ingeniería Electrónica y Telecomunicaciones (3 años)",
         "Técnico en Ingeniería con Especialización en Sistemas Eléctricos  (completa)",
         "Técnico en Ingeniería con Especialización en Telecomunicaciones (completa)",
         "Licenciatura en Ingeniería Industrial (Completa)",
         "Licenciatura en Ingeniería Mecánica Industrial (2 años)",
         "Licenciatura en Mercadeo y Comercio Internacional (completa)",
         "Licenciatura en Gestión Administrativa (completa)",
         "Licenciatura en Recursos Humanos y Gestión de la Productividad (completa)",
         "Licenciatura en Transporte y Logística Multimodal (completa)",
         "Licenciatura en Ingeniería Mecánica (2 años)",
         "Licenciatura en Mecánica Industrial (completa)",
         "Licenciatura en Refrigeración y Aire Acondicionado (completa)",
         "Licenciatura en Ingeniería en Sistemas de Información (2 años)",
         "Licenciatura en Ingeniería en Sistemas y Computación (3 años)",
         "Licenciatura en Desarrollo de Software (completa)",
         "Licenciatura en Redes Informáticas (completa)",
         "Licenciatura en Informática Aplicada a la Educación (completa)",
         "Técnico en Informática para la Gestión Empresarial (completa)",
         "Licenciatura en Comunicación Ejecutiva Bilingüe (completa)"
        };

        static string[] Turnos = new string[3]
        {
            "Turno Matutino",
            "Turno Vespertino",
            "Turno Nocturno"
        };

        static int[,,] cupos = new int[6, 26, 3];
        private void Form6_Load(object sender, EventArgs e)
        {

            // Facultad de Ingeniería Civil (posición 2)
            cupos[2, 0, 0] = 25;
            cupos[2, 0, 1] = 20;
            cupos[2, 0, 2] = 15;

            cupos[2, 1, 0] = 30;
            cupos[2, 1, 1] = 25;
            cupos[2, 1, 2] = 20;

            cupos[2, 2, 0] = 35;
            cupos[2, 2, 1] = 30;
            cupos[2, 2, 2] = 25;

            cupos[2, 3, 0] = 40;
            cupos[2, 3, 1] = 35;
            cupos[2, 3, 2] = 30;

            cupos[2, 4, 0] = 20;
            cupos[2, 4, 1] = 15;
            cupos[2, 4, 2] = 10;


            // Facultad de Ingeniería Electrónica (posición 5)
            cupos[5, 5, 0] = 30;
            cupos[5, 5, 1] = 25;
            cupos[5, 5, 2] = 20;

            cupos[5, 6, 0] = 35;
            cupos[5, 6, 1] = 30;
            cupos[5, 6, 2] = 25;

            cupos[5, 7, 0] = 25;
            cupos[5, 7, 1] = 20;
            cupos[5, 7, 2] = 15;

            cupos[5, 8, 0] = 20;
            cupos[5, 8, 1] = 15;
            cupos[5, 8, 2] = 10;

            cupos[5, 9, 0] = 20;
            cupos[5, 9, 1] = 15;
            cupos[5, 9, 2] = 10;


            // Facultad de Ingeniería Industrial (posición 0)
            cupos[0, 10, 0] = 45;
            cupos[0, 10, 1] = 35;
            cupos[0, 10, 2] = 30;

            cupos[0, 11, 0] = 30;
            cupos[0, 11, 1] = 25;
            cupos[0, 11, 2] = 20;

            cupos[0, 12, 0] = 35;
            cupos[0, 12, 1] = 30;
            cupos[0, 12, 2] = 25;

            cupos[0, 13, 0] = 25;
            cupos[0, 13, 1] = 20;
            cupos[0, 13, 2] = 15;

            cupos[0, 14, 0] = 30;
            cupos[0, 14, 1] = 25;
            cupos[0, 14, 2] = 20;

            cupos[0, 15, 0] = 40;
            cupos[0, 15, 1] = 35;
            cupos[0, 15, 2] = 25;


            // Facultad de Ingeniería Mecánica (posición 1)
            cupos[1, 16, 0] = 35;
            cupos[1, 16, 1] = 30;
            cupos[1, 16, 2] = 25;

            cupos[1, 17, 0] = 25;
            cupos[1, 17, 1] = 20;
            cupos[1, 17, 2] = 15;

            cupos[1, 18, 0] = 30;
            cupos[1, 18, 1] = 25;
            cupos[1, 18, 2] = 20;


            // Facultad de Sistemas Computacionales (posición 3)
            cupos[3, 19, 0] = 50;
            cupos[3, 19, 1] = 45;
            cupos[3, 19, 2] = 40;

            cupos[3, 20, 0] = 60;
            cupos[3, 20, 1] = 50;
            cupos[3, 20, 2] = 45;

            cupos[3, 21, 0] = 55;
            cupos[3, 21, 1] = 45;
            cupos[3, 21, 2] = 35;

            cupos[3, 22, 0] = 40;
            cupos[3, 22, 1] = 30;
            cupos[3, 22, 2] = 25;

            cupos[3, 23, 0] = 30;
            cupos[3, 23, 1] = 25;
            cupos[3, 23, 2] = 20;

            cupos[3, 24, 0] = 35;
            cupos[3, 24, 1] = 30;
            cupos[3, 24, 2] = 25;


            // Ciencias y Tecnología (posición 4)
            cupos[4, 25, 0] = 25;
            cupos[4, 25, 1] = 20;
            cupos[4, 25, 2] = 15;

            if (Facus == "Facultad de Ingenieria Industrial")
            {
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Licenciatura en Ingeniería Industrial (Completa)");
                comboBox1.Items.Add("Licenciatura en Ingeniería Mecánica Industrial (2 años)");
                comboBox1.Items.Add("Licenciatura en Mercadeo y Comercio Internacional (completa)");
                comboBox1.Items.Add("Licenciatura en Gestión Administrativa (completa)");
                comboBox1.Items.Add("Licenciatura en Recursos Humanos y Gestión de la Productividad (completa)");
                comboBox1.Items.Add("Licenciatura en Transporte y Logística Multimodal (completa)");
            }
            else if (Facus == "Facultad de Ingenieria Mecanica")
            {
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Licenciatura en Ingeniería Mecánica (2 años)");
                comboBox1.Items.Add("Licenciatura en Mecánica Industrial (completa)");
                comboBox1.Items.Add("Licenciatura en Refrigeración y Aire Acondicionado (completa)");
            }
            else if (Facus == "Facultad de Ingenieria Civil")
            {
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Licenciatura en Ingeniería Civil (3 años)");
                comboBox1.Items.Add("Licenciatura en Ingeniería Marítima y Portuaria (2 años)");
                comboBox1.Items.Add("Licenciatura en Operaciones Marítimas y Portuarias (completa)");
                comboBox1.Items.Add("Licenciatura en Edificaciones (completa)");
                comboBox1.Items.Add("Licenciatura en Topografía (completa)");
            }
            else if (Facus == "Facultad de Ingenieria Electronica")
            {
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Licenciatura en Ingeniería Eléctrica y Electrónica (3 años)");
                comboBox1.Items.Add("Licenciatura en Ingeniería Electromecánica (3 años)");
                comboBox1.Items.Add("Licenciatura en Ingeniería Electrónica y Telecomunicaciones (3 años)");
                comboBox1.Items.Add("Técnico en Ingeniería con Especialización en Sistemas Eléctricos  (completa)");
                comboBox1.Items.Add("Técnico en Ingeniería con Especialización en Telecomunicaciones (completa)");
            }
            else if (Facus == "Facultad de Ingenieria en Sistemas Computacionales")
            {
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Licenciatura en Ingeniería en Sistemas de Información (2 años)");
                comboBox1.Items.Add("Licenciatura en Ingeniería en Sistemas y Computación (3 años)");
                comboBox1.Items.Add("Licenciatura en Desarrollo de Software (completa)");
                comboBox1.Items.Add("Licenciatura en Redes Informáticas (completa)");
                comboBox1.Items.Add("Licenciatura en Informática Aplicada a la Educación (completa)");
                comboBox1.Items.Add("Técnico en Informática para la Gestión Empresarial (completa)");
            }
            else if (Facus == "Facultad de ciencias y tecnologia")
            {
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Licenciatura en Comunicación Ejecutiva Bilingüe (completa)");
            }

            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormularioPrincipal formulario3 = new FormularioPrincipal();
            formulario3.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int facultad = -1;
            int carrera = -1;
            int turno = -1;


            // Buscar facultad (viene del Form3)
            for (int i = 0; i < nombres.Length; i++)
            {
                if (Facus == nombres[i])
                {
                    facultad = i;
                    break;
                }
            }


            // Buscar carrera
            for (int i = 0; i < carreras.Length; i++)
            {
                if (comboBox1.Text == carreras[i])
                {
                    carrera = i;
                    break;
                }
            }


            // Buscar turno
            for (int i = 0; i < Turnos.Length; i++)
            {
                if (comboBox2.Text == Turnos[i])
                {
                    turno = i;
                    break;
                }
            }
           


            if (facultad == -1 || carrera == -1 || turno == -1)
            {
                MessageBox.Show("Selecciona todos los datos");
                return;
            }


            int cantidadCupos = cupos[facultad, carrera, turno];


            MessageBox.Show(
                "Facultad: " + label1.Text +
                "\nCarrera: " + comboBox1.Text +
                "\nTurno: " + comboBox2.Text +
                "\nCupos disponibles: " + cantidadCupos
            );
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
 }



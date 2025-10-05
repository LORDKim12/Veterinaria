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

namespace Veterinaria
{
    public partial class FormRegistro : Form
    {
        private FormPrincipal form1;
        public FormRegistro(FormPrincipal formulario)
        {
            InitializeComponent();
            form1 = formulario;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            form1.Show();
            this.Hide();
        }

        private void btnRegistrarMascota_Click(object sender, EventArgs e)
        {
            int Telefono;
            if (!int.TryParse(txtContactoDueño.Text, out Telefono))
            {
                MessageBox.Show("Ingresa un valor numérico válido para la edad.");
                return;
            }

            int edad;
            if (!int.TryParse(txtEdadMascota.Text, out edad))
            {
                MessageBox.Show("Ingresa un valor numérico válido para la edad.");
                return;
            }
            if (string.IsNullOrEmpty(txtNombreDueño.Text) ||
                string.IsNullOrEmpty(txtContactoDueño.Text) ||
                string.IsNullOrEmpty(txtDireccionDueño.Text) ||
                string.IsNullOrEmpty(txtNombreMascota.Text) ||
                string.IsNullOrEmpty(txtEspecieMascota.Text) ||
                string.IsNullOrEmpty(txtEdadMascota.Text) ||
                string.IsNullOrEmpty(txtRazaMascota.Text))
                {
                MessageBox.Show("Por favor, completa todos los campos.");
            }

            else
            {
                Mascotas nuevaMascota = new Mascotas
                {
                    NombreDueño = txtNombreDueño.Text,
                    Telefono = Telefono,
                    Direccion = txtDireccionDueño.Text,
                    Nombre = txtNombreMascota.Text,
                    Especie = txtEspecieMascota.Text,
                    Edad = edad,
                    Raza = txtRazaMascota.Text
                };
                MessageBox.Show("Mascota registrada con éxito.");
                form1.Mascota.Add(nuevaMascota);
                form1.RefrescarTabla();
            }
        }
    }
}

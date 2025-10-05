using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Veterinaria
{
    public partial class FormAgendar : Form
    {
        private FormPrincipal form1;

        public FormAgendar(FormPrincipal formulario)
        {
            InitializeComponent();
            form1 = formulario;
            monthCalendar1.MaxSelectionCount = 1;
          
            this.VisibleChanged += Agendar_Cita_VisibleChanged;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            form1.Show();
            this.Hide();
        }
        private void Agendar_Cita_VisibleChanged(object sender, EventArgs e)
        {
            comboPacientes.DataSource = null;
            comboPacientes.DataSource = form1.Mascota;
            comboPacientes.DisplayMember = "Nombre";

        }


        private void comboPacientes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void btnRegistrarCita_Click(object sender, EventArgs e)
        {


            
            if (comboPacientes.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una mascota.");
                return;
            }

            
            Mascotas pacienteSeleccionado = comboPacientes.SelectedItem as Mascotas;

           
            DateTime fecha = monthCalendar1.SelectionStart;
            if (fecha < DateTime.Today)
            {
                MessageBox.Show("Selecciona una fecha válida.");
                return;
            }

            
            if (string.IsNullOrEmpty(txtEspecieAC.Text) ||
                string.IsNullOrEmpty(txtRazaAC.Text) ||
                string.IsNullOrEmpty(txtEdadAC.Text))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            
            if (!int.TryParse(txtEdadAC.Text, out int edad))
            {
                MessageBox.Show("Ingresa un valor numérico válido para la edad.");
                return;
            }

            
            Consultas nuevaConsulta = new Consultas
            {
                Paciente = pacienteSeleccionado.Nombre,
                especie = pacienteSeleccionado.Especie,
                raza = pacienteSeleccionado.Raza,
                edad = pacienteSeleccionado.Edad,
                Fecha = fecha,
                Estado = "Pendiente"
            };

            
            form1.Consulta.Add(nuevaConsulta);

            
            form1.RefrescarTabla2();

            MessageBox.Show("Cita agendada con éxito.");
        }

        private void Agendar_Cita_Load(object sender, EventArgs e)
        {

        }
    }
}


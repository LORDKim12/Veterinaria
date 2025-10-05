using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace Veterinaria
{
    public partial class FormHistorial : Form
    {
        private FormPrincipal formPrincipal;

        public FormHistorial(FormPrincipal formulario)
        {
            InitializeComponent();
            formPrincipal = formulario;
        }

        private void FormHistorial_Load(object sender, EventArgs e)
        {
            comboHistorial.DataSource = null;
            comboHistorial.DataSource = formPrincipal.Mascota;
            comboHistorial.DisplayMember = "Nombre";
        }

        private void btnBuscarHistorial_Click(object sender, EventArgs e)
        {
            if (comboHistorial.SelectedItem == null) return;

            Mascotas mascota = comboHistorial.SelectedItem as Mascotas;

            var historialFiltrado = formPrincipal.Consulta
                .Where(c => c.Paciente == mascota.Nombre)
                .ToList();

            dataConsultas.DataSource = historialFiltrado
                .Select(c => new
                {
                    c.Fecha,
                    c.Paciente,
                    c.especie,
                    c.edad,
                    c.raza,
                    c.Diagnostico,
                    c.Estado
                })
                .ToList();

            dataRecetas.DataSource = historialFiltrado
                .Select(c => new
                {
                    c.Medicamento,
                    c.Dosis,
                    c.Duracion
                })
                .ToList();
        }

        private void btnPago_Click(object sender, EventArgs e)
        {
           
       
            if (dataConsultas.SelectedRows.Count == 0) return;

            var fila = dataConsultas.SelectedRows[0].DataBoundItem as Consultas;
            if (fila == null) return;

            fila.Estado = "Pagado";
            btnBuscarHistorial.PerformClick(); // Refresca la tabla
            MessageBox.Show("Consulta marcada como pagada.");
        }

        

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            formPrincipal.Show();
            this.Hide();
        }
    }
}
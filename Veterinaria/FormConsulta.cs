using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Veterinaria
{
    public partial class FormConsulta : Form
    {
        private FormPrincipal form1;
        public FormConsulta(FormPrincipal formulario)
        {
            InitializeComponent();
            form1 = formulario;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            FormPrincipal form1 = new FormPrincipal();
            form1.Show();
            this.Hide();
        }

        private void btnBuscarPaciente_Click(object sender, EventArgs e)
        {
           
        
            string nombrePaciente = txtNombreConsul.Text.Trim();

            bool encontrado = false;

            foreach (Consultas consulta in form1.Consulta)
            {
                if (consulta.Paciente == nombrePaciente)
                {
                    
                    lblNombreConsulta.Text = consulta.Paciente;
                    lblEspecieConsulta.Text = consulta.especie;
                    lblEdadConsulta.Text = consulta.edad.ToString();

                    
                    txtDiagnostico.Text = consulta.Diagnostico;
                    txtMedicamento.Text = consulta.Medicamento;
                    txtDosis.Text = consulta.Dosis;
                    txtDuracion.Text = consulta.Duracion;

                    MessageBox.Show("Paciente encontrado. Puedes registrar o modificar su información médica.");

                    
                    txtDiagnostico.Enabled = true;
                    txtMedicamento.Enabled = true;
                    txtDosis.Enabled = true;
                    txtDuracion.Enabled = true;
                    btnConsultaRegistrar.Enabled = true;

                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                MessageBox.Show("No se encontró una cita para ese paciente.");
            }
        }

        

        private void eu_Load(object sender, EventArgs e)
        {

        }

        private void btnConsultaRegistrar_Click(object sender, EventArgs e)
        {
            string nombrePaciente = txtNombreConsul.Text.Trim();

            foreach (Consultas consulta in form1.Consulta)
            {
                if (consulta.Paciente == nombrePaciente)
                {
                    if (string.IsNullOrEmpty(txtDiagnostico.Text) ||
                        string.IsNullOrEmpty(txtMedicamento.Text) ||
                        string.IsNullOrEmpty(txtDosis.Text) ||
                        string.IsNullOrEmpty(txtDuracion.Text))
                    {
                        MessageBox.Show("Por favor, completa todos los campos del tratamiento.");
                        return;
                    }

                    consulta.Diagnostico = txtDiagnostico.Text;
                    consulta.Medicamento = txtMedicamento.Text;
                    consulta.Dosis = txtDosis.Text;
                    consulta.Duracion = txtDuracion.Text;

                    MessageBox.Show("Consulta médica registrada correctamente.");

                    
                    txtNombreConsul.Clear();
                    txtDiagnostico.Clear();
                    txtMedicamento.Clear();
                    txtDosis.Clear();
                    txtDuracion.Clear();
                    lblNombreConsulta.Text = "";
                    lblEspecieConsulta.Text = "";
                    lblEdadConsulta.Text = "";

                    
                    txtDiagnostico.Enabled = false;
                    txtMedicamento.Enabled = false;
                    txtDosis.Enabled = false;
                    txtDuracion.Enabled = false;
                    btnConsultaRegistrar.Enabled = false;

                    break;
                }
            }
        }
    }
}

namespace Veterinaria
{
    public partial class FormPrincipal : Form
    {
        public List<Mascotas> Mascota = new List<Mascotas>();
        public List<Consultas> Consulta = new List<Consultas>();

        public FormPrincipal()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataMascotasRegistradas.DataSource = new BindingSource { DataSource = Mascota };
            RefrescarTabla();

            dataCitas.DataSource = new BindingSource { DataSource = Consulta };
            RefrescarTabla2();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnVentanaRegistro_Click(object sender, EventArgs e)
        {
            FormRegistro registro = new FormRegistro(this);
            registro.Show();
            this.Hide();
        }

        private void btnVentanaConsulta_Click(object sender, EventArgs e)
        {
            FormConsulta consulta = new FormConsulta (this);
            consulta.Show();
            this.Hide();
        }

        private void btnVentanaHistorial_Click(object sender, EventArgs e)
        {
            FormHistorial historial = new FormHistorial(this);
            historial.Show();
            this.Hide();
        }

        private void btnSalida_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAgendarCita_Click(object sender, EventArgs e)
        {
          FormAgendar FormAgendar = new FormAgendar(this);
            FormAgendar.Show();
            this.Hide();
        }
        public void RefrescarTabla()
        {
            dataMascotasRegistradas.DataSource = null;
            dataMascotasRegistradas.DataSource = Mascota;
            dataMascotasRegistradas.Refresh();

            
        }
        public void RefrescarTabla2()
        {
            dataCitas.DataSource = null;
            dataCitas.DataSource = Consulta;
            dataCitas.Refresh();


        }
    }
}

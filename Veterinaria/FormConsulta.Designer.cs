namespace Veterinaria
{
    partial class FormConsulta
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtNombreConsul = new TextBox();
            btnBuscarPaciente = new Button();
            lblNombreConsulta = new Label();
            lblEspecieConsulta = new Label();
            lblEdadConsulta = new Label();
            lblDiagnositicoConsulta = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtDiagnostico = new TextBox();
            txtMedicamento = new TextBox();
            txtDosis = new TextBox();
            txtDuracion = new TextBox();
            btnConsultaRegistrar = new Button();
            btnRegresar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(147, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre de Paciente:";
            // 
            // txtNombreConsul
            // 
            txtNombreConsul.Location = new Point(12, 32);
            txtNombreConsul.Name = "txtNombreConsul";
            txtNombreConsul.Size = new Size(280, 27);
            txtNombreConsul.TabIndex = 1;
            // 
            // btnBuscarPaciente
            // 
            btnBuscarPaciente.Location = new Point(12, 85);
            btnBuscarPaciente.Name = "btnBuscarPaciente";
            btnBuscarPaciente.Size = new Size(94, 29);
            btnBuscarPaciente.TabIndex = 2;
            btnBuscarPaciente.Text = "Buscar";
            btnBuscarPaciente.UseVisualStyleBackColor = true;
            btnBuscarPaciente.Click += btnBuscarPaciente_Click;
            // 
            // lblNombreConsulta
            // 
            lblNombreConsulta.AutoSize = true;
            lblNombreConsulta.Location = new Point(12, 131);
            lblNombreConsulta.Name = "lblNombreConsulta";
            lblNombreConsulta.Size = new Size(50, 20);
            lblNombreConsulta.TabIndex = 3;
            lblNombreConsulta.Text = "label2";
            // 
            // lblEspecieConsulta
            // 
            lblEspecieConsulta.AutoSize = true;
            lblEspecieConsulta.Location = new Point(12, 163);
            lblEspecieConsulta.Name = "lblEspecieConsulta";
            lblEspecieConsulta.Size = new Size(50, 20);
            lblEspecieConsulta.TabIndex = 4;
            lblEspecieConsulta.Text = "label3";
            // 
            // lblEdadConsulta
            // 
            lblEdadConsulta.AutoSize = true;
            lblEdadConsulta.Location = new Point(12, 194);
            lblEdadConsulta.Name = "lblEdadConsulta";
            lblEdadConsulta.Size = new Size(50, 20);
            lblEdadConsulta.TabIndex = 5;
            lblEdadConsulta.Text = "label4";
            // 
            // lblDiagnositicoConsulta
            // 
            lblDiagnositicoConsulta.AutoSize = true;
            lblDiagnositicoConsulta.Location = new Point(482, 9);
            lblDiagnositicoConsulta.Name = "lblDiagnositicoConsulta";
            lblDiagnositicoConsulta.Size = new Size(92, 20);
            lblDiagnositicoConsulta.TabIndex = 6;
            lblDiagnositicoConsulta.Text = "Diagnostico:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(482, 75);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 7;
            label2.Text = "Medicamento:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(482, 131);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 8;
            label3.Text = "Dosis:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(482, 194);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 9;
            label4.Text = "Duracion:";
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.Location = new Point(482, 32);
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.Size = new Size(305, 27);
            txtDiagnostico.TabIndex = 10;
            // 
            // txtMedicamento
            // 
            txtMedicamento.Location = new Point(482, 98);
            txtMedicamento.Name = "txtMedicamento";
            txtMedicamento.Size = new Size(305, 27);
            txtMedicamento.TabIndex = 11;
            // 
            // txtDosis
            // 
            txtDosis.Location = new Point(482, 154);
            txtDosis.Name = "txtDosis";
            txtDosis.Size = new Size(305, 27);
            txtDosis.TabIndex = 12;
            // 
            // txtDuracion
            // 
            txtDuracion.Location = new Point(482, 217);
            txtDuracion.Name = "txtDuracion";
            txtDuracion.Size = new Size(305, 27);
            txtDuracion.TabIndex = 13;
            // 
            // btnConsultaRegistrar
            // 
            btnConsultaRegistrar.Location = new Point(577, 301);
            btnConsultaRegistrar.Name = "btnConsultaRegistrar";
            btnConsultaRegistrar.Size = new Size(94, 29);
            btnConsultaRegistrar.TabIndex = 14;
            btnConsultaRegistrar.Text = "Registrar";
            btnConsultaRegistrar.UseVisualStyleBackColor = true;
            btnConsultaRegistrar.Click += btnConsultaRegistrar_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(12, 409);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(94, 29);
            btnRegresar.TabIndex = 15;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // FormConsulta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegresar);
            Controls.Add(btnConsultaRegistrar);
            Controls.Add(txtDuracion);
            Controls.Add(txtDosis);
            Controls.Add(txtMedicamento);
            Controls.Add(txtDiagnostico);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblDiagnositicoConsulta);
            Controls.Add(lblEdadConsulta);
            Controls.Add(lblEspecieConsulta);
            Controls.Add(lblNombreConsulta);
            Controls.Add(btnBuscarPaciente);
            Controls.Add(txtNombreConsul);
            Controls.Add(label1);
            Name = "FormConsulta";
            Text = "Consulta";
            Load += eu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNombreConsul;
        private Button btnBuscarPaciente;
        private Label lblNombreConsulta;
        private Label lblEspecieConsulta;
        private Label lblEdadConsulta;
        private Label lblDiagnositicoConsulta;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtDiagnostico;
        private TextBox txtMedicamento;
        private TextBox txtDosis;
        private TextBox txtDuracion;
        private Button btnConsultaRegistrar;
        private Button btnRegresar;
    }
}
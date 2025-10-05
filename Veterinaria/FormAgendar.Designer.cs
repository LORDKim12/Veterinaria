namespace Veterinaria
{
    partial class FormAgendar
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
            comboPacientes = new ComboBox();
            label2 = new Label();
            monthCalendar1 = new MonthCalendar();
            btnRegresar = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtEspecieAC = new TextBox();
            txtRazaAC = new TextBox();
            txtEdadAC = new TextBox();
            btnRegistrarCita = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(151, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre del Paciente:";
            // 
            // comboPacientes
            // 
            comboPacientes.FormattingEnabled = true;
            comboPacientes.Location = new Point(169, 9);
            comboPacientes.Name = "comboPacientes";
            comboPacientes.Size = new Size(222, 28);
            comboPacientes.TabIndex = 1;
            comboPacientes.SelectedIndexChanged += comboPacientes_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 176);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 2;
            label2.Text = "Fecha:";
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(12, 205);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 3;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(694, 409);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(94, 29);
            btnRegresar.TabIndex = 4;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 50);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 5;
            label3.Text = "Especie:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 91);
            label4.Name = "label4";
            label4.Size = new Size(44, 20);
            label4.TabIndex = 6;
            label4.Text = "Raza:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 133);
            label5.Name = "label5";
            label5.Size = new Size(46, 20);
            label5.TabIndex = 7;
            label5.Text = "Edad:";
            // 
            // txtEspecieAC
            // 
            txtEspecieAC.Location = new Point(80, 50);
            txtEspecieAC.Name = "txtEspecieAC";
            txtEspecieAC.Size = new Size(125, 27);
            txtEspecieAC.TabIndex = 8;
            // 
            // txtRazaAC
            // 
            txtRazaAC.Location = new Point(62, 91);
            txtRazaAC.Name = "txtRazaAC";
            txtRazaAC.Size = new Size(125, 27);
            txtRazaAC.TabIndex = 9;
            // 
            // txtEdadAC
            // 
            txtEdadAC.Location = new Point(62, 133);
            txtEdadAC.Name = "txtEdadAC";
            txtEdadAC.Size = new Size(125, 27);
            txtEdadAC.TabIndex = 10;
            // 
            // btnRegistrarCita
            // 
            btnRegistrarCita.Location = new Point(567, 409);
            btnRegistrarCita.Name = "btnRegistrarCita";
            btnRegistrarCita.Size = new Size(94, 29);
            btnRegistrarCita.TabIndex = 11;
            btnRegistrarCita.Text = "Registrar";
            btnRegistrarCita.UseVisualStyleBackColor = true;
            btnRegistrarCita.Click += btnRegistrarCita_Click;
            // 
            // Agendar_Cita
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegistrarCita);
            Controls.Add(txtEdadAC);
            Controls.Add(txtRazaAC);
            Controls.Add(txtEspecieAC);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnRegresar);
            Controls.Add(monthCalendar1);
            Controls.Add(label2);
            Controls.Add(comboPacientes);
            Controls.Add(label1);
            Name = "Agendar_Cita";
            Text = "Agendar Cita";
            Load += Agendar_Cita_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboPacientes;
        private Label label2;
        private MonthCalendar monthCalendar1;
        private Button btnRegresar;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtEspecieAC;
        private TextBox txtRazaAC;
        private TextBox txtEdadAC;
        private Button btnRegistrarCita;
    }
}
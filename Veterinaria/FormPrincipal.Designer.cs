namespace Veterinaria
{
    partial class FormPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label6 = new Label();
            button3 = new Button();
            btnVentanaRegistro = new Button();
            btnVentanaHistorial = new Button();
            btnVentanaConsulta = new Button();
            btnSalida = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            dataMascotasRegistradas = new DataGridView();
            label4 = new Label();
            label5 = new Label();
            btnAgendarCita = new Button();
            dataCitas = new DataGridView();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataMascotasRegistradas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataCitas).BeginInit();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 333);
            label6.Name = "label6";
            label6.Size = new Size(0, 20);
            label6.TabIndex = 5;
            // 
            // button3
            // 
            button3.Location = new Point(570, 268);
            button3.Name = "button3";
            button3.Size = new Size(10, 8);
            button3.TabIndex = 8;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // btnVentanaRegistro
            // 
            btnVentanaRegistro.Location = new Point(190, 5);
            btnVentanaRegistro.Name = "btnVentanaRegistro";
            btnVentanaRegistro.Size = new Size(94, 29);
            btnVentanaRegistro.TabIndex = 9;
            btnVentanaRegistro.Text = "Registro";
            btnVentanaRegistro.UseVisualStyleBackColor = true;
            btnVentanaRegistro.Click += btnVentanaRegistro_Click;
            // 
            // btnVentanaHistorial
            // 
            btnVentanaHistorial.Location = new Point(158, 117);
            btnVentanaHistorial.Name = "btnVentanaHistorial";
            btnVentanaHistorial.Size = new Size(94, 29);
            btnVentanaHistorial.TabIndex = 10;
            btnVentanaHistorial.Text = "Historial";
            btnVentanaHistorial.UseVisualStyleBackColor = true;
            btnVentanaHistorial.Click += btnVentanaHistorial_Click;
            // 
            // btnVentanaConsulta
            // 
            btnVentanaConsulta.Location = new Point(158, 82);
            btnVentanaConsulta.Name = "btnVentanaConsulta";
            btnVentanaConsulta.Size = new Size(94, 29);
            btnVentanaConsulta.TabIndex = 11;
            btnVentanaConsulta.Text = "Consulta";
            btnVentanaConsulta.UseVisualStyleBackColor = true;
            btnVentanaConsulta.Click += btnVentanaConsulta_Click;
            // 
            // btnSalida
            // 
            btnSalida.Location = new Point(12, 409);
            btnSalida.Name = "btnSalida";
            btnSalida.Size = new Size(94, 29);
            btnSalida.TabIndex = 12;
            btnSalida.Text = "Salir";
            btnSalida.UseVisualStyleBackColor = true;
            btnSalida.Click += btnSalida_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(172, 20);
            label1.TabIndex = 13;
            label1.Text = "1.- Registro de Mascotas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 86);
            label2.Name = "label2";
            label2.Size = new Size(140, 20);
            label2.TabIndex = 14;
            label2.Text = "3.- Consulta Medica";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 121);
            label3.Name = "label3";
            label3.Size = new Size(139, 20);
            label3.TabIndex = 15;
            label3.Text = "4.- Registro Medico";
            // 
            // dataMascotasRegistradas
            // 
            dataMascotasRegistradas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataMascotasRegistradas.Location = new Point(290, 37);
            dataMascotasRegistradas.Name = "dataMascotasRegistradas";
            dataMascotasRegistradas.RowHeadersWidth = 51;
            dataMascotasRegistradas.Size = new Size(498, 163);
            dataMascotasRegistradas.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(473, 14);
            label4.Name = "label4";
            label4.Size = new Size(152, 20);
            label4.TabIndex = 17;
            label4.Text = "Mascotas Registradas";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 47);
            label5.Name = "label5";
            label5.Size = new Size(117, 20);
            label5.TabIndex = 19;
            label5.Text = "2.- Agendar Cita";
            // 
            // btnAgendarCita
            // 
            btnAgendarCita.Location = new Point(159, 43);
            btnAgendarCita.Name = "btnAgendarCita";
            btnAgendarCita.Size = new Size(94, 29);
            btnAgendarCita.TabIndex = 18;
            btnAgendarCita.Text = "Agendar";
            btnAgendarCita.UseVisualStyleBackColor = true;
            btnAgendarCita.Click += btnAgendarCita_Click;
            // 
            // dataCitas
            // 
            dataCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataCitas.Location = new Point(290, 258);
            dataCitas.Name = "dataCitas";
            dataCitas.RowHeadersWidth = 51;
            dataCitas.Size = new Size(498, 180);
            dataCitas.TabIndex = 20;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(473, 235);
            label7.Name = "label7";
            label7.Size = new Size(105, 20);
            label7.TabIndex = 21;
            label7.Text = "Proximas Citas";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(dataCitas);
            Controls.Add(label5);
            Controls.Add(btnAgendarCita);
            Controls.Add(label4);
            Controls.Add(dataMascotasRegistradas);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSalida);
            Controls.Add(btnVentanaConsulta);
            Controls.Add(btnVentanaHistorial);
            Controls.Add(btnVentanaRegistro);
            Controls.Add(button3);
            Controls.Add(label6);
            Name = "Form1";
            Text = "Veterinaria PetCare";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataMascotasRegistradas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataCitas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label6;
        private Button button3;
        private Button btnVentanaRegistro;
        private Button btnVentanaHistorial;
        private Button btnVentanaConsulta;
        private Button btnSalida;
        private Label label1;
        private Label label2;
        private Label label3;
        private DataGridView dataMascotasRegistradas;
        private Label label4;
        private Label label5;
        private Button btnAgendarCita;
        private DataGridView dataCitas;
        private Label label7;
    }
}

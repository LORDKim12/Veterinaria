namespace Veterinaria
{
    partial class FormHistorial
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
            comboHistorial = new ComboBox();
            label1 = new Label();
            btnBuscarHistorial = new Button();
            label2 = new Label();
            lblNombreHistorial = new Label();
            label4 = new Label();
            lblEdadHistorial = new Label();
            lblEspecieHistorial = new Label();
            label7 = new Label();
            label8 = new Label();
            dataConsultas = new DataGridView();
            dataRecetas = new DataGridView();
            label9 = new Label();
            btnPagadoHistorial = new Button();
            btnRegresar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataConsultas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataRecetas).BeginInit();
            SuspendLayout();
            // 
            // comboHistorial
            // 
            comboHistorial.FormattingEnabled = true;
            comboHistorial.Location = new Point(177, 20);
            comboHistorial.Name = "comboHistorial";
            comboHistorial.Size = new Size(151, 28);
            comboHistorial.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(159, 20);
            label1.TabIndex = 1;
            label1.Text = "Selecciona la Mascota:";
            // 
            // btnBuscarHistorial
            // 
            btnBuscarHistorial.Location = new Point(334, 20);
            btnBuscarHistorial.Name = "btnBuscarHistorial";
            btnBuscarHistorial.Size = new Size(94, 29);
            btnBuscarHistorial.TabIndex = 2;
            btnBuscarHistorial.Text = "Buscar";
            btnBuscarHistorial.UseVisualStyleBackColor = true;
            btnBuscarHistorial.Click += btnBuscarHistorial_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 78);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 3;
            label2.Text = "Nombre:";
            // 
            // lblNombreHistorial
            // 
            lblNombreHistorial.AutoSize = true;
            lblNombreHistorial.Location = new Point(85, 78);
            lblNombreHistorial.Name = "lblNombreHistorial";
            lblNombreHistorial.Size = new Size(50, 20);
            lblNombreHistorial.TabIndex = 4;
            lblNombreHistorial.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 108);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 5;
            label4.Text = "Edad: ";
            // 
            // lblEdadHistorial
            // 
            lblEdadHistorial.AutoSize = true;
            lblEdadHistorial.Location = new Point(68, 108);
            lblEdadHistorial.Name = "lblEdadHistorial";
            lblEdadHistorial.Size = new Size(50, 20);
            lblEdadHistorial.TabIndex = 6;
            lblEdadHistorial.Text = "label5";
            // 
            // lblEspecieHistorial
            // 
            lblEspecieHistorial.AutoSize = true;
            lblEspecieHistorial.Location = new Point(12, 138);
            lblEspecieHistorial.Name = "lblEspecieHistorial";
            lblEspecieHistorial.Size = new Size(66, 20);
            lblEspecieHistorial.TabIndex = 7;
            lblEspecieHistorial.Text = "Especie: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(84, 138);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 8;
            label7.Text = "label7";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 186);
            label8.Name = "label8";
            label8.Size = new Size(131, 20);
            label8.TabIndex = 9;
            label8.Text = "Consultas Medicas";
            // 
            // dataConsultas
            // 
            dataConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataConsultas.Location = new Point(12, 209);
            dataConsultas.Name = "dataConsultas";
            dataConsultas.RowHeadersWidth = 51;
            dataConsultas.Size = new Size(416, 86);
            dataConsultas.TabIndex = 10;
            // 
            // dataRecetas
            // 
            dataRecetas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataRecetas.Location = new Point(12, 338);
            dataRecetas.Name = "dataRecetas";
            dataRecetas.RowHeadersWidth = 51;
            dataRecetas.Size = new Size(416, 80);
            dataRecetas.TabIndex = 11;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 315);
            label9.Name = "label9";
            label9.Size = new Size(158, 20);
            label9.TabIndex = 12;
            label9.Text = "Recetas de la Consulta";
            // 
            // btnPagadoHistorial
            // 
            btnPagadoHistorial.Location = new Point(543, 409);
            btnPagadoHistorial.Name = "btnPagadoHistorial";
            btnPagadoHistorial.Size = new Size(94, 29);
            btnPagadoHistorial.TabIndex = 13;
            btnPagadoHistorial.Text = "Pagado";
            btnPagadoHistorial.UseVisualStyleBackColor = true;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(694, 409);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(94, 29);
            btnRegresar.TabIndex = 14;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // FormHistorial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegresar);
            Controls.Add(btnPagadoHistorial);
            Controls.Add(label9);
            Controls.Add(dataRecetas);
            Controls.Add(dataConsultas);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(lblEspecieHistorial);
            Controls.Add(lblEdadHistorial);
            Controls.Add(label4);
            Controls.Add(lblNombreHistorial);
            Controls.Add(label2);
            Controls.Add(btnBuscarHistorial);
            Controls.Add(label1);
            Controls.Add(comboHistorial);
            Name = "FormHistorial";
            Text = "Historial";
            Load += FormHistorial_Load;
            ((System.ComponentModel.ISupportInitialize)dataConsultas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataRecetas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboHistorial;
        private Label label1;
        private Button btnBuscarHistorial;
        private Label label2;
        private Label lblNombreHistorial;
        private Label label4;
        private Label lblEdadHistorial;
        private Label lblEspecieHistorial;
        private Label label7;
        private Label label8;
        private DataGridView dataConsultas;
        private DataGridView dataRecetas;
        private Label label9;
        private Button btnPagadoHistorial;
        private Button btnRegresar;
    }
}
namespace CalcularNomina1
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNombre = new TextBox();
            txtIdentificacion = new TextBox();
            txtAsignacionDia = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtDiasLaborados = new TextBox();
            btnAlmacenarRegistro = new Button();
            bntCalcularSalario = new Button();
            label6 = new Label();
            txtTotalDevengado = new TextBox();
            btnNuevo = new Button();
            btnSalir = new Button();
            error1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)error1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(319, 9);
            label1.Name = "label1";
            label1.Size = new Size(604, 39);
            label1.TabIndex = 0;
            label1.Text = "Calculo de la Nomina del trabajador ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.InactiveCaption;
            label2.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(296, 105);
            label2.Name = "label2";
            label2.Size = new Size(82, 22);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.InactiveCaption;
            label3.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(296, 174);
            label3.Name = "label3";
            label3.Size = new Size(136, 22);
            label3.TabIndex = 2;
            label3.Text = "Identificación";
            label3.Click += label3_Click;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.Location = new Point(541, 102);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(223, 27);
            txtNombre.TabIndex = 3;
            // 
            // txtIdentificacion
            // 
            txtIdentificacion.BackColor = SystemColors.GradientInactiveCaption;
            txtIdentificacion.Location = new Point(541, 167);
            txtIdentificacion.Name = "txtIdentificacion";
            txtIdentificacion.Size = new Size(223, 27);
            txtIdentificacion.TabIndex = 4;
            // 
            // txtAsignacionDia
            // 
            txtAsignacionDia.BackColor = SystemColors.GradientInactiveCaption;
            txtAsignacionDia.Location = new Point(541, 237);
            txtAsignacionDia.Name = "txtAsignacionDia";
            txtAsignacionDia.Size = new Size(223, 27);
            txtAsignacionDia.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.InactiveCaption;
            label4.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(296, 244);
            label4.Name = "label4";
            label4.Size = new Size(210, 22);
            label4.TabIndex = 6;
            label4.Text = "Asignación Salario Día";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.InactiveCaption;
            label5.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(296, 321);
            label5.Name = "label5";
            label5.Size = new Size(147, 22);
            label5.TabIndex = 7;
            label5.Text = "Días Laborados";
            // 
            // txtDiasLaborados
            // 
            txtDiasLaborados.BackColor = SystemColors.GradientInactiveCaption;
            txtDiasLaborados.Location = new Point(541, 314);
            txtDiasLaborados.Name = "txtDiasLaborados";
            txtDiasLaborados.Size = new Size(223, 27);
            txtDiasLaborados.TabIndex = 8;
            txtDiasLaborados.TextChanged += txtDiasLaborados_TextChanged;
            // 
            // btnAlmacenarRegistro
            // 
            btnAlmacenarRegistro.BackColor = SystemColors.ScrollBar;
            btnAlmacenarRegistro.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlmacenarRegistro.Location = new Point(508, 368);
            btnAlmacenarRegistro.Name = "btnAlmacenarRegistro";
            btnAlmacenarRegistro.Size = new Size(298, 54);
            btnAlmacenarRegistro.TabIndex = 9;
            btnAlmacenarRegistro.Text = "Guardar Registro del Empleado ";
            btnAlmacenarRegistro.UseVisualStyleBackColor = false;
            btnAlmacenarRegistro.Click += btnAlmacenarRegistro_Click;
            // 
            // bntCalcularSalario
            // 
            bntCalcularSalario.BackColor = SystemColors.ScrollBar;
            bntCalcularSalario.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bntCalcularSalario.Location = new Point(551, 449);
            bntCalcularSalario.Name = "bntCalcularSalario";
            bntCalcularSalario.Size = new Size(202, 29);
            bntCalcularSalario.TabIndex = 10;
            bntCalcularSalario.Text = "CalcularSalario";
            bntCalcularSalario.UseVisualStyleBackColor = false;
            bntCalcularSalario.Click += bntCalcularSalario_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.InactiveCaption;
            label6.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(296, 520);
            label6.Name = "label6";
            label6.Size = new Size(219, 22);
            label6.TabIndex = 11;
            label6.Text = "Valor Total Devengado ";
            label6.Click += label6_Click;
            // 
            // txtTotalDevengado
            // 
            txtTotalDevengado.BackColor = SystemColors.GradientInactiveCaption;
            txtTotalDevengado.Location = new Point(551, 513);
            txtTotalDevengado.Name = "txtTotalDevengado";
            txtTotalDevengado.Size = new Size(213, 27);
            txtTotalDevengado.TabIndex = 12;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = SystemColors.ScrollBar;
            btnNuevo.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevo.Location = new Point(508, 565);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(136, 53);
            btnNuevo.TabIndex = 13;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = SystemColors.ScrollBar;
            btnSalir.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(675, 565);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(131, 53);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // error1
            // 
            error1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1122, 636);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevo);
            Controls.Add(txtTotalDevengado);
            Controls.Add(label6);
            Controls.Add(bntCalcularSalario);
            Controls.Add(btnAlmacenarRegistro);
            Controls.Add(txtDiasLaborados);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtAsignacionDia);
            Controls.Add(txtIdentificacion);
            Controls.Add(txtNombre);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Calcular Nomina ";
            ((System.ComponentModel.ISupportInitialize)error1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNombre;
        private TextBox txtIdentificacion;
        private TextBox txtAsignacionDia;
        private Label label4;
        private Label label5;
        private TextBox txtDiasLaborados;
        private Button btnAlmacenarRegistro;
        private Button bntCalcularSalario;
        private Label label6;
        private TextBox txtTotalDevengado;
        private Button btnNuevo;
        private Button btnSalir;
        private ErrorProvider error1;
    }
}

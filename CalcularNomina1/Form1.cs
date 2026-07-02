using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalcularNomina1
{
    public partial class Form1 : Form
    {
        Empleado myEmpleado = new Empleado();
        Nomina myNomina = new Nomina();
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtDiasLaborados_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private TextBox GetTxtAsignacionDia1()
        {
            return txtAsignacionDia;
        }



        private void btnAlmacenarRegistro_Click(object sender, EventArgs e)
        {
            //Validar que se ingrese un  dato
            if (txtNombre.Text == "")
            {
                error1.SetError(txtNombre, "Debe ingresar un nombre");
                txtNombre.Focus();
                return;
            }
            error1.SetError(txtNombre, "");

            //Validar que solopermita ingresar datos numericos 
            decimal asignacionDia;
            if (!decimal.TryParse(txtAsignacionDia.Text, out asignacionDia))
            {
                error1.SetError(txtAsignacionDia, "Debe ingresar un número");
                txtAsignacionDia.Focus();
                return;
            }
            error1.SetError(txtAsignacionDia, "");



            myEmpleado.nombre = txtNombre.Text;
            myEmpleado.Identificacion = txtIdentificacion.Text;
            myEmpleado.AsignacionDia = Convert.ToDecimal(txtAsignacionDia.Text);
            myNomina.DiasLaborados = Convert.ToInt32(txtDiasLaborados.Text);
            MessageBox.Show("Se guardo el registro correctamente");
        }

        private void bntCalcularSalario_Click(object sender, EventArgs e)
        {
            txtTotalDevengado.Text = myNomina.CalcularNomina(Convert.ToInt32(myNomina.DiasLaborados),
               Convert.ToDecimal(myEmpleado.AsignacionDia)).ToString();


        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtIdentificacion.Clear();
            txtAsignacionDia.Clear();
            txtDiasLaborados.Clear();
            txtTotalDevengado.Clear();

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistroEmpleados
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private bool CamposValidos()
        {
            if (txtID.Text == "" ||
                txtNombre.Text == "" ||
                txtApellidos.Text == "" ||
                txtDireccion.Text == "" ||
                txtTelefono.Text == "" ||
                txtEmail.Text == "" ||
                txtCargo.Text == "" ||
                txtSalario.Text == "" ||
                txtFecha.Text == "" ||
                txtGenero.Text == "")
            {
                MessageBox.Show("Todos los campos son obligatorios");
                return false;
            }

            if (!long.TryParse(txtTelefono.Text, out _))
            {
                MessageBox.Show("Teléfono inválido");
                return false;
            }

            if (!decimal.TryParse(txtSalario.Text, out _))
            {
                MessageBox.Show("Salario inválido");
                return false;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Email inválido");
                return false;
            }

            return true;
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblDireccion_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtSalario.Text, out _) && txtSalario.Text != "")
            {
                MessageBox.Show("Salario debe ser numérico");
                txtSalario.Text = "";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Archivo de texto|*.txt";
            open.Title = "Abrir archivo";

            if (open.ShowDialog() == DialogResult.OK)
            {
                btnAbrir.Text = File.ReadAllText(open.FileName);
                MessageBox.Show("Archivo abierto correctamente");
            }
        }


        private void lblGenero_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" ||
        txtApellidos.Text == "" ||
        txtTelefono.Text == "" ||
        txtEmail.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            MessageBox.Show("Datos guardados correctamente");

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

            var r = MessageBox.Show("¿Desea salir de la aplicación?",
                                    "Confirmar salida",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
                this.Close();
        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtTelefono.Text, "^[0-9]*$"))
            {
                MessageBox.Show("Solo se permiten números en Teléfono");
                txtTelefono.Text = "";
            }

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtNombre.Text, "^[a-zA-Z ]*$"))
            {
                MessageBox.Show("Solo letras en Nombre");
                txtNombre.Text = "";
            }
        }

        private void txtApellidos_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtApellidos.Text, "^[a-zA-Z ]*$"))
            {
                MessageBox.Show("Solo letras en Apellido");
                txtApellidos.Text = "";
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (txtEmail.Text.Contains(" "))
            {
                MessageBox.Show("Email no puede tener espacios");
                txtEmail.Text = "";
            }
        }

        private void txtMostrar_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {

        }

    }
}














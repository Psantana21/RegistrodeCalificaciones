using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistrodeCalificaciones
{
    public partial class Form1 : Form
    {

        int estudiantes = 0;
        int aprobados = 0;
        int reprobados = 0;

        double sumaPromedios = 0;
        double promedioMayor = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            bool valido = true;
            double nota1, nota2, nota3;

            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                errorProvider1.SetError(txtMatricula, "Ingrese la matrícula del estudiante");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || 
                !Regex.IsMatch(txtNombre.Text, @"^[\p{L}\p{M}\s]+$"))
            {
                errorProvider1.SetError(txtNombre, "Ingrese el nombre del estudiante");
                valido = false;
            }

            if (!double.TryParse(txtNota1.Text, out nota1) || double.IsNaN(nota1) ||
                nota1 < 0 || nota1 > 100)
            {
                errorProvider1.SetError(txtNota1, "Ingrese una nota válida entre 0 y 100");
                valido = false;
            }

            if (!double.TryParse(txtNota2.Text, out nota2) || double.IsNaN(nota2) ||
                nota2 < 0 || nota2 > 100)
            {
                errorProvider1.SetError(txtNota2, "Ingrese una nota válida entre 0 y 100");
                valido = false;
            }

            if (!double.TryParse(txtNota3.Text, out nota3) || double.IsNaN(nota3) ||
                nota3 < 0 || nota3 > 100)
            {
                errorProvider1.SetError(txtNota3, "Ingrese una nota válida entre 0 y 100");
                valido = false;
            }

            if (!valido)
            {

                MessageBox.Show(
                    "Hay campos inválidos. ",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Calcular promedio
            double promedio = (nota1 + nota2 + nota3) / 3;

            lblPromedio.Text = "Promedio: " + promedio.ToString("F2");

            estudiantes++;
            sumaPromedios += promedio;

            if (promedio >= 70)
            {
                aprobados++;
                lblEstado.Text = "Estado: Aprobado";
            }
            else
            {
                reprobados++;
                lblEstado.Text = "Estado: Reprobado";

                MessageBox.Show(
                    "El estudiante está reprobado.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            if (promedio > promedioMayor)
            {
                promedioMayor = promedio;
            }

            btnRegistrar.Enabled = false;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            lblPromedio.Text = "Promedio: ";
            lblEstado.Text = "Estado: ";
            errorProvider1.Clear();
            btnRegistrar.Enabled = true;
            txtMatricula.Focus();
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (estudiantes == 0)
            {
                MessageBox.Show(
                    "No se han registrado estudiantes.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            double promedioCurso = sumaPromedios / estudiantes;

            string resumen = "Estudiantes: " + estudiantes + "\nAprobados: " + aprobados + 
                             "\nReprobados: " + reprobados + "\nPromedio del curso:" + promedioCurso.ToString("F2") +
                             "\nPromedio mayor:" + promedioMayor.ToString("F2");

            lblResumen.Text = resumen;

            MessageBox.Show(
                resumen,
                "Resumen del curso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
                             
        }
    }

    
}

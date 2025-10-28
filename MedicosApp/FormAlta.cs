using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MedicosApp
{
     public partial class FormAlta : Form
    {
        private List<Medico> _medicos;

        public FormAlta()
        {
            InitializeComponent();
            _medicos = JsonHelper.LeerLista();
            RefrescarGrilla();
            lblRutaArchivo.Text = $"Archivo: {JsonHelper.ObtenerRutaArchivo()}";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones simples
            string dni = txtDni.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string email = txtEmail.Text.Trim();
            string especialidad = comboEspecilidad.Text.Trim();

            if (string.IsNullOrWhiteSpace(dni) ||
                string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellido)||
                string.IsNullOrWhiteSpace(email)||
                string.IsNullOrWhiteSpace(especialidad))
            {
                MessageBox.Show("Complete DNI, Nombre y Apellido.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Evitar duplicados por DNI (opcional)
            if (_medicos.Exists(m => m.Dni == dni))
            {
                var resp = MessageBox.Show("Ya existe un médico con ese DNI. ¿Desea agregarlo igual?", "Duplicado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resp == DialogResult.No) return;
            }

            if (!dni.All(char.IsDigit))
            {
                MessageBox.Show("El DNI debe contener solo números.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!nombre.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)) ||
                !apellido.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                MessageBox.Show("Nombre y Apellido solo deben contener letras.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var medico = new Medico
            {
                Dni = dni,
                Nombre = nombre,
                Apellido = apellido,
                Email = email,
                Especialidad = especialidad
            };

            _medicos.Insert(0, medico);
            _medicos.Add(medico);
            JsonHelper.GuardarLista(_medicos);
            RefrescarGrilla();
            LimpiarEntradas();
                       
        }

        private void RefrescarGrilla()
        {
            dgvMedicos.DataSource = null;
            dgvMedicos.DataSource = _medicos;
            dgvMedicos.AutoResizeColumns();
        }

        private void LimpiarEntradas()
        {
            txtDni.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtEmail.Clear();
            comboEspecilidad.SelectedIndex = -1;
            comboEspecilidad.Text = string.Empty;

            txtDni.Focus();
           
        }

        private void btnAbrirListado_Click(object sender, EventArgs e)
        {
            var listado = new FormListado();
            listado.ShowDialog(this);
            // Al volver, recargo por si se modificó el archivo desde allí
            _medicos = JsonHelper.LeerLista();
            RefrescarGrilla();
        }
    }
}

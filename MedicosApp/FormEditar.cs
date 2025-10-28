using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MedicosApp
{
    public partial class FormEditar : Form
    {
        private List<Medico> _medicos;

        public FormEditar()
        {
            InitializeComponent();
        }

        private void FormEditar_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            _medicos = JsonHelper.LeerLista();  // Lee el JSON
            dgvEditar1.DataSource = null;
            dgvEditar1.DataSource = _medicos;    // Muestra en la grilla
            dgvEditar1.AutoResizeColumns();
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            JsonHelper.GuardarLista(_medicos);  // Guarda todo el contenido modificado
            MessageBox.Show("Cambios guardados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarDatos();  // Recarga por si se actualizó algo
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Confirmación antes de borrar una fila
        private void dgvEditar_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            var resp = MessageBox.Show("¿Seguro que desea eliminar este médico?",
                                       "Confirmar eliminación",
                                       MessageBoxButtons.YesNo,
                                       MessageBoxIcon.Question);
            if (resp == DialogResult.No)
                e.Cancel = true;
        }

        private void dgvEditar1_Click(object sender, EventArgs e)
        {

        }
    }
}

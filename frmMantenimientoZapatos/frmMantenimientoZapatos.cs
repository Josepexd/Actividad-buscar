using Modelos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmMantenimientoZapatos
{
    public partial class frmMantenimientoZapatos : Form
    {
        public frmMantenimientoZapatos()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void frmMantenimientoZapatos_Load(object sender, EventArgs e)
        {
            caragarEspecialidad();
            cargarZapatos();
        }

        private void cargarZapatos()
        {
            //--Pestaña 1-------------------------------------------------------------------------//
            
            dgvProductos1.DataSource = null;
            dgvProductos1.DataSource = Zapato.cargarZapato();

            //--Pestaña 2-------------------------------------------------------------------------//
            
            dtgProductos2.DataSource = null;
            dtgProductos2.DataSource = Zapato.cargarZapato();
        }

        //crear metodo caragar especialidad o categoria

        private void caragarEspecialidad()
        {
            //--Pestaña 1-----------------------------------------------------------------------------//

            cmbCategoria.DataSource = null;
            cmbCategoria.DataSource = Categoria.cargarCategoria();

            //displayMember

            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "Id";
            cmbCategoria.SelectedIndex = -1; // No seleccionar nada por defecto

            //--Pestaña 2-----------------------------------------------------------------------------//

            cmbCategoria2.DataSource = null;
            cmbCategoria2.DataSource = Categoria.cargarCategoria();

            //displayMember

            cmbCategoria2.DisplayMember = "Nombre";
            cmbCategoria2.ValueMember = "Id";
            cmbCategoria2.SelectedIndex = -1; // No seleccionar nada por defecto
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombreZapato.Text))
                {
                    MessageBox.Show("No puede dejar el campo de nombre vacio :(.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPrecio.Text) || !double.TryParse(txtPrecio.Text, out _))
                {
                    MessageBox.Show("No puede dejar el campo de precio vacio y debe colocar numeros mayores a 0.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbCategoria.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar una categoría.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Zapato zapato = new Zapato();
                zapato.Nombre = txtNombreZapato.Text;
                zapato.Precio = double.Parse(txtPrecio.Text);
                zapato.FechaCreacion = dtpFechaRegistro.Value;
                zapato.CategoriaId = Convert.ToInt32(cmbCategoria.SelectedValue);
                zapato.ImagenURL = "";

                zapato.insertarZapato();
                cargarZapatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el zapato: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Zapato zapatoEliminar = new Zapato();
            int id = int.Parse(dgvProductos1.CurrentRow.Cells[0].Value.ToString());
            string registroEliminar = dgvProductos1.CurrentRow.Cells[1].Value.ToString();

            DialogResult respuesta = MessageBox.Show($"¿Estás seguro de eliminar el registro: {registroEliminar}?", "Confirmación de Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                if (zapatoEliminar.eliminarZapato(id))
                {
                    MessageBox.Show("Registro eliminado exitosamente.", "Eliminación Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarZapatos();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Zapato zapato = new Zapato();
            zapato.Nombre = txtNombreZapato2.Text;
            zapato.Precio = double.Parse(txtPrecio2.Text);
            zapato.FechaCreacion = dtpFechaRegistro2.Value;
            zapato.CategoriaId = Convert.ToInt32(cmbCategoria2.SelectedValue);
            //Faltaba meter la imagen , en este caso debe estar vacia porque no esta completa esta parte
            zapato.ImagenURL = "";
            zapato.IdZapato = int.Parse(dtgProductos2.CurrentRow.Cells[0].Value.ToString());
            if (zapato.actualizarZapato() == true)
            {
                MessageBox.Show("Registro Actualizado exitosamente.", "Actualizacion Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarZapatos();
            }
            else
            {
                MessageBox.Show("Error al Actualizar el registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }






        }

        private void cmbCategoria2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPrecio2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombreZapato2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpFechaRegistro2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtgProductos2_DoubleClick(object sender, EventArgs e)
        {
            txtNombreZapato2.Text = dtgProductos2.CurrentRow.Cells[1].Value.ToString();
            txtPrecio2.Text = dtgProductos2.CurrentRow.Cells[2].Value.ToString();
            //dtpFechaRegistro2.Value = DateTime.Parse(dtgProductos2.CurrentRow.Cells[3].Value.ToString());
           
        }

        private void dtgProductos2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dtgProductos2.DataSource = null;
                dtgProductos2.DataSource = Zapato.Buscar(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar el zapato: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dtgProductos2.DataSource = null;
                dtgProductos2.DataSource = Zapato.Buscar(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar el zapato: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

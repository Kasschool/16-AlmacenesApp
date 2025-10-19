using Entidades;
using LogicaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlmacenesApp
{
	public partial class FrmUsuarios : Form
	{
		UsuarioManejador _usuariomanejador;
		public static Usuario usuario = new Usuario
		{
			Id = 0,
			NombreUsuario = "",
			Clave = "",
			Email = ""
		};
		public FrmUsuarios()
		{
			InitializeComponent();
			_usuariomanejador = new UsuarioManejador();
		}


		private void BtnCancelar_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void BtnAgregar_Click_1(object sender, EventArgs e)
		{
			Usuario nuevoUsuario = new Usuario
			{
				Id = 0,
				NombreUsuario = "",
				Clave = "",
				Email = ""
			};


			FrmDatosUsuarios fdu = new FrmDatosUsuarios(nuevoUsuario);
			fdu.ShowDialog();
		}

		private void BtnCancelar_Click_1(object sender, EventArgs e)
		{
			Close();
		}


		private void FrmUsuarios_Load(object sender, EventArgs e)
		{

		}

		private void Busc_Click(object sender, EventArgs e)
		{
			string criterioBusqueda = TxtBuscar.Text.Trim();

			if (string.IsNullOrWhiteSpace(criterioBusqueda))
			{
				MessageBox.Show("Ingrese el nombre a buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				DataSet dsResultado = _usuariomanejador.Buscar(criterioBusqueda);
				if (dsResultado != null && dsResultado.Tables.Count > 0)
				{
				DtgDatos.DataSource = dsResultado.Tables[0];
					DtgDatos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
				}
				else
				{
					DtgDatos.DataSource = null;
					MessageBox.Show("No se encontraron usuarios.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ocurrió un error al buscar usuarios: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void BtnEliminar_Click(object sender, EventArgs e)
		{
			if (DtgDatos.SelectedRows.Count == 0)
			{
				MessageBox.Show("Seleccione un usuario para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			int idUsuario = Convert.ToInt32(DtgDatos.SelectedRows[0].Cells["Id"].Value);
			string nombreUsuario = DtgDatos.SelectedRows[0].Cells["NombreUsuario"].Value.ToString();

			DialogResult confirmacion = MessageBox.Show(
				$"¿Está seguro de eliminar al usuario '{nombreUsuario}'?",
				"Confirmar eliminación",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question
			);

			if (confirmacion == DialogResult.Yes)
			{
				try
				{
					bool eliminado = _usuariomanejador.Eliminar(idUsuario);

					if (eliminado)
					{
						MessageBox.Show("Usuario eliminado .", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
					else
					{
						MessageBox.Show("No se pudo eliminar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
					}
				catch (Exception ex)
				{
					MessageBox.Show($"Error al eliminar usuario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
	
	}
}

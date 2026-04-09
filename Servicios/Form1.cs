using BaseWinformsDI.DTO;
using BaseWinformsDI.Servicios;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaseWinformsDI
{
    public partial class Form1 : Form
    {
        private readonly CategoriaServicio _servicio;

        public Form1(CategoriaServicio servicio)
        {
            InitializeComponent();
            _servicio = servicio;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await CargarCategorias();
        }

        private async Task CargarCategorias()
        {
            try
            {
                var lista = await _servicio.ObtenerCategoriasOrdenadasAsync();
                dataGridView1.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

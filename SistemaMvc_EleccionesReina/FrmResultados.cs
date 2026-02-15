using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SistemaEleccionReina.Datos;

namespace SistemaMvc_EleccionesReina
{
    public partial class FrmResultados : Form
    {
        public FrmResultados()
        {
            InitializeComponent();
            this.Load += FrmResultados_Load;

        }

        private void FrmResultados_Load(object sender, EventArgs e)
        {
            VotoRepositorio repo = new VotoRepositorio();
            var resultados = repo.ObtenerResultadosReina();

            dgvResultados.DataSource = resultados;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

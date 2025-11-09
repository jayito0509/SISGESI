using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prueba2
{
    public partial class frmReportePrueba : Form
    {
        public frmReportePrueba()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            try
            {
                ReportDocument reporte = new ReportDocument();
                // 🔹 Carga el archivo del reporte (.rpt)
                string ruta = Application.StartupPath + @"\rptPrueba.rpt";
                if (!System.IO.File.Exists(ruta))
                {
                    MessageBox.Show("No se encontró el archivo del reporte: " +
                   ruta);
                    return;
                }
                reporte.Load(ruta);            
                crystalReportViewer1.ReportSource = reporte;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar el reporte: " + ex.Message);
            }
        }
    }
}

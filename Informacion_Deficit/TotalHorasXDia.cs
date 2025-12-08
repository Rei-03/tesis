using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using OfficeOpenXml;

namespace Informacion_Deficit
{
    public partial class TotalHorasXDia : Form
    {
        public TotalHorasXDia()
        {
            InitializeComponent();
        }

        private void TotalHorasXDia_Load(object sender, EventArgs e)
        {
            try
            {
                // Configurar fechas por defecto (últimos 30 días)
                dtDesde.Value = DateTime.Now.AddDays(-30);
                dtHasta.Value = DateTime.Now;

                // Cargar y calcular datos
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos()
        {
            try
            {
                // Crear DataTable para almacenar los resultados
                DataTable dtResultados = new DataTable();
                dtResultados.Columns.Add("Fecha", typeof(DateTime));
                dtResultados.Columns.Add("Total_Horas_Afectacion", typeof(double));
                dtResultados.Columns.Add("Circuitos_Afectados", typeof(int));

                // Obtener datos de afectaciones en el rango de fechas
                this.ap_lisApagonCFGTableAdapter.Fill(this.sIGEREDataSet.ap_lisApagonCFG, "CFG", dtHasta.Value);

                // Filtrar por rango de fechas y calcular horas por día
                var datosAgrupados = this.sIGEREDataSet.ap_lisApagonCFG.AsEnumerable()
                    .Where(row => row.Field<DateTime>("FechaRetiro") >= dtDesde.Value.Date &&
                                 row.Field<DateTime>("FechaRetiro") <= dtHasta.Value.Date)
                    .GroupBy(row => row.Field<DateTime>("FechaRetiro").Date)
                    .Select(g => new
                    {
                        Fecha = g.Key,
                        TotalHoras = g.Sum(row =>
                        {
                            DateTime fechaRetiro = row.Field<DateTime>("FechaRetiro");
                            DateTime fechaCierre = row.Field<DateTime>("FechaCierre");
                            TimeSpan duracion = fechaCierre - fechaRetiro;
                            return duracion.TotalHours;
                        }),
                        CircuitosAfectados = g.Count()
                    })
                    .OrderBy(x => x.Fecha);

                // Llenar el DataTable con los resultados
                foreach (var item in datosAgrupados)
                {
                    dtResultados.Rows.Add(item.Fecha, Math.Round(item.TotalHoras, 2), item.CircuitosAfectados);
                }

                // Mostrar en el DataGridView
                dataGridView1.DataSource = dtResultados;

                // Configurar columnas
                dataGridView1.Columns["Fecha"].HeaderText = "Fecha";
                dataGridView1.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView1.Columns["Total_Horas_Afectacion"].HeaderText = "Total Horas Afectación";
                dataGridView1.Columns["Circuitos_Afectados"].HeaderText = "Circuitos Afectados";

                // Autoajustar columnas
                dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

                // Calcular totales
                double totalHoras = datosAgrupados.Sum(x => x.TotalHoras);
                int totalCircuitos = datosAgrupados.Sum(x => x.CircuitosAfectados);
                int totalDias = datosAgrupados.Count();

                lblTotales.Text = string.Format("Total: {0} días, {1} horas, {2} circuitos afectados", totalDias, Math.Round(totalHoras, 2), totalCircuitos);

                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void exportarAExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog fichero = new SaveFileDialog();
            fichero.Filter = "XLSX files (*.xlsx)|*.xlsx";
            if (fichero.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (ExcelPackage excel = new ExcelPackage())
                    {
                        ExcelWorksheet worksheet = excel.Workbook.Worksheets.Add("Total Horas x Dia");

                        // Agregar título
                        worksheet.Cells[1, 1].Value = "REPORTE: TOTAL HORAS POR DÍA";
                        worksheet.Cells[1, 1].Style.Font.Bold = true;
                        worksheet.Cells[1, 1].Style.Font.Size = 14;

                        // Agregar período
                        worksheet.Cells[2, 1].Value = string.Format("Período: {0} - {1}", dtDesde.Value.ToShortDateString(), dtHasta.Value.ToShortDateString());
                        worksheet.Cells[2, 1].Style.Font.Bold = true;

                        // Agregar totales
                        worksheet.Cells[3, 1].Value = lblTotales.Text;
                        worksheet.Cells[3, 1].Style.Font.Bold = true;

                        // Agregar encabezados
                        int startRow = 5;
                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        {
                            worksheet.Cells[startRow, i + 1].Value = dataGridView1.Columns[i].HeaderText;
                            worksheet.Cells[startRow, i + 1].Style.Font.Bold = true;
                            worksheet.Cells[startRow, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            worksheet.Cells[startRow, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                        }

                        // Agregar datos
                        for (int i = 0; i < dataGridView1.Rows.Count; i++)
                        {
                            for (int j = 0; j < dataGridView1.Columns.Count; j++)
                            {
                                worksheet.Cells[i + startRow + 1, j + 1].Value = dataGridView1.Rows[i].Cells[j].Value;
                            }
                        }

                        // Autoajustar columnas
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        // Guardar archivo
                        FileInfo excelFile = new FileInfo(fichero.FileName);
                        excel.SaveAs(excelFile);

                        MessageBox.Show("Guardado exitoso", "Exportación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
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
    public partial class AperturasRangoHorarios : Form
    {
        Subro.Controls.DataGridViewGrouper listCircuitos = new Subro.Controls.DataGridViewGrouper();
        public AperturasRangoHorarios()
        {
            InitializeComponent();
        }

        private void AperturasRangoHorarios_Load(object sender, EventArgs e)
        {
            try
            {
                TimeSpan hi, hf;
                dtDesde.Value = DateTime.Now.AddDays(-7);
                dtHoraI.Value = new DateTime(1999, 1, 1, 0, 0, 0);
                dtHoraF.Value = new DateTime(1999, 1, 1, 6, 0, 0);
                hi = new TimeSpan(dtHoraI.Value.Hour, dtHoraI.Value.Minute, dtHoraI.Value.Second);
                hf = new TimeSpan(dtHoraF.Value.Hour, dtHoraF.Value.Minute, dtHoraF.Value.Second);
                this.ap_apertxRangoHorarioTableAdapter.Fill(this.sIGEREDataSet.ap_apertxRangoHorario, hi, hf, dtDesde.Value);

                // Verificar si hay datos válidos para agrupar
                bool hasValidData = false;
                foreach (DataRow row in this.sIGEREDataSet.ap_apertxRangoHorario.Rows)
                {
                    if (row["CircuitoP"] != DBNull.Value && !string.IsNullOrEmpty(row["CircuitoP"].ToString()))
                    {
                        hasValidData = true;
                        break;
                    }
                }

                dataGridView1.DataSource = this.sIGEREDataSet.ap_apertxRangoHorario;

                listCircuitos = new Subro.Controls.DataGridViewGrouper(dataGridView1);
                listCircuitos.RemoveGrouping();

                if (hasValidData)
                {
                    listCircuitos.SetGroupOn("CircuitoP");
                }
                listCircuitos.Options.ShowGroupName = false;
                listCircuitos.Options.GroupSortOrder = System.Windows.Forms.SortOrder.None;
                listCircuitos.CollapseAll();
                dataGridView1.Columns[2].Visible = false;

                dataGridView1.RowHeadersVisible = false;
                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos de aperturas: " + ex.Message, "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                TimeSpan hi, hf;
                hi = new TimeSpan(dtHoraI.Value.Hour, dtHoraI.Value.Minute, dtHoraI.Value.Second);
                hf = new TimeSpan(dtHoraF.Value.Hour, dtHoraF.Value.Minute, dtHoraF.Value.Second);
                this.ap_apertxRangoHorarioTableAdapter.Fill(this.sIGEREDataSet.ap_apertxRangoHorario, hi, hf, dtDesde.Value);

                // Verificar si hay datos válidos para agrupar
                bool hasValidData = false;
                foreach (DataRow row in this.sIGEREDataSet.ap_apertxRangoHorario.Rows)
                {
                    if (row["CircuitoP"] != DBNull.Value && !string.IsNullOrEmpty(row["CircuitoP"].ToString()))
                    {
                        hasValidData = true;
                        break;
                    }
                }

                dataGridView1.DataSource = this.sIGEREDataSet.ap_apertxRangoHorario;

                listCircuitos = new Subro.Controls.DataGridViewGrouper(dataGridView1);
                listCircuitos.RemoveGrouping();

                if (hasValidData)
                {
                    listCircuitos.SetGroupOn("CircuitoP");
                }
                listCircuitos.Options.ShowGroupName = false;
                listCircuitos.Options.GroupSortOrder = System.Windows.Forms.SortOrder.None;
                listCircuitos.CollapseAll();
                dataGridView1.Columns[2].Visible = false;

                dataGridView1.RowHeadersVisible = false;
                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                        ExcelWorksheet worksheet = excel.Workbook.Worksheets.Add("Aperturas");

                        // Agregar encabezados
                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        {
                            worksheet.Cells[1, i + 1].Value = dataGridView1.Columns[i].HeaderText;
                        }

                        // Agregar datos
                        for (int i = 0; i < dataGridView1.Rows.Count; i++)
                        {
                            for (int j = 0; j < dataGridView1.Columns.Count; j++)
                            {
                                worksheet.Cells[i + 2, j + 1].Value = dataGridView1.Rows[i].Cells[j].Value;
                            }
                        }

                        // Autoajustar columnas
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        // Guardar archivo
                        FileInfo excelFile = new FileInfo(fichero.FileName);
                        excel.SaveAs(excelFile);

                        MessageBox.Show("Guardado exitoso");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el archivo: " + ex.Message);
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                listCircuitos.ExpandAll();
            }
            else
            {
                listCircuitos.CollapseAll();
            }
        }
    }
}

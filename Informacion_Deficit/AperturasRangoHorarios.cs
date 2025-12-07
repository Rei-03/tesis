using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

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
            TimeSpan hi, hf;
            dtDesde.Value = DateTime.Now.AddDays(-7);
            dtHoraI.Value = new DateTime(1999, 1, 1, 0, 0, 0);
            dtHoraF.Value = new DateTime(1999, 1, 1, 6, 0, 0);
            hi = new TimeSpan(dtHoraI.Value.Hour, dtHoraI.Value.Minute, dtHoraI.Value.Second);
            hf = new TimeSpan(dtHoraF.Value.Hour, dtHoraF.Value.Minute, dtHoraF.Value.Second);
            this.ap_apertxRangoHorarioTableAdapter.Fill(this.sIGEREDataSet.ap_apertxRangoHorario, hi, hf, dtDesde.Value);

            listCircuitos = new Subro.Controls.DataGridViewGrouper(dataGridView1);
            listCircuitos.RemoveGrouping();
            listCircuitos.SetGroupOn("CircuitoP");
            listCircuitos.Options.ShowGroupName = false;
            listCircuitos.Options.GroupSortOrder = System.Windows.Forms.SortOrder.None;
            listCircuitos.CollapseAll();
            dataGridView1.Columns[2].Visible = false;

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.ClearSelection();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TimeSpan hi, hf;
            hi = new TimeSpan(dtHoraI.Value.Hour, dtHoraI.Value.Minute, dtHoraI.Value.Second);
            hf = new TimeSpan(dtHoraF.Value.Hour, dtHoraF.Value.Minute, dtHoraF.Value.Second);
            this.ap_apertxRangoHorarioTableAdapter.Fill(this.sIGEREDataSet.ap_apertxRangoHorario, hi, hf, dtDesde.Value);

            listCircuitos = new Subro.Controls.DataGridViewGrouper(dataGridView1);
            listCircuitos.RemoveGrouping();
            listCircuitos.SetGroupOn("CircuitoP");
            listCircuitos.Options.ShowGroupName = false;
            listCircuitos.Options.GroupSortOrder = System.Windows.Forms.SortOrder.None;
            listCircuitos.CollapseAll();
            dataGridView1.Columns[2].Visible = false;

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.ClearSelection();
        }

        private void exportarAExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog fichero = new SaveFileDialog();
            fichero.Filter = "XLS files (*.xls)|*.xls|" + "XLSX files (*.xlsx, *.xlsm, *.xltx, *.xltm)|*.xlsx;*.xlsm;*.xltx;*.xltm";
            if (fichero.ShowDialog() == DialogResult.OK)
            {
                Microsoft.Office.Interop.Excel.Application aplicacion;
                Microsoft.Office.Interop.Excel.Workbook libros_trabajo;
                Microsoft.Office.Interop.Excel.Worksheet hoja_trabajo;
                aplicacion = new Microsoft.Office.Interop.Excel.Application();
                libros_trabajo = aplicacion.Workbooks.Add();
                hoja_trabajo =
                    (Microsoft.Office.Interop.Excel.Worksheet)libros_trabajo.Worksheets.get_Item(1);

                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    hoja_trabajo.Cells[1, i + 1] = dataGridView1.Columns[i].HeaderText;
                }
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        hoja_trabajo.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value;
                    }
                }

                libros_trabajo.SaveAs(fichero.FileName,
                   Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal);
                libros_trabajo.Close(true);
                aplicacion.Quit();
                MessageBox.Show("Guardado exitoso");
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

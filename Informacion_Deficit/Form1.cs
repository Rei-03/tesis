using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml;

namespace Informacion_Deficit
{
    public partial class Form1 : Form
    {
        double mwAseg = 0;
        double mwAf = 0;
        double deficit = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private bool ValidarConexiones()
        {
            int intentos = 3;
            for (int i = 0; i < intentos; i++)
            {
                try
                {
                    using (System.Data.SqlClient.SqlConnection connSIGERE = new System.Data.SqlClient.SqlConnection(Properties.Settings.Default.SIGEREConnectionString))
                    {
                        connSIGERE.Open();
                        connSIGERE.Close();
                    }

                    using (System.Data.SqlClient.SqlConnection connPSFV = new System.Data.SqlClient.SqlConnection(Properties.Settings.Default.PSFVConnectionString))
                    {
                        connPSFV.Open();
                        connPSFV.Close();
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    if (i == intentos - 1)
                    {
                        MessageBox.Show("Error al validar conexiones después de " + intentos + " intentos: " + ex.Message, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                    else
                    {
                        System.Threading.Thread.Sleep(1000); // Esperar 1 segundo antes de reintentar
                    }
                }
            }
            return false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Validar disponibilidad de bases de datos
            if (!ValidarConexiones())
            {
                MessageBox.Show("No se pudo conectar a las bases de datos. La aplicación se cerrará.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            try
            {
                // Carga de datos comentada para pruebas sin bases de datos
                // TODO: This line of code loads data into the 'pSFVDataSet.ap_Aseguramientos' table. You can move, or remove it, as needed.
                // actualizar();

                // this.ap_lisApagonCFGTableAdapter.Fill(this.sIGEREDataSet.ap_lisApagonCFG, "CFG", DateTime.Now);

                // Cargar MSW_Aseguramientos de SIGERE
                // using (System.Data.SqlClient.SqlConnection connSIGERE = new System.Data.SqlClient.SqlConnection(Properties.Settings.Default.SIGEREConnectionString))
                // {
                //     connSIGERE.Open();
                //     System.Data.SqlClient.SqlCommand cmdMSW = new System.Data.SqlClient.SqlCommand("SELECT * FROM MSW_Aseguramientos", connSIGERE);
                //     System.Data.SqlClient.SqlDataAdapter daMSW = new System.Data.SqlClient.SqlDataAdapter(cmdMSW);
                //     daMSW.Fill(this.sIGEREDataSet, "MSW_Aseguramientos");
                // }

                // Cargar ap_curvas de SIGERE
                // using (System.Data.SqlClient.SqlConnection connSIGERE2 = new System.Data.SqlClient.SqlConnection(Properties.Settings.Default.SIGEREConnectionString))
                // {
                //     connSIGERE2.Open();
                //     System.Data.SqlClient.SqlCommand cmdCurvas = new System.Data.SqlClient.SqlCommand("SELECT * FROM ap_curvas", connSIGERE2);
                //     System.Data.SqlClient.SqlDataAdapter daCurvas = new System.Data.SqlClient.SqlDataAdapter(cmdCurvas);
                //     daCurvas.Fill(this.sIGEREDataSet, "ap_curvas");
                // }

                // this.ap_ProxAperturasTableAdapter1.Fill(this.pSFVDataSet.ap_ProxAperturas);

                // calculoMW(this.pSFVDataSet.ap_Aseguramientos, this.sIGEREDataSet.ap_lisApagonCFG);

                // Cargar datos reales de las bases de datos
                this.ap_lisApagonCFGTableAdapter.Fill(this.sIGEREDataSet.ap_lisApagonCFG, "CFG", DateTime.Now);
                this.ap_ProxAperturasTableAdapter1.Fill(this.pSFVDataSet.ap_ProxAperturas);
                this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, DateTime.Now);

                calculoMW(this.pSFVDataSet.ap_Aseguramientos, this.sIGEREDataSet.ap_lisApagonCFG);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void calculoMW(PSFVDataSet.ap_AseguramientosDataTable ap_Aseguramientos, SIGEREDataSet.ap_lisApagonCFGDataTable ap_lisApagonCFG)
        {
            double mwAf = 0;
            mwAseg = 0;
            int countAs = ap_Aseguramientos.Rows.Count;
            int countAf = ap_lisApagonCFG.Rows.Count;
            for (int i = 0; i < countAf; i++)
            {
                mwAf += Double.Parse(ap_lisApagonCFG.Rows[i][5].ToString());
            }

            lMWAfectados.Text = "MW Afectados: " + mwAf;

            DataRow dr;
            int count = this.pSFVDataSet.ap_Aseguramientos.Count;
            for (int i = 0; i < count; i++)
            {
                dr = this.pSFVDataSet.ap_Aseguramientos[i];
                mwAseg += Double.Parse(dr[5].ToString());
            }
            lAseguramientos.Text = "MW Asegurados: " + mwAseg;

            deficit = mwAf - mwAseg;
            lTotal.Text = "Total MW (Afectados + Asegurados): " + (mwAf + mwAseg) + " | Déficit: " + deficit + " MW";
        }

        private void insertarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exportarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel Files|*.xlsx";
                    sfd.Title = "Exportar órdenes a Excel";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        using (ExcelPackage package = new ExcelPackage())
                        {
                            ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Ordenes");

                            // Headers
                            worksheet.Cells[1, 1].Value = "ID Circuito";
                            worksheet.Cells[1, 2].Value = "Circuito";
                            worksheet.Cells[1, 3].Value = "MW";
                            worksheet.Cells[1, 4].Value = "Bloque";

                            // Data
                            int row = 2;
                            foreach (DataRow dr in this.pSFVDataSet.ap_ProxAperturas.Rows)
                            {
                                worksheet.Cells[row, 1].Value = dr["id_Circuito"];
                                worksheet.Cells[row, 2].Value = dr["Circiuto"];
                                worksheet.Cells[row, 3].Value = dr["MW Hora Actual"];
                                worksheet.Cells[row, 4].Value = dr["Bloque"];
                                row++;
                            }

                            package.SaveAs(new System.IO.FileInfo(sfd.FileName));
                            MessageBox.Show("Exportado exitosamente a " + sfd.FileName, "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void proximasAperturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InsertProxAperturas pa = new InsertProxAperturas();
            pa.ShowDialog();
            this.ap_ProxAperturasTableAdapter1.Fill(this.pSFVDataSet.ap_ProxAperturas);
        }

        private void fillByToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.ap_ProxAperturasTableAdapter1.FillBy(this.pSFVDataSet.ap_ProxAperturas);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void fillBy1ToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.ap_ProxAperturasTableAdapter1.FillBy1(this.pSFVDataSet.ap_ProxAperturas);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void advancedDataGridView1_FilterStringChanged(object sender, EventArgs e)
        {
            this.aplisApagonCFGBindingSource.Filter = advancedDataGridView1.FilterString;
        }

        private void advancedDataGridView1_SortStringChanged(object sender, EventArgs e)
        {
            this.aplisApagonCFGBindingSource.Sort = advancedDataGridView1.SortString;
        }

        private void bActualizar_Click(object sender, EventArgs e)
        {
            this.ap_ProxAperturasTableAdapter1.Fill(this.pSFVDataSet.ap_ProxAperturas);
            int counter = this.pSFVDataSet.ap_ProxAperturas.Rows.Count;
            double mw1 = 0, mw2 = 0;
            for (int i = 0; i < counter; i++)
            {
                if (this.pSFVDataSet.ap_ProxAperturas.Rows[i][3].ToString().Equals("1"))
                {
                    mw1 += Double.Parse(this.pSFVDataSet.ap_ProxAperturas.Rows[i][2].ToString());
                }
                else
                {
                    mw2 += Double.Parse(this.pSFVDataSet.ap_ProxAperturas.Rows[i][2].ToString());
                }
            }
            lBloq1.Text = "Bloque 1: " + mw1 + " MW";
            lBloq2.Text = "Bloque 2: " + mw2 + " MW";
        }

        private void bBloque1_Click(object sender, EventArgs e)
        {
            this.ap_ProxAperturasTableAdapter1.DeleteQuery(1);
            this.ap_ProxAperturasTableAdapter1.Fill(this.pSFVDataSet.ap_ProxAperturas);
            int counter = this.pSFVDataSet.ap_ProxAperturas.Rows.Count;
            double mw1 = 0, mw2 = 0;
            for (int i = 0; i < counter; i++)
            {
                if (this.pSFVDataSet.ap_ProxAperturas.Rows[i][3].ToString().Equals("1"))
                {
                    mw1 += Double.Parse(this.pSFVDataSet.ap_ProxAperturas.Rows[i][2].ToString());
                }
                else
                {
                    mw2 += Double.Parse(this.pSFVDataSet.ap_ProxAperturas.Rows[i][2].ToString());
                }
            }
            lBloq1.Text = "Bloque 1: " + mw1 + " MW";
            lBloq2.Text = "Bloque 2: " + mw2 + " MW";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.ap_ProxAperturasTableAdapter1.DeleteQuery(2);
            this.ap_ProxAperturasTableAdapter1.Fill(this.pSFVDataSet.ap_ProxAperturas);
            int counter = this.pSFVDataSet.ap_ProxAperturas.Rows.Count;
            double mw1 = 0, mw2 = 0;
            for (int i = 0; i < counter; i++)
            {
                if (this.pSFVDataSet.ap_ProxAperturas.Rows[i][3].ToString().Equals("1"))
                {
                    mw1 += Double.Parse(this.pSFVDataSet.ap_ProxAperturas.Rows[i][2].ToString());
                }
                else
                {
                    mw2 += Double.Parse(this.pSFVDataSet.ap_ProxAperturas.Rows[i][2].ToString());
                }
            }
            lBloq1.Text = "Bloque 1: " + mw1 + " MW";
            lBloq2.Text = "Bloque 2: " + mw2 + " MW";
        }

        private void aperturasEnRangoDeHorariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AperturasRangoHorarios arh = new AperturasRangoHorarios();
            arh.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            actualizar();
            this.ap_lisApagonCFGTableAdapter.Fill(this.sIGEREDataSet.ap_lisApagonCFG, "CFG", dtFecha.Value);
            calculoMW(this.pSFVDataSet.ap_Aseguramientos, this.sIGEREDataSet.ap_lisApagonCFG);

            // Mostrar resumen de datos cargados
            string mensaje = "Datos actualizados para " + dtFecha.Value.ToShortDateString() + ":\n";
            mensaje += "• Afectaciones: " + this.sIGEREDataSet.ap_lisApagonCFG.Rows.Count + " registros\n";
            mensaje += "• Aseguramientos: " + this.pSFVDataSet.ap_Aseguramientos.Rows.Count + " registros";

            if (this.pSFVDataSet.ap_Aseguramientos.Rows.Count == 0)
            {
                mensaje += "\n\nNota: No hay aseguramientos configurados para esta fecha.";
            }

            MessageBox.Show(mensaje, "Actualización completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void actualizar()
        {
            try
            {
                DataRow dr;
                Decimal mw = 0;
                this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, DateTime.Now);
                int count = this.pSFVDataSet.ap_Aseguramientos.Count;
                for (int i = 0; i < count; i++)
                {
                    dr = this.pSFVDataSet.ap_Aseguramientos.Rows[i];
                    this.ap_mwxHoraTableAdapter1.Fill(this.pSFVDataSet.ap_mwxHora, Int16.Parse(dr[0].ToString()), DateTime.Now);
                    if (this.pSFVDataSet.ap_mwxHora.Rows.Count > 0)
                    {
                        mw = Decimal.Parse(this.pSFVDataSet.ap_mwxHora.Rows[0]["mw"].ToString());
                        // Usar Update en lugar de UpdateQuery para evitar duplicados
                        // Los parámetros parecen estar mal ordenados, corregir la lógica
                        try
                        {
                            // Intentar actualizar el registro existente
                            this.ap_AseguramientosTableAdapter.UpdateQuery(
                                DateTime.Parse(dr[2].ToString()), // fecha_inicio
                                DateTime.Parse(dr[3].ToString()), // fecha_fin
                                dr[4].ToString(), // descripcion
                                mw, // mw_actualizado
                                dr[6].ToString(), // observaciones
                                dr[1].ToString(), // id_circuito
                                DateTime.Parse(dr[2].ToString()) // fecha_original
                            );
                        }
                        catch (Exception updateEx)
                        {
                            // Si falla el update, intentar insertar (pero esto no debería pasar)
                            MessageBox.Show("Error al actualizar aseguramiento para circuito " + dr[1].ToString() + ": " + updateEx.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, DateTime.Now);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en actualizar(): " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void aseguramientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Aseguramientos aseg = new Aseguramientos("Insertar");
            aseg.ShowDialog(); // Cambiar a ShowDialog para esperar que se cierre
            this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, DateTime.Now);
        }

        private void aseguramientosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Aseguramientos aseg = new Aseguramientos("Modificar");
            aseg.ShowDialog();
            this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, DateTime.Now);
        }

        private void aseguramientosToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Aseguramientos aseg = new Aseguramientos("Eliminar");
            aseg.ShowDialog();
            this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, DateTime.Now);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dtFecha.Value = DateTime.Now;
        }

        private void totalHorasXDiaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                TotalHorasXDia thd = new TotalHorasXDia();
                thd.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir Total Horas x Dia: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

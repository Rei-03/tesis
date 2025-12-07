using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Informacion_Deficit
{
    public partial class Form1 : Form
    {
        double mwAseg = 0;
        double mwAf = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'pSFVDataSet.ap_Aseguramientos' table. You can move, or remove it, as needed.
            actualizar();

            this.ap_lisApagonCFGTableAdapter.Fill(this.sIGEREDataSet.ap_lisApagonCFG, "CFG", DateTime.Now);

            this.ap_ProxAperturasTableAdapter1.Fill(this.pSFVDataSet.ap_ProxAperturas);

            calculoMW(this.pSFVDataSet.ap_Aseguramientos, this.sIGEREDataSet.ap_lisApagonCFG);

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

            lTotal.Text = "Total MW (Afectados + Asegurados): " + (mwAf + mwAseg);
        }

        private void insertarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void proximasAperturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InsertProxAperturas pa = new InsertProxAperturas();
            pa.Show();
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
            arh.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            actualizar();
            this.ap_lisApagonCFGTableAdapter.Fill(this.sIGEREDataSet.ap_lisApagonCFG, "CFG", dtFecha.Value);
            calculoMW(this.pSFVDataSet.ap_Aseguramientos, this.sIGEREDataSet.ap_lisApagonCFG);
        }

        private void actualizar()
        {
            DataRow dr;
            Decimal mw = 0;
            this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, dtFecha.Value);
            int count = this.pSFVDataSet.ap_Aseguramientos.Count;
            for (int i = 0; i < count; i++)
            {
                dr = this.pSFVDataSet.ap_Aseguramientos.Rows[i];
                this.ap_mwxHoraTableAdapter1.Fill(this.pSFVDataSet.ap_mwxHora, Int16.Parse(dr[0].ToString()), dtFecha.Value);
                mw = Decimal.Parse(this.pSFVDataSet.ap_mwxHora.Rows[0]["mw"].ToString());
                this.ap_AseguramientosTableAdapter.UpdateQuery(DateTime.Parse(dr[2].ToString()), DateTime.Parse(dr[3].ToString()), dr[4].ToString(), mw, dr[6].ToString(), dr[1].ToString(), DateTime.Parse(dr[2].ToString()));
            }
            this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, dtFecha.Value);
        }

        private void aseguramientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Aseguramientos aseg = new Aseguramientos("Insertar");
            aseg.Show();
            this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, dtFecha.Value);
        }

        private void aseguramientosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Aseguramientos aseg = new Aseguramientos("Modificar");
            aseg.Show();
            this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, dtFecha.Value);
        }

        private void aseguramientosToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Aseguramientos aseg = new Aseguramientos("Eliminar");
            aseg.Show();
            this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, dtFecha.Value);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dtFecha.Value = DateTime.Now;
        }
    }
}

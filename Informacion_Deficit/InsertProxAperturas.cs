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
    public partial class InsertProxAperturas : Form
    {
        DataGridViewRow dgvr;
        List<string[]> ctos = new List<string[]>();
        public InsertProxAperturas()
        {
            InitializeComponent();
        }

        private void InsertProxAperturas_Load(object sender, EventArgs e)
        {
            this.ap_lisCircuitosApagablesCFGTableAdapter.Fill(this.sIGEREDataSet.ap_lisCircuitosApagablesCFG, "CFG", DateTime.Now, 0, 0, false);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DataRowView dr;
            string[] param = new string[] { "", "", "", "" };
            string[] split = lMW1.Text.Split(':');
            double mw = Double.Parse(split[1]);
            string id = "";
            //string[] datos = new string[] { "", "" };
            int index = 0;
            if (advancedDataGridView1.SelectedCells.Count > 0)
            {
                //index = advancedDataGridView1.CurrentCell.RowIndex;
                dr = (DataRowView)aplisCircuitosApagablesCFGBindingSource.Current;
                id = dr[0].ToString();
                if (!buscarCto(id))
                {
                    param[0] = id;
                    param[1] = dr[2].ToString();
                    param[2] = dr[3].ToString();
                    param[3] = "1";
                    //dt.Rows.Add(param);
                    dataGridView1.Rows.Add(param);
                    ctos.Add(param);
                    mw += Double.Parse(param[2]);
                    advancedDataGridView1.Rows[aplisCircuitosApagablesCFGBindingSource.Position].DefaultCellStyle.BackColor = Color.Red;
                    //this.sIGEREDataSet.ap_lisCircuitosApagablesCFG.Rows[this.aplisCircuitosApagablesCFGBindingSource.Position].Delete();
                    lMW1.Text = split[0] + ": " + mw;
                }
                else
                {
                    MessageBox.Show("Circuito ya seleccionada");
                }
            }
            else
            {
                MessageBox.Show("Debe seleccionar un circuito");
            }
        }

        private bool buscarCto(string id)
        {
            for(int i = 0; i < ctos.Count; i++)
            {
                if (ctos[i][0].Equals(id))
                {
                    return true;
                }
            }
            return false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataRowView dr;
            string[] param = new string[] { "", "", "", "" };
            string[] split = lMW2.Text.Split(':');
            double mw = Double.Parse(split[1]);
            string id;
            //string[] datos = new string[] { "", "" };
            int index = 0;
            if (advancedDataGridView1.SelectedCells.Count > 0)
            {
                dr = (DataRowView)aplisCircuitosApagablesCFGBindingSource.Current;
                id = dr[0].ToString();
                if (!buscarCto(id))
                {
                    param[0] = id;
                    param[1] = dr[2].ToString();
                    param[2] = dr[3].ToString();
                    param[3] = "2";
                    //dt.Rows.Add(param);
                    dataGridView2.Rows.Add(param);
                    ctos.Add(param);
                    mw += Double.Parse(param[2]);
                    advancedDataGridView1.Rows[aplisCircuitosApagablesCFGBindingSource.Position].DefaultCellStyle.BackColor = Color.Blue;
                    //this.sIGEREDataSet.ap_lisCircuitosApagablesCFG.Rows[this.aplisCircuitosApagablesCFGBindingSource.Position].Delete();
                    lMW2.Text = split[0] + ": " + mw;
                }
                else
                {
                    MessageBox.Show("Circuito ya seleccionada");
                }
            }
            else
            {
                MessageBox.Show("Debe seleccionar un circuito");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Esta seguro de la información","",MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id, bloque;
                decimal mw;
                for (int i = 0; i < ctos.Count; i++)
                {
                    id = Int16.Parse(ctos[i][0]);
                    mw = Decimal.Parse(ctos[i][2]);
                    bloque = Int16.Parse(ctos[i][3]);
                    ap_ProxAperturasTableAdapter1.Insert(id, ctos[i][1], mw, bloque);
                    this.Dispose();
                }
            }
        }

        private void advancedDataGridView1_FilterStringChanged(object sender, EventArgs e)
        {
            this.aplisCircuitosApagablesCFGBindingSource.Filter = advancedDataGridView1.FilterString;
        }

        private void advancedDataGridView1_SortStringChanged(object sender, EventArgs e)
        {
            this.aplisCircuitosApagablesCFGBindingSource.Sort = advancedDataGridView1.SortString;
            
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {

        }
    }
}

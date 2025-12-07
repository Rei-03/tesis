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
    public partial class Aseguramientos : Form
    {
        string boton;
        public Aseguramientos(string nombre)
        {
            InitializeComponent();
            boton = nombre;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = dataGridView1.CurrentCell.RowIndex;
            cbCircuitos.SelectedItem = dataGridView1.Rows[index].Cells[1].Value;
            dtDesde.Value = DateTime.Parse(""+dataGridView1.Rows[index].Cells[2].Value);
            dtHasta.Value = DateTime.Parse("" + dataGridView1.Rows[index].Cells[3].Value);
            cbTipo.SelectedItem = dataGridView1.Rows[index].Cells[6].Value;
            tbObservaciones.Text = ""+ dataGridView1.Rows[index].Cells[4].Value;

        }

        private void Aseguramientos_Load(object sender, EventArgs e)
        {
            this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, dtDesde.Value);

            this.ap_circuitosTableAdapter1.Fill(this.sigereDataSet1.ap_circuitos);
            int count = this.sigereDataSet1.ap_circuitos.Count;
            for(int i = 0; i < count; i++)
            {
                cbCircuitos.Items.Add(this.sigereDataSet1.ap_circuitos.Rows[i][4].ToString());
            }
            bInsertar.Text = boton;
        }

        private void bInsertar_Click(object sender, EventArgs e)
        {
            int id;
            try
            {
                id = buscarID("" + cbCircuitos.SelectedItem);
                if ( id != -1)
                {
                    if(bInsertar.Text == "Insertar")
                    {
                        dtDesde.Value = new DateTime(dtDesde.Value.Year, dtDesde.Value.Month, dtDesde.Value.Day, dtDesde.Value.Hour, dtDesde.Value.Minute, 0);
                        dtHasta.Value = new DateTime(dtHasta.Value.Year, dtHasta.Value.Month, dtHasta.Value.Day, dtHasta.Value.Hour, dtHasta.Value.Minute, 0);
                        this.ap_AseguramientosTableAdapter.InsertQuery(id, "" + cbCircuitos.SelectedItem, dtDesde.Value, dtHasta.Value, tbObservaciones.Text, 0, "" + cbTipo.SelectedItem);
                    }
                    else if (bInsertar.Text == "Modificar")
                    {

                    }
                    else
                    {

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aseguramiento Existente");
            }

            this.ap_AseguramientosTableAdapter.Fill(this.pSFVDataSet.ap_Aseguramientos, dtDesde.Value);
            tbObservaciones.Text = "";
        }

        private int buscarID(string selectedText)
        {
            int count = this.sigereDataSet1.ap_circuitos.Count;
            int i = 0;
            while(i < count && !this.sigereDataSet1.ap_circuitos.Rows[i][4].Equals(selectedText))
            {
                i++;
            }
            if(i < count)
            {
                return Int16.Parse(this.sigereDataSet1.ap_circuitos.Rows[i][0].ToString());
            }
            return -1;
        }
    }
}

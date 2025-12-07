namespace Informacion_Deficit
{
    partial class InsertProxAperturas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.id_Circuito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Circuito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MW_HoraActual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Bloque = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel3 = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.lMW2 = new System.Windows.Forms.Label();
            this.lMW1 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.aplisCircuitosApagablesCFGBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sIGEREDataSet = new Informacion_Deficit.SIGEREDataSet();
            this.ap_lisCircuitosApagablesCFGTableAdapter = new Informacion_Deficit.SIGEREDataSetTableAdapters.ap_lisCircuitosApagablesCFGTableAdapter();
            this.panel4 = new System.Windows.Forms.Panel();
            this.advancedDataGridView1 = new ADGV.AdvancedDataGridView();
            this.idCircuitoPDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bloqueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.circuitoPDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mWDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cerradoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.horaServicioDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ap_ProxAperturasTableAdapter1 = new Informacion_Deficit.PSFVDataSetTableAdapters.ap_ProxAperturasTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.aplisCircuitosApagablesCFGBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sIGEREDataSet)).BeginInit();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(1181, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(331, 753);
            this.panel1.TabIndex = 0;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn5});
            this.dataGridView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView2.Location = new System.Drawing.Point(0, 0);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(331, 753);
            this.dataGridView2.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "id_Circuito";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.HeaderText = "Circuito";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.HeaderText = "MW";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Bloque";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Visible = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(851, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(330, 753);
            this.panel2.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id_Circuito,
            this.Circuito,
            this.MW_HoraActual,
            this.Bloque});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(330, 753);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.DoubleClick += new System.EventHandler(this.dataGridView1_DoubleClick);
            // 
            // id_Circuito
            // 
            this.id_Circuito.HeaderText = "id_Circuito";
            this.id_Circuito.Name = "id_Circuito";
            this.id_Circuito.Visible = false;
            // 
            // Circuito
            // 
            this.Circuito.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Circuito.HeaderText = "Circuito";
            this.Circuito.Name = "Circuito";
            // 
            // MW_HoraActual
            // 
            this.MW_HoraActual.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MW_HoraActual.HeaderText = "MW";
            this.MW_HoraActual.Name = "MW_HoraActual";
            // 
            // Bloque
            // 
            this.Bloque.HeaderText = "Bloque";
            this.Bloque.Name = "Bloque";
            this.Bloque.Visible = false;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.button3);
            this.panel3.Controls.Add(this.lMW2);
            this.panel3.Controls.Add(this.lMW1);
            this.panel3.Controls.Add(this.button2);
            this.panel3.Controls.Add(this.button1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(638, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(213, 753);
            this.panel3.TabIndex = 2;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(8, 550);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(182, 63);
            this.button3.TabIndex = 4;
            this.button3.Text = "Aceptar";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // lMW2
            // 
            this.lMW2.AutoSize = true;
            this.lMW2.Font = new System.Drawing.Font("Palatino Linotype", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lMW2.Location = new System.Drawing.Point(50, 236);
            this.lMW2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lMW2.Name = "lMW2";
            this.lMW2.Size = new System.Drawing.Size(81, 27);
            this.lMW2.TabIndex = 3;
            this.lMW2.Text = "MW2: 0";
            // 
            // lMW1
            // 
            this.lMW1.AutoSize = true;
            this.lMW1.Font = new System.Drawing.Font("Palatino Linotype", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lMW1.Location = new System.Drawing.Point(50, 22);
            this.lMW1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lMW1.Name = "lMW1";
            this.lMW1.Size = new System.Drawing.Size(81, 27);
            this.lMW1.TabIndex = 2;
            this.lMW1.Text = "MW1: 0";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(8, 325);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(182, 63);
            this.button2.TabIndex = 1;
            this.button2.Text = "Segundo Bloque";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(8, 102);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(182, 65);
            this.button1.TabIndex = 0;
            this.button1.Text = "Primer Bloque";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // aplisCircuitosApagablesCFGBindingSource
            // 
            this.aplisCircuitosApagablesCFGBindingSource.DataMember = "ap_lisCircuitosApagablesCFG";
            this.aplisCircuitosApagablesCFGBindingSource.DataSource = this.sIGEREDataSet;
            // 
            // sIGEREDataSet
            // 
            this.sIGEREDataSet.DataSetName = "SIGEREDataSet";
            this.sIGEREDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ap_lisCircuitosApagablesCFGTableAdapter
            // 
            this.ap_lisCircuitosApagablesCFGTableAdapter.ClearBeforeFill = true;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.advancedDataGridView1);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(638, 753);
            this.panel4.TabIndex = 3;
            // 
            // advancedDataGridView1
            // 
            this.advancedDataGridView1.AutoGenerateColumns = false;
            this.advancedDataGridView1.AutoGenerateContextFilters = true;
            this.advancedDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.advancedDataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idCircuitoPDataGridViewTextBoxColumn,
            this.bloqueDataGridViewTextBoxColumn,
            this.circuitoPDataGridViewTextBoxColumn,
            this.mWDataGridViewTextBoxColumn,
            this.cerradoDataGridViewTextBoxColumn,
            this.horaServicioDataGridViewTextBoxColumn});
            this.advancedDataGridView1.DataSource = this.aplisCircuitosApagablesCFGBindingSource;
            this.advancedDataGridView1.DateWithTime = false;
            this.advancedDataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.advancedDataGridView1.Location = new System.Drawing.Point(0, 0);
            this.advancedDataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.advancedDataGridView1.Name = "advancedDataGridView1";
            this.advancedDataGridView1.RowTemplate.Height = 24;
            this.advancedDataGridView1.Size = new System.Drawing.Size(638, 753);
            this.advancedDataGridView1.TabIndex = 0;
            this.advancedDataGridView1.TimeFilter = false;
            this.advancedDataGridView1.SortStringChanged += new System.EventHandler(this.advancedDataGridView1_SortStringChanged);
            this.advancedDataGridView1.FilterStringChanged += new System.EventHandler(this.advancedDataGridView1_FilterStringChanged);
            // 
            // idCircuitoPDataGridViewTextBoxColumn
            // 
            this.idCircuitoPDataGridViewTextBoxColumn.DataPropertyName = "idCircuitoP";
            this.idCircuitoPDataGridViewTextBoxColumn.HeaderText = "idCircuitoP";
            this.idCircuitoPDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.idCircuitoPDataGridViewTextBoxColumn.Name = "idCircuitoPDataGridViewTextBoxColumn";
            this.idCircuitoPDataGridViewTextBoxColumn.ReadOnly = true;
            this.idCircuitoPDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.idCircuitoPDataGridViewTextBoxColumn.Visible = false;
            // 
            // bloqueDataGridViewTextBoxColumn
            // 
            this.bloqueDataGridViewTextBoxColumn.DataPropertyName = "Bloque";
            this.bloqueDataGridViewTextBoxColumn.HeaderText = "Bloque";
            this.bloqueDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.bloqueDataGridViewTextBoxColumn.Name = "bloqueDataGridViewTextBoxColumn";
            this.bloqueDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // circuitoPDataGridViewTextBoxColumn
            // 
            this.circuitoPDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.circuitoPDataGridViewTextBoxColumn.DataPropertyName = "CircuitoP";
            this.circuitoPDataGridViewTextBoxColumn.HeaderText = "CircuitoP";
            this.circuitoPDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.circuitoPDataGridViewTextBoxColumn.Name = "circuitoPDataGridViewTextBoxColumn";
            this.circuitoPDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // mWDataGridViewTextBoxColumn
            // 
            this.mWDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.mWDataGridViewTextBoxColumn.DataPropertyName = "MW";
            this.mWDataGridViewTextBoxColumn.HeaderText = "MW";
            this.mWDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.mWDataGridViewTextBoxColumn.Name = "mWDataGridViewTextBoxColumn";
            this.mWDataGridViewTextBoxColumn.ReadOnly = true;
            this.mWDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // cerradoDataGridViewTextBoxColumn
            // 
            this.cerradoDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.cerradoDataGridViewTextBoxColumn.DataPropertyName = "Cerrado";
            this.cerradoDataGridViewTextBoxColumn.HeaderText = "Cerrado";
            this.cerradoDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.cerradoDataGridViewTextBoxColumn.Name = "cerradoDataGridViewTextBoxColumn";
            this.cerradoDataGridViewTextBoxColumn.ReadOnly = true;
            this.cerradoDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // horaServicioDataGridViewTextBoxColumn
            // 
            this.horaServicioDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.horaServicioDataGridViewTextBoxColumn.DataPropertyName = "HoraServicio";
            this.horaServicioDataGridViewTextBoxColumn.HeaderText = "HoraServicio";
            this.horaServicioDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.horaServicioDataGridViewTextBoxColumn.Name = "horaServicioDataGridViewTextBoxColumn";
            this.horaServicioDataGridViewTextBoxColumn.ReadOnly = true;
            this.horaServicioDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // ap_ProxAperturasTableAdapter1
            // 
            this.ap_ProxAperturasTableAdapter1.ClearBeforeFill = true;
            // 
            // InsertProxAperturas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1512, 753);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Palatino Linotype", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "InsertProxAperturas";
            this.Text = "InsertProxAperturas";
            this.Load += new System.EventHandler(this.InsertProxAperturas_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.aplisCircuitosApagablesCFGBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sIGEREDataSet)).EndInit();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.BindingSource aplisCircuitosApagablesCFGBindingSource;
        private SIGEREDataSet sIGEREDataSet;
        private SIGEREDataSetTableAdapters.ap_lisCircuitosApagablesCFGTableAdapter ap_lisCircuitosApagablesCFGTableAdapter;
        private System.Windows.Forms.Panel panel4;
        private ADGV.AdvancedDataGridView advancedDataGridView1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lMW2;
        private System.Windows.Forms.Label lMW1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Bloque;
        private System.Windows.Forms.DataGridViewTextBoxColumn MW_HoraActual;
        private System.Windows.Forms.DataGridViewTextBoxColumn Circuito;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_Circuito;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private PSFVDataSetTableAdapters.ap_ProxAperturasTableAdapter ap_ProxAperturasTableAdapter1;
        private System.Windows.Forms.DataGridViewTextBoxColumn horaServicioDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cerradoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mWDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn circuitoPDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bloqueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idCircuitoPDataGridViewTextBoxColumn;
    }
}
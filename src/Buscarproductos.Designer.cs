namespace Fact_System
{
    partial class Buscarproductos
    {



        private System.ComponentModel.IContainer components = null;




        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code




        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Buscarproductos));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ddlbuscar = new System.Windows.Forms.ComboBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label11 = new System.Windows.Forms.Label();
            this.txtBus = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.referencia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unidades = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.urlImagen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IVA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pvp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prov_nombc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.p_compra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Fvencimiento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.porc_utilidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descuento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.desc_estado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();



            this.groupBox1.BackColor = System.Drawing.Color.SteelBlue;
            this.groupBox1.Controls.Add(this.ddlbuscar);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txtBus);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(8, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(547, 63);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Busqueda";



            this.ddlbuscar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlbuscar.FormattingEnabled = true;
            this.ddlbuscar.Location = new System.Drawing.Point(101, 26);
            this.ddlbuscar.Name = "ddlbuscar";
            this.ddlbuscar.Size = new System.Drawing.Size(122, 24);
            this.ddlbuscar.TabIndex = 0;



            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Play1Pressed.png");



            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(2, 28);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(98, 18);
            this.label11.TabIndex = 4;
            this.label11.Text = "Buscar Por:";



            this.txtBus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBus.Location = new System.Drawing.Point(229, 26);
            this.txtBus.Name = "txtBus";
            this.txtBus.Size = new System.Drawing.Size(270, 23);
            this.txtBus.TabIndex = 1;
            this.txtBus.TextChanged += new System.EventHandler(this.txtBus_TextChanged);



            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Location = new System.Drawing.Point(-1, -2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(568, 74);
            this.panel1.TabIndex = 9;



            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Location = new System.Drawing.Point(18, 89);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(528, 312);
            this.panel2.TabIndex = 8;



            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.ColumnHeadersHeight = 32;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.codigo,
            this.referencia,
            this.categoria,
            this.descripcion,
            this.stock,
            this.unidades,
            this.urlImagen,
            this.IVA,
            this.pvp,
            this.prov_nombc,
            this.p_compra,
            this.Fvencimiento,
            this.porc_utilidad,
            this.descuento,
            this.desc_estado});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 10;
            this.dataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridView1.ShowEditingIcon = false;
            this.dataGridView1.Size = new System.Drawing.Size(528, 312);
            this.dataGridView1.TabIndex = 1;



            this.codigo.DataPropertyName = "codigo";
            this.codigo.HeaderText = "Codigo";
            this.codigo.Name = "codigo";
            this.codigo.ReadOnly = true;
            this.codigo.Width = 60;



            this.referencia.DataPropertyName = "referencia";
            this.referencia.HeaderText = "Referencia";
            this.referencia.Name = "referencia";
            this.referencia.ReadOnly = true;
            this.referencia.Width = 70;



            this.categoria.DataPropertyName = "categoria";
            this.categoria.HeaderText = "Categoria";
            this.categoria.Name = "categoria";
            this.categoria.ReadOnly = true;
            this.categoria.Width = 70;



            this.descripcion.DataPropertyName = "descripcion";
            this.descripcion.HeaderText = "Descripcion";
            this.descripcion.Name = "descripcion";
            this.descripcion.ReadOnly = true;



            this.stock.DataPropertyName = "stock";
            this.stock.HeaderText = "Stock";
            this.stock.Name = "stock";
            this.stock.ReadOnly = true;
            this.stock.Width = 60;



            this.unidades.DataPropertyName = "unidades";
            this.unidades.HeaderText = "Unidades";
            this.unidades.Name = "unidades";
            this.unidades.ReadOnly = true;
            this.unidades.Width = 60;



            this.urlImagen.DataPropertyName = "urlImagen";
            this.urlImagen.HeaderText = "Imagen";
            this.urlImagen.Name = "urlImagen";
            this.urlImagen.ReadOnly = true;
            this.urlImagen.Visible = false;



            this.IVA.DataPropertyName = "IVA";
            this.IVA.HeaderText = "IVA";
            this.IVA.Name = "IVA";
            this.IVA.ReadOnly = true;
            this.IVA.Visible = false;



            this.pvp.DataPropertyName = "pvp";
            this.pvp.HeaderText = "PVP";
            this.pvp.Name = "pvp";
            this.pvp.ReadOnly = true;
            this.pvp.Width = 60;



            this.prov_nombc.DataPropertyName = "prov_nombc";
            this.prov_nombc.HeaderText = "Proveedor";
            this.prov_nombc.Name = "prov_nombc";
            this.prov_nombc.ReadOnly = true;
            this.prov_nombc.Width = 60;



            this.p_compra.DataPropertyName = "p_compra";
            this.p_compra.HeaderText = "Costo";
            this.p_compra.Name = "p_compra";
            this.p_compra.ReadOnly = true;
            this.p_compra.Visible = false;



            this.Fvencimiento.DataPropertyName = "Fvencimiento";
            this.Fvencimiento.HeaderText = "Fecha Vencimiento";
            this.Fvencimiento.Name = "Fvencimiento";
            this.Fvencimiento.ReadOnly = true;
            this.Fvencimiento.Visible = false;



            this.porc_utilidad.DataPropertyName = "proc_utilidad";
            this.porc_utilidad.HeaderText = "Procentaje Utilidad";
            this.porc_utilidad.Name = "porc_utilidad";
            this.porc_utilidad.ReadOnly = true;
            this.porc_utilidad.Visible = false;



            this.descuento.DataPropertyName = "descuento";
            this.descuento.HeaderText = "Descuento";
            this.descuento.Name = "descuento";
            this.descuento.ReadOnly = true;
            this.descuento.Visible = false;



            this.desc_estado.DataPropertyName = "desc_estado";
            this.desc_estado.HeaderText = "estado";
            this.desc_estado.Name = "desc_estado";
            this.desc_estado.ReadOnly = true;
            this.desc_estado.Visible = false;



            this.button2.ImageIndex = 0;
            this.button2.ImageList = this.imageList1;
            this.button2.Location = new System.Drawing.Point(505, 26);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(34, 24);
            this.button2.TabIndex = 3;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);



            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(564, 410);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Name = "Buscarproductos";
            this.Text = "Buscarproductos";
            this.Load += new System.EventHandler(this.Buscarproductos_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox ddlbuscar;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtBus;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn referencia;
        private System.Windows.Forms.DataGridViewTextBoxColumn categoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn stock;
        private System.Windows.Forms.DataGridViewTextBoxColumn unidades;
        private System.Windows.Forms.DataGridViewTextBoxColumn urlImagen;
        private System.Windows.Forms.DataGridViewTextBoxColumn IVA;
        private System.Windows.Forms.DataGridViewTextBoxColumn pvp;
        private System.Windows.Forms.DataGridViewTextBoxColumn prov_nombc;
        private System.Windows.Forms.DataGridViewTextBoxColumn p_compra;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fvencimiento;
        private System.Windows.Forms.DataGridViewTextBoxColumn porc_utilidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn descuento;
        private System.Windows.Forms.DataGridViewTextBoxColumn desc_estado;
    }
}
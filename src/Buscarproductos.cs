using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Fact_System
{
    public partial class Buscarproductos : Form
    {
        public Buscarproductos()
        {
            InitializeComponent();
        }
        void cargar_ddl()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM busqueda3 WHERE estado = 'A' ORDER BY descripcion_b");
            if (dt != null)
            {
                this.ddlbuscar.DataSource = dt;
                this.ddlbuscar.DisplayMember = "descripcion_b";
                this.ddlbuscar.ValueMember = "id_busqueda";
            }
        }
        void cargar_datos()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM Articulos");
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = false;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();

            }
        }
        private void Buscarproductos_Load(object sender, EventArgs e)
        {
            
            cargar_ddl();
            cargar_datos();
        }

        private void txtBus_TextChanged(object sender, EventArgs e)
        {
            string tipo_busqueda;
            tipo_busqueda = Convert.ToString(this.ddlbuscar.SelectedValue);
            string sql = ("Select * FROM Articulos WHERE " + tipo_busqueda + " LIKE '%" + txtBus.Text + "%'");
            DataTable dt = Comunes.ConsultaDatos(sql);
            this.dataGridView1.DataSource = dt;
            this.dataGridView1.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (this.dataGridView1.CurrentCell != null)
            {
                int fila = this.dataGridView1.CurrentCell.RowIndex;
                Facturacion.codigo_prod = Convert.ToString(this.dataGridView1.Rows[fila].Cells["codigo"].Value);
                frmCompra.cod_prod = Convert.ToString(this.dataGridView1.Rows[fila].Cells["codigo"].Value);


            }
            else
                Facturacion.codigo_prod = "";
            this.Close();
        }
    }
}
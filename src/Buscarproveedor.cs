using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Configuration;

namespace Fact_System
{
    public partial class Buscarproveedor : Form
    {
        public Buscarproveedor()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        void cargar_ddl()
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);  
            string sql = "SELECT * FROM busqueda6 WHERE estado = 'A'";
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            this.ddlbuscar.DataSource = dt;
            this.ddlbuscar.DisplayMember = "descripcion_b";
            this.ddlbuscar.ValueMember = "id_busqueda";
        }
        void cargar_datos()
        {

            DataTable dt = Comunes.ConsultaDatos("Select * FROM Proveedor Where estado = 'A'");
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = false;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
                this.dataGridView1.AutoResizeColumns();
            }
        }

        private void Buscarproveedor_Load(object sender, EventArgs e)
        {
            cargar_ddl();
            cargar_datos();
        }

        private void txtBus_TextChanged(object sender, EventArgs e)
        {
            string tipo_busqueda;
            tipo_busqueda = Convert.ToString(this.ddlbuscar.SelectedValue);


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            string sql = ("Select * FROM Proveedor WHERE estado = 'A' AND " + tipo_busqueda + " LIKE '%" + txtBus.Text + "%'");


            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            this.dataGridView1.DataSource = dt;
            this.dataGridView1.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (this.dataGridView1.CurrentCell != null)
            {
                int fila = this.dataGridView1.CurrentCell.RowIndex;
                
                if(Convert.ToString(this.dataGridView1.Rows[fila].Cells["nomb_comercial"].Value) != "")
                {
                    if (Productos.modo_prov == 1)
                    {
                        Productos.nomb_proveedor = Convert.ToString(this.dataGridView1.Rows[fila].Cells["nomb_comercial"].Value);
                    }
                    frmCompra.nomb_prov = Convert.ToString(this.dataGridView1.Rows[fila].Cells["nomb_comercial"].Value);
                }else
                    {
                        if (Productos.modo_prov == 1)
                        {
                            Productos.nomb_proveedor = Convert.ToString(this.dataGridView1.Rows[fila].Cells["razon_social"].Value);
                        }
                        
                        frmCompra.nomb_prov = Convert.ToString(this.dataGridView1.Rows[fila].Cells["razon_social"].Value);
                    }

                if (Convert.ToString(this.dataGridView1.Rows[fila].Cells["RUC"].Value) != "")
                {
                    frmCompra.ruc_prov = Convert.ToString(this.dataGridView1.Rows[fila].Cells["RUC"].Value);

                }
                else
                {
                    frmCompra.ruc_prov = Convert.ToString(this.dataGridView1.Rows[fila].Cells["cedula_id"].Value);
                }
                frmCompra.cod_prov = Convert.ToString(this.dataGridView1.Rows[fila].Cells["codigo"].Value);
            }
            else
            {
                frmCompra.cod_prov = "";
                frmCompra.nomb_prov = "";
                frmCompra.ruc_prov = "";                
            }
            this.Close();
        }

        private void ddlbuscar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
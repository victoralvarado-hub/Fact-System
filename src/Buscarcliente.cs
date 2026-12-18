using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Fact_System
{
    public partial class Buscarcliente : Form
    {
        public Buscarcliente()
        {
            InitializeComponent();
        }

        private void Buscarcliente_Load(object sender, EventArgs e)
        {
            cargar_ddl();
            cargar_datos();
        }
        void cargar_ddl()
        {
            /*Conexion cadena2 = new Conexion();
            SqlConnection Conn = new SqlConnection(cadena2.chain());*/
            string sql = "SELECT * FROM busqueda1 WHERE estado = 'A'";
            /*SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable dt = new DataTable();*/
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {

                this.ddlbuscar.DataSource = dt;
                this.ddlbuscar.DisplayMember = "descripcion_b";
                this.ddlbuscar.ValueMember = "id_busqueda";
            }
        }
        void cargar_datos()
        {

            DataTable dt = Comunes.ConsultaDatos("Select * FROM Cliente Where estado = 'A'");
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = false;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
                this.dataGridView1.AutoResizeColumns();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtBus_TextChanged(object sender, EventArgs e)
        {
            string tipo_busqueda;
            tipo_busqueda = Convert.ToString(this.ddlbuscar.SelectedValue);


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            string sql = ("Select * FROM Cliente WHERE estado = 'A' AND " + tipo_busqueda + " LIKE '%" + txtBus.Text + "%'");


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
                Facturacion.codigo = Convert.ToString(this.dataGridView1.Rows[fila].Cells["codigo"].Value);
                Facturacion.nombre = Convert.ToString(this.dataGridView1.Rows[fila].Cells["nom_cliente"].Value);
                Facturacion.dir = Convert.ToString(this.dataGridView1.Rows[fila].Cells["direccion"].Value);
                if (Convert.ToString(this.dataGridView1.Rows[fila].Cells["RUC"].Value) != "")
                {
                    Facturacion.id = Convert.ToString(this.dataGridView1.Rows[fila].Cells["RUC"].Value);

                }
                else
                {
                    Facturacion.id = Convert.ToString(this.dataGridView1.Rows[fila].Cells["cedula_id"].Value);
                }
            }
            else
            {
                Facturacion.codigo = "";
                Facturacion.nombre = "";
                Facturacion.dir = "";
                Facturacion.id = "";
            }
               this.Close();
        }

        private void ddlbuscar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
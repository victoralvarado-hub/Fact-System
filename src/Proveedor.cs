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
    public partial class Proveedor : Form
    {
        public Proveedor()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void Proveedor_Load(object sender, EventArgs e)
        {
            cargar_ddl();
            cargar_datos();
        }
        void cargar_datos()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM Proveedor");
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = false;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
                this.dataGridView1.AutoResizeColumns();


                
               
            }
        }
        void cargar_ddl()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM busqueda2 WHERE estado = 'A'");
            if (dt != null)
            {
                this.ddlbuscar.DataSource = dt;
                this.ddlbuscar.DisplayMember = "descripcion_b";
                this.ddlbuscar.ValueMember = "id_busqueda";
            }

        }

        private void tbProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.txtBus.Text = "";
            this.btnmodificar.Visible = true;
            this.lblgrabar2.Text = "Actualizar";
            if (this.tbProveedor.SelectedIndex == 0)
                cargar_datos();
            if (this.dataGridView1.CurrentCell != null)
            {
                int fila = this.dataGridView1.CurrentCell.RowIndex;
                this.lblcod2.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["cod_prov"].Value);
                this.txtruc.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["RUC"].Value);
                this.txt_razonsocial.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["razon_social"].Value);
                this.txtnomb_comercial.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["nomb_comercial"].Value);
                this.txtcedula.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["cedula_id"].Value);
                this.txtcontacto.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["contacto"].Value);
                this.txtDir.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["direccion"].Value);
                this.txtprov.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["provincia"].Value);
                this.txtfono.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["telefono"].Value);
                this.txtcorreo.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["correo"].Value);
                this.dateTimePicker1.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["fecha_entrada"].Value);
                this.lblTitulo2.Text = "Ficha de Proveedor";
                this.lblTitulo2.Visible = true;
                this.txt_razonsocial.Focus();
                this.btnnuevo2.Enabled = true;
                this.label14.Visible = true;
                this.lblcod2.Visible = true;
                btneliminar2.Enabled = true;


            }
            else
            {
                reset();
                this.lblTitulo2.Text = "Ingreso de Proveedor";
                this.label14.Text = "";
                this.lblcod2.Text = "";
                this.btnnuevo2.Enabled = false;
                this.btnguardarpv.Visible = true;
                this.lblgrabar2.Text = "Grabar";
                this.btnmodificar.Visible = false;
                btneliminar2.Enabled = false;
            }
        }
        void reset()
        {
            this.txtruc.Text = "";
            this.txt_razonsocial.Text = "";
            this.txtnomb_comercial.Text = "";
            this.txtcedula.Text = "";
            this.txtcontacto.Text = "";
            this.txtDir.Text = "";
            this.txtprov.Text = "";
            this.txtfono.Text = "";
            this.txtcorreo.Text = "";
            this.dateTimePicker1.Value = DateTime.Today;
        }

        private void btnnuevo2_Click(object sender, EventArgs e)
        {
            this.tbProveedor.SelectedIndex = 1;
            reset();
            this.btnguardarpv.Visible = true;
            this.lblgrabar2.Text = "Grabar";
            this.btnmodificar.Visible = false;
            this.lblTitulo2.Text = "Ingreso de Proveedor";
            this.lblTitulo2.Visible = true;
            int indx = Convert.ToInt16(this.dataGridView1.RowCount) - 1;

            this.lblcod2.Visible = false;
            this.label14.Visible = false;
            btneliminar2.Enabled = false;




        }

        private void button2_Click(object sender, EventArgs e)
        {
            cargar_datos();
        }

        private void btncerrar2_Click(object sender, EventArgs e)
        {
            reset();
            this.tbProveedor.SelectedIndex = 0;
            cargar_datos();
        }

        private void btnguardarpv_Click(object sender, EventArgs e)
        {
            if (this.txtnomb_comercial.Text != "")
            {


                string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conn = new SqlConnection(cadena);
                string sql = " INSERT INTO Proveedor (RUC,razon_social,nomb_comercial,cedula_id,contacto,direccion,provincia,telefono,correo,fecha_entrada,estado) VALUES (@RUC,@razon_social,@nomb_comercial,@cedula_id,@contacto,@direccion,@provincia,@telefono,@correo,@fecha_entrada,@estado)";

                SqlCommand comando = new SqlCommand(sql, conn);

                SqlParameter param = new SqlParameter();
                param.ParameterName = "@RUC";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 13;
                param.SqlValue = this.txtruc.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "razon_social";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txt_razonsocial.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "nomb_comercial";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtnomb_comercial.Text;
                comando.Parameters.Add(param);


                param = new SqlParameter();
                param.ParameterName = "@cedula_id";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 10;
                param.SqlValue = this.txtcedula.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "contacto";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtcontacto.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@direccion";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtDir.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@provincia";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtprov.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@telefono";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 10;
                param.SqlValue = this.txtfono.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@correo";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtcorreo.Text;
                comando.Parameters.Add(param);







                param = new SqlParameter();
                param.ParameterName = "@fecha_entrada";
                param.SqlDbType = SqlDbType.Date;
                param.Size = 10;
                param.SqlValue = this.dateTimePicker1.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@estado";
                param.SqlDbType = SqlDbType.Char;
                param.SqlValue = "A";
                comando.Parameters.Add(param);

                conn.Open();
                comando.ExecuteNonQuery();
                conn.Close();

                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("El Proveedor fue ingresado correctamente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                this.tbProveedor.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("El campo de nombre comercial no puede estar en blanco");
            }
        }

        private void btneliminar2_Click(object sender, EventArgs e)
        {
            DialogResult reply = new DialogResult();
            reply = MessageBox.Show("¿Eliminar Proveedor?", "Confimacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            if (reply == DialogResult.Yes)
            {
                int fila = this.dataGridView1.CurrentCell.RowIndex;
                string codigo = Convert.ToString(this.dataGridView1.Rows[fila].Cells["cod_prov"].Value);
                string sql = "DELETE FROM Proveedor WHERE cod_prov = " + codigo;


                string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conn = new SqlConnection(cadena);
                SqlCommand comando = new SqlCommand(sql, conn);
                conn.Open();
                comando.ExecuteNonQuery();
                conn.Close();
                this.tbProveedor.SelectedIndex = 0;
            }
        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            if (this.txtnomb_comercial.Text != "")
            {


                string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conn = new SqlConnection(cadena);
                string sql = " UPDATE Proveedor SET RUC = @RUC, razon_social = @razon_social, nomb_comercial = @nomb_comercial, cedula_id = @cedula_id, contacto = @contacto, direccion = @direccion, provincia = @provincia, telefono = @telefono, correo = @correo, fecha_entrada = @fecha_entrada WHERE cod_prov = " + this.lblcod2.Text;

                SqlCommand comando = new SqlCommand(sql, conn);

                SqlParameter param = new SqlParameter();
                param.ParameterName = "@RUC";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 13;
                param.SqlValue = this.txtruc.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "razon_social";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txt_razonsocial.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "nomb_comercial";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtnomb_comercial.Text;
                comando.Parameters.Add(param);


                param = new SqlParameter();
                param.ParameterName = "@cedula_id";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 10;
                param.SqlValue = this.txtcedula.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "contacto";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtcontacto.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@direccion";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtDir.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@provincia";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtprov.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@telefono";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 10;
                param.SqlValue = this.txtfono.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@correo";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtcorreo.Text;
                comando.Parameters.Add(param);







                param = new SqlParameter();
                param.ParameterName = "@fecha_entrada";
                param.SqlDbType = SqlDbType.Date;
                param.Size = 10;
                param.SqlValue = this.dateTimePicker1.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@estado";
                param.SqlDbType = SqlDbType.Char;
                param.SqlValue = "A";
                comando.Parameters.Add(param);

                conn.Open();
                comando.ExecuteNonQuery();
                conn.Close();

                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("El Proveedor fue actualizado correctamente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                this.tbProveedor.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("El nombre comercial no puede estar en blanco");
            }
        }

        private void btnsalir2_Click(object sender, EventArgs e)
        {
            Tienda.ActiveForm.BringToFront();

            this.Close();        

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tipo_busqueda;
            tipo_busqueda = Convert.ToString(this.ddlbuscar.SelectedValue);


            string sql = ("Select * FROM Proveedor WHERE estado = 'A' AND " + tipo_busqueda + " LIKE '%" + txtBus.Text + "%'");




            DataTable dt = Comunes.ConsultaDatos(sql);


            this.dataGridView1.DataSource = dt;
            this.dataGridView1.Show();
            this.dataGridView1.AutoResizeColumns();
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        { 
            try 
            {
            if (this.dataGridView1.Columns[e.ColumnIndex].Name == "IR")
                this.tbProveedor.SelectedIndex = 1;
            else
            {
               
            }
            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("haga doble en el boton de ingreso ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }

       
    }
}
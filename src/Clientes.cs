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
    public partial class Clientes : Form
    {
               
        
        public Clientes()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.ddlbuscar.ValueMember = "nom_cliente";           
            cargar_ddl();
            cargar_datos();
            
            
            

        }
        void cargar_datos()
        {

            DataTable dt = Comunes.ConsultaDatos("Select * FROM Cliente Where estado = 'A'");
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = true;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
                this.dataGridView1.AutoResizeColumns();
                this.lblTitulo.Text = "Ficha de Cliente";
                this.lblTitulo.Visible = true;
            }
 
        }
        void cargar_ddl()
    {                  






            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM busqueda1 WHERE estado = 'A'");
            if (dt != null)
            {
                this.ddlbuscar.DataSource = dt;
                this.ddlbuscar.DisplayMember = "descripcion_b";
                this.ddlbuscar.ValueMember = "id_busqueda";
            }
          
           
    }
      

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

           
        }

        private void button3_Click(object sender, EventArgs e)
        {
          
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
           

        }

        private void Tbclientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            this.btnactualizar.Visible = true;
            this.lblgrabar.Text = "Actualizar";
            if (this.Tbclientes.SelectedIndex == 0)
                cargar_datos();
            if (dataGridView1.CurrentCell != null)
            {
                int fila = dataGridView1.CurrentCell.RowIndex;
                this.lblcod.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["codigo"].Value);
                this.txtNomb.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["nom_cliente"].Value);
                this.txtRUC.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["RUC"].Value);
                this.txDir.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["direccion"].Value);
                this.txtcedula_i.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["cedula_id"].Value);
                this.txtTelef.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["telefono"].Value);
                this.txtCel.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["celular"].Value);
                this.txtCorreo.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["correo"].Value);
                this.dateTimePicker1.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["fecha_entrada"].Value);
                this.lblTitulo.Text = "Ficha de Cliente";
                this.lblTitulo.Visible = true;
                this.txtcedula_i.Focus();
                this.btnnuevo.Enabled = true;
                button3.Enabled = true;


            }
            else
            {
                
                
                reset();
                this.lblTitulo.Text = "Ingreso de Clientes";
                this.label2.Text = "";
                this.lblcod.Text = "";
                this.btnnuevo.Enabled = false;
                this.btngrabar.Visible = true;
                this.lblgrabar.Text = "Grabar";
                this.btnactualizar.Visible = false;
                button3.Enabled = false;
                
                
            }
           
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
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
            this.dataGridView1.AutoResizeColumns();
              
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cargar_datos();
        }

        private void button3_Click_2(object sender, EventArgs e)
        {
            this.Tbclientes.SelectedIndex = 1;
            reset();
            this.btngrabar.Visible = true;
            this.lblgrabar.Text = "Grabar";
            this.btnactualizar.Visible = false;
            this.lblTitulo.Text = "Ingreso de Clientes";
            this.lblTitulo.Visible = true;
            int indx = Convert.ToInt16(this.dataGridView1.RowCount) - 1;
            int codigo = Convert.ToInt16(this.dataGridView1.Rows[indx].Cells["codigo"].Value) + 1 ;
            this.lblcod.Text = Convert.ToString(codigo);
            button3.Enabled = false;
            

        }
        void reset()
        {
           
            this.txtcedula_i.Text = "";
            this.txtRUC.Text = "";
            this.txtNomb.Text = "";
            this.txtTelef.Text  = "";
            this.txtCel.Text = "";
            this.txtCorreo.Text = "";
            this.txDir.Text = "";
            this.dateTimePicker1.Value = DateTime.Today;         
        }

        private void btncanc_Click(object sender, EventArgs e)
        {
            reset();
            this.Tbclientes.SelectedIndex = 0;
            cargar_datos();
        }

        private void btngrabar_Click(object sender, EventArgs e)
        {
            if (this.txtNomb.Text != "")
            {


                string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conn = new SqlConnection(cadena);  
                string sql = " INSERT INTO Cliente (nom_cliente,direccion,RUC,cedula_id,telefono,correo,celular,fecha_entrada,estado) VALUES (@nom_cliente,@direccion,@RUC,@cedula_id,@telefono,@correo,@celular,@fecha_entrada,@estado)";

                SqlCommand comando = new SqlCommand(sql, conn);

                SqlParameter param = new SqlParameter();
                param.ParameterName = "@nom_cliente";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtNomb.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@direccion";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txDir.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@RUC";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 13;
                param.SqlValue = this.txtRUC.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@cedula_id";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 10;
                param.SqlValue = this.txtcedula_i.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@telefono";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 10;
                param.SqlValue = this.txtTelef.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@correo";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtCorreo.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@celular";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 12;
                param.SqlValue = this.txtCel.Text;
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
                reply = MessageBox.Show("El Cliente fue ingresado correctamente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                this.Tbclientes.SelectedIndex = 0;
            }             
            else
            {
                MessageBox.Show("El Cliente mínimo debe de tener un nombre");
            }
        }

        private void button3_Click_3(object sender, EventArgs e)
        {
            DialogResult reply = new DialogResult();
            reply = MessageBox.Show("¿Eliminar Cliente?", "Confimacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            if (reply == DialogResult.Yes)
            {
            int fila = dataGridView1.CurrentCell.RowIndex;
            string codigo = Convert.ToString(this.dataGridView1.Rows[fila].Cells["codigo"].Value);
            string sql = "DELETE FROM CLiente WHERE codigo = " + codigo;
            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn = new SqlConnection(cadena);  
            SqlCommand comando = new SqlCommand(sql, conn);
            conn.Open();
            comando.ExecuteNonQuery();
            conn.Close();
            this.Tbclientes.SelectedIndex = 0;
            }            
            else
            {}
            
        }

        private void tbficha_Click(object sender, EventArgs e)
        {

        }

        private void btnactualizar_Click(object sender, EventArgs e)
        {
            if (this.txtNomb.Text != "")
            {


                string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conn = new SqlConnection(cadena);  
                string sql = " UPDATE Cliente SET nom_cliente = @nom_cliente, direccion = @direccion, RUC = @RUC, cedula_id = @cedula_id, telefono = @telefono, correo=@correo, celular = @celular, fecha_entrada = @fecha_entrada WHERE codigo = " + lblcod.Text;

                SqlCommand comando = new SqlCommand(sql, conn);

                SqlParameter param = new SqlParameter();
                param.ParameterName = "@nom_cliente";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtNomb.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@direccion";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txDir.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@RUC";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 13;
                param.SqlValue = this.txtRUC.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@cedula_id";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 10;
                param.SqlValue = this.txtcedula_i.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@telefono";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 10;
                param.SqlValue = this.txtTelef.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@correo";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtCorreo.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@celular";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 12;
                param.SqlValue = this.txtCel.Text;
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
                reply = MessageBox.Show("El Cliente fue actualizado correctamente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                this.Tbclientes.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("El nombre del cliente no debe quedar en blanco");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Tienda.ActiveForm.BringToFront();

            this.Close();      

            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dataGridView1.Columns[e.ColumnIndex].Name == "IR")
                    this.Tbclientes.SelectedIndex = 1;
                else
                {
                }
            }
            catch
            {


            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tbclientes1_Click(object sender, EventArgs e)
        {

        }

        private void txtcedula_i_KeyPress(object sender, KeyPressEventArgs e)
        {
            FuncionesGlobales.validar_solo_numeros(sender, e);
        }

        private void txtRUC_KeyPress(object sender, KeyPressEventArgs e)
        {
            FuncionesGlobales.validar_solo_numeros(sender, e);

        }

        private void txtTelef_KeyPress(object sender, KeyPressEventArgs e)
        {
            FuncionesGlobales.validar_solo_numeros(sender, e);
        }

        private void txtCel_KeyPress(object sender, KeyPressEventArgs e)
        {
            FuncionesGlobales.validar_solo_numeros(sender, e);
        }
    
    
     
    }
}
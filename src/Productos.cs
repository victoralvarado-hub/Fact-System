using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;


namespace Fact_System
{
    public partial class Productos : Form
    {
        public static int modo;
        public static string codigo_comp;
        public static string nomb_proveedor;
        public static int modo_prov;  

        public static int prim;
        public Productos()
        {
            InitializeComponent();
        }

        private void Productos_Load(object sender, EventArgs e)
        {
            cargar_cbcompra();
            cargar_ddl();
            cargar_datos();
            cargar_datoscompra();
            cargar_ddlcategoria();
            cargar_ddlunidad();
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
        void cargar_datoscompra()
        {
            string sql="SELECT cod_compra,tipo_docu,fecha,total,Proveedor.nomb_comercial,estadof FROM Compra,Proveedor WHERE Proveedor.cod_prov = Compra.cod_proveedor";
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView2.AutoGenerateColumns = false;
                this.dataGridView2.DataSource = dt;
                this.dataGridView2.Show();

            }
        }
        void cargar_datoscompra2(string sql)
        {

            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView2.AutoGenerateColumns = false;
                this.dataGridView2.DataSource = dt;
                this.dataGridView2.Show();

            }
        }
        private void lblreferencia_Click(object sender, EventArgs e)
        {

        }

        void resetod()
        {
            cmbprovee.SelectedIndex = 0;
            txthasta.Text = "";
            txtndes.Text = "";
            txtprove.Text = "";
            dateTimePicker2.Value = DateTime.Today;
            dateTimePicker3.Value = DateTime.Today;
            numericUpDown2.Value = 0;
        }

        void visible_ordn(int opc)
        {
            resetod();
            lbldesde.Visible = false;
            lblhasta.Visible = false;
            txtndes.Visible = false;
            txthasta.Visible = false;
            txtprove.Visible = false;
            txtnum_docu.Visible = false;
            dateTimePicker3.Visible = false;
            dateTimePicker2.Visible = false;
            cmbprovee.Visible = false;
            lblmonto.Visible = false;
            numericUpDown2.Visible = false;
            lblnumdocu.Visible = false;

            
            switch (opc)
            {
                case 1:
                    lblhasta.Visible = true;
                    lbldesde.Visible = true;
                    txthasta.Visible = true;
                    txtndes.Visible = true;
                    
                    break;
                case 2:
                    lblhasta.Visible = true;
                    lbldesde.Visible = true;
                    dateTimePicker2.Visible = true;
                    dateTimePicker3.Visible = true;
                    break;
                case 3:
                    cmbprovee.Visible = true;
                    txtprove.Visible = true;
                    break;
                case 4:
                    lblmonto.Visible = true;
                    numericUpDown2.Visible = true;
                    break;
                case 5:
                    break;
                case 6:
                    lblnumdocu.Visible = true;
                    txtnum_docu.Visible = true;
                    break;
            }
 
        }

        void cargar_cbcompra()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM busqueda5 WHERE estado = 'A'");
            if (dt != null)
            {
                this.cbcomprabus.DataSource = dt;
                this.cbcomprabus.DisplayMember = "descripcion_b";
                this.cbcomprabus.ValueMember = "id_busqueda";

            }
        }

        void cargar_ddl()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM busqueda3 WHERE estado = 'A'");
            if (dt != null)
            {
                this.ddlbuscar.DataSource = dt;
                this.ddlbuscar.DisplayMember = "descripcion_b";
                this.ddlbuscar.ValueMember = "id_busqueda";
                
            }
        }
        void cargar_ddlcategoria()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM Categorias");
            if (dt != null)
            {
                this.ddlcate.DataSource = dt;
                this.ddlcate.DisplayMember = "Descripcion";
                this.ddlcate.ValueMember = "Codigo_cate";
            }
        }        
        
        void cargar_ddlunidad()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM Unidades");
            if (dt != null)
            {
                this.ddlunidad.DataSource = dt;
                this.ddlunidad.DisplayMember = "descripcion";
                this.ddlunidad.ValueMember = "codigo_unidad";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                this.openFileDialog1.ShowDialog();
                if (this.openFileDialog1.FileName != null)
                {
                    pictureBox1.Image = Image.FromFile(this.openFileDialog1.FileName.ToString());
                   
                }
                else
                {

                }
            }
            catch
            {

            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1 (this.openFileDialog1.FileName.ToString());            
            form1.Show();            
            
        }

        private void button3_Click_1(object sender, EventArgs e)
        {



            saveFileDialog1.Filter = "JPeg Image|*.jpg|Bitmap Image|*.bmp|Gif Image|*.gif";
            saveFileDialog1.Title = "Save an Image File";
            this.saveFileDialog1.FileName = this.txtdescripcion.Text;
            saveFileDialog1.ShowDialog();

            if (saveFileDialog1.FileName != "")
            {

                System.IO.FileStream fs =
                   (System.IO.FileStream)saveFileDialog1.OpenFile();



                switch (saveFileDialog1.FilterIndex)
                {
                    case 1:
                        this.pictureBox1.Image.Save(fs,
                           System.Drawing.Imaging.ImageFormat.Jpeg);
                        break;

                    case 2:
                        this.pictureBox1.Image.Save(fs,
                           System.Drawing.Imaging.ImageFormat.Bmp);
                        break;

                    case 3:
                        this.pictureBox1.Image.Save(fs,
                           System.Drawing.Imaging.ImageFormat.Gif);
                        break;
                }

                fs.Close();
            }

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
         {
            this.txtBus.Text = "";
            if (this.tabControl1.SelectedIndex == 1)
            {
                this.btnmodificarprod.Visible = true;
                this.lblgrabar2.Text = "Actualizar";


                if (this.dataGridView1.CurrentCell != null)
                {
                    btneliminar23.Enabled = true;
                    int fila = this.dataGridView1.CurrentCell.RowIndex;
                    this.txtcodigo.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["codigo"].Value);
                    this.label10.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["codigo"].Value);
                    this.txtreferencia.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["referencia"].Value);
                    this.ddlcate.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["categoria"].Value);
                    this.txtdescripcion.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["descripcion"].Value);
                    this.txtstock.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["stock"].Value);
                    this.txtprov.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["prov_nombc"].Value);
                    this.dateTimePicker1.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["Fvencimiento"].Value);
                    this.ddlunidad.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["unidades"].Value);
                    this.ddliva.SelectedIndex = Convert.ToInt16(this.dataGridView1.Rows[fila].Cells["IVA"].Value);
                    this.numd_costo.Value = Convert.ToDecimal(this.dataGridView1.Rows[fila].Cells["p_compra"].Value);
                    this.numd_pvp.Value = Convert.ToDecimal(this.dataGridView1.Rows[fila].Cells["pvp"].Value);
                    this.numd_utilidad.Value = Convert.ToDecimal(this.dataGridView1.Rows[fila].Cells["porc_utilidad"].Value);
                    this.numd_desc.Value = Convert.ToDecimal(this.dataGridView1.Rows[fila].Cells["descuento"].Value);
                    if (Convert.ToString(this.dataGridView1.Rows[fila].Cells["desc_estado"].Value) == "A")
                        this.checkBox1.Checked = true;
                    else
                        this.checkBox1.Checked = false;
                    this.btnguardarpd.Visible = false;
                    this.label1.Text = "Ficha de Productos";
                    this.lblgrabar2.Text = "Actualizar";
                    this.openFileDialog1.FileName = Convert.ToString(this.dataGridView1.Rows[fila].Cells["urlImagen"].Value);
                    try
                    {
                        if (Convert.ToString(this.dataGridView1.Rows[fila].Cells["urlImagen"].Value) != "")
                        {
                            this.pictureBox1.Image = Image.FromFile(Convert.ToString(this.dataGridView1.Rows[fila].Cells["urlImagen"].Value));
                        }
                        else
                            this.pictureBox1.Image = this.pictureBox1.ErrorImage;
                    }
                    catch
                    {
                        this.pictureBox1.Image = this.pictureBox1.ErrorImage;
                    }

                }
            }
            else
                cargar_datos();
        }
        void reset()
        {
            btneliminar23.Enabled = false;
            this.txtcodigo.Text = "";
            this.txtreferencia.Text = "";
            this.ddlcate.SelectedIndex = 0;
            this.txtdescripcion.Text = "";
            this.txtstock.Text = "";
            this.dateTimePicker1.Value = DateTime.Today;
            this.ddlunidad.SelectedIndex = 0;
            this.numd_costo.Value = 0;
            this.txtprov.Text = "";
            this.numd_utilidad.Value = 0;
            this.ddliva.SelectedIndex = 0;
            this.numd_pvp.Value = 0;
            this.checkBox1.Checked = false;
            this.numd_desc.Value = 0;
            this.numericUpDown1.Value = 0;
            this.pictureBox1.Image = this.pictureBox1.ErrorImage;
 
        }

        private void numd_costo_ValueChanged(object sender, EventArgs e)
        {
            this.numd_pvp.Value = this.numd_costo.Value + (this.numd_costo.Value * this.numd_utilidad.Value)/100;
        }

        private void numd_utilidad_ValueChanged(object sender, EventArgs e)
        {
            this.numd_pvp.Value = this.numd_costo.Value + (this.numd_costo.Value * this.numd_utilidad.Value) / 100;
        }

        private void tbProductos_Click(object sender, EventArgs e)
        {
            
        }

        private void numd_desc_ValueChanged(object sender, EventArgs e)
        {
            this.numericUpDown1.Value = Convert.ToDecimal(this.numd_pvp.Value - (this.numd_pvp.Value * this.numd_desc.Value) / 100);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (this.checkBox1.Checked == true)
                this.panel4.Visible = true;
            else
                this.panel4.Visible = false;
        }

        private void btnnuevo3_Click(object sender, EventArgs e)
        {
            reset();
            btneliminar23.Enabled = false;
            this.btnexam.Visible = true;
            this.label1.Text="Ingreso de Productos";
            this.lblgrabar2.Text = "Grabar";
            this.btnguardarpd.Visible = true;

            this.btnmodificarprod.Visible = false;
        }

        private void ddlcate_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnguardarpd_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Articulos WHERE codigo ='" + this.txtcodigo.Text + "'";
            if (FuncionesGlobales.validar_existencia(sql) == true)
            {
                MessageBox.Show(" el codigo ya existe \n ingrese otro diferente");

            }
            else
            {
                if (this.txtcodigo.Text != "" && this.txtdescripcion.Text != "" && this.numd_costo.Value != 0)
                {


                    string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                    SqlConnection conn = new SqlConnection(cadena);
                    string sqlex = " INSERT INTO Articulos (codigo,referencia,descripcion,IVA,unidades,Fvencimiento,urlImagen,stock,categoria,prov_nombc,p_compra,pvp,porc_utilidad,descuento,desc_estado,venc_estado) VALUES (@codigo,@referencia,@descripcion,@IVA,@unidades,@Fvencimiento,@urlImagen,@stock,@categoria,@prov_nombc,@p_compra,@pvp,@porc_utilidad,@descuento,@desc_estado,@venc_estado)";

                    SqlCommand comando = new SqlCommand(sqlex, conn);

                    SqlParameter param = new SqlParameter();
                    param.ParameterName = "@codigo";
                    param.SqlDbType = SqlDbType.VarChar;
                    param.Size = 38;
                    param.SqlValue = this.txtcodigo.Text;
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@referencia";
                    param.SqlDbType = SqlDbType.Char;
                    param.Size = 10;
                    param.SqlValue = this.txtreferencia.Text;
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@descripcion";
                    param.SqlDbType = SqlDbType.VarChar;
                    param.Size = 50;
                    param.SqlValue = this.txtdescripcion.Text;
                    comando.Parameters.Add(param);


                    param = new SqlParameter();
                    param.ParameterName = "@IVA";
                    param.SqlDbType = SqlDbType.Int; ;
                    param.SqlValue = this.ddliva.SelectedIndex;
                    comando.Parameters.Add(param);


                    param = new SqlParameter();
                    param.ParameterName = "@unidades";
                    param.SqlDbType = SqlDbType.VarChar;
                    param.Size = 50;
                    param.SqlValue = this.ddlunidad.Text;
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@Fvencimiento";
                    param.SqlDbType = SqlDbType.DateTime;
                    param.Size = 10;
                    param.SqlValue = this.dateTimePicker1.Text;
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@urlImagen";
                    param.SqlDbType = SqlDbType.VarChar;
                    param.Size = 200;
                    if (this.pictureBox1.Image == pictureBox1.ErrorImage)
                    {
                        param.SqlValue = "";
                    }
                    else
                    {
                        param.SqlValue = this.openFileDialog1.FileName.ToString();
                    }
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@stock";
                    param.SqlDbType = SqlDbType.Decimal;
                    if (this.txtstock.Text != "")
                    {
                        param.SqlValue = this.txtstock.Text.Replace(".", ",");
                    }
                    else
                    {
                        param.SqlValue = 0;
                    }
                        comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@categoria";
                    param.SqlDbType = SqlDbType.VarChar;
                    param.Size = 50;
                    param.SqlValue = this.ddlcate.Text;
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@prov_nombc";
                    param.SqlDbType = SqlDbType.VarChar;
                    param.Size = 50;
                    param.SqlValue = this.txtprov.Text;
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@p_compra";
                    param.SqlDbType = SqlDbType.Decimal;
                    param.SqlValue = Convert.ToDecimal(this.numd_costo.Value);
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@pvp";
                    param.SqlDbType = SqlDbType.Decimal;
                    param.SqlValue = Convert.ToDecimal(this.numd_pvp.Value);
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@porc_utilidad";
                    param.SqlDbType = SqlDbType.Decimal;
                    param.SqlValue = Convert.ToDecimal(this.numd_utilidad.Value);
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@descuento";
                    param.SqlDbType = SqlDbType.Decimal;
                    if (this.checkBox1.Checked == true)
                        param.SqlValue = Convert.ToDecimal(this.numd_desc.Value);
                    else
                        param.SqlValue = 0;
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@desc_estado";
                    param.SqlDbType = SqlDbType.Char;
                    param.Size = 1;
                    if (this.checkBox1.Checked == true)
                        param.SqlValue = 'A';
                    else
                        param.SqlValue = 'I';
                    comando.Parameters.Add(param);

                    param = new SqlParameter();
                    param.ParameterName = "@venc_estado";
                    param.SqlDbType = SqlDbType.Char;
                    param.Size = 1;
                    if (this.checkBox2.Checked == true)
                        param.SqlValue = 'A';
                    else
                        param.SqlValue = 'I';
                    comando.Parameters.Add(param);


                    conn.Open();
                    comando.ExecuteNonQuery();
                    conn.Close();

                    DialogResult reply = new DialogResult();
                    reply = MessageBox.Show("El Producto fue ingresado correctamente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    this.tabControl1.SelectedIndex = 0;
                }
                else
                {
                    if (this.txtcodigo.Text == "")
                    {
                        MessageBox.Show("ingrese el código del producto");
                    }else
                        if(this.txtdescripcion.Text =="")
                        {
                            MessageBox.Show("El producto debe tener una descripción");
                        }else
                        {
                            MessageBox.Show("Debe ingresar el costo del producto");
                        }

                }
            }
        }

       
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (this.checkBox2.Checked == true)
                this.dateTimePicker1.Visible = true;
            else
                this.dateTimePicker1.Visible = false;
        }

        private void btncerrar3_Click(object sender, EventArgs e)
        {
            reset();
            this.tabControl1.SelectedIndex = 0;
            cargar_datos();
        }

        private void btneliminar23_Click(object sender, EventArgs e)
        {
            DialogResult reply = new DialogResult();
            reply = MessageBox.Show("¿Eliminar Producto?", "Confimacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            if (reply == DialogResult.Yes)
            {
                int fila = this.dataGridView1.CurrentCell.RowIndex;
                string codigo = Convert.ToString(this.dataGridView1.Rows[fila].Cells["codigo"].Value);
                string sql = "DELETE FROM Articulos WHERE codigo = " + codigo;


                string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conn = new SqlConnection(cadena);
                SqlCommand comando = new SqlCommand(sql, conn);
                conn.Open();
                comando.ExecuteNonQuery();
                conn.Close();
                this.tabControl1.SelectedIndex = 0;
            }
        }

        private void btnmodificarprod_Click(object sender, EventArgs e)
        {
            if (this.txtcodigo.Text != "" && this.txtdescripcion.Text != "" && this.numd_costo.Value != 0)
            {


                string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conn = new SqlConnection(cadena);
                string sql = " UPDATE Articulos SET codigo = @codigo ,referencia = @referencia,descripcion = @descripcion, IVA = @IVA, unidades = @unidades, Fvencimiento = @Fvencimiento, urlImagen = @urlImagen, stock = @stock, categoria = @categoria, prov_nombc = @prov_nombc, p_compra = @p_compra, pvp = @pvp, porc_utilidad = @porc_utilidad, descuento = @descuento, desc_estado = @desc_estado, venc_estado = @venc_estado WHERE codigo = '" + this.label10.Text + "'";

                SqlCommand comando = new SqlCommand(sql, conn);

                SqlParameter param = new SqlParameter();
                param.ParameterName = "@codigo";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtcodigo.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@referencia";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 10;
                param.SqlValue = this.txtreferencia.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@descripcion";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtdescripcion.Text;
                comando.Parameters.Add(param);


                param = new SqlParameter();
                param.ParameterName = "@IVA";
                param.SqlDbType = SqlDbType.Int; ;
                param.SqlValue = this.ddliva.SelectedIndex;
                comando.Parameters.Add(param);


                param = new SqlParameter();
                param.ParameterName = "@unidades";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.ddlunidad.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@Fvencimiento";
                param.SqlDbType = SqlDbType.Date;
                param.Size = 10;
                param.SqlValue = this.dateTimePicker1.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@urlImagen";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 200;
                param.SqlValue = this.openFileDialog1.FileName.ToString();
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@stock";
                param.SqlDbType = SqlDbType.Decimal;
                if (this.txtstock.Text != "")
                {
                    param.SqlValue = this.txtstock.Text.Replace(".", ",");
                }
                else
                {
                    param.SqlValue = 0;
                }
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@categoria";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.ddlcate.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@prov_nombc";
                param.SqlDbType = SqlDbType.VarChar;
                param.Size = 50;
                param.SqlValue = this.txtprov.Text;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@p_compra";
                param.SqlDbType = SqlDbType.Decimal;
                param.SqlValue = Convert.ToDecimal(this.numd_costo.Value);
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@pvp";
                param.SqlDbType = SqlDbType.Decimal;
                param.SqlValue = Convert.ToDecimal(this.numd_pvp.Value);
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@porc_utilidad";
                param.SqlDbType = SqlDbType.Decimal;
                param.SqlValue = Convert.ToDecimal(this.numd_utilidad.Value);
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@descuento";
                param.SqlDbType = SqlDbType.Decimal;
                if (this.checkBox1.Checked == true)
                    param.SqlValue = Convert.ToDecimal(this.numd_desc.Value);
                else
                    param.SqlValue = 0;
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@desc_estado";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 1;
                if (this.checkBox1.Checked == true)
                    param.SqlValue = 'A';
                else
                    param.SqlValue = 'I';
                comando.Parameters.Add(param);

                param = new SqlParameter();
                param.ParameterName = "@venc_estado";
                param.SqlDbType = SqlDbType.Char;
                param.Size = 1;
                if (this.checkBox2.Checked == true)
                    param.SqlValue = 'A';
                else
                    param.SqlValue = 'I';
                comando.Parameters.Add(param);


                conn.Open();
                comando.ExecuteNonQuery();
                conn.Close();

                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("Los datos fueron actualizados correctamente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                this.tabControl1.SelectedIndex = 0;
            }
            else
            {
                if (this.txtcodigo.Text == "")
                {
                    MessageBox.Show("ingrese el código del producto");
                }
                else
                    if (this.txtdescripcion.Text == "")
                    {
                        MessageBox.Show("El producto debe tener una descripción");
                    }
                    else
                    {
                        MessageBox.Show("Debe ingresar el costo del producto");
                    }

            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dataGridView1.Columns[e.ColumnIndex].Name == "IR")
                    this.tabControl1.SelectedIndex = 1;
            }
            catch
            { 
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cargar_datos();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tipo_busqueda;
            tipo_busqueda = Convert.ToString(this.ddlbuscar.SelectedValue);
            string sql = ("Select * FROM Articulos WHERE " + tipo_busqueda + " LIKE '%" + txtBus.Text + "%'");
            DataTable dt = Comunes.ConsultaDatos(sql);
            this.dataGridView1.DataSource = dt;
            this.dataGridView1.Show();
            this.dataGridView1.AutoResizeColumns();
        }

        private void btnsalir2_Click(object sender, EventArgs e)
        {
            Tienda.ActiveForm.BringToFront();

            this.Close();
        }

        private void cbcomprabus_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (cbcomprabus.SelectedIndex == 0)
            {
                visible_ordn(1);                
            }
            else
                if (cbcomprabus.SelectedIndex == 1)
                {
                    visible_ordn(2);
                }
                else
                    if (cbcomprabus.SelectedIndex == 2)
                    {
                        visible_ordn(3);
                    }
                    else
                        if (cbcomprabus.SelectedIndex == 3)
                        {
                            visible_ordn(4);
                        }
                        else
                            if (cbcomprabus.SelectedIndex == 4 || cbcomprabus.SelectedIndex == 5)
                            {
                                visible_ordn(5);
                            }
                            else
                                if (cbcomprabus.SelectedIndex == 6)
                                {
                                    visible_ordn(6);
                                }
        }

        private void btnnuevo_Click(object sender, EventArgs e)
        {
            modo = 0;
            frmCompra frmcomp = new frmCompra();
            if (frmcomp.ShowDialog() == DialogResult.Cancel)
            {
                cargar_datoscompra();
            }
        }

        private void ddlbuscar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            cargar_datoscompra();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string tipo_bus;
            tipo_bus = Convert.ToString(this.cbcomprabus.SelectedValue);
            string sql = "SELECT cod_compra,tipo_docu,fecha,total,Proveedor.nomb_comercial,estadof FROM Compra,Proveedor WHERE Proveedor.cod_prov = Compra.cod_proveedor";
            int opc = this.cbcomprabus.SelectedIndex;
            switch(opc)
            {
                case 0:
                sql += " AND " + tipo_bus + " >= " + this.txtndes.Text + " AND " + tipo_bus + " <= " + txthasta.Text;
                break;
                case 1:
                    sql += " AND " + tipo_bus + " >= '" + this.dateTimePicker2.Text + "' AND " + tipo_bus + " <= '" + this.dateTimePicker3.Text+"'";
                    break;
                case 2:
                    if(this.cmbprovee.SelectedIndex == 0)
                    sql += " AND Proveedor.RUC LIKE '%" + this.txtprove.Text + "%'";
                    else
                        if(this.cmbprovee.SelectedIndex ==1)
                            sql += " AND Proveedor.razon_social LIKE '%" + this.txtprove.Text + "%'";
                        else
                            if(this.cmbprovee.SelectedIndex == 2)
                                sql += " AND Proveedor.nomb_comercial LIKE '%"+this.txtprove.Text+"%'";
                    break;
                case 3:
                    string monto = Convert.ToString(numericUpDown2.Value);
                    sql += " AND " + tipo_bus + " >= " +monto ;
                    break;
                case 4:
                    sql += " AND estadof = 'C'";
                    break;
                case 5:
                    sql += " AND estadof = 'P'";
                    break;
                case 6:
                    sql += " AND ns3 ='" + this.txtnum_docu.Text + "'";
                    break;
            }
            cargar_datoscompra2(sql);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentCell != null)
            {
                int fila = dataGridView2.CurrentCell.RowIndex;
                codigo_comp = Convert.ToString(dataGridView2.Rows[fila].Cells["num_compra"].Value);
            }
            modo = 1;
            frmCompra frmcomp = new frmCompra();
            if (frmcomp.ShowDialog() == DialogResult.Cancel)
            {
                cargar_datoscompra();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentCell != null)
            {
                int fila = dataGridView2.CurrentCell.RowIndex;
                codigo_comp = Convert.ToString(dataGridView2.Rows[fila].Cells["num_compra"].Value);
            }
            prim = 2;
            modo = 1;
            frmCompra frmc = new frmCompra();
            frmc.ShowDialog();

            prim = 0;
        }

        private void btncanc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Tienda.form_modo = 2;
            frmPago frmpag = new frmPago();
            int fila = this.dataGridView2.CurrentCell.RowIndex;
            codigo_comp = Convert.ToString(this.dataGridView2.Rows[fila].Cells["num_compra"].Value);
            if (Convert.ToString(this.dataGridView2.Rows[fila].Cells["estadof"].Value) != "C")
            {
                if (frmpag.ShowDialog() == DialogResult.Cancel)
                {
                    Tienda.form_modo = 0;
                    codigo_comp = "";
                    cargar_datoscompra();
                }
            }
            else
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("La Compra no tiene saldo pendiente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            modo_prov = 1;
            Buscarproveedor frmprove = new Buscarproveedor();
            if (frmprove.ShowDialog() == DialogResult.Cancel)
            {
                this.txtprov.Text = nomb_proveedor;
            }
        }

        private void txtcodigo_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void txtstock_KeyPress(object sender, KeyPressEventArgs e)
        {
            FuncionesGlobales.validar_solo_numeros(sender, e);
        }
        }
    }

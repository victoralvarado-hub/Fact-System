using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace Fact_System

{   
    public partial class Facturacion : Form
    {            
        public static string codigo;
        public static string codigo_prod;
        public static string nombre;
        public static string dir;
        public static string id;
        public static decimal suma;
        public static decimal suma0;
        public static decimal suma12;
        public static decimal stocktemp;
        public static decimal conteo;
        public static decimal descuentodet;
        public static string cod_docu;
        public static string sqlb;
        public DataTable dt_detalle = new DataTable();
        public static int modo = 0;

        public static string cliente;
        public static string serie_fact;
        public static string docu_tipo;

        public static string num_diario;
        public static string fecha1;
        public static string referencia1;
        public static string total_ast;
        public static string coment;
        public static string saldo1;


        public static decimal C;
        public static decimal j;
        public static decimal R;
        public static decimal n;
        public static decimal m;
        public static decimal nm;

           
       
        public Facturacion()
        {
            InitializeComponent();
          
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        void set_datos()
        {
            referencia1 = "Venta/ "+comboBox1.Text+" Nro" +txts3.Text+ " pago " + comboBox2.Text;
            fecha1 = dateTimePicker1.Text;
            total_ast = num_total.Value.ToString();
            total_ast = total_ast.Replace(",", ".");
            coment = "Venta de Productos";
        }


        decimal get_saldo(string cod)
        {
            decimal sald;


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn = new SqlConnection(cadena);
            conn.Open();
            string sql3 = "SELECT saldo FROM Cuentas WHERE cod_cuenta =" + cod;
            SqlDataAdapter da = new SqlDataAdapter(sql3, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            int fil = dt.Rows.Count - 1;
            DataRow dr = dt.Rows[fil];
            sald = Convert.ToDecimal(dr["saldo"]);

            conn.Close();
            return sald;
        }


        void guardarasiento()
        {
            set_datos();
            decimal sal1 = 0;
            decimal sal2 = 0;
            string sql = "INSERT INTO Diario (referencia,fecha) VALUES ('";
            sql += referencia1 + "','" + fecha1 + "')";
            Comunes.IngresarDatos(sql);



            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn = new SqlConnection(cadena);
            conn.Open();
            string sql3 = "SELECT num_diario FROM Diario";
            SqlDataAdapter da = new SqlDataAdapter(sql3, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            int fil = dt.Rows.Count - 1;
            DataRow dr = dt.Rows[fil];
            num_diario = dr["num_diario"].ToString();
            conn.Close();
            string sql2 = "INSERT INTO Asiento (cod_cuenta,debito,credito,num_diario,coment) VALUES (";
            if (this.comboBox2.SelectedIndex == 0)
            {
                sql2 += "11050,";
                sal1 = get_saldo("11050");
            }
            else
                if (this.comboBox2.SelectedIndex == 1)
                {
                    sql2 += "13000,";
                    sal1 = get_saldo("13000");
                }
            total_ast = total_ast.Replace(".", ",");  
            sal1 = sal1 + Convert.ToDecimal(total_ast);
            saldo1 = sal1.ToString();
            saldo1 = saldo1.Replace(",", ".");
            total_ast = total_ast.Replace(",", ".");    
            sql2 += total_ast + ",null," + num_diario + ",'" + coment + "')";
            Comunes.IngresarDatos(sql2);            
            string sqlsaldo1 = "UPDATE Cuentas SET saldo =" + saldo1 + " WHERE cod_cuenta = ";
             if (this.comboBox2.SelectedIndex == 0)
            {
                sqlsaldo1 += "11050";
            }
            else
                if (comboBox2.SelectedIndex == 1)
                {
                    sqlsaldo1 += "13000";
                }
            Comunes.actuaDatos(sqlsaldo1);
            string sql4 = "INSERT INTO Asiento (cod_cuenta,debito,credito,num_diario,coment) VALUES (";
             
            sql4+= "41100,null,"+total_ast+","+num_diario+",'"+coment+"')";
                    Comunes.IngresarDatos(sql4);
                    sal2 = get_saldo("41100");
                    total_ast = total_ast.Replace(".", ",");
                    sal2 = sal2 + Convert.ToDecimal(total_ast);
                    saldo1 = sal2.ToString();
                    saldo1 = saldo1.Replace(",", ".");
                    string sqlsaldo2 = "UPDATE Cuentas SET saldo =" + saldo1 +" WHERE cod_cuenta = 41100";
                    Comunes.actuaDatos(sqlsaldo2);      


        }


        private void btnagreCL_Click(object sender, EventArgs e)
        {
            Clientes frmcliente = new Clientes();
            frmcliente.Show();   
        }


        private void button4_Click(object sender, EventArgs e)
        {
            Tienda.ActiveForm.BringToFront();
            this.Close(); 
        }

        void serie()
        {
            int nums3 = 0;
            this.txts1.Text = "001";
            this.txts2.Text = "001";
            if (this.dgvdocu.CurrentCell != null)
            {
                int fila = this.dgvdocu.Rows.Count -1;
                if (Convert.ToString(this.dgvdocu.Rows[fila].Cells["num_s3"].Value) != "" )
                {
                    nums3 = Convert.ToInt32(this.dgvdocu.Rows[fila].Cells["num_s3"].Value) + 1;
                    if (nums3 <= 9)
                        this.txts3.Text = "000000";
                    else
                        if (nums3 <= 99)
                            this.txts3.Text = "00000";
                        else
                            if (nums3 <= 999)
                                this.txts3.Text = "0000";
                            else
                                if (nums3 <= 9999)
                                    this.txts3.Text = "000";
                                else
                                    if (nums3 <= 99999)
                                        this.txts3.Text = "00";
                                    else
                                        if (nums3 <= 999999)
                                            this.txts3.Text = "0";
                                        else
                                            if (nums3 <= 9999999)
                                                this.txts3.Text = "";
                    this.txts3.Text += Convert.ToString(nums3);                        
                }
                else
                {
                    this.txts3.Text = "0000001";
                }
            }else
                this.txts3.Text = "0000001";
         }


      
        private void btnbusCL_Click(object sender, EventArgs e)
        {
            Buscarcliente frmBusCliente = new Buscarcliente();         
            if (frmBusCliente.ShowDialog() == DialogResult.Cancel)
            {
                /*Conexion cadena = new Conexion();
                SqlConnection Conn = new SqlConnection(cadena.chain());
                string sql = ("Select * FROM Cliente WHERE estado = 'A' AND codigo LIKE '%" + codigo + "%'");
                SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
                DataTable dt = new DataTable();
                da.Fill(dt);*/
                this.txtnombrecl.Text = nombre;
                this.txtdir.Text = dir;             
                this.txtID.Text = id;               
            }

        }


        void Configurar_tabla()
        {
           DataColumn dc0 = new DataColumn("codigo", System.Type.GetType("System.String"));
            DataColumn dc1 = new DataColumn("descripcion", System.Type.GetType("System.String"));
            DataColumn dc2 = new DataColumn("cantidad", System.Type.GetType("System.Decimal"));
            DataColumn dc3 = new DataColumn("precio",System.Type.GetType("System.Decimal"));
            DataColumn dc4 = new DataColumn("total", System.Type.GetType("System.Decimal"));
            DataColumn dc5 = new DataColumn("tarifa", System.Type.GetType("System.String"));


            dt_detalle.Columns.Add(dc0);
            dt_detalle.Columns.Add(dc1);
            dt_detalle.Columns.Add(dc2);
            dt_detalle.Columns.Add(dc3);
            dt_detalle.Columns.Add(dc4);
            dt_detalle.Columns.Add(dc5);
            this.dataGridView1.DataSource = dt_detalle;
        }


        void agregar_datos()
        {
            if (this.txtcodp.Text != "" && this.txtsubtot.Text != "" && Convert.ToDecimal(this.txtstock.Text) > 0 && this.numCant.Value <= Convert.ToDecimal(this.txtstock.Text))
            {
              /*  int fila = this.dataGridView2.CurrentCell.RowIndex;
                
                string iva = Convert.ToString(this.dataGridView2.Rows[fila].Cells["IVA"].Value);
            string sql = "INSERT INTO Detalle Values('" + this.txtcodp.Text;
            if(iva=="1")
                sql += "','i" + this.txtdescrip.Text;
            else
                sql += "','" + this.txtdescrip.Text;
            sql += "'," + Convert.ToString(this.numCant.Value);            
            sql += ",'" + this.txtpvp.Text;
                sql += "','57','0','11')";*/
            
                /*if (iva == "1")
            {
                sql += "'i" + this.txtdescrip.Text + "'";
            }
            else
            {
                sql += "'" + this.txtdescrip.Text + "'";
            }
                sql+= "," + Convert.ToString(this.numCant.Value) + "," + this.txtpvp.Text;
                sql+= "," + this.txtsubtot.Text;
                sql+= "," + iva + ",11)";

                Comunes.IngresarDatos(sql);*/

            DataRow dr = dt_detalle.NewRow();
            descuentodet = 0;   
            int fila = this.dataGridView2.CurrentCell.RowIndex;
            string iva = Convert.ToString(this.dataGridView2.Rows[fila].Cells["IVA"].Value);
            dr[0] = this.txtcodp.Text;
                if(iva=="1")
            dr[1] = "i"+this.txtdescrip.Text;
                else
            dr[1] =this.txtdescrip.Text;
            dr[2] = Convert.ToDecimal(this.numCant.Value);
            dr[3] = Convert.ToDecimal(this.txtpvp.Text);            
            dr[4] = Convert.ToDecimal(this.txtsubtot.Text);
            dr[5] = iva; 
            dt_detalle.Rows.Add(dr);
            descuentodet = this.num_desc.Value + (Convert.ToDecimal(this.txtsubtot.Text) * Convert.ToDecimal(this.dataGridView2.Rows[fila].Cells["descuento"].Value) / 100);//Convert.ToDecimal(this.txtdescuento.Text)+( Convert.ToDecimal(this.txtsubtot.Text) * Convert.ToDecimal(this.dataGridView2.Rows[fila].Cells["descuento"].Value))/100;

            this.num_desc.Value = descuentodet;//this.txtdescuento.Text = Convert.ToString(descuentodet);

            suma = sumatot(this.dataGridView1, suma);

            this.num_subt.Value = suma;//this.txtsubtotal2.Text = Convert.ToString(suma);
            suma0 = sumatot2(this.dataGridView1, suma0, 0);
            this.num_base0.Value = suma0;//this.txtbase0.Text = Convert.ToString(suma0);
            suma12 = sumatot2(this.dataGridView1, suma12, 1);
            this.num_base12.Value = suma12;//this.txtbase12.Text = Convert.ToString(suma12);
            decimal iva12 =0;
            this.num_desc.Value = descuentodet;//this.txtdescuento.Text = Convert.ToString(descuentodet);
            decimal bas12 = 0;

            bas12 = this.num_base12.Value - descuentodet;//bas12 = Convert.ToDecimal(this.txtbase12.Text) - Convert.ToDecimal(descuentodet);
            iva12 = (bas12 * 12) / 100;



            this.num_iva.Value = iva12;//this.txtIVA.Text = Convert.ToString(iva12);
            decimal sumatot3 = suma0 + suma12 + iva12 - this.num_desc.Value;//Convert.ToDecimal(this.txtdescuento.Text);
            this.num_total.Value = sumatot3;//this.txttotal.Text = Convert.ToString(sumatot3);

            this.txtcodp.Text = "";    
                
            }
            else
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("No hay stock suficiente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }

                
        }


        void cargar_datos1(DataGridView dgv)
        {

            int fila = dgv.CurrentCell.RowIndex;
            int codigofact = Convert.ToInt32(dgv.Rows[fila].Cells["cod_doc"].Value);
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM Detalle WHERE cod_fact = " + codigofact); 
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = false;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
            }
        }

        void cargar_ddl()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM busqueda4 WHERE estado = 'A'");
            if (dt != null)
            {
                this.ddlbuscar.DataSource = dt;
                this.ddlbuscar.DisplayMember = "descripcion_b";
                this.ddlbuscar.ValueMember = "id_busqueda";

            }
        }

        private void Facturacion_Load(object sender, EventArgs e)
        {
            this.comboBox1.SelectedIndex = 1;
            this.comboBox2.SelectedIndex = 0;
            this.dateTimePicker2.Value = DateTime.Now;
            this.dateTimePicker1.Value = DateTime.Today;
            cargar_ddl();
            this.cmbtipo_doc.SelectedIndex = 0;
            string sql = "Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente";
            cargar_datosfact(sql);           
            Configurar_tabla();
        }

        void cargar_datosfact(string sql)
        {

            DataTable dt = Comunes.ConsultaDatos(sql); /*AND Cuenta >= 11100 AND Cuenta <= 11999*/
            if (dt != null)
            {
                this.dataGridView3.AutoGenerateColumns = false;
                this.dataGridView3.DataSource = dt;
                this.dataGridView3.Show();
            }
        }

        void cargar_datosdocu(string sql)
        {
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dgvdocu.AutoGenerateColumns = true;
                this.dgvdocu.DataSource = dt;
                this.dgvdocu.Show();
                this.dgvdocu.Visible = false;
            }
        }


        private void btnprod_Click(object sender, EventArgs e)
        {
            Buscarproductos frmproduc = new Buscarproductos();
            if (frmproduc.ShowDialog() == DialogResult.Cancel)
            {
                this.txtcodp.Text = codigo_prod;
            }
        }


        private void txtcodp_TextChanged(object sender, EventArgs e)
        {




                string sql = ("Select * FROM Articulos WHERE codigo LIKE '" + txtcodp.Text + "'");
                DataTable dt = Comunes.ConsultaDatos(sql);
                this.dataGridView2.DataSource = dt;
                this.dataGridView2.Show();
                if (this.dataGridView2.CurrentCell != null)
                {
                    int fila = this.dataGridView2.CurrentCell.RowIndex;
                    
                    this.txtdescrip.Text = Convert.ToString(this.dataGridView2.Rows[fila].Cells["descripcion"].Value);
                    conteo = contador(dataGridView1, conteo, Convert.ToString(this.txtcodp.Text));
                    stocktemp = Convert.ToDecimal(this.dataGridView2.Rows[fila].Cells["stock"].Value)-conteo;
                    this.txtstock.Text = Convert.ToString(stocktemp);
                    this.txtpvp.Text = Convert.ToString(this.dataGridView2.Rows[fila].Cells["pvp"].Value);
                    this.numCant.Value = 1;
                    try
                    {
                        if (Convert.ToString(this.dataGridView2.Rows[fila].Cells["urlImagen"].Value) != "")
                        {
                            this.pictureBox1.Image = Image.FromFile(Convert.ToString(this.dataGridView2.Rows[fila].Cells["urlImagen"].Value));
                        }
                        else
                            this.pictureBox1.Image = this.pictureBox1.ErrorImage;
                    }
                    catch
                    {
                        this.pictureBox1.Image = this.pictureBox1.ErrorImage;
                    }
                    this.numCant.ReadOnly = false;
                    decimal subtot = 0;
                    subtot = this.numCant.Value * Convert.ToDecimal(this.txtpvp.Text);
                    this.txtsubtot.Text = Convert.ToString(subtot);

                   
                }
                else
                {
                    this.txtdescrip.Text = "";
                    this.txtpvp.Text = "";
                    this.txtstock.Text = "";
                    this.pictureBox1.Image = this.pictureBox1.ErrorImage;
                    this.numCant.Value = 1;
                    this.txtsubtot.Text = "";
                    this.numCant.ReadOnly = true;

                }
            
           
        }

        private void txtcodp_RightToLeftChanged(object sender, EventArgs e)
        {
           
        }

        private void txtcodp_Leave(object sender, EventArgs e)
        {

        }

        private void numCant_ValueChanged(object sender, EventArgs e)
        {
            if (this.dataGridView2.CurrentCell != null)
            {
                this.numCant.ReadOnly = false;
                if (Convert.ToDecimal(this.txtstock.Text) > 0)
                {
                    decimal subtot = 0;
                    subtot = this.numCant.Value * Convert.ToDecimal(this.txtpvp.Text);
                    this.txtsubtot.Text = Convert.ToString(subtot);
                }
            }
            else
            {
                this.numCant.Value = 1;
                this.numCant.ReadOnly = true;
            }
        }


        decimal sumatot(DataGridView dgv, decimal sum)
        {
            sum = 0;
            for (int i = 0; i <= dgv.Rows.Count - 1; i++)
            {
                sum += Convert.ToDecimal(dgv.Rows[i].Cells[4].Value);

            }
            return (sum);
        }


        decimal sumatot2(DataGridView dgv, decimal sum,int porc)
        {
            sum = 0;
            int porc2=0;
            for (int i = 0; i <= dgv.Rows.Count - 1; i++)
            {
                porc2=Convert.ToInt16(dgv.Rows[i].Cells[5].Value);
                if (porc2 == porc)
                {
                    sum += Convert.ToDecimal(dgv.Rows[i].Cells[4].Value);
                }

            }
            return (sum);
        }


        decimal contador(DataGridView dgv, decimal cont,string cod)
        {
            cont = 0;
            for (int i = 0; i <= dgv.Rows.Count - 1; i++)
            {
                string cod2 = Convert.ToString(dgv.Rows[i].Cells[0].Value);
                if ( cod2 == cod)
                {
                    cont += Convert.ToDecimal(dgv.Rows[i].Cells[2].Value);
                }

            }
            return (cont);
        }


        void visible2(int opc)
        {
            switch(opc)
            {
                case 0:
                    this.txttipo_doc.Visible = true;
                    this.txthora.Visible = true;
                    this.txttipo_pago.Visible = true;
                    this.txtfecha_pago.Visible = true;
                    this.txtfecha.Visible=true;
                    this.comboBox1.Visible = false;
                    this.dateTimePicker1.Visible = false;
                    this.comboBox2.Visible = false;
                    this.dateTimePicker2.Visible = false;
                    this.button9.Visible = true;
                    this.button7.Enabled = false;
                    this.label18.Enabled = false;
                    this.label16.Text = "Imprimir";
                    break;

                case 1:
                    this.txttipo_doc.Visible = false;
                    this.txthora.Visible = false;
                    this.txttipo_pago.Visible = false;
                    this.txtfecha_pago.Visible = false;
                    this.txtfecha.Visible = false;
                    this.comboBox1.Visible = true;
                    this.dateTimePicker1.Visible = true;
                    this.comboBox2.Visible = true;
                    this.dateTimePicker2.Visible = true;
                    this.button9.Visible = false;
                    this.button7.Enabled = true;
                    this.label18.Enabled = true;
                    this.label16.Text = "Gurdar e \nImprimir";
                    break;
        }
        }


        void visible()
        {
            this.lblfact.Visible = false;
            this.lblnota.Visible = false;
            this.lbldoc.Visible = false;
            this.txts.Visible = false;
            this.txtss.Visible = false;
            this.txtsss.Visible = false;
            this.lbls.Visible = false;
            this.lblss.Visible = false;
            this.lbldesde.Visible = false;
            this.lblhasta.Visible = false;
            this.dtpdesd.Visible = false;
            this.dtphast.Visible = false;
            this.lblcm.Visible = false;
            this.cmbcliente.Visible = false;
            this.txtcriterio.Visible = false;
            this.numericUpDown1.Visible = false;
        }
        void visibledoc()
        {
            this.txts.Visible = true;
            this.txtss.Visible = true;
            this.txtsss.Visible = true;
            this.lbls.Visible = true;
            this.lblss.Visible = true;
        }

        void reset()
        {
            this.dateTimePicker1.Value = DateTime.Today;
            this.dateTimePicker2.Value = DateTime.Now;
            this.txtnombrecl.Text = "";
            this.txtdir.Text = "";
            this.txtID.Text = "";
            this.num_subt.Value = 0;
            this.num_base0.Value = 0;
            this.num_base12.Value = 0;
            this.num_desc.Value = 0;
            this.num_iva.Value = 0;
            this.num_total.Value = 0;
        }

        private void numCant_Enter(object sender, EventArgs e)
        {
            this.numCant.Select(0,999);
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (txtcodp.Text != "")
            {
                agregar_datos();
            }
            else
            {
                MessageBox.Show("Ingrese codigo del producto");
            }
            
        }

        private void dataGridView1_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {


            this.txtdescuento.Text = Convert.ToString(descuentodet);

        }

        private void txtsubtotal2_TextChanged(object sender, EventArgs e)
        {
           
            
        }

        private void txtbase12_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.comboBox2.SelectedIndex == 1)
            {
                this.label22.Visible = true;                
                this.dateTimePicker3.Visible = true;
                this.groupBox6.Visible = true;


                this.numPago.Value = 0;
                this.comboBox3.SelectedIndex = 0;
            }else
                if (this.comboBox2.SelectedIndex == 0)
                {
                    this.comboBox3.SelectedIndex = 0;
                    this.groupBox6.Visible = false;
                    this.label22.Visible = false;

                    this.dateTimePicker3.Visible = false;

                }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sql;
            sql = "SELECT tipo_doc,num_s1,num_s2,num_s3 FROM Factura";
            if (this.comboBox1.SelectedIndex == 0)
            {
                sql += " WHERE tipo_doc = 'Factura'";
                
            }else
                if (this.comboBox1.SelectedIndex == 1)
                {
                    sql += " WHERE tipo_doc = 'Nota de Venta'";
                }
            cargar_datosdocu(sql);
            serie();

        }

        private void ddlbuscar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.ddlbuscar.SelectedIndex == 0)
            {
                try
                {
                    if (this.cmbtipo_doc.SelectedIndex == 1)
                    {
                        visible();
                        visibledoc();
                        this.lblfact.Visible = true;
                    }
                    else
                        if (this.cmbtipo_doc.SelectedIndex == 2)
                        {
                            visible();
                            visibledoc();
                            this.lblnota.Visible = true;

                        }
                        else
                        {
                            visible();
                            visibledoc();
                            this.lbldoc.Visible = true;
                        }

                }
                catch
                { }
                
            }else
            if (this.ddlbuscar.SelectedIndex == 1)
            {

                visible();
                this.lbldesde.Visible = true;
                this.lblhasta.Visible = true;
                this.dtphast.Value = DateTime.Today;
                this.dtphast.Visible = true;
                this.dtpdesd.Value = DateTime.Today;
                this.dtpdesd.Visible = true;
            }
            else
                if (this.ddlbuscar.SelectedIndex == 2)
                {

                    visible();                    
                    this.lblcm.Text = "Cliente:";                    
                    this.lblcm.Visible = true;                    
                    this.cmbcliente.Visible = true;
                    this.cmbcliente.SelectedIndex = 0;
                    this.txtcriterio.Visible = true;
                }
                else
                    if (this.ddlbuscar.SelectedIndex == 3)
                    {

                        visible();
                        this.lblcm.Text = "Monto mayor o igual a:";
                        this.lblcm.Visible = true;
                        this.numericUpDown1.Visible = true;
                    }
                    else
                        if (this.ddlbuscar.SelectedIndex == 4)
                        {

                            visible();
                        }
                        else
                            if (this.ddlbuscar.SelectedIndex == 5)
                            {

                                visible();
                            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void cmbtipo_doc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sql = "Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente";
            if (this.cmbtipo_doc.SelectedIndex == 0)
            {
                this.ddlbuscar.SelectedIndex = 0;
                visible();
                visibledoc();
                this.lbldoc.Visible = true;
                cargar_datosfact(sql);
            }
            else
                if (this.cmbtipo_doc.SelectedIndex == 1)
                {
                    this.ddlbuscar.SelectedIndex = 0;
                    visible();
                    visibledoc();                   
                    this.lblfact.Visible = true;
                    sql +=" AND tipo_doc LIKE '%Factura%'";
                    cargar_datosfact(sql);
                }
                else
                    if (this.cmbtipo_doc.SelectedIndex == 2)
                    {
                        this.ddlbuscar.SelectedIndex = 0;
                        visible();
                        visibledoc();
                        this.lblnota.Visible = true;
                        sql +=" AND tipo_doc LIKE '%Nota de Venta%'";
                        cargar_datosfact(sql);
                    }
        }

        private void btnnuevo_Click(object sender, EventArgs e)
        {
            modo = 1;
            visible2(1);
            string sql;
            sql = "SELECT tipo_doc,num_s1,num_s2,num_s3 FROM Factura";
            if (this.comboBox1.SelectedIndex == 0)
            {
                sql += " WHERE tipo_doc = 'Factura'";

            }
            else
                if (this.comboBox1.SelectedIndex == 1)
                {
                    sql += " WHERE tipo_doc = 'Nota de Venta'";
                }
            cargar_datosdocu(sql);
            serie();
            this.tbfactura.SelectedIndex = 1;
            this.dataGridView1.Enabled = true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
         
        }

        private void btnactualizar_Click(object sender, EventArgs e)
        {

        }

        void stock_update(DataGridView dgv)
        {
            for (int i = 0; i <= dgv.Rows.Count - 1; i++)
            {
                string cod;
                decimal stoc;
                cod = Convert.ToString(dgv.Rows[i].Cells[0].Value);
                stoc = Convert.ToDecimal(dgv.Rows[i].Cells[2].Value);
                update_invent(cod, stoc);

            }
        }

        void update_invent(string cod,decimal stoc)
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn = new SqlConnection(cadena);
            string sql = " UPDATE Articulos SET stock = stock - "+stoc+" WHERE codigo = '" + cod +"'";
            SqlCommand comando = new SqlCommand(sql, conn);
            conn.Open();
            comando.ExecuteNonQuery();
            conn.Close();
 
        }

        void guardar()
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn = new SqlConnection(cadena);
            string sql = " INSERT INTO Factura (tipo_doc,num_s1,num_s2,num_s3,fecha,hora,forma_pago,cod_cliente,cod_membrt,cod_autoriz,subtotal,base0,base12,des,IVA,total,estadof,pago,saldo,fecha_pago) VALUES(@tipo_doc,@num_s1,@num_s2,@num_s3,@fecha,@hora,@forma_pago,@cod_cliente,@cod_membrt,@cod_autoriz,@subtotal,@base0,@base12,@des,@IVA,@total,@estadof,@pago,@saldo,@fecha_pago)";

            SqlCommand comando = new SqlCommand(sql, conn);

            SqlParameter param = new SqlParameter();
            param.ParameterName = "@tipo_doc";
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = 50;
            param.SqlValue = this.comboBox1.Text;
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@num_s1";
            param.SqlDbType = SqlDbType.Char;
            param.Size = 3;
            param.SqlValue = this.txts1.Text;
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@num_s2";
            param.SqlDbType = SqlDbType.Char;
            param.Size = 3;
            param.SqlValue = this.txts2.Text;
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@num_s3";
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = 7;
            param.SqlValue = this.txts3.Text;
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@fecha";
            param.SqlDbType = SqlDbType.Char;
            param.Size = 10;
            param.SqlValue = this.dateTimePicker1.Text;//ojo
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@hora";
            param.SqlDbType = SqlDbType.Char;
            param.Size = 10;
            param.SqlValue = this.dateTimePicker2.Text;//ojo
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@forma_pago";
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = 20;
            param.SqlValue = this.comboBox2.Text;
            comando.Parameters.Add(param);


            param = new SqlParameter();
            param.ParameterName = "@cod_cliente";
            param.SqlDbType = SqlDbType.Int;
            param.SqlValue = codigo;
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@cod_membrt";
            param.SqlDbType = SqlDbType.Int;
            param.SqlValue = 1;
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@cod_autoriz";
            param.SqlDbType = SqlDbType.Int;
            param.SqlValue = 1;
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@subtotal";
            param.SqlDbType = SqlDbType.Decimal;
            param.SqlValue = this.num_subt.Value;//Convert.ToDecimal(this.txtsubtotal2.Text);
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@base0";
            param.SqlDbType = SqlDbType.Decimal;
            param.SqlValue = this.num_base0.Value;//Convert.ToDecimal(this.txtbase0.Text);
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@base12";
            param.SqlDbType = SqlDbType.Decimal;
            param.SqlValue = this.num_base12.Value;//Convert.ToDecimal(this.txtbase12.Text);
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@des";
            param.SqlDbType = SqlDbType.Decimal;
            param.SqlValue = this.num_desc.Value;//Convert.ToDecimal(this.txtdescuento.Text);
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@IVA";
            param.SqlDbType = SqlDbType.Decimal;
            param.SqlValue = this.num_iva.Value;//Convert.ToDecimal(this.txtIVA.Text);
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@total";
            param.SqlDbType = SqlDbType.Decimal;
            param.SqlValue = this.num_total.Value;//Convert.ToDecimal(this.txttotal.Text);
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@estadof";
            param.SqlDbType = SqlDbType.Char;
            param.Size = 1;
            if (this.comboBox2.SelectedIndex == 0)
                param.SqlValue = "C";
            else                  
            param.SqlValue = "P";
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@pago";
            param.SqlDbType = SqlDbType.Decimal;
            if(this.numPago.Value >= this.num_total.Value)
                param.SqlValue = this.num_total.Value;
            else
            param.SqlValue = this.numPago.Value;
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@saldo";
            param.SqlDbType = SqlDbType.Decimal;
            if (this.numPago.Value >= this.num_total.Value)
                param.SqlValue = 0;
            else
            param.SqlValue = decimal.Round(this.numSaldo.Value,2);
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@fecha_pago";
            param.SqlDbType = SqlDbType.Char;
            param.Size = 10;
            if (this.comboBox2.SelectedIndex == 0)
                param.SqlValue = "";
            else
                param.SqlValue = this.dateTimePicker3.Text; 

            comando.Parameters.Add(param);

            conn.Open();
            comando.ExecuteNonQuery();
            string sql2 = "SELECT cod_doc FROM Factura";
            SqlDataAdapter da = new SqlDataAdapter(sql2, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            int fil = dt.Rows.Count - 1;
            DataRow dr = dt.Rows[fil];
            cod_docu = dr["cod_doc"].ToString();
            conn.Close();
            stock_update(dataGridView1);

            for (int i = 0; i <= this.dataGridView1.Rows.Count - 1; i++)
            {


                string cadena1 = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection conn1 = new SqlConnection(cadena);
                string sql1 = " INSERT INTO Detalle (codigo,descripcion,cantidad,precio,total,tarifa,cod_fact) VALUES(@codigo,@descripcion,@cantidad,@precio,@total,@tarifa,@cod_fact)";

                SqlCommand comando1 = new SqlCommand(sql1, conn1);

                SqlParameter param1 = new SqlParameter();
                param1.ParameterName = "@codigo";
                param1.SqlDbType = SqlDbType.VarChar;
                param1.Size = 22;
                param1.SqlValue = Convert.ToString(this.dataGridView1.Rows[i].Cells["Codigo_producto"].Value);
                comando1.Parameters.Add(param1);

                param1 = new SqlParameter();
                param1.ParameterName = "@descripcion";
                param1.SqlDbType = SqlDbType.VarChar;
                param1.Size = 50;
                param1.SqlValue = Convert.ToString(this.dataGridView1.Rows[i].Cells["descripcion_producto"].Value);
                comando1.Parameters.Add(param1);

                param1 = new SqlParameter();
                param1.ParameterName = "@cantidad";
                param1.SqlDbType = SqlDbType.Decimal;
                param1.SqlValue = Convert.ToDecimal(this.dataGridView1.Rows[i].Cells["cantidad_producto"].Value);
                comando1.Parameters.Add(param1);

                param1 = new SqlParameter();
                param1.ParameterName = "@precio";
                param1.SqlDbType = SqlDbType.Decimal;
                param1.SqlValue = Convert.ToDecimal(this.dataGridView1.Rows[i].Cells["precio_pvp"].Value);
                comando1.Parameters.Add(param1);

                param1 = new SqlParameter();
                param1.ParameterName = "@total";
                param1.SqlDbType = SqlDbType.Decimal;
                param1.SqlValue = Convert.ToDecimal(this.dataGridView1.Rows[i].Cells["total_producto"].Value);
                comando1.Parameters.Add(param1);

                param1 = new SqlParameter();
                param1.ParameterName = "@tarifa";
                param1.SqlDbType = SqlDbType.Decimal;
                param1.SqlValue = Convert.ToDecimal(this.dataGridView1.Rows[i].Cells["tarifa"].Value);
                comando1.Parameters.Add(param1);

                param1 = new SqlParameter();
                param1.ParameterName = "@cod_fact";
                param1.SqlDbType = SqlDbType.Int;
                param1.SqlValue = Convert.ToInt32(cod_docu);
                comando1.Parameters.Add(param1);

                conn1.Open();
                comando1.ExecuteNonQuery();
                conn1.Close();
            }
        }
        private void button7_Click(object sender, EventArgs e)
        {
            if (this.comboBox1.Text != "" && this.comboBox2.Text != "" && this.txtnombrecl.Text != "" && this.dataGridView1.CurrentCell != null)
            {
                if (this.comboBox2.Text == "Efectivo" && this.numPago.Value < this.num_total.Value)
                {
                    MessageBox.Show("El pago no puede ser menor que el total de la venta");
                }
                else
                {
                    guardar();
                    guardarasiento();
                    string sql = "Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente";
                    cargar_datosfact(sql);
                    DialogResult reply = new DialogResult();
                    reply = MessageBox.Show("La transacción fue ingresada correctamente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    this.tbfactura.SelectedIndex = 0;
                }
            }else
                if (this.comboBox1.Text == "")
                {
                    MessageBox.Show("el campo de tipo de documento no puede estar en blanco");
                }else
                    if(this.comboBox2.Text == "")
                    {
                        MessageBox.Show("el campo de tipo de pago no puede estar en blanco");
                    }else
                        if(this.txtnombrecl.Text == "")
                        {
                            MessageBox.Show("el campo de cliente no puede ir en blanco");
                        }else
                            if(this.dataGridView1.CurrentCell == null)
                            {
                                MessageBox.Show("la venta no tiene detalle");
                            }
        }

        private void tbfactura_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (this.tbfactura.SelectedIndex == 1)
            {
                if (this.dataGridView3.CurrentCell != null && modo==0)
                {
                    visible2(0);
                    this.groupBox2.Enabled = false;
                    this.numPago.ReadOnly = true;
                    this.numPago.Increment = 0;
                    this.btnagreCL.Visible = false;
                    this.btnbusCL.Visible = false;

                    this.dateTimePicker1.Enabled = false;


                    this.txtcodp.Text = "";
                    this.btnagregar.Visible = false;
                    this.btneliminar.Visible = false;
                    this.dataGridView1.Enabled = false;
                    cargar_datos1(this.dataGridView3);
                    int fila = this.dataGridView3.CurrentCell.RowIndex;
                    if (Convert.ToString(this.dataGridView3.Rows[fila].Cells["tipo_doc"].Value) == "Factura")
                    {
                       this.comboBox1.SelectedIndex = 0;
                       this.txttipo_doc.Text = this.comboBox1.Text;
                    }
                    else
                    {
                        this.comboBox1.SelectedIndex = 1;
                        this.txttipo_doc.Text = this.comboBox1.Text;
                    }
                    if (Convert.ToString(this.dataGridView3.Rows[fila].Cells["Terminos"].Value) == "Efectivo" || Convert.ToString(this.dataGridView3.Rows[fila].Cells["Terminos"].Value) == "Contado")
                    {

                        this.comboBox2.SelectedIndex = 0;
                        this.txttipo_pago.Text = this.comboBox2.Text;
                        this.txtfecha_pago.Visible = false;
                    }
                    else
                    {
                        this.comboBox2.SelectedIndex = 1;
                        this.txttipo_pago.Text = this.comboBox2.Text;
                        this.txtfecha_pago.Visible = true;
                    }
                    this.txts1.Text = Convert.ToString(this.dataGridView3.Rows[fila].Cells["num_s1"].Value);
                    this.txts2.Text = Convert.ToString(this.dataGridView3.Rows[fila].Cells["num_s2"].Value);
                    this.txts3.Text = Convert.ToString(this.dataGridView3.Rows[fila].Cells["num_s3"].Value);
                    this.num_subt.Value = Convert.ToDecimal(this.dataGridView3.Rows[fila].Cells["subtotal"].Value);
                    this.num_base0.Value = Convert.ToDecimal(this.dataGridView3.Rows[fila].Cells["base0"].Value);
                    this.num_base12.Value = Convert.ToDecimal(this.dataGridView3.Rows[fila].Cells["base12"].Value);
                    this.num_desc.Value = Convert.ToDecimal(this.dataGridView3.Rows[fila].Cells["des"].Value);
                    this.num_iva.Value = Convert.ToDecimal(this.dataGridView3.Rows[fila].Cells["IVA2"].Value);
                    this.num_total.Value = Convert.ToDecimal(this.dataGridView3.Rows[fila].Cells["totalf"].Value);
                    this.numPago.Value = Convert.ToDecimal(this.dataGridView3.Rows[fila].Cells["pago"].Value);
                    this.numSaldo.Value = Convert.ToDecimal(this.dataGridView3.Rows[fila].Cells["saldo"].Value);
                    this.txtfecha.Text = Convert.ToString(this.dataGridView3.Rows[fila].Cells["fecha"].Value);
                    this.txthora.Text = Convert.ToString(this.dataGridView3.Rows[fila].Cells["hora"].Value);
                    this.txtfecha_pago.Text = Convert.ToString(this.dataGridView3.Rows[fila].Cells["fecha_pago"].Value);
                    this.txtfecha.Text = this.txtfecha.Text.Substring(0, 10);


                    this.txtnombrecl.Text = Convert.ToString(this.dataGridView3.Rows[fila].Cells["cod_cliente"].Value);
                    this.txtdir.Text = Convert.ToString(this.dataGridView3.Rows[fila].Cells["direccion_cnt"].Value);
                    if (Convert.ToString(this.dataGridView3.Rows[fila].Cells["RUC_cnt"].Value) != "")
                    {
                        this.txtID.Text = Convert.ToString(this.dataGridView3.Rows[fila].Cells["RUC_cnt"].Value);

                    }
                    else
                    {
                        this.txtID.Text = Convert.ToString(this.dataGridView3.Rows[fila].Cells["cedula_cnt"].Value);
                    }
                } if (modo == 1)
                {
                    visible2(1);
                    this.groupBox2.Enabled = true;
                    this.comboBox1.SelectedIndex = 1;
                    this.comboBox2.SelectedIndex = 0;
                    this.btnagreCL.Visible = true;
                    this.btnbusCL.Visible = true;
                    this.dateTimePicker1.Enabled = true;
                    this.dateTimePicker2.Enabled = true;
                    reset();
                    this.btnagregar.Visible = true;
                    this.numPago.ReadOnly = false;
                    this.numPago.Increment = 1;
                    this.numPago.Value = 0;
                    dt_detalle.Clear();
                    this.dataGridView1.DataSource = dt_detalle;
                    modo = 0;                  
                    
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tipo_busqueda;
            tipo_busqueda = Convert.ToString(this.ddlbuscar.SelectedValue);
            
            if (this.ddlbuscar.SelectedIndex == 0)
            {
                sqlb = ("Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente AND " + tipo_busqueda + " LIKE '%" + this.txtsss.Text + "%' AND num_s2 LIKE '%" + this.txtss.Text + "%' AND num_s1 LIKE '%" + this.txts.Text + "%'");
            }else
                if (this.ddlbuscar.SelectedIndex == 1)
                {
                    sqlb = ("Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente AND " + tipo_busqueda + " >= '" + this.dtpdesd.Text + "' AND " + tipo_busqueda + " <= '" + this.dtphast.Text + "'" );
                }
                else
                    if (this.ddlbuscar.SelectedIndex == 2)
                    {
                        if (this.cmbcliente.SelectedIndex == 0)
                        {
                            sqlb = ("Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente AND cnt.nom_cliente LIKE '%" + this.txtcriterio.Text + "%'");
                        }
                        else
                            if (this.cmbcliente.SelectedIndex == 1)
                            {
                                sqlb = ("Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente AND cnt.cedula_id LIKE '%" + this.txtcriterio.Text + "%'");
                            }
                            else
                                if (this.cmbcliente.SelectedIndex == 2)
                                {
                                    sqlb = ("Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente AND cnt.RUC LIKE '%" + this.txtcriterio.Text + "%'");
                                }



                    }
                    else
                        if (this.ddlbuscar.SelectedIndex == 3 )
                        {
                            sqlb = ("Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente AND " + tipo_busqueda + " >= " + Convert.ToString(this.numericUpDown1.Value) );
                        }
                        else
                            if (this.ddlbuscar.SelectedIndex == 4)
                            {
                                sqlb = ("Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente AND estadof = 'C'");
                            }
                            else
                                if (this.ddlbuscar.SelectedIndex == 5)
                                {
                                    sqlb = ("Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente AND estadof = 'P'");
                                }



            if (this.cmbtipo_doc.Text == "Factura")
            {
                sqlb = sqlb + " AND tipo_doc LIKE '%Factura%'";
            }else
                if (this.cmbtipo_doc.Text == "Nota de Venta")
                {
                    sqlb = sqlb + " AND tipo_doc LIKE '%Nota de Venta%'";
                }

            DataTable dt = Comunes.ConsultaDatos(sqlb);
            this.dataGridView3.DataSource = dt;
            this.dataGridView3.Show();
            this.dataGridView3.AutoGenerateColumns = false ;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.tbfactura.SelectedIndex = 1;
        }

        private void tbpregistro_Click(object sender, EventArgs e)
        {

        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            descuentodet = 0;
            int fila = this.dataGridView1.CurrentCell.RowIndex;            



            int fila2 = this.dataGridView2.CurrentCell.RowIndex;
            descuentodet = this.num_desc.Value - (Convert.ToDecimal(this.txtsubtot.Text) * Convert.ToDecimal(this.dataGridView2.Rows[fila2].Cells["descuento"].Value) / 100);//Convert.ToDecimal(this.txtdescuento.Text)+( Convert.ToDecimal(this.txtsubtot.Text) * Convert.ToDecimal(this.dataGridView2.Rows[fila].Cells["descuento"].Value))/100;

            this.num_desc.Value = descuentodet;//this.txtdescuento.Text = Convert.ToString(descuentodet);

            dt_detalle.Rows[fila].Delete();
            suma = sumatot(this.dataGridView1, suma);

            this.num_subt.Value = suma;//this.txtsubtotal2.Text = Convert.ToString(suma);
            suma0 = sumatot2(this.dataGridView1, suma0, 0);
            this.num_base0.Value = suma0;//this.txtbase0.Text = Convert.ToString(suma0);
            suma12 = sumatot2(this.dataGridView1, suma12, 1);
            this.num_base12.Value = suma12;//this.txtbase12.Text = Convert.ToString(suma12);
            decimal iva12 = 0;

            decimal bas12 = 0;

            bas12 = this.num_base12.Value - descuentodet;//bas12 = Convert.ToDecimal(this.txtbase12.Text) - Convert.ToDecimal(descuentodet);
            iva12 = (bas12 * 12) / 100;



            this.num_iva.Value = iva12;//this.txtIVA.Text = Convert.ToString(iva12);
            decimal sumatot3 = suma0 + suma12 + iva12 - this.num_desc.Value;//Convert.ToDecimal(this.txtdescuento.Text);
            this.num_total.Value = sumatot3;//this.txttotal.Text = Convert.ToString(sumatot3);

            reset_detalle();
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (this.comboBox1.Text != "" && this.comboBox2.Text != "" && this.txtnombrecl.Text != "" && this.dataGridView1.CurrentCell != null)
            {
                if (this.comboBox2.Text == "Efectivo" && this.numPago.Value < this.num_total.Value)
                {
                    MessageBox.Show("El pago no puede ser menor que el total de la venta");
                }
                else
                {
                    guardar();
                    guardarasiento();
                    string sql = "Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente";
                    cargar_datosfact(sql);
                    DialogResult reply = new DialogResult();
                    reply = MessageBox.Show("La transacción fue ingresada correctamente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                    Reporte reportfact = new Reporte();
                    if (reportfact.ShowDialog() == DialogResult.Cancel)
                    {
                    }
                    this.tbfactura.SelectedIndex = 0;
                }
            }
            else
                if (this.comboBox1.Text == "")
                {
                    MessageBox.Show("el campo de tipo de documento no puede estar en blanco");
                }
                else
                    if (this.comboBox2.Text == "")
                    {
                        MessageBox.Show("el campo de tipo de pago no puede estar en blanco");
                    }
                    else
                        if (this.txtnombrecl.Text == "")
                        {
                            MessageBox.Show("el campo de cliente no puede ir en blanco");
                        }
                        else
                            if (this.dataGridView1.CurrentCell == null)
                            {
                                MessageBox.Show("la venta no tiene detalle");
                            }

        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
           /* if (cod_docu != "")
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("¿Eliminar Cliente?", "Confimacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                if (reply == DialogResult.Yes)
                {
                    int fila = dataGridView1.CurrentCell.RowIndex;
                    string codigo = Convert.ToString(this.dataGridView1.Rows[fila].Cells["codigo"].Value);
                    string sql = "DELETE FROM CLiente WHERE codigo = " + codigo;
                    Conexion cadena = new Conexion();
                    SqlConnection conn = new SqlConnection(cadena.chain());
                    SqlCommand comando = new SqlCommand(sql, conn);
                    conn.Open();
                    comando.ExecuteNonQuery();
                    conn.Close();
                    
                }
                else
                { }
            }
            else
            {
 
            }*/
            this.tbfactura.SelectedIndex = 0;
        }

        private void btncanc_Click(object sender, EventArgs e)
        {
            Tienda.ActiveForm.BringToFront();
            this.Close();
        }





        void llenar_vencimiento()
        {
            decimal vCuota;
            decimal vValorCuot;
            DateTime vFecha;
            vCuota=this.numUD_cuota.Value;
            vFecha=this.dateTimePicker3.Value;
            vValorCuot=R;

            DataTable dt = new DataTable();
            dt.Columns.Add("fecha");
            dt.Columns.Add("cuota");
            dt.Columns.Add("valcuota");
            

            string[] fila = new string[3];
            fila[0] = "1";
            fila[1] = "1";
            fila[2] = decimal.Round(R,2).ToString();//decimal.Round(C * (j / m), 2).ToString();
            dt.Rows.Add(fila);

            /*for (int i = 2; i <= vCuota; i++)
            {
                fila[1] = i.ToString();
                int eledgv = (dt.Rows.Count - 1);
                C = Convert.ToDecimal(dt.Rows[eledgv]["capital"].ToString()) - Convert.ToDecimal(dt.Rows[eledgv]["bono"].ToString());
                fila[1] = decimal.Round(C, 2).ToString();
                fila[2] = decimal.Round(C * (j / m), 2).ToString();
                fila[3] = decimal.Round(R, 2).ToString();
                fila[4] = decimal.Round((R - (C * (j / m))), 2).ToString();
                dt.Rows.Add(fila);
            }

            decimal depositos = 0, intereses = 0, monto = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                monto += Convert.ToDecimal(dt.Rows[i]["bono"].ToString());
                depositos += Convert.ToDecimal(dt.Rows[i]["pago"].ToString());
                try
                {
                    intereses += Convert.ToDecimal(dt.Rows[i]["interes"].ToString());
                }
                catch { intereses += 0; }
            }
            fila[0] = "T O T A L";
            fila[1] = "";
            fila[2] = intereses.ToString();
            fila[3] = depositos.ToString();
            fila[4] = monto.ToString();
            dt.Rows.Add(fila);*/
            this.dataGridView4.AutoGenerateColumns = false;
            this.dataGridView4.DataSource = dt;
            this.dataGridView4.Show();
        }



        void calculo_credito()
        {
            C = this.numSaldo.Value;
            j = 21;
            n=this.numMeses.Value/12;
            m = 12;
            R = C / (Convert.ToDecimal((1 - Math.Pow((Double)(1 + ((j / 100) / m)), (Double)(-1 * n * m)))) / ((j / 100) / m));
            R = decimal.Round(R, 2);
            txtcuota.Text = Convert.ToString(R);
            NumTot_Credito.Value = R * this.numMeses.Value;
        }


        void set_cuotas()
        {
            if (comboBox3.Text == "Mensual")
            {
                this.numUD_cuota.Value = this.numMeses.Value;
            }
            else
            {
                if(comboBox3.Text=="Semanal")
                this.numUD_cuota.Value = this.numMeses.Value * 4;
            }
        }

        void cambio()
        {
            this.numSaldo.Value = this.numPago.Value - this.num_total.Value;
            if (this.numPago.Value >= this.num_total.Value)
                this.label21.Text = "Cambio:";
            else
                if (this.numPago.Value < this.num_total.Value)
                {
                    this.label21.Text = "Saldo:";
                    this.numSaldo.Value = this.numSaldo.Value * -1;
                }
        }
        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            cambio();
            
        }

        private void num_total_ValueChanged(object sender, EventArgs e)
        {
            cambio();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int fila = this.dataGridView1.CurrentCell.RowIndex;
            this.txtcodp.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["Codigo_producto"].Value);
            this.numCant.Value = Convert.ToDecimal(this.dataGridView1.Rows[fila].Cells["cantidad_producto"].Value);
            this.btnagregar.Visible = false;
            this.btneliminar.Visible = true;
            this.btncancelar.Visible = true;
            this.btnmodificarp.Visible = true;
        }
        void reset_detalle()
        {
            this.btnmodificarp.Visible = false;
            this.btneliminar.Visible = false;
            this.btncancelar.Visible = false;
            this.btnagregar.Visible = true;
            this.txtcodp.Text = "";
            this.numCant.Value = 1;
        }
        private void btncancelar_Click(object sender, EventArgs e)
        {
            reset_detalle();
        }

        private void btnmodificarp_Click(object sender, EventArgs e)
        {
            decimal total3 = 0;
            descuentodet = 0;
            int fila = this.dataGridView1.CurrentCell.RowIndex;
            int fila2 = this.dataGridView2.CurrentCell.RowIndex;
            decimal cant =Convert.ToDecimal ( this.dataGridView1.Rows[fila].Cells["cantidad_producto"].Value);
            decimal total1 = Convert.ToDecimal(this.dataGridView1.Rows[fila].Cells["total_producto"].Value);
            DataRow dr = dt_detalle.Rows[fila];
            dr["cantidad"] = Convert.ToDecimal(this.numCant.Value);
            decimal total2=Convert.ToDecimal(this.txtsubtot.Text);
            dr["total"] = total2;
            if ( Convert.ToDecimal(this.numCant.Value) > cant)
            {
                total3 = total2 - total1;
                descuentodet = this.num_desc.Value + (total3 * Convert.ToDecimal(this.dataGridView2.Rows[fila].Cells["descuento"].Value) / 100);
            }
            else
                if (Convert.ToDecimal(this.numCant.Value) < cant)
                {
                    total3 = total1 - total2;
                    descuentodet = this.num_desc.Value - (total3 * Convert.ToDecimal(this.dataGridView2.Rows[fila].Cells["descuento"].Value) / 100);
                }
                else { descuentodet = this.num_desc.Value; }
            this.num_desc.Value = descuentodet;
            suma = sumatot(this.dataGridView1, suma);

            this.num_subt.Value = suma;//this.txtsubtotal2.Text = Convert.ToString(suma);
            suma0 = sumatot2(this.dataGridView1, suma0, 0);
            this.num_base0.Value = suma0;//this.txtbase0.Text = Convert.ToString(suma0);
            suma12 = sumatot2(this.dataGridView1, suma12, 1);
            this.num_base12.Value = suma12;//this.txtbase12.Text = Convert.ToString(suma12);
            decimal iva12 = 0;

            decimal bas12 = 0;

            bas12 = this.num_base12.Value - descuentodet;//+ this.num_base0.Value;//bas12 = Convert.ToDecimal(this.txtbase12.Text) - Convert.ToDecimal(descuentodet);
            iva12 = (bas12 * 12) / 100;



            this.num_iva.Value = iva12;//this.txtIVA.Text = Convert.ToString(iva12);
            decimal sumatot3 = suma0 + suma12 + iva12 - this.num_desc.Value;//Convert.ToDecimal(this.txtdescuento.Text);
            this.num_total.Value = sumatot3;//this.txttotal.Text = Convert.ToString(sumatot3);
            reset_detalle();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (this.dataGridView3.CurrentCell != null)
            {
                int fila = this.dataGridView3.CurrentCell.RowIndex;
                cod_docu = Convert.ToString(this.dataGridView3.Rows[fila].Cells["cod_doc"].Value);
                Reporte reportfact = new Reporte();
                
                reportfact.Show();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string sql = "Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente";
            this.ddlbuscar.SelectedIndex = 0;
            visible();
            visibledoc();
            this.lbldoc.Visible = true;
            cargar_datosfact(sql);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (this.dataGridView3.CurrentCell != null)
            {
                int fila = this.dataGridView3.CurrentCell.RowIndex;
                cod_docu = Convert.ToString(this.dataGridView3.Rows[fila].Cells["cod_doc"].Value);
                Reporte reportfact = new Reporte();

                if (reportfact.ShowDialog() == DialogResult.Cancel)
                { 
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            int fila = this.dataGridView3.CurrentCell.RowIndex;
            cod_docu = Convert.ToString(this.dataGridView3.Rows[fila].Cells["cod_doc"].Value);
            cliente = Convert.ToString(this.dataGridView3.Rows[fila].Cells["cod_cliente"].Value);
            serie_fact = Convert.ToString(this.dataGridView3.Rows[fila].Cells["num_s3"].Value);
            docu_tipo = Convert.ToString(this.dataGridView3.Rows[fila].Cells["tipo_doc"].Value);
            Tienda.form_modo = 1;
            frmPago frmpag = new frmPago();
            if (Convert.ToString(this.dataGridView3.Rows[fila].Cells["estado"].Value) != "C")
            {
                if (frmpag.ShowDialog() == DialogResult.Cancel)
                {
                    string sql = "Select cnt.nom_cliente AS cliente_cnt,cnt.direccion AS direccion_cnt,cnt.RUC AS RUC_cnt,cnt.cedula_id AS cedula_cnt, * FROM Cliente cnt, Factura WHERE cnt.codigo = cod_cliente";
                    cargar_datosfact(sql);
                    cod_docu = "";
                    cliente = "";
                    serie_fact = "";
                    docu_tipo = "";
                    Tienda.form_modo = 0;
                }
            }
            else
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("La Venta no tiene saldo pendiente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
        }

        private void txttipo_doc_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void tbpfactu_Click(object sender, EventArgs e)
        {

        }

        private void lblcancelar_Click(object sender, EventArgs e)
        {

        }

        private void numSaldo_ValueChanged(object sender, EventArgs e)
        {
            calculo_credito();
        }

        private void numMeses_ValueChanged(object sender, EventArgs e)
        {
            set_cuotas();
            calculo_credito();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            set_cuotas();
        }

        private void btn_venc_Click(object sender, EventArgs e)
        {
            llenar_vencimiento();
        }
      
    }
}
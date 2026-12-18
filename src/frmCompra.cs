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
    public partial class frmCompra : Form
    {
        public static string cod_prod;
        public DataTable dt_detalle = new DataTable();
        public static decimal suma;
        public static decimal suma0;
        public static decimal suma12;
        public static decimal descuento;
        public static decimal iva;
        public static decimal total;
        public static string cod_compra;
        public static string cod_prov;
        public static string nomb_prov;
        public static string ruc_prov;

        public static string num_diario;
        public static string fecha;
        public static string referencia;
        public static string total_ast;
        public static string coment;
        public static string saldo;


        public frmCompra()
        {
            InitializeComponent();
        }

        private void frmCompra_Load(object sender, EventArgs e)
        {
            modo();
        }




        void cargar_docu(string sql)
        {
             DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dgvdocu.AutoGenerateColumns = true;
                this.dgvdocu.DataSource = dt;
                this.dgvdocu.Show();
            }
        }


        void imprimir_compra()
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            string sql = "SELECT * FROM Detalle_comp WHERE cod_compra = " + this.txtncomp.Text;
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();             
                crptCompras rpt = new crptCompras();
                rpt.SetDataSource(ds);
                set_datcompras(rpt);
                reporte.crystalReportViewer1.ReportSource = rpt;
                reporte.crystalReportViewer1.Dock = DockStyle.Fill;
                reporte.crystalReportViewer1.ReportSource = rpt;
                Form frm = new Form();
                frm.Controls.Add(reporte.crystalReportViewer1);
                frm.Text = "Orden de compras";
                frm.WindowState = FormWindowState.Maximized;
                frm.ShowDialog();


            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }
        void set_datcompras(crptCompras rpt)
        {
           rpt.SetParameterValue ("numero_compra",txtncomp.Text);
           if (Productos.modo == 0)
           {
               rpt.SetParameterValue("fecha_comp", dateTimePicker1.Text);
               rpt.SetParameterValue("tipo_comp", cmb_tipoc.Text);
               rpt.SetParameterValue("forma_pago", cmb_fpago.Text);
           }
           else
           {
               rpt.SetParameterValue("fecha_comp", txtfecha.Text);
               rpt.SetParameterValue("tipo_comp", txttipodoc.Text);
               rpt.SetParameterValue("forma_pago", txtformpag.Text);
           }
           rpt.SetParameterValue("prov_compra", txtproveedor.Text);
           rpt.SetParameterValue("ruc_comp", txtRUC.Text);           
           rpt.SetParameterValue("subtotal", txtsubtotal2.Text);
           rpt.SetParameterValue("base0", txtbase0.Text );
           rpt.SetParameterValue("base12", txtbase12.Text);
           rpt.SetParameterValue("descuento", txtdesc.Text);
           rpt.SetParameterValue("12iva", txtiva.Text);
           rpt.SetParameterValue("total", txttotal.Text);           
            string serie= txtns1.Text +"-"+ txtns2.Text +"-"+ txtns3.Text; 
           rpt.SetParameterValue("nserie_comp", serie);
           
        }

        void cargar_prov(string sql)
        {
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView3.AutoGenerateColumns = true;
                this.dataGridView3.DataSource = dt;
                this.dataGridView3.Show();
            }
        }
        void cargar_detalle(string sql)
        {
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = false;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
            }
        }

        void serie()
        {
           
            int num_compra;
            
            if (this.dgvdocu.CurrentCell != null)
            {
                int fila = this.dgvdocu.Rows.Count - 1;  
                if (Convert.ToString(this.dgvdocu.Rows[fila].Cells["cod_compra"].Value) != "")
                {
                    num_compra = Convert.ToInt16(this.dgvdocu.Rows[fila].Cells["cod_compra"].Value)+1;
                    if (num_compra <= 9)
                    {
                        txtncomp.Text = "000";
                    }
                    else
                        if (num_compra <= 99)
                        {
                            txtncomp.Text = "00";
                        }
                        else
                            if (num_compra <= 999)
                            {
                                txtncomp.Text = "0";
                            }
                            else
                                if (num_compra <= 9999)
                                {
                                    txtncomp.Text = "";
                                 }
                    txtncomp.Text += Convert.ToString(num_compra);
                }
                else
                {
                    this.txtncomp.Text = "0001";
                }
            }
            else
                this.txtncomp.Text = "0001";
        }

        void modo()
        {
            string sql;
            if (Productos.modo == 0)
            {
                
                sql = "SELECT cod_compra FROM Compra";
                cargar_docu(sql);
                serie();
                cmb_tipoc.SelectedIndex = 0;
                cmb_fpago.SelectedIndex = 0;
                Configurar_tabla();
                txtcod_prod.ReadOnly = false;
                txtns1.ReadOnly = false;
                txtns2.ReadOnly = false;
                txtns3.ReadOnly = false;
                this.label16.Text = "Guardar e\n Imprimir";

            }
            else
                if (Productos.modo == 1)
                {
                   
                    button7.Enabled = false;
                    button9.Enabled = false;
                    button9.Visible = false;
                    sql = "SELECT * FROM Compra WHERE cod_compra ="+Productos.codigo_comp;
                    cargar_docu(sql);
                    string sql3 = "SELECT * FROM Detalle_comp WHERE cod_compra =" + Productos.codigo_comp;
                    cargar_detalle(sql3);
                    this.groupBox2.Enabled = false;
                    btn_creaProv.Enabled = false;
                    btnbusc_prov.Enabled = false;
                    txtncomp.ReadOnly = true;
                    txtns1.ReadOnly = true;
                    txtns2.ReadOnly = true;
                    txtns3.ReadOnly = true;
                    txtproveedor.ReadOnly = true;
                    txtRUC.ReadOnly = true;
                    txttipodoc.Visible = true;
                    txtformpag.Visible = true;
                    txtfecha.Visible = true;
                    cmb_tipoc.Visible = false;
                    cmb_fpago.Visible = false;
                    dateTimePicker1.Visible = false;
                    dataGridView1.Enabled = false;
                    numPago.ReadOnly = true;
                    numPago.Increment = 0;
                    label11.Visible = false;
                    label12.Visible = false;
                    label16.Text = "Imprimir";
                    num_desc.Visible = false;
                    num_iva.Visible = false;

                    if (dgvdocu.CurrentCell != null)
                    {
                        int fila = dgvdocu.CurrentCell.RowIndex;
                        string codigo_prov = Convert.ToString(dgvdocu.Rows[fila].Cells["cod_proveedor"].Value);
                        string sql2 = "SELECT * FROM Proveedor WHERE cod_prov =" + codigo_prov;
                        cargar_prov(sql2);
                        if (dataGridView3.CurrentCell != null)
                        {
                            int fila2 = dataGridView3.CurrentCell.RowIndex;
                            if (Convert.ToString(dataGridView3.Rows[fila2].Cells["nomb_comercial"].Value) != "")
                            {
                                txtproveedor.Text = Convert.ToString(dataGridView3.Rows[fila2].Cells["nomb_comercial"].Value);
                            }
                            else
                            {
                                txtproveedor.Text = Convert.ToString(dataGridView3.Rows[fila2].Cells["razon_social"].Value);
                            }
                            if (Convert.ToString(dataGridView3.Rows[fila2].Cells["RUC"].Value) != "")
                            {
                                this.txtRUC.Text = Convert.ToString(dataGridView3.Rows[fila2].Cells["RUC"].Value);
                            }
                            else
                            {
                                this.txtRUC.Text = Convert.ToString(dataGridView3.Rows[fila2].Cells["cedula_id"].Value);
                            }
                        }
                        this.txtncomp.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["cod_compra"].Value);
                        txtns1.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["ns1"].Value);
                        txtns2.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["ns2"].Value);
                        txtns3.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["ns3"].Value);
                        txttipodoc.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["tipo_docu"].Value);
                        txtformpag.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["forma_pago"].Value);
                        txtfecha.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["fecha"].Value);
                        txtsubtotal2.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["subtotal"].Value);
                        txtbase0.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["base0"].Value);
                        txtbase12.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["base12"].Value);
                        txtdesc.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["des"].Value);
                        txtiva.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["iva"].Value);
                        txttotal.Text = Convert.ToString(dgvdocu.Rows[fila].Cells["total"].Value);
                        numPago.Value = Convert.ToDecimal(dgvdocu.Rows[fila].Cells["pago"].Value);
                        numSaldo.Value = Convert.ToDecimal(dgvdocu.Rows[fila].Cells["saldo"].Value);

                    } 
                    if (Productos.prim == 2)
                    {
                        imprimir_compra();
                        this.Close();
                    }
 
                }
        }

        void calc_sub()
        {
            decimal subtot = 0;
            subtot = this.numCant.Value * this.num_pu.Value;
            this.txtsubtotal.Text = Convert.ToString(subtot);
        }

        void Configurar_tabla()
        {
            DataColumn dc0 = new DataColumn("codigo", System.Type.GetType("System.String"));
            DataColumn dc1 = new DataColumn("descripcion", System.Type.GetType("System.String"));
            DataColumn dc2 = new DataColumn("cantidad", System.Type.GetType("System.Decimal"));
            DataColumn dc3 = new DataColumn("precio", System.Type.GetType("System.Decimal"));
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
            if (this.txtcod_prod.Text != "")
            {
                DataRow dr = dt_detalle.NewRow();
                int fila = this.dataGridView2.CurrentCell.RowIndex;
                string iva = this.cmb_tarifa.SelectedIndex.ToString();//Convert.ToString(this.dataGridView2.Rows[fila].Cells["IVA"].Value);
                dr[0] = this.txtcod_prod.Text;
                if (iva == "1")
                    dr[1] = "i" + this.txtdescrip.Text;
                else
                    dr[1] = this.txtdescrip.Text;
                dr[2] = Convert.ToDecimal(this.numCant.Value);
                dr[3] = this.num_pu.Value;
                dr[4] = Convert.ToDecimal(this.txtsubtotal.Text);
                dr[5] = iva;
                dt_detalle.Rows.Add(dr);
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


        decimal sumatot2(DataGridView dgv, decimal sum, int porc)
        {
            sum = 0;
            int porc2 = 0;
            for (int i = 0; i <= dgv.Rows.Count - 1; i++)
            {
                porc2 = Convert.ToInt16(dgv.Rows[i].Cells[5].Value);
                if (porc2 == porc)
                {
                    sum += Convert.ToDecimal(dgv.Rows[i].Cells[4].Value);
                }

            }
            return (sum);
        }

        void calc_descuento()
        {
            decimal descuento1 = suma0 * (this.num_desc.Value / 100);
            decimal descuento2 = suma12 * (this.num_desc.Value / 100);
            descuento = descuento1 + descuento2;// suma * (this.num_desc.Value / 100);
            this.txtdesc.Text = decimal.Round(descuento, 2).ToString();
        }
        void calc_iva()
        {
            decimal descuento2 = suma12 * (this.num_desc.Value / 100);
            decimal base12 = suma12 - descuento2;
            iva = base12 * (this.num_iva.Value / 100);
            this.txtiva.Text = decimal.Round(iva, 2).ToString();
        }

        void calc_totales()
        {
            suma = sumatot(dataGridView1, suma);
            this.txtsubtotal2.Text = suma.ToString();
            suma0 = sumatot2(dataGridView1, suma0, 0);
            this.txtbase0.Text = suma0.ToString();
            suma12 = sumatot2(dataGridView1, suma12, 1);
            this.txtbase12.Text = suma12.ToString();
            calc_descuento();
            calc_iva();
            total = (suma - descuento) + iva;
            this.txttotal.Text = decimal.Round(total,2).ToString();

           
        }

        void reset_detalle()
        {
            this.btnagregar.Visible = true;
            this.btneliminar.Visible = false;
            this.btnregresar.Visible = false;
            this.btnmodificar.Visible = false;
            txtcod_prod.Text = "";
            this.num_pu.Value = 1;
            this.numCant.Value = 1;
            this.cmb_tarifa.SelectedIndex = 0;
        }


        void calc_saldo()
        {
            decimal total;
            decimal saldo;
            total = Convert.ToDecimal(this.txttotal.Text);
            saldo = total - numPago.Value;
            if (this.numPago.Value < total)
            {
                this.lblsaldo.Text="Saldo:";
                this.numSaldo.Value = saldo;
            }else
                if (numPago.Value == total)
                {
                    this.lblsaldo.Text = "Saldo:";
                    this.numSaldo.Value = 0;
                }
                else
                {
                    this.lblsaldo.Text = "Cambio:";
                    this.numSaldo.Value = saldo *-1;

                }
        }

        void set_datos()
        {
            referencia = "Comp. Nro" + txtncomp.Text + " " + cmb_tipoc.Text + " Nro" + txtns3.Text + " " + cmb_fpago.Text;
            fecha = dateTimePicker1.Text;
            total_ast = txttotal.Text;
            total_ast = total_ast.Replace(",", ".");
            coment = "Compra Mercaderia";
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
                sql += referencia + "','" + fecha + "')";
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
                    sql2 += "14100,"+total_ast+",null,"+num_diario+",'"+coment+"')";
                    Comunes.IngresarDatos(sql2);
                    sal1 = get_saldo("14100");
                    total_ast = total_ast.Replace(".", ",");
                    sal1 = sal1 + Convert.ToDecimal(total_ast);
                    saldo = sal1.ToString();
                    saldo = saldo.Replace(",", ".");
                    string sqlsaldo1 = "UPDATE Cuentas SET saldo =" + saldo +" WHERE cod_cuenta = 14100";
                    Comunes.actuaDatos(sqlsaldo1);
                    string sql4 = "INSERT INTO Asiento (cod_cuenta,debito,credito,num_diario,coment) VALUES (";
                    if (cmb_fpago.SelectedIndex == 0)
                    {
                        sql4 += "11050,";
                        sal2 = get_saldo("11050");
                    }else
                        if (cmb_fpago.SelectedIndex == 1)
                        {
                            sql4 += "21000,";
                            sal2 = get_saldo("21000");
                        }
                    sal2 = sal2 - Convert.ToDecimal(total_ast);
                    saldo = sal2.ToString();
                    saldo = saldo.Replace(",", ".");
                    total_ast = total_ast.Replace(",", ".");
                    sql4 += "null,"+total_ast+","+num_diario + ",'" + coment + "')";
                    Comunes.IngresarDatos(sql4);
                    string sqlsaldo2 = "UPDATE Cuentas SET saldo = " + saldo + " WHERE cod_cuenta = ";
                    if (cmb_fpago.SelectedIndex == 0)       
                    {
                        sqlsaldo2 += "11050";
                    }else
                        if (cmb_fpago.SelectedIndex == 1)
                        {
                            sqlsaldo2 += "21000";
                        }         
          
                    Comunes.actuaDatos(sqlsaldo2);


                        }

        void guardar()
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn = new SqlConnection(cadena);
            string sql = " INSERT INTO Compra (tipo_docu,ns1,ns2,ns3,fecha,forma_pago,fecha_pago,cod_proveedor,subtotal,des,iva,total,estadof,pago,saldo,base0,base12) VALUES(@tipo_docu,@ns1,@ns2,@ns3,@fecha,@forma_pago,@fecha_pago,@cod_proveedor,@subtotal,@des,@iva,@total,@estadof,@pago,@saldo,@base0,@base12)";
        SqlCommand comando = new SqlCommand(sql, conn);

        SqlParameter param = new SqlParameter();
        param.ParameterName = "@tipo_docu";
        param.SqlDbType = SqlDbType.VarChar;
        param.Size = 50;
        param.SqlValue = this.cmb_tipoc.Text;
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@ns1";
        param.SqlDbType = SqlDbType.Char;
        param.Size = 3;
        param.SqlValue = this.txtns1.Text;
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@ns2";
        param.SqlDbType = SqlDbType.Char;
        param.Size = 3;
        param.SqlValue = this.txtns2.Text;
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@ns3";
        param.SqlDbType = SqlDbType.VarChar;
        param.Size = 7;
        param.SqlValue = this.txtns3.Text;
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@fecha";
        param.SqlDbType = SqlDbType.Char;
        param.Size = 10;
        param.SqlValue = DateTime.Today.ToString();;//ojo
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@forma_pago";
        param.SqlDbType = SqlDbType.VarChar;
        param.Size = 20;
        param.SqlValue = this.cmb_fpago.Text;
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@fecha_pago";
        param.SqlDbType = SqlDbType.Char;
        param.Size = 10;
        param.SqlValue = this.dateTimePicker1.Text; 
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@cod_proveedor";
        param.SqlDbType = SqlDbType.Int;
        param.SqlValue = cod_prov;
        comando.Parameters.Add(param);
      

        param = new SqlParameter();
        param.ParameterName = "@subtotal";
        param.SqlDbType = SqlDbType.Decimal;
        param.SqlValue = suma;//Convert.ToDecimal(this.txtsubtotal2.Text);
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@des";
        param.SqlDbType = SqlDbType.Decimal;
        param.SqlValue = descuento;//Convert.ToDecimal(this.txtdescuento.Text);
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@iva";
        param.SqlDbType = SqlDbType.Decimal;
        param.SqlValue = iva;//this.num_iva.Value;//Convert.ToDecimal(this.txtIVA.Text);
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@total";
        param.SqlDbType = SqlDbType.Decimal;
        param.SqlValue = total;//this.num_total.Value;//Convert.ToDecimal(this.txttotal.Text);
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@estadof";
        param.SqlDbType = SqlDbType.Char;
        param.Size = 1;
        if (this.cmb_fpago.SelectedIndex == 0)
            param.SqlValue = "C";
        else
            param.SqlValue = "P";
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@pago";
        param.SqlDbType = SqlDbType.Decimal;
        if (this.numPago.Value >= total)
            param.SqlValue = total;
        else
            param.SqlValue = this.numPago.Value;
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@saldo";
        param.SqlDbType = SqlDbType.Decimal;
        if (this.numPago.Value >= total)
            param.SqlValue = 0;
        else
            param.SqlValue = decimal.Round(this.numSaldo.Value, 2);
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@base0";
        param.SqlDbType = SqlDbType.Decimal;
        param.SqlValue = suma0;//this.num_base0.Value;
        comando.Parameters.Add(param);

        param = new SqlParameter();
        param.ParameterName = "@base12";
        param.SqlDbType = SqlDbType.Decimal;
        param.SqlValue = suma12;// this.num_base12.Value;//Convert.ToDecimal(this.txtbase12.Text);
        comando.Parameters.Add(param);
       
        conn.Open();
        comando.ExecuteNonQuery();
        string sql2 = "SELECT cod_compra FROM Compra";
        SqlDataAdapter da = new SqlDataAdapter(sql2, conn);
        DataTable dt = new DataTable();
        da.Fill(dt);
        int fil = dt.Rows.Count - 1;
        DataRow dr = dt.Rows[fil];
        cod_compra = dr["cod_compra"].ToString();
        conn.Close();
       stock_update(dataGridView1);
        for (int i = 0; i <= this.dataGridView1.Rows.Count - 1; i++)
        {


            string cadena1 = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn1 = new SqlConnection(cadena);
            string sql1 = " INSERT INTO Detalle_comp (codigo,descripcion,cantidad,precio,total,cod_compra,tarifa) VALUES(@codigo,@descripcion,@cantidad,@precio,@total,@cod_compra,@tarifa)";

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
            param1.ParameterName = "@cod_compra";
            param1.SqlDbType = SqlDbType.Int;
            param1.SqlValue = Convert.ToInt32(cod_compra);
            comando1.Parameters.Add(param1);

            conn1.Open();
            comando1.ExecuteNonQuery();
            conn1.Close();
        }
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


        void update_invent(string cod, decimal stoc)
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn = new SqlConnection(cadena);
            string sql = " UPDATE Articulos SET stock = stock + " + stoc + " WHERE codigo = '" + cod + "'";
            SqlCommand comando = new SqlCommand(sql, conn);
            conn.Open();
            comando.ExecuteNonQuery();
            conn.Close();

        }


        private void cmb_tipoc_SelectedIndexChanged(object sender, EventArgs e)
        {
           
           
        }

        private void btn_buscar_Click(object sender, EventArgs e)
        {
            Buscarproductos frmproductos = new Buscarproductos();
            if (frmproductos.ShowDialog() == DialogResult.Cancel)
            {
                txtcod_prod.Text = cod_prod;
            }
        }

        private void txtcod_prod_TextChanged(object sender, EventArgs e)
        {
            string sql = ("Select * FROM Articulos WHERE codigo LIKE '" + txtcod_prod.Text + "'");
            DataTable dt = Comunes.ConsultaDatos(sql);
            this.dataGridView2.DataSource = dt;
            this.dataGridView2.Show();
            if (this.dataGridView2.CurrentCell != null)
            {
                int fila = this.dataGridView2.CurrentCell.RowIndex;

                this.txtdescrip.Text = Convert.ToString(this.dataGridView2.Rows[fila].Cells["descripcion"].Value);
                this.num_pu.Value = Convert.ToDecimal(this.dataGridView2.Rows[fila].Cells["p_compra"].Value);
                this.numCant.Value = 1;
                if (Convert.ToString(this.dataGridView2.Rows[fila].Cells["urlImagen"].Value) != "")
                {
                    this.pictureBox1.Image = Image.FromFile(Convert.ToString(this.dataGridView2.Rows[fila].Cells["urlImagen"].Value));
                }
                else
                    this.pictureBox1.Image = this.pictureBox1.ErrorImage;
                this.numCant.ReadOnly = false;
                if (Convert.ToString(this.dataGridView2.Rows[fila].Cells["IVA"].Value) == "0")
                {
                    cmb_tarifa.SelectedIndex = 0;
                }
                else
                {
                    cmb_tarifa.SelectedIndex = 1;
                }
                calc_sub();


            }
            else
            {
                this.txtdescrip.Text = "";
                this.num_pu.Value = 0;                
                this.pictureBox1.Image = this.pictureBox1.ErrorImage;
                this.numCant.Value = 1;
                this.txtsubtotal.Text = "";

                this.numCant.ReadOnly = true;
                this.cmb_tarifa.SelectedIndex = 0;

            }
            
        }

        private void numCant_ValueChanged(object sender, EventArgs e)
        {
            calc_sub();
        }

        private void num_pu_ValueChanged(object sender, EventArgs e)
        {
            calc_sub();
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            agregar_datos();
            calc_totales();
            this.txtcod_prod.Text = "";
            this.num_pu.Value = 1;
            this.numCant.Value = 1;
            this.cmb_tarifa.SelectedIndex = 0;
        }

        private void num_desc_ValueChanged(object sender, EventArgs e)
        {
            calc_totales();
        }

        private void num_iva_ValueChanged(object sender, EventArgs e)
        {
            calc_totales();
        }

        private void txtsubtotal2_TextChanged(object sender, EventArgs e)
        {
            calc_totales();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int fila = this.dataGridView1.CurrentCell.RowIndex;
            this.txtcod_prod.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["Codigo_producto"].Value);
            this.numCant.Value = Convert.ToDecimal(this.dataGridView1.Rows[fila].Cells["cantidad_producto"].Value);
            this.btnagregar.Visible = false;
            this.btneliminar.Visible = true;
            this.btnregresar.Visible = true;
            this.btnmodificar.Visible = true;
        }

        private void btnregresar_Click(object sender, EventArgs e)
        {
            reset_detalle();
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            int fila = this.dataGridView1.CurrentCell.RowIndex;
            dt_detalle.Rows[fila].Delete();
            calc_totales();
            reset_detalle();
        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            int fila = this.dataGridView1.CurrentCell.RowIndex;
            DataRow dr = dt_detalle.Rows[fila];
            dr["cantidad"] = Convert.ToDecimal(this.numCant.Value);
            decimal total2 = Convert.ToDecimal(this.txtsubtotal.Text);
            dr["precio"] = Convert.ToDecimal(num_pu.Value);
            dr["total"] = total2;
            calc_totales();
            reset_detalle();
        }

        private void btn_cprod_Click(object sender, EventArgs e)
        {
            Productos frmproduc = new Productos();
            if (frmproduc.ShowDialog() == DialogResult.Cancel)
            {
 
            }
        }

        private void btnbusc_prov_Click(object sender, EventArgs e)
        {
            Buscarproveedor frmprove = new Buscarproveedor();
            if (frmprove.ShowDialog() == DialogResult.Cancel)
            {
                this.txtcodprov.Text = cod_prov;
                this.txtproveedor.Text = nomb_prov;
                this.txtRUC.Text = ruc_prov;
            }

        }

        private void numPago_ValueChanged(object sender, EventArgs e)
        {
            calc_saldo();
        }

        private void txttotal_TextChanged(object sender, EventArgs e)
        {
            calc_saldo();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (cmb_tipoc.Text != "" && txtns1.Text != "" && txtns2.Text != "" && txtns3.Text != "" && cmb_fpago.Text != "" && txtproveedor.Text != "" && this.dataGridView1.CurrentCell != null)
            {
                if (cmb_fpago.Text == "Efectivo" && numPago.Value < Convert.ToDecimal(txttotal.Text))
                {
                    MessageBox.Show("El pago no puede ser menor que el total de la compra");
                }
                else
                {
                    guardar();
                    guardarasiento();
                    DialogResult reply = new DialogResult();
                    reply = MessageBox.Show("La compra fue ingresada correctamente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    this.Close();
                   
                }
               
            }
            else
            {
                if (cmb_tipoc.Text == "")
                {
                    MessageBox.Show("El campo Tipo de Comprobante no puede ir en blanco");
                }else
                    if(txtns1.Text == "" && txtns2.Text =="" && txtns3.Text == "")
                    {
                        MessageBox.Show("EL número del comprobante esta incompleto");
                    }else
                        if(txtproveedor.Text == "")
                        {
                            MessageBox.Show("el campo de proveedor no puede ir en blanco");
                        }
                        else
                           if (dataGridView1.CurrentCell == null)
                           {
                            MessageBox.Show("La compra no tiene ningún detalle");
                           }
            }

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (cmb_tipoc.Text != "" && txtns1.Text != "" && txtns2.Text != "" && txtns3.Text != "" && cmb_fpago.Text != "" && txtproveedor.Text != "" && this.dataGridView1.CurrentCell != null)
            {
                if (cmb_fpago.Text == "Efectivo" && numPago.Value < Convert.ToDecimal(txttotal.Text))
                {
                    MessageBox.Show("El pago no puede ser menor que el total de la compra");
                }
                else
                {
                    guardar();
                    guardarasiento();
                    DialogResult reply = new DialogResult();
                    reply = MessageBox.Show("La compra fue ingresada correctamente ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    imprimir_compra();
                    this.Close();

                }

            }
            else
            {
                if (cmb_tipoc.Text == "")
                {
                    MessageBox.Show("El campo Tipo de Comprobante no puede ir en blanco");
                }
                else
                    if (txtns1.Text == "" && txtns2.Text == "" && txtns3.Text == "")
                    {
                        MessageBox.Show("EL número del comprobante esta incompleto");
                    }
                    else
                        if (txtproveedor.Text == "")
                        {
                            MessageBox.Show("el campo de proveedor no puede ir en blanco");
                        }
                        else
                            if (dataGridView1.CurrentCell == null)
                            {
                                MessageBox.Show("La compra no tiene ningún detalle");
                            }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            imprimir_compra();
            
        }
    }
}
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
    public partial class frmPago : Form
    {
        public static decimal t, p, s;
        public static string cnt;
        public static string referen;
        public static string cod;
        public static string fecha;
        public static decimal monto;
        public static int tiporeport = 2;
        public static string tdocu;
        public static string nums;

        public static decimal saldo1=0;
        public static decimal saldo2=0;
        public static decimal saldo3=0;

        public frmPago()
        {
            InitializeComponent();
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


        void update_cobro()
        {   
            
            decimal sald_ant;
            string saldo_fin;
            saldo1 = p + this.numericUpDown1.Value;
            if (saldo1 > t)
            {
                saldo2 = t-p;
            }else
                if (saldo1 == t)
                {
                    saldo2 = numericUpDown1.Value;
                }else
                    if (saldo1 < t)
                    {
                        saldo2 = numericUpDown1.Value;
                    }
            string sql1 = "UPDATE Cuentas SET saldo =";
            sald_ant = get_saldo("11050");
            saldo3 = sald_ant + saldo2;
            saldo_fin = saldo3.ToString();
            saldo_fin = saldo_fin.Replace(",", ".");
            sql1 += saldo_fin;
            sql1 += " WHERE cod_cuenta = 11050";
            Comunes.actuaDatos(sql1);
            string sql2 = "UPDATE Cuentas SET saldo =";
            sald_ant = get_saldo("13000");
            saldo3 = sald_ant - saldo2;
            saldo_fin = saldo3.ToString();
            saldo_fin = saldo_fin.Replace(",", ".");
            sql2 += saldo_fin;
            sql2 += " WHERE cod_cuenta = 13000";
            Comunes.actuaDatos(sql2);
            saldo1 = 0;
            saldo2 = 0;
            saldo3 = 0;
            /*this.txtrefe.Text = sql1 + " " + sql2 + " ";
            this.txtrefe.Text += sald_ant.ToString();
            this.txtrefe.Text += " ";
            this.txtrefe.Text += saldo2.ToString();*/

        }

        void update_compra()
        {
            decimal sald_ant;
            string saldo_fin;
            saldo1 = p + this.numericUpDown1.Value;
            if (saldo1 > t)
            {
                saldo2 = t - p;
            }
            else
                if (saldo1 == t)
                {
                    saldo2 = numericUpDown1.Value;
                }
                else
                    if (saldo1 < t)
                    {
                        saldo2 = numericUpDown1.Value;
                    }
            string sql1 = "UPDATE Cuentas SET saldo =";
            sald_ant = get_saldo("21000");
            saldo3 = sald_ant + saldo2;
            saldo_fin = saldo3.ToString();
            saldo_fin = saldo_fin.Replace(",", ".");
            sql1 += saldo_fin;
            sql1 += " WHERE cod_cuenta = 21000";
            Comunes.actuaDatos(sql1);
            string sql2 = "UPDATE Cuentas SET saldo =";
            sald_ant = get_saldo("11050");
            saldo3 = sald_ant - saldo2;
            saldo_fin = saldo3.ToString();
            saldo_fin = saldo_fin.Replace(",", ".");
            sql2 += saldo_fin;
            sql2 += " WHERE cod_cuenta = 11050";
            Comunes.actuaDatos(sql2);
            saldo1 = 0;
            saldo2 = 0;
            saldo3 = 0;
            /*this.txtrefe.Text = sql1 + " " + sql2 + " ";
            this.txtrefe.Text += sald_ant.ToString();
            this.txtrefe.Text += " ";
            this.txtrefe.Text += saldo2.ToString();*/

        }


        void ReciboPago()
        {
             try
            {
                Reporte report = new Reporte();
                Recibo_pag rpt = new Recibo_pag();
                
                string cliente = cnt;
                string fech = fecha;
                string tot = t.ToString();
                string abo = decimal.Round((p + monto), 2).ToString();
                string sal = s.ToString();
                if (Tienda.form_modo == 1)
                    rpt.SetParameterValue("lblcliente", "Cliente:");
                else
                { rpt.SetParameterValue("lblcliente", "Proveedor:"); }
                rpt.SetParameterValue("cliente", cliente);
                rpt.SetParameterValue("fecha", fech);
                rpt.SetParameterValue("total", tot);
                rpt.SetParameterValue("abono", abo);
                rpt.SetParameterValue("saldo", sal);
                report.crystalReportViewer1.ReportSource = rpt;
                report.crystalReportViewer1.Dock = DockStyle.Fill;
                 Form frmrpago = new Form();
                 frmrpago.Controls.Add(report.crystalReportViewer1);
                 frmrpago.Text = "Recibo de Pago";
                 frmrpago.ShowDialog();
                 frmrpago.WindowState = FormWindowState.Normal;

            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
           
        }

        void cargar_datcompra(string coddoc)
        {
            string sql = "SELECT total,pago,ns3,tipo_docu,Proveedor.nomb_comercial FROM Compra,Proveedor WHERE cod_compra = " + coddoc + " AND Proveedor.cod_prov = Compra.cod_proveedor";
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = true;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
            }

        }

        void cargar_datfact(string coddoc)
        {
            string sql = "SELECT total,pago FROM Factura WHERE cod_doc = " + coddoc;
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = true;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
            }
 
        }

        void set_dat()
        {
            int fila = this.dataGridView1.CurrentCell.RowIndex;
            this.lbltotal.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["total"].Value);
            this.lblpago.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["pago"].Value);
            
        }

        void set_datcomp()
        {
            int fila = this.dataGridView1.CurrentCell.RowIndex;
            cnt = Convert.ToString(this.dataGridView1.Rows[fila].Cells["nomb_comercial"].Value);            
            nums = Convert.ToString(this.dataGridView1.Rows[fila].Cells["ns3"].Value);
            tdocu = Convert.ToString(this.dataGridView1.Rows[fila].Cells["tipo_docu"].Value);
        }

        void update_fact()
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn = new SqlConnection(cadena);
            string sql = " UPDATE Factura SET pago = @pago ,saldo = @saldo, estadof = @estadof WHERE cod_doc = " + cod;

            SqlCommand comando = new SqlCommand(sql, conn);

            SqlParameter param = new SqlParameter();
            param.ParameterName = "@pago";
            param.SqlDbType = SqlDbType.Decimal;
            param.SqlValue = decimal.Round((p + monto), 2);
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@saldo";
            param.SqlDbType = SqlDbType.Decimal;
            param.SqlValue = decimal.Round(s, 2);
            comando.Parameters.Add(param);


            param = new SqlParameter();
            param.ParameterName = "@estadof";
            param.SqlDbType = SqlDbType.VarChar;
            if (s == 0)
                param.SqlValue = "C";
            else
                param.SqlValue = "P";
            comando.Parameters.Add(param);

            conn.Open();
            comando.ExecuteNonQuery();
            conn.Close();
        }

        void update_comp()
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn = new SqlConnection(cadena);
            string sql = " UPDATE Compra SET pago = @pago ,saldo = @saldo, estadof = @estadof WHERE cod_compra = " + cod;

            SqlCommand comando = new SqlCommand(sql, conn);

            SqlParameter param = new SqlParameter();
            param.ParameterName = "@pago";
            param.SqlDbType = SqlDbType.Decimal;
            param.SqlValue = decimal.Round((p + monto), 2);
            comando.Parameters.Add(param);

            param = new SqlParameter();
            param.ParameterName = "@saldo";
            param.SqlDbType = SqlDbType.Decimal;
            param.SqlValue = decimal.Round(s, 2);
            comando.Parameters.Add(param);


            param = new SqlParameter();
            param.ParameterName = "@estadof";
            param.SqlDbType = SqlDbType.VarChar;
            if (s == 0)
                param.SqlValue = "C";
            else
                param.SqlValue = "P";
            comando.Parameters.Add(param);

            conn.Open();
            comando.ExecuteNonQuery();
            conn.Close();
        }

        private void frmPago_Load(object sender, EventArgs e)
        {
            saldo1=0;
            saldo2=0;
            saldo3=0;
            if (Tienda.form_modo == 1)
            {
                cod = Facturacion.cod_docu;
                cnt = Facturacion.cliente;
                nums = Facturacion.serie_fact;
                tdocu = Facturacion.docu_tipo;
                cargar_datfact(cod);
                
                
            }
            else
                if (Tienda.form_modo == 2)
                {
                    cod = Productos.codigo_comp;
                    cargar_datcompra(cod);
                    set_datcomp();
                    
                }
            
            set_dat();
            referen = "x " + tdocu + " Nº" + nums;
            txtrefe.Text = referen;
            t = Convert.ToDecimal(lbltotal.Text);
            p = Convert.ToDecimal(lblpago.Text);
            s = t - p - numericUpDown1.Value;
            this.lblsaldo.Text = decimal.Round(s, 2).ToString();
            fecha = dateTimePicker1.Text;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            s = t - p - numericUpDown1.Value;
            if (s >= 0)
            {
                this.lblsaldo.Text = decimal.Round(s, 2).ToString();
                label7.Visible = false;
                lblcambio.Visible = false;
                monto = numericUpDown1.Value;
            }
            else
            {
                this.lblsaldo.Text = decimal.Round(0, 2).ToString();
                label7.Visible = true;
                lblcambio.Visible = true;
                monto = t - p;
                decimal c = s * -1;
                s = 0;
                this.lblcambio.Text = decimal.Round(c, 2).ToString();
            }
            
                
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
                this.txtrefe.Text = comboBox1.Text+" "+ referen;
            else
                if (comboBox1.SelectedIndex == 1)
                    this.txtrefe.Text =comboBox1.Text+" " + referen;
                else
                    if (comboBox1.SelectedIndex == 2)
                        this.txtrefe.Text = comboBox1.Text + " " + referen;
                    else
                        if (comboBox1.SelectedIndex == 3)
                            this.txtrefe.Text = comboBox1.Text + " " + referen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (numericUpDown1.Value > 0)
            {               
                try
                {
                    switch (Tienda.form_modo)
                    {
                        case 1:
                            update_fact();
                            if (this.checkBox1.Checked == true)
                            {
                                ReciboPago();
                            }
                            update_cobro();
                            break;
                        case 2:
                            update_comp();
                            if (this.checkBox1.Checked == true)
                            {
                                ReciboPago();
                            }
                            update_compra();
                            break;
                    }   
                    
                    this.Close();
                }
                catch(InvalidCastException ex) 
                    {
                        throw (ex);
                    }
            }
            else
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("El monto debe ser mayor a cero ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }
    }
}
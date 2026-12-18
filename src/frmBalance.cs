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
    public partial class frmBalance : Form
    {
        public static decimal total;
        public frmBalance()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        void cargar_activo()
        {
            string sql = "SELECT * FROM Cuentas WHERE clasi_cuenta = 'Activo' AND tipo_cuenta = 'Detalle' AND saldo <> 0 ";
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
               
                this.dataGridView1.AutoGenerateColumns = false;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
            }
        }
        void cargar_pasivo()
        {
            string sql = "SELECT * FROM Cuentas WHERE clasi_cuenta = 'Pasivo' AND saldo <> 0";
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                
                this.dataGridView2.AutoGenerateColumns = false;
                this.dataGridView2.DataSource = dt;
                this.dataGridView2.Show();
            }
        }
        void cargar_pat()
        {
            string sql = "SELECT * FROM Cuentas WHERE clasi_cuenta = 'Capital' AND saldo <> 0";
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                
                this.dataGridView3.AutoGenerateColumns = false;
                this.dataGridView3.DataSource = dt;
                this.dataGridView3.Show();
            }
        }
        void cargar_ventas()
        {
            string sql = "SELECT * FROM Cuentas WHERE clasi_cuenta = 'Ventas' AND tipo_cuenta = 'Detalle' AND saldo <> 0";
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {

                this.dataGridView1.AutoGenerateColumns = false;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
            }
        }
        void cargar_gastos()
        {
            string sql = "SELECT * FROM Cuentas WHERE clasi_cuenta = 'Gastos' AND tipo_cuenta = 'Detalle' AND saldo <> 0";
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {

                this.dataGridView2.AutoGenerateColumns = false;
                this.dataGridView2.DataSource = dt;
                this.dataGridView2.Show();
            }
        }


        decimal suma_tot(DataGridView dgv)
        {
            decimal sum;
            if (dgv.CurrentCell != null)
            {
                sum= 0;
                for (int i = 0; i <= dgv.Rows.Count - 1; i++)
                {


                    sum += Convert.ToDecimal(dgv.Rows[i].Cells[2].Value);

                }
                return sum;
                    
            }
            else
            {
                sum = 0;
                return sum;
            }
            
        }

        void imprimir_balance()
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            string sql = "SELECT * FROM Cuentas WHERE estado = 'A' AND tipo_cuenta = 'Detalle' AND saldo <> 0";
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();
                rptBalanceG rpt = new rptBalanceG();
                rpt.SetDataSource(ds);
                rpt.SetParameterValue("tot_activo", textBox1.Text);
                rpt.SetParameterValue("tot_pp", textBox4.Text);
                reporte.crystalReportViewer1.ReportSource = rpt;
                reporte.crystalReportViewer1.Dock = DockStyle.Fill;
                reporte.crystalReportViewer1.ReportSource = rpt;
                Form frm = new Form();
                frm.Controls.Add(reporte.crystalReportViewer1);
                frm.Text = "Balance General";
                frm.WindowState = FormWindowState.Maximized;
                frm.ShowDialog();


            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }


        void imprimir_estado()
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            string sql = "SELECT * FROM Cuentas WHERE estado = 'A' AND tipo_cuenta = 'Detalle' AND saldo <> 0";
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();
                rptEstR rpt = new rptEstR();
                rpt.SetDataSource(ds);
                rpt.SetParameterValue("total", total);
                reporte.crystalReportViewer1.ReportSource = rpt;
                reporte.crystalReportViewer1.Dock = DockStyle.Fill;
                reporte.crystalReportViewer1.ReportSource = rpt;
                Form frm = new Form();
                frm.Controls.Add(reporte.crystalReportViewer1);
                frm.Text = "Estado de Resultado";
                frm.WindowState = FormWindowState.Maximized;
                frm.ShowDialog();


            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }

        private void frmBalance_Load(object sender, EventArgs e)
        {
            
            decimal sa;
            decimal sp;
            decimal sc;
            if (Contabilidad.modo_balance == 0)
            {
                cargar_activo();
                cargar_pasivo();
                cargar_pat();
                sa = suma_tot(dataGridView1);
                sp = suma_tot(dataGridView2);
                sc = suma_tot(dataGridView3);
                this.textBox1.Text = sa.ToString();
                this.textBox2.Text = sp.ToString();
                this.textBox3.Text = sc.ToString();
                this.textBox4.Text = decimal.Round((sp + sc), 2).ToString();
                imprimir_balance();
            }
            else
                if (Contabilidad.modo_balance == 1)
                {
                    cargar_ventas();
                    cargar_gastos();
                    sa = suma_tot(dataGridView1);
                    sp = suma_tot(dataGridView2);
                    this.textBox1.Text = sa.ToString();
                    this.textBox2.Text = sp.ToString();
                    total = decimal.Round((sa - sp), 2);
                    this.textBox4.Text = total.ToString();                     
                    imprimir_estado();
                }
            this.Close();
        }
    }
}
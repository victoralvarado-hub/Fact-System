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
    public partial class frmFecha : Form
    {
        public static string fecha1;
        public static string fecha2;
        public frmFecha()
        {
            InitializeComponent();
        }

        void imprimir_mayor(string sql)
        {



            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);  
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();
                rptMayor rpt = new rptMayor();
                rpt.SetDataSource(ds);
                reporte.crystalReportViewer1.ReportSource = rpt;
                reporte.crystalReportViewer1.Dock = DockStyle.Fill;
                reporte.crystalReportViewer1.ReportSource = rpt;
                Form frm = new Form();
                frm.Controls.Add(reporte.crystalReportViewer1);
                frm.Text = "Mayor";
                frm.WindowState = FormWindowState.Maximized;
                frm.ShowDialog();


            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }


        void imprimir_diario(string sql,string sql2)
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();           
                rptdiario1 rpt = new rptdiario1();
                rpt.SetDataSource(ds);
                reporte.crystalReportViewer1.ReportSource = rpt;
                reporte.crystalReportViewer1.Dock = DockStyle.Fill;
                reporte.crystalReportViewer1.ReportSource = rpt;
                Form frm = new Form();
                frm.Controls.Add(reporte.crystalReportViewer1);
                frm.Text = sql2;
                frm.WindowState = FormWindowState.Maximized;
                frm.ShowDialog();


            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }

        void imprimir_ventas(string sql)
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();
                rptVentas rpt = new rptVentas();
                rpt.SetDataSource(ds);
                reporte.crystalReportViewer1.ReportSource = rpt;
                reporte.crystalReportViewer1.Dock = DockStyle.Fill;
                reporte.crystalReportViewer1.ReportSource = rpt;
                Form frm = new Form();
                frm.Controls.Add(reporte.crystalReportViewer1);
                frm.Text = "Reporte";
                frm.WindowState = FormWindowState.Maximized;
                frm.ShowDialog();


            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }

        void imprimir_compras(string sql)
        {
            try
            {


                string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection Conn = new SqlConnection(cadena);
                SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            
                Reporte reporte = new Reporte();
                rptCompras rpt = new rptCompras();
                rpt.SetDataSource(ds);
                reporte.crystalReportViewer1.ReportSource = rpt;
                reporte.crystalReportViewer1.Dock = DockStyle.Fill;
                reporte.crystalReportViewer1.ReportSource = rpt;
                Form frm = new Form();
                frm.Controls.Add(reporte.crystalReportViewer1);
                frm.Text = "Reporte";
                frm.WindowState = FormWindowState.Maximized;
                frm.ShowDialog();


            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }

        private void frmFecha_Load(object sender, EventArgs e)
        {
            if (Contabilidad.ctacod != "")
            {
                this.radioButton1.Checked = true;
            }
            else
            {
                this.radioButton2.Checked = true;
            }
                if (Contabilidad.modo_reporte == 1)
            {
                this.groupBox1.Visible = false;
            }else
                if (Contabilidad.modo_reporte == 2)
                {
                    this.groupBox1.Visible = true;
                }else
                    if (frmReportes.modo_reporte == 1)
                    {
                        this.groupBox1.Visible = false;
                    }else
                        if (frmReportes.modo_reporte == 2)
                        {
                            this.groupBox1.Visible = false;
                        }else
                            if (frmReportes.modo_reporte == 3)
                            {
                                this.groupBox1.Visible = false;
                            }else
                                if (frmReportes.modo_reporte == 4)
                                {
                                    this.groupBox1.Visible = false;
                                }
                       




        }

        private void button1_Click(object sender, EventArgs e)
        {
            Contabilidad.fecha_dsd = dateTimePicker1.Text;
            Contabilidad.fecha_hst = dateTimePicker2.Text;
            string sql;
            if (Contabilidad.modo_reporte == 1)
            {
                sql = "SELECT Diario.num_diario,referencia,fecha,Asiento.cod_cuenta,Cuentas.descripcion,Asiento.debito,Asiento.credito,Asiento.coment FROM Diario,Asiento,Cuentas WHERE Cuentas.cod_cuenta = Asiento.cod_cuenta AND Asiento.num_diario = Diario.num_diario";
                sql += " AND fecha >= '"+dateTimePicker1.Text+"' AND fecha <= '"+dateTimePicker2.Text+"'";
                imprimir_diario(sql,"Libro Diario");
            }else
                if (Contabilidad.modo_reporte == 2)
                {
                    sql = "SELECT Diario.num_diario,fecha,referencia,Asiento.cod_cuenta,Cuentas.descripcion,Asiento.debito,Asiento.credito FROM Diario,Asiento,Cuentas WHERE Cuentas.cod_cuenta = Asiento.cod_cuenta AND Asiento.num_diario = Diario.num_diario";
                    if (this.radioButton1.Checked == true)
                    {
                        if (Contabilidad.ctacod != "")
                        {
                            sql += " AND Asiento.cod_cuenta = " + Contabilidad.ctacod;
                        }
                    }
                    sql += " AND fecha >= '" + dateTimePicker1.Text + "' AND fecha <= '" + dateTimePicker2.Text + "'";
                    imprimir_mayor(sql);
                }else
                    if (frmReportes.modo_reporte == 1)
                    {
                        sql = "SELECT tipo_doc,num_s3,fecha,subtotal,base0,base12,IVA,total,forma_pago FROM Factura WHERE fecha >= '" + dateTimePicker1.Text + "' AND fecha <= '" + dateTimePicker2.Text + "' ORDER BY fecha";
                        imprimir_ventas(sql);
                    }else
                        if (frmReportes.modo_reporte == 2)
                        {
                            sql = "SELECT * FROM Compra WHERE fecha >= '" + dateTimePicker1.Text + "' OR fecha <= '" + dateTimePicker2.Text + "' ORDER BY fecha";
                            imprimir_compras(sql);
                        }else
                            if (frmReportes.modo_reporte == 3)
                            {
                                fecha1 = dateTimePicker1.Text;
                                fecha2 = dateTimePicker2.Text;
                               
                            }else
                                if (frmReportes.modo_reporte == 4)
                                {
                                    fecha1 = dateTimePicker1.Text;
                                    fecha2 = dateTimePicker2.Text;
                                   
                                }
                       
            this.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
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
    public partial class frmReportes : Form
    {
        public static int modo_reporte;
        public frmReportes()
        {
            InitializeComponent();
        }

        void imprimir_productos(string sql)
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);  
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();
                rptProductos rpt = new rptProductos();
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

        void imprimir_clientes(string sql)
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();
                rptClientes rpt = new rptClientes();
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

        void imprimir_proveedores(string sql)
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();
                rptProv rpt = new rptProv();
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

        private void button1_Click(object sender, EventArgs e)
        {
            modo_reporte = 1;
            frmFecha fremfecc = new frmFecha();
            if (fremfecc.ShowDialog() == DialogResult.Cancel)
            {

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            modo_reporte = 2;
            frmFecha fremfecc = new frmFecha();
            if (fremfecc.ShowDialog() == DialogResult.Cancel)
            {

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Articulos ORDER BY codigo ASC, categoria";
            imprimir_productos(sql);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Cliente ORDER BY nom_cliente";
            imprimir_clientes(sql);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM Proveedor";
            imprimir_proveedores(sql);
        }

        private void frmReportes_Load(object sender, EventArgs e)
        {

        }
    }
}
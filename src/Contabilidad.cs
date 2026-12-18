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
    public partial class Contabilidad : Form
    {
        public static string codi_cuenta;
        public static string descri_cuenta;
        public static string clas_cuenta;
        public static string tip_cuenta;
        public static int modo_cuenta;
        public static int modo_asiento;
        public static int modo_reporte;
        public static int modo_balance;
        public static string numero_diario;

        public static string fecha_dsd;
        public static string fecha_hst;

        public static string cuenta;
        public static string descri_ct;

        public static string ctacod;

        public Contabilidad()
        {
            InitializeComponent();
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            modo_cuenta = 0;
            frmcta_set frmadd = new frmcta_set();
            if (frmadd.ShowDialog() == DialogResult.Cancel)
            {
                cargar_cuenta();
            }
            
        }


        void cargar_mayor(string sql)
        {
            
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dgvmayor.AutoGenerateColumns = false;
                this.dgvmayor.DataSource = dt;
                this.dgvmayor.Show();
            }
        }

        void imprimir_cuenta()
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            string sql = "SELECT * FROM Cuentas WHERE estado = 'A'";
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();
                rptCta rpt = new rptCta();
                rpt.SetDataSource(ds);                
                reporte.crystalReportViewer1.ReportSource = rpt;
                reporte.crystalReportViewer1.Dock = DockStyle.Fill;
                reporte.crystalReportViewer1.ReportSource = rpt;
                Form frm = new Form();
                frm.Controls.Add(reporte.crystalReportViewer1);
                frm.Text = "Lista de Cuentas";
                frm.WindowState = FormWindowState.Maximized;
                frm.ShowDialog();


            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }


        void imprimir_balance()
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            string sql = "SELECT * FROM Cuentas WHERE estado = 'A' AND tipo_cuenta = 'Detalle'";
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                Reporte reporte = new Reporte();
                rptEstR rpt = new rptEstR();
                rpt.SetDataSource(ds);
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

       
        
        void cargar_cuentas()
        {
            string sql = "SELECT * FROM Cuentas WHERE cod_cuenta = " + this.txtcta.Text;
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = true;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
                this.dataGridView1.Visible = false;
            }
        }


        void cargar_cuenta()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM Cuentas WHERE estado = 'A'");
            if (dt != null)
            {
                this.dgvcta.AutoGenerateColumns = false;
                this.dgvcta.DataSource = dt;
                this.dgvcta.Show();
            }
        }

        void cargar_diario()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT Diario.num_diario,referencia,fecha,Asiento.cod_cuenta,Cuentas.descripcion,Asiento.debito,Asiento.credito,Asiento.coment FROM Diario,Asiento,Cuentas WHERE Cuentas.cod_cuenta = Asiento.cod_cuenta AND Asiento.num_diario = Diario.num_diario");
            if (dt != null)
            {
                this.dgv_diario.AutoGenerateColumns = false;
                this.dgv_diario.DataSource = dt;
                this.dgv_diario.Show();
            }
        }

        private void Contabilidad_Load(object sender, EventArgs e)
        {
            cargar_cuenta();
            cargar_diario();
        }

        private void btn_modi_Click(object sender, EventArgs e)
        {
            modo_cuenta = 1;
            if (this.dgvcta.CurrentCell != null)
            {
                int fila = dgvcta.CurrentCell.RowIndex;
                codi_cuenta = Convert.ToString(dgvcta.Rows[fila].Cells["cod_cuenta"].Value);
                descri_cuenta = Convert.ToString(dgvcta.Rows[fila].Cells["descripcion"].Value);
                clas_cuenta = Convert.ToString(dgvcta.Rows[fila].Cells["clasi_cuenta"].Value);
                tip_cuenta = Convert.ToString(dgvcta.Rows[fila].Cells["tipo_cuenta"].Value);
                frmcta_set frmadd = new frmcta_set();
                if (frmadd.ShowDialog() == DialogResult.Cancel)
                {
                    cargar_cuenta();
                }
            }
            else
            {
                MessageBox.Show("No hay cuentas ingresadas");
            }
        }

        private void btn_elim_Click(object sender, EventArgs e)
        {
            DialogResult reply = new DialogResult();
            reply = MessageBox.Show("¿Está seguro que desea eliminar la cuenta?", "Confimacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            if (reply == DialogResult.Yes)
            {
                int fila = dgvcta.CurrentCell.RowIndex;
                codi_cuenta = Convert.ToString(dgvcta.Rows[fila].Cells["cod_cuenta"].Value);
                string sql = "UPDATE Cuentas SET estado = 'E' WHERE cod_cuenta =" + codi_cuenta;
                Comunes.actuaDatos(sql);
                cargar_cuenta();
            }
         
        }

        private void btn_lista_Click(object sender, EventArgs e)
        {
            imprimir_cuenta();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            modo_asiento = 0;
            frmAsiento frmasient = new frmAsiento();
            if (frmasient.ShowDialog() == DialogResult.Cancel) 
            {
                cargar_diario();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (this.dgv_diario.CurrentCell != null)
            {
                int fila = dgv_diario.CurrentCell.RowIndex;
                numero_diario = Convert.ToString(dgv_diario.Rows[fila].Cells["num_diario"].Value);
                modo_asiento = 1;
                frmAsiento frmasient = new frmAsiento();
                if (frmasient.ShowDialog() == DialogResult.Cancel)
                {
                    cargar_diario();

                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            modo_cuenta = 4;
            frmbuscuenta frmcta = new frmbuscuenta();
            if (frmcta.ShowDialog() == DialogResult.Cancel)
            {
                txtcta.Text = cuenta;
                txtdes.Text = descri_ct;
            }
         }

        private void txtcta_TextChanged(object sender, EventArgs e)
        {
            cargar_cuentas();
            if (dataGridView1.CurrentCell != null)
            {
                int fila = dataGridView1.CurrentCell.RowIndex;
                this.txtdes.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["descripcion"].Value);
            }
            else
                txtdes.Text = "";
            string sql = "SELECT Diario.num_diario,fecha,referencia,Asiento.debito,Asiento.credito FROM Diario,Asiento,Cuentas WHERE Cuentas.cod_cuenta = Asiento.cod_cuenta AND Asiento.num_diario = Diario.num_diario AND Asiento.cod_cuenta = " + this.txtcta.Text;
            cargar_mayor(sql);
        }

        private void btnmod_Click(object sender, EventArgs e)
        {
            if (this.dgvmayor.CurrentCell != null)
            {
                int fila =dgvmayor.CurrentCell.RowIndex;
                numero_diario = Convert.ToString(dgvmayor.Rows[fila].Cells["num_dia"].Value);
                modo_asiento = 1;
                frmAsiento frmasient = new frmAsiento();
                if (frmasient.ShowDialog() == DialogResult.Cancel)
                {
                    cargar_diario();
                    string sql = "SELECT Diario.num_diario,fecha,referencia,Asiento.debito,Asiento.credito FROM Diario,Asiento,Cuentas WHERE Cuentas.cod_cuenta = Asiento.cod_cuenta AND Asiento.num_diario = Diario.num_diario AND Asiento.cod_cuenta = " + this.txtcta.Text;
                    cargar_mayor(sql);

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.dgv_diario.CurrentCell != null)
            {
                int fila = dgv_diario.CurrentCell.RowIndex;
                numero_diario = Convert.ToString(dgv_diario.Rows[fila].Cells["num_diario"].Value);
                string sql = "DELETE FROM Asiento WHERE num_diario = " + numero_diario;
                string sql2 = "DELETE FROM Diario WHERE num_diario = " + numero_diario;
                Comunes.actuaDatos(sql);
                Comunes.actuaDatos(sql2);
                cargar_diario();
            } 
        }

        private void btnfech_Click(object sender, EventArgs e)
        {
            frmFecha frmfech = new frmFecha();
            if (frmfech.ShowDialog() == DialogResult.Cancel)
            {
                string sql = "SELECT Diario.num_diario,fecha,referencia,Asiento.debito,Asiento.credito FROM Diario,Asiento,Cuentas WHERE Cuentas.cod_cuenta = Asiento.cod_cuenta AND Asiento.num_diario = Diario.num_diario AND Asiento.cod_cuenta = " + this.txtcta.Text;
                sql += " AND fecha >= '" + fecha_dsd + "' AND fecha <= '" + fecha_hst + "'";
                cargar_mayor(sql);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            modo_reporte = 1;
            frmFecha fremfecc = new frmFecha();
            if (fremfecc.ShowDialog() == DialogResult.Cancel)
            {
 
            }
            
        }

        private void btn_rportmayor_Click(object sender, EventArgs e)
        {
            ctacod = txtcta.Text;
            modo_reporte = 2;            
            frmFecha fremfecc = new frmFecha();
            if (fremfecc.ShowDialog() == DialogResult.Cancel)
            {

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            /*modo_reporte = 3;
            frmFecha fremfecc = new frmFecha();
            if (fremfecc.ShowDialog() == DialogResult.Cancel)
            {

            }
            */
            modo_balance = 0;
            frmBalance frmbalan = new frmBalance();
            if (frmbalan.ShowDialog() == DialogResult.Cancel)
            {

            }
        }

        private void btn_estado_Click(object sender, EventArgs e)
        {
            /*modo_reporte = 4;
            frmFecha fremfecc = new frmFecha();
            if (fremfecc.ShowDialog() == DialogResult.Cancel)
            {

            }*/
            modo_balance = 1;
            frmBalance frmbalan = new frmBalance();
            if (frmbalan.ShowDialog() == DialogResult.Cancel)
            {

            }
        }
    }
}
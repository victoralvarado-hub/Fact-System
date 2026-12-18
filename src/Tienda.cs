using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Timers;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Security;
using System.Configuration;

namespace Fact_System
{
    public partial class Tienda : Form
    {
        public static int form_modo;

        public static string usuario;
        public static int sesion;
        public static int modo_user;

        public static int alarma_activa = 0;
        public static string codigo;
        public static DataTable dtalarm = new DataTable();

        
        public Tienda()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            modo_user = 3;
            clave frmclav = new clave();            
           if (frmclav.ShowDialog() == DialogResult.Cancel)
            {
                if (sesion == 0)
                {
                    this.Close();
                }else
                    if (sesion == 1)
                    {
                        lbluser.Text = Tienda.usuario;
                        this.WindowState = FormWindowState.Maximized;
                        string sql = "Select cod_doc,cod_cliente,fecha_pago FROM Factura WHERE estadof = 'P'";
                        cargar_datosfact(sql);
                        string sql2 = "SELECT a.cod_doc,a.cod_cliente,b.nom_cliente,a.fecha_pago,a.pago,a.saldo,a.total,a.tipo_doc,a.num_s3 FROM Factura a,Cliente b WHERE a.cod_cliente = b.codigo AND a.estadof = 'P' AND a.fecha_pago <= '"+this.dateTimePicker1.Text+"'";
                        textBox1.Text = sql2;
                        dtalarm = Comunes.ConsultaDatos(sql2);
                        
                    }
            }
           
            
        }

        void cargar_datosfact(string sql)
        {

            DataTable dt = Comunes.ConsultaDatos(sql); 
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = true;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();

               this.dataGridView1.Visible = false;
            }
        }

        void respaldo(string dir)
        {


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            string sql = @"BACKUP DATABASE tienda TO DISK=N'"+dir+"'";
            SqlCommand comando1 = new SqlCommand(sql, Conn);
            try
            {
                if (dir != null)
                {
                    Conn.Open();
                    comando1.ExecuteNonQuery();
                    MessageBox.Show("Se ha creado un BackUp de La base de datos satisfactoriamente", "Copia de seguridad de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Conn.Close();
                }
            }
            catch(Exception ex)
            {
               MessageBox.Show(ex.Message,"Error al copiar la base de datos",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    
      
     

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clientes frmcleintes = new Clientes();
            if (frmcleintes.ShowDialog() == DialogResult.Cancel)
            {

            }
            

        }

        private void catagoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void inventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Productos frmproducto = new Productos();
            if (frmproducto.ShowDialog() == DialogResult.Cancel)
            {
 
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clientes frmcleintes = new Clientes();
            if (frmcleintes.ShowDialog() == DialogResult.Cancel)
            {
 
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Proveedor frmprov = new Proveedor();
            if (frmprov.ShowDialog() == DialogResult.Cancel)
            {
 
            }
        }

        private void btnproductos_Click(object sender, EventArgs e)
        {
            Productos frmprod = new Productos();
            if (frmprod.ShowDialog() == DialogResult.Cancel)
            {
 
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Facturacion frmfact = new Facturacion();
            if (frmfact.ShowDialog() == DialogResult.Cancel)
            {
 
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Contabilidad frmconta = new Contabilidad();
            if (frmconta.ShowDialog() == DialogResult.Cancel)
            {

            }
        }

        private void RolloverTime()
        {
            
            /*if (DateTime.Now.TimeOfDay.CompareTo(alarmTime.TimeOfDay) >= 0)
            {
                alarmTime = new DateTime(DateTime.Now.Year,
            DateTime.Now.Month, DateTime.Now.Day + 1,
            alarmTime.Hour, alarmTime.Minute, alarmTime.Second);
            }
            else
            {
                alarmTime = new DateTime(DateTime.Now.Year,
            DateTime.Now.Month, DateTime.Now.Day,
            alarmTime.Hour, alarmTime.Minute, alarmTime.Second);
            }*/
            
        }

        void get_code()
        {
            
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (alarma_activa == 0)
            {
                for (int i = 0; i <= this.dataGridView1.Rows.Count - 1; i++)
                {
                    dateTimePicker1.Text = Convert.ToString(dataGridView1.Rows[i].Cells["fecha_pago"].Value);
                    codigo = Convert.ToString(dataGridView1.Rows[i].Cells["cod_doc"].Value);
                    if (dateTimePicker1.Value <= DateTime.Today)
                    {
                        AlarmNotifyIcon.BalloonTipText = "Atencion Cobro";
                        AlarmNotifyIcon.ShowBalloonTip(600000);
                        Console.Beep();
                        alarma_activa = 1;
                    }

                }
            }
           /* if (this.textBox1.Text == this.textBox2.Text)
            {
                AlarmNotifyIcon.BalloonTipText = "Atencion";
                AlarmNotifyIcon.ShowBalloonTip(60000);
                Console.Beep();
            }*/
            /* if (DateTime.Today.Date == datp.Value)
            {

                AlarmNotifyIcon.BalloonTipText ="Attention!";
                AlarmNotifyIcon.ShowBalloonTip(60000);
                Console.Beep();
            }
            */
        }

        private void AlarmNotifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (alarma_activa == 1)
            {
                
                Alarma frmalarm = new Alarma();
                if (frmalarm.ShowDialog() == DialogResult.Cancel)
                {
                    
                }
            }
        }

        private void proveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Proveedor frmprov = new Proveedor();
            if (frmprov.ShowDialog() == DialogResult.Cancel)
            {
                
            }
        }

        private void inventarioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Productos frmprod = new Productos();
            if (frmprod.ShowDialog() == DialogResult.Cancel)
            {
                
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            admicuenta frmclav = new admicuenta();
            if (frmclav.ShowDialog() == DialogResult.Cancel)
            {
 
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frmReportes frmreport = new frmReportes();
            if (frmreport.ShowDialog() == DialogResult.Cancel)
            {            
            }
        }

        private void copiaDeSeguridadToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                this.saveFileDialog1.FileName = null;
                if (this.saveFileDialog1.ShowDialog() != DialogResult.Cancel)
                {
                    if (this.saveFileDialog1.FileName != null)
                    {
                        string dir = this.saveFileDialog1.FileName.ToString();

                        respaldo(dir);


                    }
                    else
                    {

                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cambiarImpresoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDialog printDialog1 = new PrintDialog();
            printDialog1.Document = printDocument1;
            DialogResult result = printDialog1.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            frmConfgApp frmApp = new frmConfgApp();
            if (frmApp.ShowDialog() == DialogResult.Cancel)
            { 
            }
            
        }

        private void Tienda_Deactivate(object sender, EventArgs e)
        {

        }

        private void Tienda_FormClosed(object sender, FormClosedEventArgs e)
        {

            AlarmNotifyIcon.Dispose();            
        }

        private void configuracionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

       

       

       
    }
}
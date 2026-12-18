using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Fact_System
{
    public partial class Alarma : Form
    {
        public Alarma()
        {
            InitializeComponent();
        }
        public static string cod_cnt;
        public static string nomb_cnt;
        public static string tipod;
        public static string numserie;
        public static string pago1;
        public static string saldo1;
        public static string total1;

        void cargar_datosfact(string sql)
        {

            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = true;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
            }
        }


        void cargar_datoscnt(string sql)
        {

            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView2.AutoGenerateColumns = true;
                this.dataGridView2.DataSource = dt;
                this.dataGridView2.Show();
            }
        }

        private void Alarma_Load(object sender, EventArgs e)
        {
            this.dataGridView3.AutoGenerateColumns = true;
            this.dataGridView3.DataSource = Tienda.dtalarm;
            this.dataGridView3.Show();

            string sql = "SELECT cod_doc,cod_cliente,pago,saldo,total,tipo_doc,num_s3 FROM Factura WHERE cod_doc =" + Tienda.codigo;
            cargar_datosfact(sql);
            if(dataGridView1.CurrentCell != null)
            {
                int fila = dataGridView1.CurrentCell.RowIndex;
                cod_cnt = Convert.ToString(this.dataGridView1.Rows[fila].Cells["cod_cliente"].Value);
                string sql2="SELECT *  FROM Cliente WHERE codigo ="+cod_cnt;
                cargar_datoscnt(sql2);
                if (dataGridView2.CurrentCell != null)
                {
                    int fila2 = dataGridView2.CurrentCell.RowIndex;
                    nomb_cnt = Convert.ToString(this.dataGridView2.Rows[fila2].Cells["nom_cliente"].Value);
                    tipod = Convert.ToString(this.dataGridView1.Rows[fila].Cells["tipo_doc"].Value);
                    numserie = Convert.ToString(this.dataGridView1.Rows[fila].Cells["num_s3"].Value);
                    this.label2.Text += nomb_cnt +" para la "+tipod+" Nro."+numserie;
                    pago1 = Convert.ToString(this.dataGridView1.Rows[fila].Cells["pago"].Value);
                    saldo1 = Convert.ToString(this.dataGridView1.Rows[fila].Cells["saldo"].Value);
                    total1 = Convert.ToString(this.dataGridView1.Rows[fila].Cells["total"].Value);
                    this.lblpago.Text = pago1;
                    lblsaldo.Text = saldo1;
                    lbltot.Text = total1;
                }
            }
           
            
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
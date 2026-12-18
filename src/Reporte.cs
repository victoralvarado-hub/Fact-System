using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.ReportSource;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.Shared;
using System.Data.SqlClient;
using System.Configuration;
namespace Fact_System
{
    public partial class Reporte : Form
    {

        public static string cod_docu;
        public static string cod_auto;
        public static string cod_mem;
        public static string cod_client;
        public static string nombre_comercial1;
        public static string razon_social;
        public static string RUCC;
        public static string direccion;
        public static string provincia;
        public static string autorizacion;
        public static string fecha_fin;
        public static string tipo_docu;
        public static string num_serie;
        public static string fecha;
        public static string hora;
        public static string nombrec;
        public static string dirclient;
        public static string ruc_ced;
        public static string subtotal;
        public static string base0;
        public static string base12;
        public static string des;
        public static string IVA;
        public static string total;

       
        public Reporte()
        {
            InitializeComponent();
        }

        private void Reporte_Load(object sender, EventArgs e)
        {
            cod_docu = Facturacion.cod_docu;
            cargar_fact("SELECT * FROM Factura WHERE cod_doc = ",cod_docu);
            cargar_auto();
            cargar_mem();
            cargar_client();
            Reportefact();
        }

        void cargar_fact(string sql,string cod)
        {

            DataTable dt = Comunes.ConsultaDatos(sql + cod);
            if (dt != null)
            {
                this.dgvfact.AutoGenerateColumns = true;
                this.dgvfact.DataSource = dt;
                this.dgvfact.Show();
            }
        }
        void cargar_auto()
        {
            int fila = this.dgvfact.CurrentCell.RowIndex;
            cod_auto = Convert.ToString(this.dgvfact.Rows[fila].Cells["cod_autoriz"].Value);
            
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM Autorizacion WHERE codauto = " + cod_auto);
            if (dt != null)
            {
                this.dgvauto.AutoGenerateColumns = true;
                this.dgvauto.DataSource = dt;
                this.dgvauto.Show();
            }
        }
        void cargar_mem()
        {
            int fila = this.dgvfact.CurrentCell.RowIndex;
            cod_mem = Convert.ToString(this.dgvfact.Rows[fila].Cells["cod_membrt"].Value);

            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM Membrete WHERE cod_membrete = " + cod_mem);
            if (dt != null)
            {
                this.dgvmem.AutoGenerateColumns = true;
                this.dgvmem.DataSource = dt;
                this.dgvmem.Show();
            }
        }
        void cargar_client()
        {
            int fila = this.dgvfact.CurrentCell.RowIndex;
            cod_client = Convert.ToString(this.dgvfact.Rows[fila].Cells["cod_cliente"].Value);

            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM Cliente WHERE codigo = " + cod_client);
            if (dt != null)
            {
                this.dgvclient.AutoGenerateColumns = true;
                this.dgvclient.DataSource = dt;
                this.dgvclient.Show();
            }
        }

        void set_membrete(RptFact rpt)
        {
            int fila= this.dgvmem.CurrentCell.RowIndex;
            nombre_comercial1 = Convert.ToString(this.dgvmem.Rows[fila].Cells["nombre_comercial"].Value);
            razon_social = Convert.ToString(this.dgvmem.Rows[fila].Cells["razonsocial"].Value);
            RUCC = Convert.ToString(this.dgvmem.Rows[fila].Cells["RUC"].Value);
            direccion = Convert.ToString(this.dgvmem.Rows[fila].Cells["direccion"].Value);
            provincia = Convert.ToString(this.dgvmem.Rows[fila].Cells["provincia"].Value);

            rpt.SetParameterValue("nombre_comercial", nombre_comercial1);
            rpt.SetParameterValue("razon_social1", razon_social);
            rpt.SetParameterValue("RUC1", RUCC);
            rpt.SetParameterValue("dir1", direccion);
            rpt.SetParameterValue("dir2", provincia);
            

        }
        void set_autorz(RptFact rpt)
        {
            int fila = this.dgvauto.CurrentCell.RowIndex;
            autorizacion = Convert.ToString(this.dgvauto.Rows[fila].Cells["no_auto"].Value);
            fecha_fin = Convert.ToString(this.dgvauto.Rows[fila].Cells["fechavenc"].Value);

            rpt.SetParameterValue("autor1", autorizacion);
            rpt.SetParameterValue("validez", fecha_fin);         

        }
        void set_datfact(RptFact rpt)
        {
            int fila = this.dgvfact.CurrentCell.RowIndex;
            tipo_docu = Convert.ToString(this.dgvfact.Rows[fila].Cells["tipo_doc"].Value);
            num_serie = Convert.ToString(this.dgvfact.Rows[fila].Cells["num_s1"].Value) + "-" + Convert.ToString(this.dgvfact.Rows[fila].Cells["num_s2"].Value) + "-" + Convert.ToString(this.dgvfact.Rows[fila].Cells["num_s3"].Value);
            fecha = Convert.ToString(this.dgvfact.Rows[fila].Cells["fecha"].Value);
            hora = Convert.ToString(this.dgvfact.Rows[fila].Cells["hora"].Value);
            subtotal = Convert.ToString(this.dgvfact.Rows[fila].Cells["subtotal"].Value);
            base0 = Convert.ToString(this.dgvfact.Rows[fila].Cells["base0"].Value);
            base12 = Convert.ToString(this.dgvfact.Rows[fila].Cells["base12"].Value);
            des = Convert.ToString(this.dgvfact.Rows[fila].Cells["des"].Value);
            IVA = Convert.ToString(this.dgvfact.Rows[fila].Cells["IVA"].Value);
            total = Convert.ToString(this.dgvfact.Rows[fila].Cells["total"].Value);

            rpt.SetParameterValue("tipodocu", tipo_docu);
            rpt.SetParameterValue("numeros", num_serie);
            rpt.SetParameterValue("fecha1", fecha);
            rpt.SetParameterValue("hora1", hora);
            rpt.SetParameterValue("subtotal", subtotal);
            rpt.SetParameterValue("bas0", base0);
            rpt.SetParameterValue("bas12", base12);
            rpt.SetParameterValue("desc", des);
            rpt.SetParameterValue("IVA1", IVA);
            rpt.SetParameterValue("total", total);
        }

       /* void set_datcompras()
        {
            int fila = this.
        }*/

        void set_datclient(RptFact rpt)
        {
           int fila = this.dgvclient.CurrentCell.RowIndex;
           nombrec = Convert.ToString(this.dgvclient.Rows[fila].Cells["nom_cliente"].Value);
           dirclient = Convert.ToString(this.dgvclient.Rows[fila].Cells["direccion"].Value);
           if (Convert.ToString(this.dgvclient.Rows[fila].Cells["RUC"].Value) != "")
                {
                    ruc_ced = Convert.ToString(this.dgvclient.Rows[fila].Cells["RUC"].Value);

                }
                else
                {
                    ruc_ced = Convert.ToString(this.dgvclient.Rows[fila].Cells["cedula_id"].Value);
                }

                rpt.SetParameterValue("nombreclient", nombrec);
                rpt.SetParameterValue("dirclient", dirclient);
                rpt.SetParameterValue("idclient", ruc_ced);

        }

        void Reportefact()
        {



            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            string sql = "SELECT * FROM Detalle WHERE cod_fact =" + cod_docu;
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable ds = new DataTable();
            da.Fill(ds);
            try
            {
                
                RptFact rpt = new RptFact();                
                rpt.SetDataSource(ds);
                set_membrete(rpt);
                set_autorz(rpt);
                set_datfact(rpt);
                set_datclient(rpt);
                crystalReportViewer1.ReportSource = rpt;
                

            }
            catch
            {
                DialogResult reply = new DialogResult();
                reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }
   
    }
}
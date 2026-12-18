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
    public partial class frmAsiento : Form
    {

        public static string referencia;
        public static string fecha;
        public static string codigo_cta;
        public static string codigo_asiento;
        public static string debe1;
        public static string haber1;
        public static string saldocta;
        public static string comentario;
        public static string ndiario;

        public static decimal[] de = new decimal[20] ;
        public static decimal[] ha = new decimal[20] ;
        public static decimal d1=0;
        public static decimal h1=0;

        public static int mod;
        public static string cod_cta;
        public static string des_cta;

        public static decimal sum_debe=0;
        public static decimal sum_haber=0;
        decimal dife;
        public static int j;
        public DataTable dt_detalle = new DataTable();
        public frmAsiento()
        {
            InitializeComponent();
        }


        void modo()
        {
            if (Contabilidad.modo_asiento == 0)
            {
                Configurar_tabla(0);
                reset();
               
            }else
                if (Contabilidad.modo_asiento == 1)
                {
                    
                        
                    
                    label3.Text = "Modificar Diario Nº " + Contabilidad.numero_diario;
                    Configurar_tabla(1);
                    suma_debehaber();
                    diferent();
                    cargar_diario();
                    cargar_asiento();
                    if (dataGridView2.CurrentCell != null)
                    {
                        int fila = dataGridView2.CurrentCell.RowIndex;
                        this.txtrefe.Text = Convert.ToString(dataGridView2.Rows[fila].Cells["referencia"].Value);
                        this.dateTimePicker1.Text = Convert.ToString(dataGridView2.Rows[fila].Cells["fecha"].Value);
                    }
                    j = this.dgv_asiento.Rows.Count - 1;
                    label3.Text += Convert.ToString(j);
                }
        }


        void set_datos()
        {
            referencia = this.txtrefe.Text;
            fecha = this.dateTimePicker1.Text; 
        }

        void set_datos2(int fila)
        {

            codigo_cta = Convert.ToString(this.dgv_asiento.Rows[fila].Cells["cod_cuenta"].Value);
           
                if (this.dgv_asiento.Rows[fila].Cells["debe"].Value != System.DBNull.Value)
                {
                    debe1 = Convert.ToString(this.dgv_asiento.Rows[fila].Cells["debe"].Value);
                    debe1 = debe1.Replace(",", ".");
                    haber1 = "";
                }
                else
                    if (this.dgv_asiento.Rows[fila].Cells["credito"].Value != System.DBNull.Value)
                    {
                        haber1 = Convert.ToString(this.dgv_asiento.Rows[fila].Cells["credito"].Value);
                        haber1 = haber1.Replace(",", ".");
                        debe1 = "";
                    }
                comentario = Convert.ToString(this.dgv_asiento.Rows[fila].Cells["coment"].Value);
                if (Contabilidad.modo_asiento == 1 && mod == 1) 
                codigo_asiento = Convert.ToString(this.dataGridView3.Rows[fila].Cells["cod_asiento"].Value);
       
           
        }

        decimal get_saldo(string cod)
        {
            decimal sald;


            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conn = new SqlConnection(cadena);
            conn.Open();
            string sql3 = "SELECT saldo FROM Cuentas WHERE cod_cuenta ="+cod;
            SqlDataAdapter da = new SqlDataAdapter(sql3, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            int fil = dt.Rows.Count - 1;
            DataRow dr = dt.Rows[fil];
            sald = Convert.ToDecimal(dr["saldo"]);

            conn.Close();
            return sald;
        }

        void guardar()
        {
            if (Contabilidad.modo_asiento == 0)
            {
                set_datos();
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
                ndiario = dr["num_diario"].ToString();

                conn.Close();
                
                for (int i = 0; i <= this.dgv_asiento.Rows.Count - 1; i++)
                {
                    set_datos2(i);
                    decimal sa = get_saldo(codigo_cta);
                    string sql2 = "INSERT INTO Asiento (cod_cuenta,debito,credito,num_diario,coment) VALUES (";
                    sql2 += codigo_cta + ",";
                    if (debe1 != "")
                    {
                        sql2 += debe1 + ",null,";
                        d1 = 0;
                        d1 = Convert.ToDecimal(debe1);
                        h1 = 0;
                    }
                    else
                        if (haber1 != "")
                        {
                            sql2 += "null," + haber1 + ",";
                            d1 = 0;
                            h1 = 0;
                            h1 = Convert.ToDecimal(haber1);
                        }
                    sql2 += ndiario + ",'" + comentario + "')";

                    Comunes.IngresarDatos(sql2);
                    decimal s = (d1 - h1)+sa;
                    saldocta = Convert.ToString(s);
                    saldocta = saldocta.Replace(",", ".");
                    string sqlsaldo1 = "UPDATE Cuentas SET saldo =" + saldocta + " WHERE cod_cuenta =" + codigo_cta;
                    Comunes.actuaDatos(sqlsaldo1);
                }
                
                MessageBox.Show("El Asiento fue registrado \n en el libro diario", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            else
                if (Contabilidad.modo_asiento == 1)
                {
                    set_datos();
                    string sql = " UPDATE Diario SET referencia ='"+referencia+"',fecha = '"+dateTimePicker1.Text+"' WHERE num_diario = "+Contabilidad.numero_diario;
                    Comunes.actuaDatos(sql);                    
                    for (int i = 0; i <= j ; i++)
                    {
                        mod = 1;
                        set_datos2(i);
                        decimal sa = get_saldo(codigo_cta);
                        string sql2 = "UPDATE Asiento SET cod_cuenta = "+codigo_cta+",";
                        if (debe1 != "")
                        {
                            sql2 += "debito =" + debe1 + ", credito = null,";
                            debe1 = debe1.Replace(".", ",");
                            h1 = 0;
                            if (de[i] != 0)
                            {
                                if ((de[i] - Convert.ToDecimal(debe1)) == 0)
                                {
                                    d1 = 0;
                                }
                                else
                                    if ((de[i] - Convert.ToDecimal(debe1)) > 0)
                                    {
                                        d1 = (de[i] - Convert.ToDecimal(debe1)) * -1;                                        
                                    }
                                    else
                                        if ((de[i] - Convert.ToDecimal(debe1)) < 0 )
                                        {
                                            d1 = (de[i] - Convert.ToDecimal(debe1)) * -1;
                                           
                                        }
                                
                            }else
                                if (de[i] == 0)
                                {
                                    d1 = 0;
                                }
                        }
                        else
                            if (haber1 != "")
                            {
                                sql2 += "debito = null, credito = " + haber1 + ",";
                                haber1 = haber1.Replace(".", ",");
                                d1 = 0;
                                if (ha[i] != 0)
                                {

                                    if ((ha[i] - Convert.ToDecimal(haber1)) == 0 )
                                    {
                                        h1 = 0;                                       
                                        
                                    }
                                    else
                                        if ((ha[i] - Convert.ToDecimal(haber1)) > 0)
                                        {
                                            h1 = -1*(ha[i] - Convert.ToDecimal(haber1));
                                            
                                        }
                                        else
                                            if ((ha[i] - Convert.ToDecimal(haber1)) < 0 )
                                            {
                                                h1 = (ha[i] - Convert.ToDecimal(haber1))*-1;                                                
                                                
                                            }
                                }
                                else
                                    if (ha[i] == 0)
                                    {
                                        h1 = 0;
                                        
                                    }

                               
                            }
                        sql2 += "coment = '"+comentario+"' WHERE num_diario = "+Contabilidad.numero_diario+" AND cod_asiento ="+codigo_asiento;
                        Comunes.actuaDatos(sql2);
                        decimal s = (d1 - h1) + sa;
                        saldocta = Convert.ToString(s);
                        saldocta = saldocta.Replace(",", ".");
                        string sqlsaldo1 = "UPDATE Cuentas SET saldo =" + saldocta + " WHERE cod_cuenta =" + codigo_cta;
                        Comunes.actuaDatos(sqlsaldo1);
                    }
                    for (int i = j+1; i <= this.dgv_asiento.Rows.Count - 1; i++)
                    {
                        mod = 0;
                        set_datos2(i);
                       decimal sa = get_saldo(codigo_cta);
                        string sql2 = "INSERT INTO Asiento (cod_cuenta,debito,credito,num_diario,coment) VALUES (";
                        sql2 += codigo_cta + ",";
                        if (debe1 != "")
                        {
                            sql2 += debe1 + ",null,";
                            d1 = Convert.ToDecimal(debe1);
                            h1 = 0;
                        }
                        else
                            if (haber1 != "")
                            {
                                sql2 += "null," + haber1 + ",";
                                d1 = 0;
                                h1 = Convert.ToDecimal(haber1);
                            }
                        sql2 += Contabilidad.numero_diario + ",'" + comentario + "')";

                        Comunes.IngresarDatos(sql2);
                        decimal s = (d1 - h1) + sa;
                        saldocta = Convert.ToString(s);
                        saldocta = saldocta.Replace(",", ".");
                        string sqlsaldo1 = "UPDATE Cuentas SET saldo =" + saldocta + " WHERE cod_cuenta =" + codigo_cta;
                        Comunes.actuaDatos(sqlsaldo1);
                    }
               
                }
            

        }

        void suma_debehaber()
        {
            if (dgv_asiento.CurrentCell != null)
            {
                sum_debe = 0;
                sum_haber = 0;
                for (int i = 0; i <= this.dgv_asiento.Rows.Count - 1; i++)
                {

                    if (Convert.ToString(dgv_asiento.Rows[i].Cells[1].Value) != "")
                    {
                        sum_debe += Convert.ToDecimal(dgv_asiento.Rows[i].Cells[1].Value);
                    }
                    else
                    {
                        sum_debe += 0;
                    }
                    if (Convert.ToString(dgv_asiento.Rows[i].Cells[2].Value) != "")
                    {
                        sum_haber += Convert.ToDecimal(dgv_asiento.Rows[i].Cells[2].Value);
                    }
                    else
                    {
                        sum_haber += 0;
                    }
                }
                txtdebe_tot.Text = Convert.ToString(sum_debe);
                txtcred_total.Text = Convert.ToString(sum_haber);
            }
            else
            {
                txtdebe_tot.Text = "0,00";
                txtcred_total.Text = "0,00";
            }
                diferent();
        }

        void set_button(int opc)
        {
            switch (opc)
            {
                case 1:
                    this.button2.Visible = true;
                    this.btn_modi.Visible = false;
                    this.btn_cancelar.Visible = false;
                    this.btn_elim.Visible = false;
                    break;
                case 2:
                    this.button2.Visible = false;
                    this.btn_modi.Visible = true;
                    this.btn_cancelar.Visible = true;
                    this.btn_elim.Visible = true;
                    break;
            }
        }

        void cargar_diario()
        {
            string sql = "SELECT * FROM Diario WHERE num_diario = " + Contabilidad.numero_diario;
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView2.AutoGenerateColumns = true;
                this.dataGridView2.DataSource = dt;
                this.dataGridView2.Show();
            }
        }
        void cargar_cuentas()
        {
            string sql = "SELECT * FROM Cuentas WHERE cod_cuenta = "+this.txtcod.Text;
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = true;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
            }
        }

        void cargar_asiento()
        {
            string sql = "SELECT * FROM Asiento WHERE num_diario = " + Contabilidad.numero_diario;
            DataTable dt = Comunes.ConsultaDatos(sql);
            if (dt != null)
            {
                this.dataGridView3.AutoGenerateColumns = true;
                this.dataGridView3.DataSource = dt;
                this.dataGridView3.Show();
            }
        }

        void diferent()
        {
            decimal debe = Convert.ToDecimal(txtdebe_tot.Text);
            decimal haber = Convert.ToDecimal(txtcred_total.Text);


            if (debe > haber)
            {
                dife = debe - haber;
            }
            else
                if (debe < haber)
                {
                    dife = haber - debe;
                }
                else
                    if (debe == haber)
                    {
                        dife = 0;
                    }
            lbldife.Text = decimal.Round(dife, 2).ToString();
        }

        void reset()
        {
            txtcod.Text = "";
            txtdescri.Text = "";
            txtcoment.Text = "";
            num_val.Value = 0;
            txtdebe.Text = "";
            txtcred.Text = "";
            radioButton1.Checked = true;
        }

        void agregar_datos()
        {
            if (txtcod.Text != "")
            {
                DataRow dr = dt_detalle.NewRow();
                dr["cod_cuenta"] = txtcod.Text;

                if(radioButton1.Checked == true)
                {
                    dr["debito"] = Convert.ToDecimal(num_val.Value);//this.txtdebe.Text;
                    dr["credito"] = System.DBNull.Value;
                }else

                    if(radioButton2.Checked == true)
                    {
                        dr["debito"] = System.DBNull.Value;
                        dr["credito"] = Convert.ToDecimal(num_val.Value);//this.txtdebe.Text;
                    }
                    dr["coment"] = txtcoment.Text;
                dt_detalle.Rows.Add(dr);
            }
        }

        void Configurar_tabla(int modo)
        {
            DataColumn dc0 = new DataColumn("cod_cuenta", System.Type.GetType("System.String"));
            DataColumn dc1 = new DataColumn("debito", System.Type.GetType("System.Decimal"));
            DataColumn dc2 = new DataColumn("credito", System.Type.GetType("System.Decimal"));
            DataColumn dc3 = new DataColumn("coment", System.Type.GetType("System.String"));
            dt_detalle.Columns.Add(dc0);
            dt_detalle.Columns.Add(dc1);
            dt_detalle.Columns.Add(dc2);
            dt_detalle.Columns.Add(dc3);
            if (modo == 1)
            {
                 string sql = "SELECT cod_cuenta,debito,credito,coment FROM Asiento WHERE num_diario = " + Contabilidad.numero_diario;
                 DataTable dt = Comunes.ConsultaDatos(sql);
                if (dt != null)
                {
                    dt_detalle = dt;
                }
            }
            this.dgv_asiento.DataSource = dt_detalle;
            this.dgv_asiento.AutoGenerateColumns = false;
            this.dgv_asiento.Columns["coment"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmbuscuenta frmbcta = new frmbuscuenta();
            if (frmbcta.ShowDialog() == DialogResult.Cancel)
            {
                txtcod.Text = cod_cta;
                txtdescri.Text = des_cta;
            }
        }

        private void frmAsiento_Load(object sender, EventArgs e)
        {
            
            modo();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (this.num_val.Value != 0)
            {
                agregar_datos();
                suma_debehaber();
                reset();
            }else
                MessageBox.Show("El valor tiene que ser mayor a 0", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
           /* if (radioButton1.Checked == true)
            {
                txtdebe.Enabled = true;
                txtcred.Enabled = false;
                
            }*/
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            /*if (radioButton2.Checked == true)
            {
                txtdebe.Enabled = false;
                txtcred.Enabled = true;
                
            }*/
        }

        private void dgv_asiento_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
        
        }

        private void txtcred_TextChanged(object sender, EventArgs e)
        {
            /*if (txtcred.Text != "")
            {
                radioButton1.Enabled = false;
            }
            else
                radioButton1.Enabled = true;*/
        }

        private void txtdebe_TextChanged(object sender, EventArgs e)
        {
            /*if (txtdebe.Text != "")
            {
                radioButton2.Enabled = false;
            }
            else
                radioButton2.Enabled = true;*/
        }

        private void txtdebe_tot_TextChanged(object sender, EventArgs e)
        {
            
            
        }

        private void dgv_asiento_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            set_button(2);
            int fila = this.dgv_asiento.CurrentCell.RowIndex;
            this.txtcod.Text = Convert.ToString(this.dgv_asiento.Rows[fila].Cells["cod_cuenta"].Value);
            this.txtcoment.Text = Convert.ToString(this.dgv_asiento.Rows[fila].Cells["coment"].Value);
            if (this.dgv_asiento.Rows[fila].Cells["debe"].Value != System.DBNull.Value)
            {
                this.num_val.Value = Convert.ToDecimal(this.dgv_asiento.Rows[fila].Cells["debe"].Value);
                this.radioButton1.Checked = true;
            }else
                if (this.dgv_asiento.Rows[fila].Cells["credito"].Value != System.DBNull.Value)
                {
                    this.num_val.Value = Convert.ToDecimal(this.dgv_asiento.Rows[fila].Cells["credito"].Value);
                    this.radioButton2.Checked = true;

                }
           
        }

        private void txtcod_TextChanged(object sender, EventArgs e)
        {
            cargar_cuentas();
            if (dataGridView1.CurrentCell != null)
            {
                int fila = dataGridView1.CurrentCell.RowIndex;
                txtdescri.Text = Convert.ToString(this.dataGridView1.Rows[fila].Cells["descripcion"].Value);
            }
            else
                txtdescri.Text = "";
        }

        private void btn_modi_Click(object sender, EventArgs e)
        {
            int fila = this.dgv_asiento.CurrentCell.RowIndex;   
            DataRow dr = dt_detalle.Rows[fila];
            dr["cod_cuenta"] = this.txtcod.Text;
            if (radioButton1.Checked == true)
            {
                if (Contabilidad.modo_asiento == 1)
                {
                    if (dgv_asiento.Rows[fila].Cells["debe"].Value != System.DBNull.Value)
                    {
                        de[fila] = Convert.ToDecimal(dgv_asiento.Rows[fila].Cells["debe"].Value);
                    }
                    else
                    {
                        de[fila] = 0;
                    }
                }
                dr["debito"] = Convert.ToDecimal(num_val.Value);//this.txtdebe.Text;
                dr["credito"] = System.DBNull.Value;
                
            }
            else

                if (radioButton2.Checked == true)
                {
                    if (Contabilidad.modo_asiento == 1)
                    {
                        if (dgv_asiento.Rows[fila].Cells["credito"].Value != System.DBNull.Value)
                        {
                            ha[fila] = Convert.ToDecimal(dgv_asiento.Rows[fila].Cells["credito"].Value);
                        }
                        else 
                        {
                            ha[fila] = 0;
                        }
                    }
                    dr["debito"] = System.DBNull.Value;
                    dr["credito"] = Convert.ToDecimal(num_val.Value);//this.txtdebe.Text;
                }
            dr["coment"] = txtcoment.Text;
            reset();
            set_button(1);
            suma_debehaber();
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            set_button(1);
            reset();
        }

        private void btn_elim_Click(object sender, EventArgs e)
        {
            if (Contabilidad.modo_asiento == 0)
            {
                int fila1 = this.dgv_asiento.CurrentCell.RowIndex;
                dt_detalle.Rows[fila1].Delete();
                set_button(1);
            }
            else
                if (Contabilidad.modo_asiento == 1)
                {
                    int fila2 = this.dgv_asiento.CurrentCell.RowIndex;

                    this.txtrefe.Text = Convert.ToString(fila2);
                    dt_detalle.Rows[fila2].Delete();
                    dt_detalle.AcceptChanges();
                    set_button(1);
                    j = j - 1;
                    string cod_asiento = Convert.ToString(this.dataGridView3.Rows[fila2].Cells["cod_asiento"].Value);
                    this.txtrefe.Text = cod_asiento;
                    string sql = "DELETE FROM Asiento WHERE cod_asiento  = " + cod_asiento;
                    Comunes.actuaDatos(sql);
                    cargar_asiento();
                }
            reset();
            suma_debehaber();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (this.dgv_asiento.CurrentCell != null && this.txtrefe.Text != ""&&Convert.ToDecimal(this.lbldife.Text) == 0)
            {
                guardar();
                this.Close();
            }else
                if(this.dgv_asiento.CurrentCell == null)
                    MessageBox.Show("No se ha ingresado ningún asiento", "Confimación", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                else
                    if(this.txtrefe.Text == "")
                        MessageBox.Show("Necesita ingresar una referencia", "Confimación", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    else
                        if(Convert.ToDecimal(this.lbldife.Text) != 0)
                            MessageBox.Show("el Débito y el Crédito deben ser igual", "Confimación", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);


        }
    }
}
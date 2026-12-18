using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Fact_System
{
    public partial class frmcta_set : Form
    {
        public static string cod_cuenta;
        public static string descripcion;
        public static string clasi_cuenta;
        public static string tipo_cuenta;
        public frmcta_set()
        {
            InitializeComponent();
        }


        void set_dating()
        {
            cod_cuenta = txtcod_cuenta.Text;
            descripcion = txtdescri.Text;
            if(rdactivo.Checked == true)
            {
                clasi_cuenta = " 'Activo' ";
            }else
                if (rdpasivo.Checked == true)
                {
                    clasi_cuenta = " 'Pasivo' ";
                }
                else
                    if (rdcapital.Checked == true)
                    {
                        clasi_cuenta = " 'Capital' ";
                    }
                    else
                        if (rdventas.Checked == true)
                        {
                            clasi_cuenta = " 'Ventas' ";
                        }
                        else
                            if (rdgastos.Checked == true)
                            {
                                clasi_cuenta = " 'Gastos' ";
                            }
            if (rddetalle.Checked == true)
            {
                tipo_cuenta = "Detalle";
            }
            else
                if (rdsub.Checked == true)
                {
                    tipo_cuenta = "De grupo";
                }
        }

        void set_datos()
        {
            txtcod_cuenta.Text = Contabilidad.codi_cuenta;
            txtdescri.Text= Contabilidad.descri_cuenta;
            if (Contabilidad.clas_cuenta == "Activo")
            {
                this.rdactivo.Checked = true;
            }else
                if (Contabilidad.clas_cuenta == "Pasivo")
            {
                this.rdpasivo.Checked = true;
            }
                else
                if (Contabilidad.clas_cuenta == "Capital")
                {
                    this.rdcapital.Checked = true;
                }
                else
                    if (Contabilidad.clas_cuenta == "Ventas")
                    {
                        this.rdventas.Checked = true;
                    }
                    else
                        if (Contabilidad.clas_cuenta == "Gastos")
                        {
                            this.rdgastos.Checked = true;
                        }
        if (Contabilidad.tip_cuenta == "Detalle")
        {
            this.rddetalle.Checked = true;
        }else
            if (Contabilidad.tip_cuenta == "De grupo")
            {
                this.rdsub.Checked = true;
            }
        }

        void reset()
        {
           cod_cuenta = "";
           descripcion = "";
           clasi_cuenta = "";
           tipo_cuenta = "";
           txtcod_cuenta.Text = "";
           txtdescri.Text = "";
           rdactivo.Checked = true;
           rddetalle.Checked = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (Contabilidad.modo_cuenta == 0)
            {
                set_dating();
                string sql = "INSERT INTO Cuentas (cod_cuenta,descripcion,clasi_cuenta,tipo_cuenta,estado,saldo) VALUES (";
                sql += cod_cuenta + ",'" + descripcion + "'," + clasi_cuenta + ",'" + tipo_cuenta + "','A',0)";
                string sql2 = "SELECT * FROM Cuentas WHERE cod_cuenta = " + txtcod_cuenta.Text;
               
                    if (this.txtcod_cuenta.Text != "" && this.txtdescri.Text != "")
                    {
                        if (FuncionesGlobales.validar_existencia(sql2) == true)
                        {
                            MessageBox.Show(" el codigo ya existe \n ingrese otro diferente");
                        }
                        else
                        {
                            decimal codigo_cnt;
                            codigo_cnt = Convert.ToDecimal(txtcod_cuenta.Text);
                            int opc;
                            if (rdactivo.Checked == true)
                                opc = 1;
                            else
                                if (rdpasivo.Checked == true)
                                    opc = 2;
                                else
                                    if (rdcapital.Checked == true)
                                        opc = 3;
                                    else
                                        if (rdventas.Checked == true)
                                            opc = 4;
                                        else
                                            opc = 5;

                            switch (opc)
                            {
                                case 1:
                                    if (codigo_cnt >= 10000 && codigo_cnt <= 19999 && rdactivo.Checked != true)
                                    {
                                        MessageBox.Show("Este código debe ser usado como cuenta de Activo");
                                    }
                                    else
                                        if (codigo_cnt < 10000 || codigo_cnt > 19999 && rdactivo.Checked == true)
                                        {
                                            MessageBox.Show("Este código no corresponde a las cuentas de Activo \n use códigos del 10000 al 19999");
                                        }
                                        else
                                        {
                                            Comunes.IngresarDatos(sql);
                                            MessageBox.Show("Nueva cuenta agregada", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                            reset();
                                        }

                                    break;
                                case 2:
                                    if (codigo_cnt >= 20000 && codigo_cnt <= 29999 && rdpasivo.Checked != true)
                                    {
                                        MessageBox.Show("Este código debe ser usado como cuenta de Pasivo");
                                    }
                                    else
                                        if (codigo_cnt < 20000 || codigo_cnt > 29999 && rdpasivo.Checked == true)
                                        {
                                            MessageBox.Show("Este código no corresponde a las cuentas de Pasivo \n use códigos del 20000 al 29999");
                                        }
                                        else
                                        {
                                            Comunes.IngresarDatos(sql);
                                            MessageBox.Show("Nueva cuenta agregada", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                            reset();
                                        }

                                    break;
                                case 3:
                                    if (codigo_cnt >= 30000 && codigo_cnt <= 39999 && rdcapital.Checked != true)
                                    {
                                        MessageBox.Show("Este código debe ser usado como cuenta de Capital");
                                    }
                                    else
                                        if (codigo_cnt < 30000 || codigo_cnt > 39999 && rdcapital.Checked == true)
                                        {
                                            MessageBox.Show("Este código no corresponde a las cuentas de Capital \n use códigos del 30000 al 39999");
                                        }
                                        else
                                        {
                                            Comunes.IngresarDatos(sql);
                                            MessageBox.Show("Nueva cuenta agregada", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                            reset();
                                        }

                                    break;
                                case 4:

                                    if (codigo_cnt >= 40000 && codigo_cnt <= 49999 && this.rdventas.Checked != true)
                                    {
                                        MessageBox.Show("Este código debe ser usado como cuenta de Ventas");
                                    }
                                    else
                                        if (codigo_cnt < 40000 || codigo_cnt > 49999 && rdventas.Checked == true)
                                        {
                                            MessageBox.Show("Este código no corresponde a las cuentas de Ventas \n use códigos del 40000 al 49999");
                                        }
                                        else
                                        {
                                            Comunes.IngresarDatos(sql);
                                            MessageBox.Show("Nueva cuenta agregada", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                            reset();
                                        }

                                    break;
                                case 5: if (codigo_cnt >= 50000 && codigo_cnt <= 69999 && this.rdgastos.Checked != true)
                                    {
                                        MessageBox.Show("Este código debe ser usado como cuenta de Gastos");
                                    }
                                    else
                                        if (codigo_cnt < 50000 || codigo_cnt > 69999 && rdgastos.Checked == true)
                                        {
                                            MessageBox.Show("Este código no corresponde a las cuentas de Gastos \n use códigos del 50000 al 69999");
                                        }
                                        else
                                        {
                                            Comunes.IngresarDatos(sql);
                                            MessageBox.Show("Nueva cuenta agregada", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                            reset();
                                        }
                                    break;
                            }
                        }
                                                  
                    }
                    else
                    {
                        if (txtcod_cuenta.Text == "")
                        {
                            MessageBox.Show("La cuenta debe tener un código");
                        }
                        else
                        {
                            MessageBox.Show("La descripción de la cuenta no puede estar en blanco"); 
                        }                            
                    }
                
            }else
                if (Contabilidad.modo_cuenta == 1)
                {
                     set_dating();
                     string sql = "UPDATE Cuentas SET cod_cuenta = " + cod_cuenta + ",descripcion = '" + descripcion + "',clasi_cuenta = " + clasi_cuenta + ",tipo_cuenta = '" + tipo_cuenta + "' WHERE cod_cuenta = " + Contabilidad.codi_cuenta ;
                     Comunes.actuaDatos(sql);
                    MessageBox.Show("La cuenta fue modificada correctamente", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    textBox1.Text = sql;
                }

        }

        private void frmcta_set_Load(object sender, EventArgs e)
        {
            if (Contabilidad.modo_cuenta == 0)
            {
 
            }
            else
            if (Contabilidad.modo_cuenta == 1)
            {
                label3.Text = "Modificar Cuenta";
                set_datos();
            }
        }
    }
}
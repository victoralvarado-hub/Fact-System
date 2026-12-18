using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace Fact_System
{
    public class FuncionesGlobales
    {
        public static void validar_solo_numeros(object obj, KeyPressEventArgs k)
        {
            TextBox txt = (TextBox)obj;
            char[] cadena = txt.Text.ToCharArray();
            if (!((k.KeyChar < 48 || k.KeyChar > 57) && k.KeyChar != 8 && k.KeyChar != 46))
            {
                int band = 0;
                for (int i = 0; i < cadena.Length; i++)
                {
                    if (cadena[i] == 46)
                        band = 1;
                }
                if ((band == 1 && k.KeyChar == 46))
                {
                    k.Handled = true;
                    return;
                }
                k.Handled = false;
            }
            else
            {
                k.Handled = true;
            }
        }
        public static bool validar_existencia(string sql)
        {
            bool existe = false;
            try
            {


                string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
                SqlConnection Conn = new SqlConnection(cadena);
                SqlCommand comando = new SqlCommand(sql, Conn);
                Conn.Open();
                SqlDataReader leerdb = comando.ExecuteReader();
                if (leerdb.Read() == true)
                {
                    existe = true;                    
                }
                else 
                {
                    existe = false;
                }
                return existe;
            }
            catch
            {
                MessageBox.Show("error ");
                return existe;
                
            }

 
        }

        public static string get_data(string sql,string campo)
        {
            string data="";
            string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection Conn = new SqlConnection(cadena);
            SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 0)
            {
                MessageBox.Show("no existen datos");
            }
            else
            {
                int index = dt.Rows.Count-1;
                DataRow dr = dt.Rows[index];
                data = dr[campo].ToString();
            }

            return data;
        }
            
    }
}

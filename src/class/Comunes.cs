using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Fact_System
{
   public class Comunes
    {
       public Comunes()
       { 
       }
       public static DataTable ConsultaDatos(string sql)
       {
           try
           {


               string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
               SqlConnection Conn = new SqlConnection(cadena);
               SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
               DataTable dt = new DataTable();
               da.Fill(dt);
               return dt;
           }
           catch
           {
               return null;
           }
       }
       public static void IngresarDatos(string sql)
       {


           string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
           SqlConnection Conn = new SqlConnection(cadena);  
           SqlCommand comando1 = new SqlCommand(sql, Conn);
           try
           {
               Conn.Open();
               comando1.ExecuteNonQuery();
               Conn.Close();
           }
           catch
           {
               Conn.Close();
               DialogResult reply = new DialogResult();
               reply = MessageBox.Show("error ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
           }
       }
       public static void actuaDatos(string sql)
       {


           string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
           SqlConnection Conn = new SqlConnection(cadena);  
           SqlCommand comando1 = new SqlCommand(sql, Conn);
           try
           {
               Conn.Open();
               comando1.ExecuteNonQuery();
               Conn.Close();
           }
           catch
           {
               Conn.Close();
               DialogResult reply = new DialogResult();
               reply = MessageBox.Show("error2 ", "Confimacion", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
           }
       }
       public static DataSet ConsultaDataSet(string sql)
       {
           try
           {


               string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
               SqlConnection Conn = new SqlConnection(cadena);  
               SqlDataAdapter da = new SqlDataAdapter(sql, Conn);
               DataSet ds = new DataSet();
               da.Fill(ds);
               return ds;
           }
           catch
           {
               return null;
           }
       }

    }
     
}

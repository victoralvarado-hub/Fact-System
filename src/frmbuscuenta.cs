using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Fact_System
{
    public partial class frmbuscuenta : Form
    {
        public frmbuscuenta()
        {
            InitializeComponent();
        }


        void cargar_cuenta()
        {
            DataTable dt = Comunes.ConsultaDatos("SELECT * FROM Cuentas WHERE estado = 'A' AND cod_cuenta LIKE '"+txtcod.Text+"%' AND clasi_cuenta LIKE '"+comboBox1.Text +"%' AND tipo_cuenta = 'Detalle'");
            if (dt != null)
            {
                this.dataGridView1.AutoGenerateColumns = false;
                this.dataGridView1.DataSource = dt;
                this.dataGridView1.Show();
            }
        }


        private void frmbuscuenta_Load(object sender, EventArgs e)
        {
            cargar_cuenta();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.dataGridView1.CurrentCell != null)
            {
                int fila = this.dataGridView1.CurrentCell.RowIndex;
                frmAsiento.cod_cta = Convert.ToString(dataGridView1.Rows[fila].Cells["cod_cuenta"].Value);
                frmAsiento.des_cta = Convert.ToString(dataGridView1.Rows[fila].Cells["descri_cuenta"].Value);
                if (Contabilidad.modo_cuenta == 4)
                {
                    Contabilidad.cuenta = Convert.ToString(dataGridView1.Rows[fila].Cells["cod_cuenta"].Value);
                    Contabilidad.descri_ct = Convert.ToString(dataGridView1.Rows[fila].Cells["descri_cuenta"].Value);
                }
            }
            this.Close();
        }

        private void txtcod_TextChanged(object sender, EventArgs e)
        {
            cargar_cuenta();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            cargar_cuenta();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (this.dataGridView1.CurrentCell != null)
            {
                int fila = this.dataGridView1.CurrentCell.RowIndex;
                frmAsiento.cod_cta = Convert.ToString(dataGridView1.Rows[fila].Cells["cod_cuenta"].Value);
                frmAsiento.des_cta = Convert.ToString(dataGridView1.Rows[fila].Cells["descri_cuenta"].Value);
                if (Contabilidad.modo_cuenta == 4)
                {
                    Contabilidad.cuenta = Convert.ToString(dataGridView1.Rows[fila].Cells["cod_cuenta"].Value);
                    Contabilidad.descri_ct = Convert.ToString(dataGridView1.Rows[fila].Cells["descri_cuenta"].Value);
                }
            }
            this.Close();
        }
        
    }
}
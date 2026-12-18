namespace Fact_System
{
    partial class frmcta_set
    {



        private System.ComponentModel.IContainer components = null;




        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code




        private void InitializeComponent()
        {
            this.lblcod_cuenta = new System.Windows.Forms.Label();
            this.txtcod_cuenta = new System.Windows.Forms.TextBox();
            this.lbl_descri = new System.Windows.Forms.Label();
            this.txtdescri = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdgastos = new System.Windows.Forms.RadioButton();
            this.rdventas = new System.Windows.Forms.RadioButton();
            this.rdcapital = new System.Windows.Forms.RadioButton();
            this.rdpasivo = new System.Windows.Forms.RadioButton();
            this.rdactivo = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdsub = new System.Windows.Forms.RadioButton();
            this.rddetalle = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();



            this.lblcod_cuenta.AutoSize = true;
            this.lblcod_cuenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcod_cuenta.Location = new System.Drawing.Point(3, 9);
            this.lblcod_cuenta.Name = "lblcod_cuenta";
            this.lblcod_cuenta.Size = new System.Drawing.Size(119, 16);
            this.lblcod_cuenta.TabIndex = 0;
            this.lblcod_cuenta.Text = "Codigo de Cuenta:";



            this.txtcod_cuenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcod_cuenta.Location = new System.Drawing.Point(6, 28);
            this.txtcod_cuenta.Name = "txtcod_cuenta";
            this.txtcod_cuenta.Size = new System.Drawing.Size(145, 22);
            this.txtcod_cuenta.TabIndex = 1;



            this.lbl_descri.AutoSize = true;
            this.lbl_descri.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_descri.Location = new System.Drawing.Point(189, 9);
            this.lbl_descri.Name = "lbl_descri";
            this.lbl_descri.Size = new System.Drawing.Size(147, 16);
            this.lbl_descri.TabIndex = 2;
            this.lbl_descri.Text = "Descripcion de Cuenta:";



            this.txtdescri.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdescri.Location = new System.Drawing.Point(192, 28);
            this.txtdescri.Name = "txtdescri";
            this.txtdescri.Size = new System.Drawing.Size(197, 22);
            this.txtdescri.TabIndex = 3;



            this.groupBox1.Controls.Add(this.rdgastos);
            this.groupBox1.Controls.Add(this.rdventas);
            this.groupBox1.Controls.Add(this.rdcapital);
            this.groupBox1.Controls.Add(this.rdpasivo);
            this.groupBox1.Controls.Add(this.rdactivo);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(6, 69);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(432, 55);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Clasificacion de la Cuenta:";



            this.rdgastos.AutoSize = true;
            this.rdgastos.Location = new System.Drawing.Point(341, 23);
            this.rdgastos.Name = "rdgastos";
            this.rdgastos.Size = new System.Drawing.Size(84, 20);
            this.rdgastos.TabIndex = 7;
            this.rdgastos.TabStop = true;
            this.rdgastos.Text = "Gastos(5)";
            this.rdgastos.UseVisualStyleBackColor = true;



            this.rdventas.AutoSize = true;
            this.rdventas.Location = new System.Drawing.Point(256, 23);
            this.rdventas.Name = "rdventas";
            this.rdventas.Size = new System.Drawing.Size(83, 20);
            this.rdventas.TabIndex = 6;
            this.rdventas.TabStop = true;
            this.rdventas.Text = "Ventas(4)";
            this.rdventas.UseVisualStyleBackColor = true;



            this.rdcapital.AutoSize = true;
            this.rdcapital.Location = new System.Drawing.Point(171, 23);
            this.rdcapital.Name = "rdcapital";
            this.rdcapital.Size = new System.Drawing.Size(83, 20);
            this.rdcapital.TabIndex = 5;
            this.rdcapital.TabStop = true;
            this.rdcapital.Text = "Capital(3)";
            this.rdcapital.UseVisualStyleBackColor = true;



            this.rdpasivo.AutoSize = true;
            this.rdpasivo.Location = new System.Drawing.Point(86, 23);
            this.rdpasivo.Name = "rdpasivo";
            this.rdpasivo.Size = new System.Drawing.Size(83, 20);
            this.rdpasivo.TabIndex = 5;
            this.rdpasivo.TabStop = true;
            this.rdpasivo.Text = "Pasivo(2)";
            this.rdpasivo.UseVisualStyleBackColor = true;



            this.rdactivo.AutoSize = true;
            this.rdactivo.Checked = true;
            this.rdactivo.Location = new System.Drawing.Point(6, 23);
            this.rdactivo.Name = "rdactivo";
            this.rdactivo.Size = new System.Drawing.Size(78, 20);
            this.rdactivo.TabIndex = 0;
            this.rdactivo.TabStop = true;
            this.rdactivo.Text = "Activo(1)";
            this.rdactivo.UseVisualStyleBackColor = true;



            this.groupBox2.Controls.Add(this.rdsub);
            this.groupBox2.Controls.Add(this.rddetalle);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(6, 136);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(432, 55);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tipo de Cuenta";



            this.rdsub.AutoSize = true;
            this.rdsub.Location = new System.Drawing.Point(159, 21);
            this.rdsub.Name = "rdsub";
            this.rdsub.Size = new System.Drawing.Size(158, 20);
            this.rdsub.TabIndex = 7;
            this.rdsub.TabStop = true;
            this.rdsub.Text = "Contiene Sub Cuentas";
            this.rdsub.UseVisualStyleBackColor = true;



            this.rddetalle.AutoSize = true;
            this.rddetalle.Checked = true;
            this.rddetalle.Location = new System.Drawing.Point(6, 23);
            this.rddetalle.Name = "rddetalle";
            this.rddetalle.Size = new System.Drawing.Size(133, 20);
            this.rddetalle.TabIndex = 0;
            this.rddetalle.TabStop = true;
            this.rddetalle.Text = "Cuenta de Detalle";
            this.rddetalle.UseVisualStyleBackColor = true;



            this.panel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(457, 32);
            this.panel1.TabIndex = 6;



            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(211, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Adicionar una Nueva Cuenta";



            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.lblcod_cuenta);
            this.panel2.Controls.Add(this.txtcod_cuenta);
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Controls.Add(this.lbl_descri);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.txtdescri);
            this.panel2.Location = new System.Drawing.Point(1, 38);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(447, 208);
            this.panel2.TabIndex = 7;



            this.panel3.BackColor = System.Drawing.Color.SteelBlue;
            this.panel3.Controls.Add(this.textBox1);
            this.panel3.Controls.Add(this.button2);
            this.panel3.Controls.Add(this.button1);
            this.panel3.Location = new System.Drawing.Point(0, 252);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(458, 38);
            this.panel3.TabIndex = 8;



            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(10, 6);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(145, 22);
            this.textBox1.TabIndex = 6;
            this.textBox1.Visible = false;



            this.button2.Location = new System.Drawing.Point(317, 5);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 1;
            this.button2.Text = "Salir";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);



            this.button1.Location = new System.Drawing.Point(221, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Aceptar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);



            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(454, 289);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "frmcta_set";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cuentas";
            this.Load += new System.EventHandler(this.frmcta_set_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblcod_cuenta;
        private System.Windows.Forms.TextBox txtcod_cuenta;
        private System.Windows.Forms.Label lbl_descri;
        private System.Windows.Forms.TextBox txtdescri;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdgastos;
        private System.Windows.Forms.RadioButton rdventas;
        private System.Windows.Forms.RadioButton rdcapital;
        private System.Windows.Forms.RadioButton rdpasivo;
        private System.Windows.Forms.RadioButton rdactivo;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdsub;
        private System.Windows.Forms.RadioButton rddetalle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
    }
}
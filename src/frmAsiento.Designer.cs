namespace Fact_System
{
    partial class frmAsiento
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAsiento));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblfecha = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.txtrefe = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lbldife = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtcred_total = new System.Windows.Forms.TextBox();
            this.txtdebe_tot = new System.Windows.Forms.TextBox();
            this.dgv_asiento = new System.Windows.Forms.DataGridView();
            this.cod_cuenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.coment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.debe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.credito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.txtcod = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtdescri = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.tbc_asiento = new System.Windows.Forms.TabControl();
            this.tbp_asiento = new System.Windows.Forms.TabPage();
            this.btn_elim = new System.Windows.Forms.Button();
            this.btn_cancelar = new System.Windows.Forms.Button();
            this.btn_modi = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.num_val = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.txtdebe = new System.Windows.Forms.TextBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.button2 = new System.Windows.Forms.Button();
            this.txtcoment = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtcred = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.button4 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_asiento)).BeginInit();
            this.tbc_asiento.SuspendLayout();
            this.tbp_asiento.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_val)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            this.SuspendLayout();



            this.panel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(0, -13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(668, 32);
            this.panel1.TabIndex = 7;



            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(173, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Adicionar un Nuevo Asiento";



            this.lblfecha.AutoSize = true;
            this.lblfecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfecha.Location = new System.Drawing.Point(12, 27);
            this.lblfecha.Name = "lblfecha";
            this.lblfecha.Size = new System.Drawing.Size(49, 16);
            this.lblfecha.TabIndex = 8;
            this.lblfecha.Text = "Fecha:";



            this.dateTimePicker1.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(63, 25);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(85, 20);
            this.dateTimePicker1.TabIndex = 9;



            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(154, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Referencia:";



            this.txtrefe.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtrefe.Location = new System.Drawing.Point(238, 24);
            this.txtrefe.Name = "txtrefe";
            this.txtrefe.Size = new System.Drawing.Size(376, 22);
            this.txtrefe.TabIndex = 11;



            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.lbldife);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtcred_total);
            this.groupBox1.Controls.Add(this.txtdebe_tot);
            this.groupBox1.Controls.Add(this.dgv_asiento);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(15, 48);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(632, 254);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Asiento";



            this.textBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.Location = new System.Drawing.Point(223, 200);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(64, 22);
            this.textBox3.TabIndex = 29;
            this.textBox3.Visible = false;



            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(152, 200);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(64, 22);
            this.textBox2.TabIndex = 28;
            this.textBox2.Visible = false;



            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(78, 200);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(64, 22);
            this.textBox1.TabIndex = 27;
            this.textBox1.Visible = false;



            this.lbldife.Location = new System.Drawing.Point(532, 225);
            this.lbldife.Name = "lbldife";
            this.lbldife.Size = new System.Drawing.Size(63, 21);
            this.lbldife.TabIndex = 26;
            this.lbldife.Text = "0,00";
            this.lbldife.TextAlign = System.Drawing.ContentAlignment.MiddleRight;



            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(460, 227);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 16);
            this.label6.TabIndex = 25;
            this.label6.Text = "Diferencia:";



            this.txtcred_total.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtcred_total.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcred_total.Location = new System.Drawing.Point(491, 200);
            this.txtcred_total.Name = "txtcred_total";
            this.txtcred_total.ReadOnly = true;
            this.txtcred_total.Size = new System.Drawing.Size(104, 22);
            this.txtcred_total.TabIndex = 24;
            this.txtcred_total.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;



            this.txtdebe_tot.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtdebe_tot.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdebe_tot.Location = new System.Drawing.Point(381, 200);
            this.txtdebe_tot.Name = "txtdebe_tot";
            this.txtdebe_tot.ReadOnly = true;
            this.txtdebe_tot.Size = new System.Drawing.Size(104, 22);
            this.txtdebe_tot.TabIndex = 23;
            this.txtdebe_tot.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtdebe_tot.TextChanged += new System.EventHandler(this.txtdebe_tot_TextChanged);



            this.dgv_asiento.AllowUserToAddRows = false;
            this.dgv_asiento.AllowUserToDeleteRows = false;
            this.dgv_asiento.AllowUserToResizeColumns = false;
            this.dgv_asiento.AllowUserToResizeRows = false;
            this.dgv_asiento.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cod_cuenta,
            this.coment,
            this.debe,
            this.credito});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_asiento.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_asiento.Location = new System.Drawing.Point(36, 23);
            this.dgv_asiento.Name = "dgv_asiento";
            this.dgv_asiento.ReadOnly = true;
            this.dgv_asiento.RowHeadersWidth = 4;
            this.dgv_asiento.Size = new System.Drawing.Size(558, 171);
            this.dgv_asiento.TabIndex = 0;
            this.dgv_asiento.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgv_asiento_RowsAdded);
            this.dgv_asiento.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_asiento_CellClick);



            this.cod_cuenta.DataPropertyName = "cod_cuenta";
            this.cod_cuenta.HeaderText = "Código Cta. ";
            this.cod_cuenta.Name = "cod_cuenta";
            this.cod_cuenta.ReadOnly = true;



            this.coment.DataPropertyName = "coment";
            this.coment.HeaderText = "Comentario";
            this.coment.Name = "coment";
            this.coment.ReadOnly = true;
            this.coment.Width = 230;



            this.debe.DataPropertyName = "debito";
            this.debe.HeaderText = "Débitos";
            this.debe.Name = "debe";
            this.debe.ReadOnly = true;
            this.debe.Width = 110;



            this.credito.DataPropertyName = "credito";
            this.credito.HeaderText = "Créditos";
            this.credito.Name = "credito";
            this.credito.ReadOnly = true;
            this.credito.Width = 110;



            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Cod. Cuenta:";
            this.label2.Click += new System.EventHandler(this.label2_Click);



            this.txtcod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcod.Location = new System.Drawing.Point(94, 9);
            this.txtcod.Name = "txtcod";
            this.txtcod.Size = new System.Drawing.Size(169, 22);
            this.txtcod.TabIndex = 14;
            this.txtcod.TextChanged += new System.EventHandler(this.txtcod_TextChanged);



            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(39, 52);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 16);
            this.label4.TabIndex = 15;
            this.label4.Text = "Cuenta:";



            this.txtdescri.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdescri.Location = new System.Drawing.Point(94, 49);
            this.txtdescri.Name = "txtdescri";
            this.txtdescri.ReadOnly = true;
            this.txtdescri.Size = new System.Drawing.Size(250, 22);
            this.txtdescri.TabIndex = 16;



            this.button1.Location = new System.Drawing.Point(269, 8);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 17;
            this.button1.Text = "Buscar Cta.";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);



            this.tbc_asiento.Controls.Add(this.tbp_asiento);
            this.tbc_asiento.Location = new System.Drawing.Point(15, 307);
            this.tbc_asiento.Name = "tbc_asiento";
            this.tbc_asiento.SelectedIndex = 0;
            this.tbc_asiento.Size = new System.Drawing.Size(633, 162);
            this.tbc_asiento.TabIndex = 14;



            this.tbp_asiento.Controls.Add(this.btn_elim);
            this.tbp_asiento.Controls.Add(this.btn_cancelar);
            this.tbp_asiento.Controls.Add(this.btn_modi);
            this.tbp_asiento.Controls.Add(this.groupBox2);
            this.tbp_asiento.Controls.Add(this.button2);
            this.tbp_asiento.Controls.Add(this.txtcoment);
            this.tbp_asiento.Controls.Add(this.label5);
            this.tbp_asiento.Controls.Add(this.button1);
            this.tbp_asiento.Controls.Add(this.txtdescri);
            this.tbp_asiento.Controls.Add(this.txtcod);
            this.tbp_asiento.Controls.Add(this.label4);
            this.tbp_asiento.Controls.Add(this.label2);
            this.tbp_asiento.Location = new System.Drawing.Point(4, 22);
            this.tbp_asiento.Name = "tbp_asiento";
            this.tbp_asiento.Padding = new System.Windows.Forms.Padding(3);
            this.tbp_asiento.Size = new System.Drawing.Size(625, 136);
            this.tbp_asiento.TabIndex = 1;
            this.tbp_asiento.Text = "Detalles de Asiento";
            this.tbp_asiento.UseVisualStyleBackColor = true;



            this.btn_elim.Location = new System.Drawing.Point(443, 84);
            this.btn_elim.Name = "btn_elim";
            this.btn_elim.Size = new System.Drawing.Size(75, 23);
            this.btn_elim.TabIndex = 27;
            this.btn_elim.Text = "Eliminar";
            this.btn_elim.UseVisualStyleBackColor = true;
            this.btn_elim.Visible = false;
            this.btn_elim.Click += new System.EventHandler(this.btn_elim_Click);



            this.btn_cancelar.Location = new System.Drawing.Point(524, 84);
            this.btn_cancelar.Name = "btn_cancelar";
            this.btn_cancelar.Size = new System.Drawing.Size(75, 23);
            this.btn_cancelar.TabIndex = 26;
            this.btn_cancelar.Text = "Cancelar";
            this.btn_cancelar.UseVisualStyleBackColor = true;
            this.btn_cancelar.Visible = false;
            this.btn_cancelar.Click += new System.EventHandler(this.btn_cancelar_Click);



            this.btn_modi.Location = new System.Drawing.Point(362, 84);
            this.btn_modi.Name = "btn_modi";
            this.btn_modi.Size = new System.Drawing.Size(75, 23);
            this.btn_modi.TabIndex = 25;
            this.btn_modi.Text = "Modificar";
            this.btn_modi.UseVisualStyleBackColor = true;
            this.btn_modi.Visible = false;
            this.btn_modi.Click += new System.EventHandler(this.btn_modi_Click);



            this.groupBox2.Controls.Add(this.num_val);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtdebe);
            this.groupBox2.Controls.Add(this.radioButton1);
            this.groupBox2.Controls.Add(this.radioButton2);
            this.groupBox2.Location = new System.Drawing.Point(360, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(239, 72);
            this.groupBox2.TabIndex = 23;
            this.groupBox2.TabStop = false;



            this.num_val.DecimalPlaces = 2;
            this.num_val.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.num_val.Location = new System.Drawing.Point(100, 14);
            this.num_val.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.num_val.Name = "num_val";
            this.num_val.Size = new System.Drawing.Size(91, 22);
            this.num_val.TabIndex = 25;
            this.num_val.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;



            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(49, 16);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 16);
            this.label7.TabIndex = 24;
            this.label7.Text = "Valor:";



            this.txtdebe.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdebe.Location = new System.Drawing.Point(100, 13);
            this.txtdebe.Name = "txtdebe";
            this.txtdebe.Size = new System.Drawing.Size(91, 22);
            this.txtdebe.TabIndex = 22;
            this.txtdebe.Visible = false;
            this.txtdebe.TextChanged += new System.EventHandler(this.txtdebe_TextChanged);



            this.radioButton1.AutoSize = true;
            this.radioButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton1.Location = new System.Drawing.Point(50, 43);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(66, 20);
            this.radioButton1.TabIndex = 20;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Débito";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);



            this.radioButton2.AutoSize = true;
            this.radioButton2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton2.Location = new System.Drawing.Point(122, 43);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(69, 20);
            this.radioButton2.TabIndex = 21;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Crédito";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);



            this.button2.Location = new System.Drawing.Point(524, 84);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 24;
            this.button2.Text = "Agregar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);



            this.txtcoment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcoment.Location = new System.Drawing.Point(92, 84);
            this.txtcoment.Name = "txtcoment";
            this.txtcoment.Size = new System.Drawing.Size(252, 22);
            this.txtcoment.TabIndex = 19;



            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 87);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 16);
            this.label5.TabIndex = 18;
            this.label5.Text = "Comentario:";



            this.txtcred.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcred.Location = new System.Drawing.Point(229, 487);
            this.txtcred.Name = "txtcred";
            this.txtcred.Size = new System.Drawing.Size(104, 22);
            this.txtcred.TabIndex = 23;
            this.txtcred.Visible = false;
            this.txtcred.TextChanged += new System.EventHandler(this.txtcred_TextChanged);



            this.panel3.BackColor = System.Drawing.Color.SteelBlue;
            this.panel3.Controls.Add(this.button3);
            this.panel3.Controls.Add(this.button4);
            this.panel3.Location = new System.Drawing.Point(0, 471);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(668, 70);
            this.panel3.TabIndex = 15;



            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button3.ImageIndex = 1;
            this.button3.ImageList = this.imageList1;
            this.button3.Location = new System.Drawing.Point(585, 8);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(59, 55);
            this.button3.TabIndex = 1;
            this.button3.Text = "Salir";
            this.button3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);



            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Disquette.png");
            this.imageList1.Images.SetKeyName(1, "Warning.png");



            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button4.ImageIndex = 0;
            this.button4.ImageList = this.imageList1;
            this.button4.Location = new System.Drawing.Point(506, 8);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(59, 55);
            this.button4.TabIndex = 0;
            this.button4.Text = "Grabar";
            this.button4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);



            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(681, 48);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(118, 150);
            this.dataGridView1.TabIndex = 16;



            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(681, 210);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(240, 150);
            this.dataGridView2.TabIndex = 24;



            this.dataGridView3.AllowUserToAddRows = false;
            this.dataGridView3.AllowUserToDeleteRows = false;
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Location = new System.Drawing.Point(681, 378);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.Size = new System.Drawing.Size(240, 149);
            this.dataGridView3.TabIndex = 25;



            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(658, 539);
            this.Controls.Add(this.dataGridView3);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.tbc_asiento);
            this.Controls.Add(this.txtrefe);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.lblfecha);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtcred);
            this.MaximizeBox = false;
            this.Name = "frmAsiento";
            this.Text = "Asientos";
            this.Load += new System.EventHandler(this.frmAsiento_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_asiento)).EndInit();
            this.tbc_asiento.ResumeLayout(false);
            this.tbp_asiento.ResumeLayout(false);
            this.tbp_asiento.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_val)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblfecha;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtrefe;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgv_asiento;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtcod;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtdescri;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TabControl tbc_asiento;
        private System.Windows.Forms.TabPage tbp_asiento;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtcoment;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtcred;
        private System.Windows.Forms.TextBox txtdebe;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtcred_total;
        private System.Windows.Forms.TextBox txtdebe_tot;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridViewTextBoxColumn cod_cuenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn coment;
        private System.Windows.Forms.DataGridViewTextBoxColumn debe;
        private System.Windows.Forms.DataGridViewTextBoxColumn credito;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown num_val;
        private System.Windows.Forms.Label lbldife;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_cancelar;
        private System.Windows.Forms.Button btn_modi;
        private System.Windows.Forms.Button btn_elim;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
    }
}
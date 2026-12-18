namespace Fact_System
{
    partial class Contabilidad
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Contabilidad));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tb_planc = new System.Windows.Forms.TabPage();
            this.dgvcta = new System.Windows.Forms.DataGridView();
            this.cod_cuenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.saldo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tipo_cuenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clasi_cuenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_elim = new System.Windows.Forms.Button();
            this.imageList2 = new System.Windows.Forms.ImageList(this.components);
            this.btn_lista = new System.Windows.Forms.Button();
            this.btn_modi = new System.Windows.Forms.Button();
            this.btn_agregar = new System.Windows.Forms.Button();
            this.tb_reportes = new System.Windows.Forms.TabPage();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_estado = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.button6 = new System.Windows.Forms.Button();
            this.tb_libromay = new System.Windows.Forms.TabPage();
            this.btn_rportmayor = new System.Windows.Forms.Button();
            this.btnfech = new System.Windows.Forms.Button();
            this.btnmod = new System.Windows.Forms.Button();
            this.dgvmayor = new System.Windows.Forms.DataGridView();
            this.num_dia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fech = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.refe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deb = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtdes = new System.Windows.Forms.TextBox();
            this.txtcta = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tb_librodiario = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.dgv_diario = new System.Windows.Forms.DataGridView();
            this.num_diario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cod_cuenta1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descri_cuenta1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.debito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.credito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.coment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tb_conta = new System.Windows.Forms.TabControl();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tb_planc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcta)).BeginInit();
            this.tb_reportes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tb_libromay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmayor)).BeginInit();
            this.tb_librodiario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_diario)).BeginInit();
            this.tb_conta.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();



            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(588, 117);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(240, 150);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.Visible = false;



            this.tb_planc.Controls.Add(this.dgvcta);
            this.tb_planc.Controls.Add(this.btn_elim);
            this.tb_planc.Controls.Add(this.btn_lista);
            this.tb_planc.Controls.Add(this.btn_modi);
            this.tb_planc.Controls.Add(this.btn_agregar);
            this.tb_planc.Location = new System.Drawing.Point(4, 27);
            this.tb_planc.Name = "tb_planc";
            this.tb_planc.Padding = new System.Windows.Forms.Padding(3);
            this.tb_planc.Size = new System.Drawing.Size(551, 441);
            this.tb_planc.TabIndex = 4;
            this.tb_planc.Text = "Plan (Catalogo) de cuentas";
            this.tb_planc.UseVisualStyleBackColor = true;



            this.dgvcta.AllowUserToAddRows = false;
            this.dgvcta.AllowUserToDeleteRows = false;
            this.dgvcta.AllowUserToResizeColumns = false;
            this.dgvcta.AllowUserToResizeRows = false;
            this.dgvcta.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cod_cuenta,
            this.descripcion,
            this.saldo,
            this.tipo_cuenta,
            this.clasi_cuenta});
            this.dgvcta.Location = new System.Drawing.Point(29, 19);
            this.dgvcta.Name = "dgvcta";
            this.dgvcta.RowHeadersWidth = 5;
            this.dgvcta.Size = new System.Drawing.Size(455, 276);
            this.dgvcta.TabIndex = 4;



            this.cod_cuenta.DataPropertyName = "cod_cuenta";
            this.cod_cuenta.HeaderText = "Codigo Cta.";
            this.cod_cuenta.Name = "cod_cuenta";



            this.descripcion.DataPropertyName = "descripcion";
            this.descripcion.HeaderText = "Descripcion";
            this.descripcion.Name = "descripcion";
            this.descripcion.Width = 177;



            this.saldo.DataPropertyName = "saldo";
            this.saldo.HeaderText = "Saldo";
            this.saldo.Name = "saldo";
            this.saldo.Visible = false;



            this.tipo_cuenta.DataPropertyName = "tipo_cuenta";
            this.tipo_cuenta.HeaderText = "Tipo Cta.";
            this.tipo_cuenta.Name = "tipo_cuenta";
            this.tipo_cuenta.Width = 70;



            this.clasi_cuenta.DataPropertyName = "clasi_cuenta";
            this.clasi_cuenta.HeaderText = "Clasificacion";
            this.clasi_cuenta.Name = "clasi_cuenta";



            this.btn_elim.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_elim.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_elim.ImageIndex = 4;
            this.btn_elim.ImageList = this.imageList2;
            this.btn_elim.Location = new System.Drawing.Point(274, 314);
            this.btn_elim.Name = "btn_elim";
            this.btn_elim.Size = new System.Drawing.Size(104, 74);
            this.btn_elim.TabIndex = 3;
            this.btn_elim.Text = "Eliminar";
            this.btn_elim.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_elim.UseVisualStyleBackColor = true;
            this.btn_elim.Click += new System.EventHandler(this.btn_elim_Click);



            this.imageList2.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList2.ImageStream")));
            this.imageList2.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList2.Images.SetKeyName(0, "Arreter.png");
            this.imageList2.Images.SetKeyName(1, "DossierDownload.png");
            this.imageList2.Images.SetKeyName(2, "Coller.png");
            this.imageList2.Images.SetKeyName(3, "Desktop.png");
            this.imageList2.Images.SetKeyName(4, "Trash_full.png");
            this.imageList2.Images.SetKeyName(5, "434px-Icono_de_esbozo.svg.png");
            this.imageList2.Images.SetKeyName(6, "My Downloads02.png");
            this.imageList2.Images.SetKeyName(7, "ist2_9045212-calendar-icon.jpg");
            this.imageList2.Images.SetKeyName(8, "ical.jpg");
            this.imageList2.Images.SetKeyName(9, "ical.png");



            this.btn_lista.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_lista.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_lista.ImageIndex = 2;
            this.btn_lista.ImageList = this.imageList2;
            this.btn_lista.Location = new System.Drawing.Point(402, 314);
            this.btn_lista.Name = "btn_lista";
            this.btn_lista.Size = new System.Drawing.Size(104, 74);
            this.btn_lista.TabIndex = 2;
            this.btn_lista.Text = "Lista de Ctas.";
            this.btn_lista.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_lista.UseVisualStyleBackColor = true;
            this.btn_lista.Click += new System.EventHandler(this.btn_lista_Click);



            this.btn_modi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_modi.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_modi.ImageIndex = 6;
            this.btn_modi.ImageList = this.imageList2;
            this.btn_modi.Location = new System.Drawing.Point(146, 314);
            this.btn_modi.Name = "btn_modi";
            this.btn_modi.Size = new System.Drawing.Size(104, 74);
            this.btn_modi.TabIndex = 1;
            this.btn_modi.Text = "Modificar Cuenta";
            this.btn_modi.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_modi.UseVisualStyleBackColor = true;
            this.btn_modi.Click += new System.EventHandler(this.btn_modi_Click);



            this.btn_agregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_agregar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_agregar.ImageIndex = 1;
            this.btn_agregar.ImageList = this.imageList2;
            this.btn_agregar.Location = new System.Drawing.Point(18, 314);
            this.btn_agregar.Name = "btn_agregar";
            this.btn_agregar.Size = new System.Drawing.Size(104, 74);
            this.btn_agregar.TabIndex = 0;
            this.btn_agregar.Text = "Adicionar Cuenta";
            this.btn_agregar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_agregar.UseVisualStyleBackColor = true;
            this.btn_agregar.Click += new System.EventHandler(this.btn_agregar_Click);



            this.tb_reportes.Controls.Add(this.pictureBox2);
            this.tb_reportes.Controls.Add(this.pictureBox1);
            this.tb_reportes.Controls.Add(this.btn_estado);
            this.tb_reportes.Controls.Add(this.button6);
            this.tb_reportes.Location = new System.Drawing.Point(4, 27);
            this.tb_reportes.Name = "tb_reportes";
            this.tb_reportes.Padding = new System.Windows.Forms.Padding(3);
            this.tb_reportes.Size = new System.Drawing.Size(551, 441);
            this.tb_reportes.TabIndex = 3;
            this.tb_reportes.Text = "Reportes Contables";
            this.tb_reportes.UseVisualStyleBackColor = true;



            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.Image = global::Fact_System.Properties.Resources.certificado;
            this.pictureBox2.Location = new System.Drawing.Point(283, 242);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(231, 182);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;



            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::Fact_System.Properties.Resources.estado_de_resultados;
            this.pictureBox1.Location = new System.Drawing.Point(44, 22);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(228, 184);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;



            this.btn_estado.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_estado.ImageIndex = 1;
            this.btn_estado.ImageList = this.imageList1;
            this.btn_estado.Location = new System.Drawing.Point(96, 273);
            this.btn_estado.Name = "btn_estado";
            this.btn_estado.Size = new System.Drawing.Size(136, 139);
            this.btn_estado.TabIndex = 1;
            this.btn_estado.Text = "Estado de Resultado";
            this.btn_estado.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_estado.UseVisualStyleBackColor = true;
            this.btn_estado.Click += new System.EventHandler(this.btn_estado_Click);



            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "imag15.jpg");
            this.imageList1.Images.SetKeyName(1, "Canal_22_EdoRes2007.GIF");



            this.button6.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button6.ImageIndex = 0;
            this.button6.ImageList = this.imageList1;
            this.button6.Location = new System.Drawing.Point(331, 49);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(136, 132);
            this.button6.TabIndex = 0;
            this.button6.Text = "Balance General";
            this.button6.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);



            this.tb_libromay.Controls.Add(this.btn_rportmayor);
            this.tb_libromay.Controls.Add(this.btnfech);
            this.tb_libromay.Controls.Add(this.btnmod);
            this.tb_libromay.Controls.Add(this.dgvmayor);
            this.tb_libromay.Controls.Add(this.txtdes);
            this.tb_libromay.Controls.Add(this.txtcta);
            this.tb_libromay.Controls.Add(this.label2);
            this.tb_libromay.Controls.Add(this.button5);
            this.tb_libromay.Controls.Add(this.label1);
            this.tb_libromay.Location = new System.Drawing.Point(4, 27);
            this.tb_libromay.Name = "tb_libromay";
            this.tb_libromay.Padding = new System.Windows.Forms.Padding(3);
            this.tb_libromay.Size = new System.Drawing.Size(693, 488);
            this.tb_libromay.TabIndex = 2;
            this.tb_libromay.Text = "Libro Mayor";
            this.tb_libromay.UseVisualStyleBackColor = true;



            this.btn_rportmayor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_rportmayor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_rportmayor.ImageIndex = 2;
            this.btn_rportmayor.ImageList = this.imageList2;
            this.btn_rportmayor.Location = new System.Drawing.Point(357, 347);
            this.btn_rportmayor.Name = "btn_rportmayor";
            this.btn_rportmayor.Size = new System.Drawing.Size(104, 76);
            this.btn_rportmayor.TabIndex = 11;
            this.btn_rportmayor.Text = "Reporte";
            this.btn_rportmayor.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_rportmayor.UseVisualStyleBackColor = true;
            this.btn_rportmayor.Click += new System.EventHandler(this.btn_rportmayor_Click);



            this.btnfech.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnfech.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnfech.ImageIndex = 9;
            this.btnfech.ImageList = this.imageList2;
            this.btnfech.Location = new System.Drawing.Point(225, 347);
            this.btnfech.Name = "btnfech";
            this.btnfech.Size = new System.Drawing.Size(104, 76);
            this.btnfech.TabIndex = 9;
            this.btnfech.Text = "Por Fechas";
            this.btnfech.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnfech.UseVisualStyleBackColor = true;
            this.btnfech.Click += new System.EventHandler(this.btnfech_Click);



            this.btnmod.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmod.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnmod.ImageIndex = 6;
            this.btnmod.ImageList = this.imageList2;
            this.btnmod.Location = new System.Drawing.Point(93, 347);
            this.btnmod.Name = "btnmod";
            this.btnmod.Size = new System.Drawing.Size(104, 76);
            this.btnmod.TabIndex = 8;
            this.btnmod.Text = "Modificar Asiento";
            this.btnmod.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnmod.UseVisualStyleBackColor = true;
            this.btnmod.Click += new System.EventHandler(this.btnmod_Click);



            this.dgvmayor.AllowUserToAddRows = false;
            this.dgvmayor.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvmayor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvmayor.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.num_dia,
            this.fech,
            this.refe,
            this.deb,
            this.cre});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvmayor.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvmayor.Location = new System.Drawing.Point(13, 85);
            this.dgvmayor.Name = "dgvmayor";
            this.dgvmayor.ReadOnly = true;
            this.dgvmayor.RowHeadersWidth = 4;
            this.dgvmayor.Size = new System.Drawing.Size(527, 256);
            this.dgvmayor.TabIndex = 5;



            this.num_dia.DataPropertyName = "num_diario";
            this.num_dia.HeaderText = "Nro. Diario";
            this.num_dia.Name = "num_dia";
            this.num_dia.ReadOnly = true;
            this.num_dia.Width = 80;



            this.fech.DataPropertyName = "fecha";
            this.fech.HeaderText = "Fecha";
            this.fech.Name = "fech";
            this.fech.ReadOnly = true;
            this.fech.Width = 90;



            this.refe.DataPropertyName = "referencia";
            this.refe.HeaderText = "Referencia";
            this.refe.Name = "refe";
            this.refe.ReadOnly = true;
            this.refe.Width = 170;



            this.deb.DataPropertyName = "debito";
            this.deb.HeaderText = "Débitos";
            this.deb.Name = "deb";
            this.deb.ReadOnly = true;
            this.deb.Width = 90;



            this.cre.DataPropertyName = "credito";
            this.cre.HeaderText = "Créditos";
            this.cre.Name = "cre";
            this.cre.ReadOnly = true;
            this.cre.Width = 90;



            this.txtdes.BackColor = System.Drawing.Color.AliceBlue;
            this.txtdes.Location = new System.Drawing.Point(154, 43);
            this.txtdes.Name = "txtdes";
            this.txtdes.ReadOnly = true;
            this.txtdes.Size = new System.Drawing.Size(303, 24);
            this.txtdes.TabIndex = 4;



            this.txtcta.BackColor = System.Drawing.Color.AliceBlue;
            this.txtcta.Location = new System.Drawing.Point(154, 7);
            this.txtcta.Name = "txtcta";
            this.txtcta.Size = new System.Drawing.Size(129, 24);
            this.txtcta.TabIndex = 1;
            this.txtcta.TextChanged += new System.EventHandler(this.txtcta_TextChanged);



            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Descripción de Cta.";



            this.button5.Location = new System.Drawing.Point(289, 8);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 23);
            this.button5.TabIndex = 2;
            this.button5.Text = "buscar";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);



            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cuenta Contable:";



            this.tb_librodiario.Controls.Add(this.panel1);
            this.tb_librodiario.Controls.Add(this.panel2);
            this.tb_librodiario.Location = new System.Drawing.Point(4, 27);
            this.tb_librodiario.Name = "tb_librodiario";
            this.tb_librodiario.Padding = new System.Windows.Forms.Padding(3);
            this.tb_librodiario.Size = new System.Drawing.Size(693, 488);
            this.tb_librodiario.TabIndex = 1;
            this.tb_librodiario.Text = "Libro Diario";
            this.tb_librodiario.UseVisualStyleBackColor = true;



            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.ImageIndex = 4;
            this.button1.ImageList = this.imageList2;
            this.button1.Location = new System.Drawing.Point(259, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(104, 77);
            this.button1.TabIndex = 7;
            this.button1.Text = "Eliminar Asiento";
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);



            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button2.ImageIndex = 2;
            this.button2.ImageList = this.imageList2;
            this.button2.Location = new System.Drawing.Point(387, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(104, 77);
            this.button2.TabIndex = 6;
            this.button2.Text = "Reporte";
            this.button2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);



            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button3.ImageIndex = 6;
            this.button3.ImageList = this.imageList2;
            this.button3.Location = new System.Drawing.Point(131, 3);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(104, 77);
            this.button3.TabIndex = 5;
            this.button3.Text = "Modificar Asiento";
            this.button3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);



            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button4.ImageIndex = 1;
            this.button4.ImageList = this.imageList2;
            this.button4.Location = new System.Drawing.Point(3, 3);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(104, 77);
            this.button4.TabIndex = 4;
            this.button4.Text = "Crear Asiento";
            this.button4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);



            this.dgv_diario.AllowUserToAddRows = false;
            this.dgv_diario.AllowUserToDeleteRows = false;
            this.dgv_diario.AllowUserToResizeColumns = false;
            this.dgv_diario.AllowUserToResizeRows = false;
            this.dgv_diario.ColumnHeadersHeight = 30;
            this.dgv_diario.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.num_diario,
            this.fecha,
            this.cod_cuenta1,
            this.descri_cuenta1,
            this.debito,
            this.credito,
            this.coment});
            this.dgv_diario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_diario.Location = new System.Drawing.Point(0, 0);
            this.dgv_diario.Name = "dgv_diario";
            this.dgv_diario.RowHeadersWidth = 4;
            this.dgv_diario.Size = new System.Drawing.Size(687, 395);
            this.dgv_diario.TabIndex = 0;



            this.num_diario.DataPropertyName = "num_diario";
            this.num_diario.HeaderText = "Nº Diario";
            this.num_diario.Name = "num_diario";
            this.num_diario.Width = 80;



            this.fecha.DataPropertyName = "fecha";
            this.fecha.HeaderText = "Fecha";
            this.fecha.Name = "fecha";
            this.fecha.Width = 70;



            this.cod_cuenta1.DataPropertyName = "cod_cuenta";
            this.cod_cuenta1.HeaderText = "Codigo Cta.";
            this.cod_cuenta1.Name = "cod_cuenta1";



            this.descri_cuenta1.DataPropertyName = "descripcion";
            this.descri_cuenta1.HeaderText = "Descripción Cta.";
            this.descri_cuenta1.Name = "descri_cuenta1";
            this.descri_cuenta1.Width = 130;



            this.debito.DataPropertyName = "debito";
            this.debito.HeaderText = "Débitos";
            this.debito.Name = "debito";
            this.debito.Width = 70;



            this.credito.DataPropertyName = "credito";
            this.credito.HeaderText = "Créditos";
            this.credito.Name = "credito";
            this.credito.Width = 70;



            this.coment.DataPropertyName = "coment";
            this.coment.HeaderText = "Comentario";
            this.coment.Name = "coment";
            this.coment.Width = 170;



            this.tb_conta.Controls.Add(this.tb_librodiario);
            this.tb_conta.Controls.Add(this.tb_libromay);
            this.tb_conta.Controls.Add(this.tb_reportes);
            this.tb_conta.Controls.Add(this.tb_planc);
            this.tb_conta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tb_conta.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_conta.Location = new System.Drawing.Point(0, 0);
            this.tb_conta.Multiline = true;
            this.tb_conta.Name = "tb_conta";
            this.tb_conta.SelectedIndex = 0;
            this.tb_conta.Size = new System.Drawing.Size(701, 519);
            this.tb_conta.TabIndex = 0;



            this.panel2.Controls.Add(this.button4);
            this.panel2.Controls.Add(this.button3);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(3, 398);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(687, 87);
            this.panel2.TabIndex = 9;



            this.panel1.Controls.Add(this.dgv_diario);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(687, 395);
            this.panel1.TabIndex = 10;



            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(701, 519);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.tb_conta);
            this.Name = "Contabilidad";
            this.Text = "Contabilidad";
            this.Load += new System.EventHandler(this.Contabilidad_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tb_planc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvcta)).EndInit();
            this.tb_reportes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tb_libromay.ResumeLayout(false);
            this.tb_libromay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmayor)).EndInit();
            this.tb_librodiario.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_diario)).EndInit();
            this.tb_conta.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TabPage tb_planc;
        private System.Windows.Forms.DataGridView dgvcta;
        private System.Windows.Forms.DataGridViewTextBoxColumn cod_cuenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn descripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn saldo;
        private System.Windows.Forms.DataGridViewTextBoxColumn tipo_cuenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn clasi_cuenta;
        private System.Windows.Forms.Button btn_elim;
        private System.Windows.Forms.Button btn_lista;
        private System.Windows.Forms.Button btn_modi;
        private System.Windows.Forms.Button btn_agregar;
        private System.Windows.Forms.TabPage tb_reportes;
        private System.Windows.Forms.Button btn_estado;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.TabPage tb_libromay;
        private System.Windows.Forms.Button btn_rportmayor;
        private System.Windows.Forms.Button btnfech;
        private System.Windows.Forms.Button btnmod;
        private System.Windows.Forms.DataGridView dgvmayor;
        private System.Windows.Forms.DataGridViewTextBoxColumn num_dia;
        private System.Windows.Forms.DataGridViewTextBoxColumn fech;
        private System.Windows.Forms.DataGridViewTextBoxColumn refe;
        private System.Windows.Forms.DataGridViewTextBoxColumn deb;
        private System.Windows.Forms.DataGridViewTextBoxColumn cre;
        private System.Windows.Forms.TextBox txtdes;
        private System.Windows.Forms.TextBox txtcta;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tb_librodiario;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridView dgv_diario;
        private System.Windows.Forms.DataGridViewTextBoxColumn num_diario;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn cod_cuenta1;
        private System.Windows.Forms.DataGridViewTextBoxColumn descri_cuenta1;
        private System.Windows.Forms.DataGridViewTextBoxColumn debito;
        private System.Windows.Forms.DataGridViewTextBoxColumn credito;
        private System.Windows.Forms.DataGridViewTextBoxColumn coment;
        private System.Windows.Forms.TabControl tb_conta;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ImageList imageList2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}
namespace Fact_System
{
    partial class Clientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Clientes));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.Buttons = new System.Windows.Forms.ImageList(this.components);
            this.Tbclientes = new System.Windows.Forms.TabControl();
            this.tbclientes1 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ddlbuscar = new System.Windows.Forms.ComboBox();
            this.button2 = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label11 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.txtBus = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.IR = new System.Windows.Forms.DataGridViewImageColumn();
            this.codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nom_cliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RUC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cedula_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telefono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.celular = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.direccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.correo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha_entrada = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbficha = new System.Windows.Forms.TabPage();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpbx_mantenimiento = new System.Windows.Forms.GroupBox();
            this.lbleliminar = new System.Windows.Forms.Label();
            this.lblcerrar = new System.Windows.Forms.Label();
            this.lblgrabar = new System.Windows.Forms.Label();
            this.lblnuevo = new System.Windows.Forms.Label();
            this.btnactualizar = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btncanc = new System.Windows.Forms.Button();
            this.btngrabar = new System.Windows.Forms.Button();
            this.btnnuevo = new System.Windows.Forms.Button();
            this.lblcod = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtcedula_i = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtNomb = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.txtCel = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTelef = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRUC = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txDir = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tooltipbuttons = new System.Windows.Forms.ToolTip(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.Tbclientes.SuspendLayout();
            this.tbclientes1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tbficha.SuspendLayout();
            this.grpbx_mantenimiento.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();



            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(768, 57);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);



            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label14.Location = new System.Drawing.Point(12, 17);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(350, 25);
            this.label14.TabIndex = 4;
            this.label14.Text = "Registro y Modificación de Clientes\r\n";



            this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button4.ImageIndex = 3;
            this.button4.ImageList = this.Buttons;
            this.button4.Location = new System.Drawing.Point(697, 3);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(59, 51);
            this.button4.TabIndex = 0;
            this.button4.Text = "Salir";
            this.button4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);



            this.Buttons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("Buttons.ImageStream")));
            this.Buttons.TransparentColor = System.Drawing.Color.Transparent;
            this.Buttons.Images.SetKeyName(0, "My Downloads.png");
            this.Buttons.Images.SetKeyName(1, "My Downloads02.png");
            this.Buttons.Images.SetKeyName(2, "DossierDownload.png");
            this.Buttons.Images.SetKeyName(3, "Warning.png");
            this.Buttons.Images.SetKeyName(4, "Disquette.png");
            this.Buttons.Images.SetKeyName(5, "Trash_full.png");



            this.Tbclientes.Controls.Add(this.tbclientes1);
            this.Tbclientes.Controls.Add(this.tbficha);
            this.Tbclientes.Cursor = System.Windows.Forms.Cursors.Default;
            this.Tbclientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Tbclientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Tbclientes.Location = new System.Drawing.Point(0, 57);
            this.Tbclientes.Name = "Tbclientes";
            this.Tbclientes.SelectedIndex = 0;
            this.Tbclientes.Size = new System.Drawing.Size(768, 480);
            this.Tbclientes.TabIndex = 1;
            this.Tbclientes.SelectedIndexChanged += new System.EventHandler(this.Tbclientes_SelectedIndexChanged);



            this.tbclientes1.Controls.Add(this.panel3);
            this.tbclientes1.Controls.Add(this.panel2);
            this.tbclientes1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbclientes1.Location = new System.Drawing.Point(4, 29);
            this.tbclientes1.Name = "tbclientes1";
            this.tbclientes1.Padding = new System.Windows.Forms.Padding(3);
            this.tbclientes1.Size = new System.Drawing.Size(760, 447);
            this.tbclientes1.TabIndex = 0;
            this.tbclientes1.Text = "Clientes";
            this.tbclientes1.UseVisualStyleBackColor = true;
            this.tbclientes1.Click += new System.EventHandler(this.tbclientes1_Click);



            this.groupBox1.Controls.Add(this.ddlbuscar);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.txtBus);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.groupBox1.Location = new System.Drawing.Point(38, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(583, 60);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Busqueda";



            this.ddlbuscar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlbuscar.FormattingEnabled = true;
            this.ddlbuscar.Location = new System.Drawing.Point(152, 25);
            this.ddlbuscar.Name = "ddlbuscar";
            this.ddlbuscar.Size = new System.Drawing.Size(96, 24);
            this.ddlbuscar.TabIndex = 0;
            this.ddlbuscar.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);



            this.button2.ImageIndex = 2;
            this.button2.ImageList = this.imageList1;
            this.button2.Location = new System.Drawing.Point(3, 22);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(50, 30);
            this.button2.TabIndex = 3;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);



            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Dupe Trasher.png");
            this.imageList1.Images.SetKeyName(1, "Find.png");
            this.imageList1.Images.SetKeyName(2, "Backup.png");
            this.imageList1.Images.SetKeyName(3, "folder search 2.png");



            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(52, 27);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(102, 20);
            this.label11.TabIndex = 4;
            this.label11.Text = "Buscar Por:";



            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderSize = 5;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.ImageIndex = 3;
            this.button1.ImageList = this.imageList1;
            this.button1.Location = new System.Drawing.Point(485, 20);
            this.button1.Name = "button1";
            this.button1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.button1.Size = new System.Drawing.Size(91, 32);
            this.button1.TabIndex = 2;
            this.button1.Text = "Buscar";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);



            this.txtBus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBus.Location = new System.Drawing.Point(253, 25);
            this.txtBus.Name = "txtBus";
            this.txtBus.Size = new System.Drawing.Size(226, 23);
            this.txtBus.TabIndex = 1;



            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(754, 71);
            this.panel2.TabIndex = 0;



            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 32;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IR,
            this.codigo,
            this.nom_cliente,
            this.RUC,
            this.cedula_id,
            this.telefono,
            this.celular,
            this.direccion,
            this.correo,
            this.fecha_entrada});
            this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 42;
            this.dataGridView1.ShowEditingIcon = false;
            this.dataGridView1.Size = new System.Drawing.Size(754, 370);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);



            this.IR.HeaderText = "";
            this.IR.Image = global::Fact_System.Properties.Resources.arrows;
            this.IR.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch;
            this.IR.Name = "IR";
            this.IR.ReadOnly = true;
            this.IR.Width = 16;



            this.codigo.DataPropertyName = "codigo";
            this.codigo.HeaderText = "Codigo";
            this.codigo.Name = "codigo";
            this.codigo.ReadOnly = true;



            this.nom_cliente.DataPropertyName = "nom_cliente";
            this.nom_cliente.HeaderText = "Nombre";
            this.nom_cliente.Name = "nom_cliente";
            this.nom_cliente.ReadOnly = true;



            this.RUC.DataPropertyName = "RUC";
            this.RUC.HeaderText = "RUC";
            this.RUC.Name = "RUC";
            this.RUC.ReadOnly = true;



            this.cedula_id.DataPropertyName = "cedula_id";
            this.cedula_id.HeaderText = "Cedula";
            this.cedula_id.Name = "cedula_id";
            this.cedula_id.ReadOnly = true;



            this.telefono.DataPropertyName = "telefono";
            this.telefono.HeaderText = "Telefono";
            this.telefono.Name = "telefono";
            this.telefono.ReadOnly = true;



            this.celular.DataPropertyName = "celular";
            this.celular.HeaderText = "Celular";
            this.celular.Name = "celular";
            this.celular.ReadOnly = true;



            this.direccion.DataPropertyName = "direccion";
            this.direccion.HeaderText = "Direccion";
            this.direccion.Name = "direccion";
            this.direccion.ReadOnly = true;



            this.correo.DataPropertyName = "correo";
            this.correo.HeaderText = "Correo";
            this.correo.Name = "correo";
            this.correo.ReadOnly = true;



            this.fecha_entrada.DataPropertyName = "fecha_entrada";
            this.fecha_entrada.HeaderText = "Fecha de Ingreso";
            this.fecha_entrada.Name = "fecha_entrada";
            this.fecha_entrada.ReadOnly = true;
            this.fecha_entrada.Resizable = System.Windows.Forms.DataGridViewTriState.False;



            this.tbficha.Controls.Add(this.lblTitulo);
            this.tbficha.Controls.Add(this.grpbx_mantenimiento);
            this.tbficha.Controls.Add(this.lblcod);
            this.tbficha.Controls.Add(this.label10);
            this.tbficha.Controls.Add(this.txtcedula_i);
            this.tbficha.Controls.Add(this.label9);
            this.tbficha.Controls.Add(this.txtNomb);
            this.tbficha.Controls.Add(this.dateTimePicker1);
            this.tbficha.Controls.Add(this.label8);
            this.tbficha.Controls.Add(this.txtCel);
            this.tbficha.Controls.Add(this.label7);
            this.tbficha.Controls.Add(this.txtCorreo);
            this.tbficha.Controls.Add(this.label6);
            this.tbficha.Controls.Add(this.txtTelef);
            this.tbficha.Controls.Add(this.label5);
            this.tbficha.Controls.Add(this.txtRUC);
            this.tbficha.Controls.Add(this.label4);
            this.tbficha.Controls.Add(this.txDir);
            this.tbficha.Controls.Add(this.label3);
            this.tbficha.Controls.Add(this.label2);
            this.tbficha.Controls.Add(this.label1);
            this.tbficha.Location = new System.Drawing.Point(4, 29);
            this.tbficha.Name = "tbficha";
            this.tbficha.Padding = new System.Windows.Forms.Padding(3);
            this.tbficha.Size = new System.Drawing.Size(715, 447);
            this.tbficha.TabIndex = 1;
            this.tbficha.Text = "Ficha";
            this.tbficha.UseVisualStyleBackColor = true;
            this.tbficha.Click += new System.EventHandler(this.tbficha_Click);



            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(209, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(60, 20);
            this.lblTitulo.TabIndex = 23;
            this.lblTitulo.Text = "label12";
            this.lblTitulo.Visible = false;



            this.grpbx_mantenimiento.Controls.Add(this.lbleliminar);
            this.grpbx_mantenimiento.Controls.Add(this.lblcerrar);
            this.grpbx_mantenimiento.Controls.Add(this.lblgrabar);
            this.grpbx_mantenimiento.Controls.Add(this.lblnuevo);
            this.grpbx_mantenimiento.Controls.Add(this.btnactualizar);
            this.grpbx_mantenimiento.Controls.Add(this.button3);
            this.grpbx_mantenimiento.Controls.Add(this.btncanc);
            this.grpbx_mantenimiento.Controls.Add(this.btngrabar);
            this.grpbx_mantenimiento.Controls.Add(this.btnnuevo);
            this.grpbx_mantenimiento.Location = new System.Drawing.Point(419, 22);
            this.grpbx_mantenimiento.Name = "grpbx_mantenimiento";
            this.grpbx_mantenimiento.Size = new System.Drawing.Size(155, 296);
            this.grpbx_mantenimiento.TabIndex = 22;
            this.grpbx_mantenimiento.TabStop = false;
            this.grpbx_mantenimiento.Text = "Opciones";



            this.lbleliminar.AutoSize = true;
            this.lbleliminar.Location = new System.Drawing.Point(74, 235);
            this.lbleliminar.Name = "lbleliminar";
            this.lbleliminar.Size = new System.Drawing.Size(65, 20);
            this.lbleliminar.TabIndex = 8;
            this.lbleliminar.Text = "Eliminar";



            this.lblcerrar.AutoSize = true;
            this.lblcerrar.Location = new System.Drawing.Point(74, 173);
            this.lblcerrar.Name = "lblcerrar";
            this.lblcerrar.Size = new System.Drawing.Size(53, 20);
            this.lblcerrar.TabIndex = 7;
            this.lblcerrar.Text = "Cerrar";



            this.lblgrabar.AutoSize = true;
            this.lblgrabar.Location = new System.Drawing.Point(74, 110);
            this.lblgrabar.Name = "lblgrabar";
            this.lblgrabar.Size = new System.Drawing.Size(68, 20);
            this.lblgrabar.TabIndex = 6;
            this.lblgrabar.Text = "Guardar";



            this.lblnuevo.AutoSize = true;
            this.lblnuevo.Location = new System.Drawing.Point(74, 46);
            this.lblnuevo.Name = "lblnuevo";
            this.lblnuevo.Size = new System.Drawing.Size(54, 20);
            this.lblnuevo.TabIndex = 5;
            this.lblnuevo.Text = "Nuevo";



            this.btnactualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnactualizar.ImageIndex = 4;
            this.btnactualizar.ImageList = this.Buttons;
            this.btnactualizar.Location = new System.Drawing.Point(20, 94);
            this.btnactualizar.Name = "btnactualizar";
            this.btnactualizar.Size = new System.Drawing.Size(53, 51);
            this.btnactualizar.TabIndex = 1;
            this.btnactualizar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnactualizar.UseVisualStyleBackColor = true;
            this.btnactualizar.Visible = false;
            this.btnactualizar.Click += new System.EventHandler(this.btnactualizar_Click);



            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ImageIndex = 5;
            this.button3.ImageList = this.Buttons;
            this.button3.Location = new System.Drawing.Point(20, 221);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(53, 51);
            this.button3.TabIndex = 3;
            this.button3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click_3);



            this.btncanc.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncanc.ImageIndex = 3;
            this.btncanc.ImageList = this.Buttons;
            this.btncanc.Location = new System.Drawing.Point(20, 158);
            this.btncanc.Name = "btncanc";
            this.btncanc.Size = new System.Drawing.Size(53, 51);
            this.btncanc.TabIndex = 2;
            this.btncanc.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btncanc.UseVisualStyleBackColor = true;
            this.btncanc.Click += new System.EventHandler(this.btncanc_Click);



            this.btngrabar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btngrabar.ImageIndex = 4;
            this.btngrabar.ImageList = this.Buttons;
            this.btngrabar.Location = new System.Drawing.Point(20, 94);
            this.btngrabar.Name = "btngrabar";
            this.btngrabar.Size = new System.Drawing.Size(53, 51);
            this.btngrabar.TabIndex = 1;
            this.btngrabar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btngrabar.UseVisualStyleBackColor = true;
            this.btngrabar.Visible = false;
            this.btngrabar.Click += new System.EventHandler(this.btngrabar_Click);



            this.btnnuevo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnuevo.ImageIndex = 1;
            this.btnnuevo.ImageList = this.Buttons;
            this.btnnuevo.Location = new System.Drawing.Point(20, 33);
            this.btnnuevo.Name = "btnnuevo";
            this.btnnuevo.Size = new System.Drawing.Size(53, 51);
            this.btnnuevo.TabIndex = 0;
            this.btnnuevo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tooltipbuttons.SetToolTip(this.btnnuevo, "Nuevo");
            this.btnnuevo.UseVisualStyleBackColor = true;
            this.btnnuevo.Click += new System.EventHandler(this.button3_Click_2);



            this.lblcod.AutoSize = true;
            this.lblcod.Location = new System.Drawing.Point(112, 44);
            this.lblcod.Name = "lblcod";
            this.lblcod.Size = new System.Drawing.Size(12, 20);
            this.lblcod.TabIndex = 21;
            this.lblcod.Text = "l";



            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(112, 45);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(0, 20);
            this.label10.TabIndex = 20;



            this.txtcedula_i.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.AllSystemSources;
            this.txtcedula_i.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcedula_i.Location = new System.Drawing.Point(110, 71);
            this.txtcedula_i.MaxLength = 10;
            this.txtcedula_i.Name = "txtcedula_i";
            this.txtcedula_i.Size = new System.Drawing.Size(133, 23);
            this.txtcedula_i.TabIndex = 19;
            this.txtcedula_i.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcedula_i_KeyPress);



            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(32, 71);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(33, 20);
            this.label9.TabIndex = 18;
            this.label9.Text = "C.I.";



            this.txtNomb.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomb.Location = new System.Drawing.Point(110, 132);
            this.txtNomb.MaxLength = 50;
            this.txtNomb.Name = "txtNomb";
            this.txtNomb.Size = new System.Drawing.Size(278, 23);
            this.txtNomb.TabIndex = 17;



            this.dateTimePicker1.CustomFormat = "";
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(163, 268);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(106, 26);
            this.dateTimePicker1.TabIndex = 16;
            this.dateTimePicker1.Value = new System.DateTime(2010, 4, 10, 0, 0, 0, 0);



            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(31, 271);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(115, 20);
            this.label8.TabIndex = 14;
            this.label8.Text = "Fecha Entrada";



            this.txtCel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCel.Location = new System.Drawing.Point(289, 193);
            this.txtCel.MaxLength = 13;
            this.txtCel.Name = "txtCel";
            this.txtCel.Size = new System.Drawing.Size(99, 23);
            this.txtCel.TabIndex = 13;
            this.txtCel.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCel_KeyPress);



            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(225, 195);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 20);
            this.label7.TabIndex = 12;
            this.label7.Text = "Celular";



            this.txtCorreo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCorreo.Location = new System.Drawing.Point(110, 222);
            this.txtCorreo.MaxLength = 50;
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(243, 23);
            this.txtCorreo.TabIndex = 11;



            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(30, 225);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 20);
            this.label6.TabIndex = 10;
            this.label6.Text = "Correo";



            this.txtTelef.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTelef.Location = new System.Drawing.Point(110, 193);
            this.txtTelef.MaxLength = 10;
            this.txtTelef.Name = "txtTelef";
            this.txtTelef.Size = new System.Drawing.Size(109, 23);
            this.txtTelef.TabIndex = 9;
            this.txtTelef.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTelef_KeyPress);



            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 196);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Telefono";



            this.txtRUC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRUC.Location = new System.Drawing.Point(110, 101);
            this.txtRUC.MaxLength = 13;
            this.txtRUC.Name = "txtRUC";
            this.txtRUC.Size = new System.Drawing.Size(133, 23);
            this.txtRUC.TabIndex = 7;
            this.txtRUC.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRUC_KeyPress);



            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(31, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "RUC";



            this.txDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txDir.Location = new System.Drawing.Point(110, 164);
            this.txDir.MaxLength = 50;
            this.txDir.Name = "txDir";
            this.txDir.Size = new System.Drawing.Size(278, 23);
            this.txDir.TabIndex = 5;



            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(31, 167);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Direccion";



            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(31, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Codigo";



            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(31, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre";



            this.tooltipbuttons.BackColor = System.Drawing.Color.AliceBlue;



            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 74);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(754, 370);
            this.panel3.TabIndex = 1;



            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(768, 537);
            this.Controls.Add(this.Tbclientes);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.HelpButton = true;
            this.Name = "Clientes";
            this.Text = "Clientes";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.Tbclientes.ResumeLayout(false);
            this.tbclientes1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tbficha.ResumeLayout(false);
            this.tbficha.PerformLayout();
            this.grpbx_mantenimiento.ResumeLayout(false);
            this.grpbx_mantenimiento.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabControl Tbclientes;
        private System.Windows.Forms.TabPage tbclientes1;
        private System.Windows.Forms.TabPage tbficha;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txDir;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTelef;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRUC;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtCel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtBus;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.TextBox txtNomb;
        private System.Windows.Forms.TextBox txtcedula_i;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblcod;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox ddlbuscar;
        private System.Windows.Forms.Button btnnuevo;
        private System.Windows.Forms.ImageList Buttons;
        private System.Windows.Forms.Button btngrabar;
        private System.Windows.Forms.Button btncanc;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ToolTip tooltipbuttons;
        private System.Windows.Forms.GroupBox grpbx_mantenimiento;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnactualizar;
        private System.Windows.Forms.Label lblgrabar;
        private System.Windows.Forms.Label lblnuevo;
        private System.Windows.Forms.Label lbleliminar;
        private System.Windows.Forms.Label lblcerrar;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridViewImageColumn IR;
        private System.Windows.Forms.DataGridViewTextBoxColumn codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn nom_cliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn RUC;
        private System.Windows.Forms.DataGridViewTextBoxColumn cedula_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn telefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn celular;
        private System.Windows.Forms.DataGridViewTextBoxColumn direccion;
        private System.Windows.Forms.DataGridViewTextBoxColumn correo;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha_entrada;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel3;
    }
}
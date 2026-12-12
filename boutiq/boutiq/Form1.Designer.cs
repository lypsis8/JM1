namespace boutiq
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            nombre = new TextBox();
            dataGridView1 = new DataGridView();
            comboCategoria = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            lblResultados = new Label();
            pictureBox2 = new PictureBox();
            dgvCarrito = new DataGridView();
            lblTotal = new Label();
            label5 = new Label();
            cmbNotasEspera = new ComboBox();
            btnAgregar = new Button();
            btnQuitar = new Button();
            btnVaciar = new Button();
            btnEspera = new Button();
            btnCobrar = new Button();
            lblNota = new Label();
            pictureBox3 = new PictureBox();
            label6 = new Label();
            pictureBox12 = new PictureBox();
            pictureBox5 = new PictureBox();
            label3 = new Label();
            label10 = new Label();
            label8 = new Label();
            cantidads = new TextBox();
            conceptos = new TextBox();
            label7 = new Label();
            ingresar = new Button();
            DINERO = new TextBox();
            label9 = new Label();
            button1 = new Button();
            button2 = new Button();
            panel4 = new Panel();
            panel5 = new Panel();
            button3 = new Button();
            metodopago = new ComboBox();
            pictureBox7 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox10 = new PictureBox();
            pictureBox9 = new PictureBox();
            button7 = new Button();
            pictureBox4 = new PictureBox();
            button4 = new Button();
            button6 = new Button();
            button5 = new Button();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // nombre
            // 
            nombre.Font = new Font("Arial Rounded MT Bold", 18F);
            nombre.Location = new Point(88, 117);
            nombre.Name = "nombre";
            nombre.Size = new Size(321, 49);
            nombre.TabIndex = 1;
            nombre.TextChanged += nombre_TextChanged;
            nombre.Enter += nombre_Enter;
            nombre.KeyDown += nombre_KeyDown;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = SystemColors.InactiveCaption;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Font = new Font("Showcard Gothic", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.ActiveCaptionText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = SystemColors.ControlDark;
            dataGridView1.Location = new Point(3, 195);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 5;
            dataGridView1.Size = new Size(1868, 203);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.KeyDown += dataGridView1_KeyDown;
            // 
            // comboCategoria
            // 
            comboCategoria.Font = new Font("Arial Rounded MT Bold", 18F);
            comboCategoria.FormattingEnabled = true;
            comboCategoria.Location = new Point(519, 116);
            comboCategoria.Name = "comboCategoria";
            comboCategoria.Size = new Size(250, 50);
            comboCategoria.TabIndex = 3;
            comboCategoria.SelectedIndexChanged += talla_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.InactiveCaption;
            label1.Font = new Font("Arial Rounded MT Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(103, 62);
            label1.Name = "label1";
            label1.Size = new Size(191, 42);
            label1.TabIndex = 5;
            label1.Text = "NOMBRE:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.InactiveCaption;
            label2.Font = new Font("Arial Rounded MT Bold", 18F);
            label2.Location = new Point(519, 64);
            label2.Name = "label2";
            label2.Size = new Size(250, 42);
            label2.TabIndex = 6;
            label2.Text = "CATEGORIA:";
            // 
            // lblResultados
            // 
            lblResultados.AutoSize = true;
            lblResultados.BackColor = SystemColors.InactiveCaption;
            lblResultados.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultados.Location = new Point(519, 15);
            lblResultados.Name = "lblResultados";
            lblResultados.Size = new Size(83, 28);
            lblResultados.TabIndex = 10;
            lblResultados.Text = "label4";
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.Left;
            pictureBox2.BackColor = Color.GhostWhite;
            pictureBox2.Location = new Point(42, 106);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(418, 435);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // dgvCarrito
            // 
            dgvCarrito.AccessibleRole = AccessibleRole.Clock;
            dgvCarrito.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvCarrito.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvCarrito.BackgroundColor = Color.GhostWhite;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle3.Font = new Font("Showcard Gothic", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvCarrito.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvCarrito.DefaultCellStyle = dataGridViewCellStyle4;
            dgvCarrito.EnableHeadersVisualStyles = false;
            dgvCarrito.GridColor = Color.Gray;
            dgvCarrito.Location = new Point(466, 0);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.RowHeadersWidth = 5;
            dgvCarrito.Size = new Size(1414, 557);
            dgvCarrito.TabIndex = 15;
            dgvCarrito.CellBeginEdit += dgvCarrito_CellBeginEdit;
            dgvCarrito.CellContentClick += dgvCarrito_CellContentClick;
            dgvCarrito.CellEndEdit += dgvCarrito_CellEndEdit;
            dgvCarrito.CellFormatting += dgvCarrito_CellFormatting;
            dgvCarrito.CellValidating += dgvCarrito_CellValidating;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTotal.AutoSize = true;
            lblTotal.BackColor = SystemColors.InactiveCaption;
            lblTotal.Font = new Font("Arial Rounded MT Bold", 18F);
            lblTotal.Location = new Point(1599, 572);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(124, 42);
            lblTotal.TabIndex = 16;
            lblTotal.Text = "label4";
            lblTotal.Click += lblTotal_Click;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.BackColor = Color.GhostWhite;
            label5.Font = new Font("Arial Rounded MT Bold", 18F);
            label5.Location = new Point(1413, 575);
            label5.Name = "label5";
            label5.Size = new Size(152, 42);
            label5.TabIndex = 17;
            label5.Text = "TOTAL:";
            // 
            // cmbNotasEspera
            // 
            cmbNotasEspera.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmbNotasEspera.Font = new Font("Arial Rounded MT Bold", 18F);
            cmbNotasEspera.FormattingEnabled = true;
            cmbNotasEspera.Location = new Point(305, 567);
            cmbNotasEspera.Name = "cmbNotasEspera";
            cmbNotasEspera.Size = new Size(199, 50);
            cmbNotasEspera.TabIndex = 18;
            cmbNotasEspera.SelectedIndexChanged += cmbNotasEspera_SelectedIndexChanged_1;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAgregar.BackColor = SystemColors.InactiveCaption;
            btnAgregar.Font = new Font("Arial Rounded MT Bold", 18F);
            btnAgregar.Location = new Point(168, 648);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(264, 64);
            btnAgregar.TabIndex = 19;
            btnAgregar.Text = "AGREGAR";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnQuitar
            // 
            btnQuitar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnQuitar.Font = new Font("Arial Rounded MT Bold", 18F);
            btnQuitar.ForeColor = Color.FromArgb(192, 0, 0);
            btnQuitar.Location = new Point(438, 648);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(264, 64);
            btnQuitar.TabIndex = 20;
            btnQuitar.Text = "ELIMINAR";
            btnQuitar.UseVisualStyleBackColor = true;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // btnVaciar
            // 
            btnVaciar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVaciar.Font = new Font("Arial Rounded MT Bold", 18F);
            btnVaciar.Location = new Point(708, 648);
            btnVaciar.Name = "btnVaciar";
            btnVaciar.Size = new Size(429, 64);
            btnVaciar.TabIndex = 21;
            btnVaciar.Text = "VACIAR CARRITO";
            btnVaciar.UseVisualStyleBackColor = true;
            btnVaciar.Click += btnVaciar_Click;
            // 
            // btnEspera
            // 
            btnEspera.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEspera.BackColor = SystemColors.InactiveCaption;
            btnEspera.Font = new Font("Arial Rounded MT Bold", 18F);
            btnEspera.Location = new Point(519, 564);
            btnEspera.Name = "btnEspera";
            btnEspera.Size = new Size(347, 54);
            btnEspera.TabIndex = 22;
            btnEspera.Text = "CREAR NOTA";
            btnEspera.UseVisualStyleBackColor = false;
            btnEspera.Click += btnEspera_Click;
            // 
            // btnCobrar
            // 
            btnCobrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCobrar.BackColor = SystemColors.InactiveCaption;
            btnCobrar.Font = new Font("Arial Rounded MT Bold", 18F);
            btnCobrar.Location = new Point(1523, 638);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(267, 50);
            btnCobrar.TabIndex = 23;
            btnCobrar.Text = "PAGAR";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // lblNota
            // 
            lblNota.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblNota.AutoSize = true;
            lblNota.BackColor = Color.GhostWhite;
            lblNota.Font = new Font("Arial Rounded MT Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNota.Location = new Point(90, 576);
            lblNota.Name = "lblNota";
            lblNota.Size = new Size(124, 42);
            lblNota.TabIndex = 24;
            lblNota.Text = "label4";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(405, 117);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(55, 49);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 26;
            pictureBox3.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.GhostWhite;
            label6.Font = new Font("Arial Rounded MT Bold", 18F);
            label6.Location = new Point(191, 58);
            label6.Name = "label6";
            label6.Size = new Size(124, 42);
            label6.TabIndex = 43;
            label6.Text = "label6";
            // 
            // pictureBox12
            // 
            pictureBox12.BackColor = Color.GhostWhite;
            pictureBox12.Image = (Image)resources.GetObject("pictureBox12.Image");
            pictureBox12.Location = new Point(90, 51);
            pictureBox12.Name = "pictureBox12";
            pictureBox12.Size = new Size(56, 49);
            pictureBox12.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox12.TabIndex = 42;
            pictureBox12.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = SystemColors.InactiveCaption;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(0, 91);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(82, 93);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 29;
            pictureBox5.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.InactiveCaption;
            label3.Font = new Font("Arial Rounded MT Bold", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(277, 11);
            label3.Name = "label3";
            label3.Size = new Size(197, 32);
            label3.TabIndex = 30;
            label3.Text = "PORDUCTOS";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = SystemColors.InactiveCaption;
            label10.Font = new Font("Arial Rounded MT Bold", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(111, 9);
            label10.Name = "label10";
            label10.Size = new Size(323, 32);
            label10.TabIndex = 34;
            label10.Text = "CARRITO DE COMPRA";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial Rounded MT Bold", 18F);
            label8.Location = new Point(1133, 64);
            label8.Name = "label8";
            label8.Size = new Size(212, 42);
            label8.TabIndex = 3;
            label8.Text = "CANTIDAD";
            label8.Click += label8_Click;
            // 
            // cantidads
            // 
            cantidads.Font = new Font("Arial Rounded MT Bold", 18F);
            cantidads.Location = new Point(1089, 116);
            cantidads.Name = "cantidads";
            cantidads.Size = new Size(309, 49);
            cantidads.TabIndex = 1;
            cantidads.TextChanged += cantidad_TextChanged;
            cantidads.KeyPress += cantidads_KeyPress;
            // 
            // conceptos
            // 
            conceptos.Font = new Font("Arial Rounded MT Bold", 18F);
            conceptos.Location = new Point(864, 116);
            conceptos.Name = "conceptos";
            conceptos.Size = new Size(218, 49);
            conceptos.TabIndex = 0;
            conceptos.TextChanged += concepto_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Rounded MT Bold", 18F);
            label7.Location = new Point(864, 64);
            label7.Name = "label7";
            label7.Size = new Size(228, 42);
            label7.TabIndex = 2;
            label7.Text = "CONCEPTO";
            // 
            // ingresar
            // 
            ingresar.BackColor = Color.GhostWhite;
            ingresar.Font = new Font("Arial Rounded MT Bold", 18F);
            ingresar.Location = new Point(1505, 91);
            ingresar.Name = "ingresar";
            ingresar.Size = new Size(349, 74);
            ingresar.TabIndex = 4;
            ingresar.Text = "INGRESAR ";
            ingresar.UseVisualStyleBackColor = false;
            ingresar.Click += ingresar_Click;
            // 
            // DINERO
            // 
            DINERO.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            DINERO.BackColor = SystemColors.InactiveCaption;
            DINERO.Font = new Font("Arial Rounded MT Bold", 18F);
            DINERO.Location = new Point(1115, 569);
            DINERO.Name = "DINERO";
            DINERO.Size = new Size(283, 49);
            DINERO.TabIndex = 44;
            DINERO.TextChanged += DINERO_TextChanged;
            DINERO.KeyDown += DINERO_KeyDown;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.BackColor = SystemColors.InactiveCaption;
            label9.Font = new Font("Arial Rounded MT Bold", 18F);
            label9.Location = new Point(884, 570);
            label9.Name = "label9";
            label9.Size = new Size(214, 42);
            label9.TabIndex = 45;
            label9.Text = "EFECTIVO:";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.BackColor = SystemColors.InactiveCaption;
            button1.Font = new Font("Arial Rounded MT Bold", 18F);
            button1.Location = new Point(1523, 716);
            button1.Name = "button1";
            button1.Size = new Size(267, 51);
            button1.TabIndex = 46;
            button1.Text = "SIN TICKET";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button2.Font = new Font("Arial Rounded MT Bold", 18F);
            button2.Location = new Point(1154, 648);
            button2.Name = "button2";
            button2.Size = new Size(237, 64);
            button2.TabIndex = 47;
            button2.Text = "CORTESIA";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = SystemColors.InactiveCaption;
            panel4.Controls.Add(cantidads);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(lblResultados);
            panel4.Controls.Add(dataGridView1);
            panel4.Controls.Add(conceptos);
            panel4.Controls.Add(comboCategoria);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(ingresar);
            panel4.Controls.Add(nombre);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(pictureBox3);
            panel4.Controls.Add(pictureBox5);
            panel4.Controls.Add(label3);
            panel4.Location = new Point(387, 773);
            panel4.Name = "panel4";
            panel4.Size = new Size(1883, 570);
            panel4.TabIndex = 48;
            // 
            // panel5
            // 
            panel5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel5.BackColor = Color.GhostWhite;
            panel5.Controls.Add(button3);
            panel5.Controls.Add(metodopago);
            panel5.Controls.Add(button1);
            panel5.Controls.Add(pictureBox2);
            panel5.Controls.Add(label6);
            panel5.Controls.Add(label9);
            panel5.Controls.Add(DINERO);
            panel5.Controls.Add(button2);
            panel5.Controls.Add(pictureBox12);
            panel5.Controls.Add(lblNota);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(cmbNotasEspera);
            panel5.Controls.Add(lblTotal);
            panel5.Controls.Add(btnCobrar);
            panel5.Controls.Add(btnEspera);
            panel5.Controls.Add(label10);
            panel5.Controls.Add(btnVaciar);
            panel5.Controls.Add(dgvCarrito);
            panel5.Controls.Add(btnQuitar);
            panel5.Controls.Add(btnAgregar);
            panel5.Location = new Point(387, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(1883, 781);
            panel5.TabIndex = 49;
            panel5.Paint += panel5_Paint;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button3.BackColor = SystemColors.InactiveCaption;
            button3.Font = new Font("Arial Rounded MT Bold", 18F);
            button3.Location = new Point(1285, 716);
            button3.Name = "button3";
            button3.Size = new Size(208, 48);
            button3.TabIndex = 49;
            button3.Text = "REGALO";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click_1;
            // 
            // metodopago
            // 
            metodopago.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            metodopago.Font = new Font("Arial Rounded MT Bold", 18F);
            metodopago.FormattingEnabled = true;
            metodopago.Location = new Point(-220, 573);
            metodopago.Name = "metodopago";
            metodopago.Size = new Size(290, 50);
            metodopago.TabIndex = 48;
            metodopago.SelectedIndexChanged += metodopago_SelectedIndexChanged;
            // 
            // pictureBox7
            // 
            pictureBox7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(234, 190);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(75, 81);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 33;
            pictureBox7.TabStop = false;
            pictureBox7.Click += pictureBox7_Click;
            // 
            // pictureBox8
            // 
            pictureBox8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(225, 520);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(84, 82);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 33;
            pictureBox8.TabStop = false;
            // 
            // pictureBox10
            // 
            pictureBox10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.Location = new Point(234, 364);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(75, 92);
            pictureBox10.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox10.TabIndex = 37;
            pictureBox10.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(205, 809);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(118, 130);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 35;
            pictureBox9.TabStop = false;
            // 
            // button7
            // 
            button7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button7.Font = new Font("Arial Rounded MT Bold", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.Location = new Point(182, 945);
            button7.Name = "button7";
            button7.Size = new Size(179, 65);
            button7.TabIndex = 41;
            button7.Text = "CONFIGURACION:";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(0, 1219);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(384, 124);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 31;
            pictureBox4.TabStop = false;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button4.Font = new Font("Arial Rounded MT Bold", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(182, 277);
            button4.Name = "button4";
            button4.Size = new Size(162, 72);
            button4.TabIndex = 35;
            button4.Text = "CERRAR:";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button6
            // 
            button6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button6.Font = new Font("Arial Rounded MT Bold", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.Location = new Point(182, 443);
            button6.Name = "button6";
            button6.Size = new Size(162, 71);
            button6.TabIndex = 40;
            button6.Text = "PRODUCTOS:";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button5.Font = new Font("Arial Rounded MT Bold", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.Location = new Point(182, 608);
            button5.Name = "button5";
            button5.Size = new Size(162, 71);
            button5.TabIndex = 39;
            button5.Text = "ENVIAR:";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(205, 37);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(132, 132);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(pictureBox9);
            panel1.Controls.Add(pictureBox10);
            panel1.Controls.Add(pictureBox8);
            panel1.Controls.Add(pictureBox7);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(384, 1343);
            panel1.TabIndex = 27;
            panel1.Paint += panel1_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            ClientSize = new Size(2270, 1343);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(3000, 1800);
            MinimumSize = new Size(1000, 650);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JM";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            MouseDown += Form1_MouseDown;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TextBox nombre;
        private DataGridView dataGridView1;
        private ComboBox comboCategoria;
        private Label label1;
        private Label label2;
        private Label lblResultados;
        private PictureBox pictureBox2;
        private DataGridView dgvCarrito;
        private Label lblTotal;
        private Label label5;
        private ComboBox cmbNotasEspera;
        private Button btnAgregar;
        private Button btnQuitar;
        private Button btnVaciar;
        private Button btnEspera;
        private Button btnCobrar;
        private Label lblNota;
        private PictureBox pictureBox3;
        private PictureBox pictureBox5;
        private Label label3;
        private Label label10;
        private Label label6;
        private PictureBox pictureBox12;
        private Label label7;
        private TextBox cantidads;
        private TextBox conceptos;
        private Label label8;
        private Button ingresar;
        private TextBox DINERO;
        private Label label9;
        private Button button1;
        private Button button2;
        private Panel panel4;
        private Panel panel5;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private PictureBox pictureBox10;
        private PictureBox pictureBox9;
        private Button button7;
        private PictureBox pictureBox4;
        private Button button4;
        private Button button6;
        private Button button5;
        private PictureBox pictureBox1;
        private Panel panel1;
        private ComboBox metodopago;
        private Button button3;
    }
}

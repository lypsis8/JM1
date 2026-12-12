namespace boutiq
{
    partial class PRODUCTOS
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PRODUCTOS));
            dgvProductos = new DataGridView();
            txtBuscar = new TextBox();
            txtNombre = new TextBox();
            txtCodigo = new TextBox();
            cmbCategoria = new ComboBox();
            pictureBox1 = new PictureBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            btnFoto = new Button();
            txtCantidad = new TextBox();
            txtCodigos_barras = new TextBox();
            txtPrecio = new TextBox();
            dgvCategorias = new DataGridView();
            txtCategoria = new TextBox();
            btnEliminarCategoria = new Button();
            btnGuardarCategoria = new Button();
            btnNuevaCategoria = new Button();
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            pictureBox3 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label12 = new Label();
            label13 = new Label();
            panel1 = new Panel();
            pictureBox7 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox9 = new PictureBox();
            panel2 = new Panel();
            borracodigo = new TextBox();
            label11 = new Label();
            label10 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            cantidadescaneada = new TextBox();
            panel3 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProductos
            // 
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvProductos.BackgroundColor = Color.GhostWhite;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProductos.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProductos.Location = new Point(635, 109);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 5;
            dgvProductos.Size = new Size(899, 796);
            dgvProductos.TabIndex = 0;
            dgvProductos.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = SystemColors.InactiveCaption;
            txtBuscar.Font = new Font("Arial Rounded MT Bold", 18F);
            txtBuscar.Location = new Point(635, 51);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(742, 49);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.InactiveCaption;
            txtNombre.Font = new Font("Arial Rounded MT Bold", 14F);
            txtNombre.Location = new Point(23, 436);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(285, 40);
            txtNombre.TabIndex = 2;
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = SystemColors.InactiveCaption;
            txtCodigo.Font = new Font("Arial Rounded MT Bold", 14F);
            txtCodigo.Location = new Point(23, 320);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(285, 40);
            txtCodigo.TabIndex = 3;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // cmbCategoria
            // 
            cmbCategoria.BackColor = SystemColors.InactiveCaption;
            cmbCategoria.Font = new Font("Arial Rounded MT Bold", 14F);
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(23, 557);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(285, 40);
            cmbCategoria.TabIndex = 4;
            cmbCategoria.SelectedIndexChanged += cmbCategoria_SelectedIndexChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.LightGray;
            pictureBox1.Location = new Point(338, 423);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(302, 184);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = SystemColors.InactiveCaption;
            btnNuevo.Font = new Font("Arial Rounded MT Bold", 14F);
            btnNuevo.Location = new Point(193, 923);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(229, 80);
            btnNuevo.TabIndex = 6;
            btnNuevo.Text = "LIMPIAR";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.InactiveCaption;
            btnGuardar.Font = new Font("Arial Rounded MT Bold", 14F);
            btnGuardar.Location = new Point(100, 842);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(223, 75);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "ACTUALIZAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.White;
            btnEliminar.Font = new Font("Arial Rounded MT Bold", 14F);
            btnEliminar.ForeColor = Color.FromArgb(192, 0, 0);
            btnEliminar.Location = new Point(338, 842);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(197, 75);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnFoto
            // 
            btnFoto.BackColor = Color.White;
            btnFoto.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFoto.ForeColor = Color.Black;
            btnFoto.Location = new Point(389, 613);
            btnFoto.Name = "btnFoto";
            btnFoto.Size = new Size(206, 45);
            btnFoto.TabIndex = 9;
            btnFoto.Text = "ASIGNA FOTO";
            btnFoto.UseVisualStyleBackColor = false;
            btnFoto.Click += btnFoto_Click;
            // 
            // txtCantidad
            // 
            txtCantidad.BackColor = SystemColors.InactiveCaption;
            txtCantidad.Font = new Font("Arial Rounded MT Bold", 14F);
            txtCantidad.Location = new Point(252, 697);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(187, 40);
            txtCantidad.TabIndex = 12;
            // 
            // txtCodigos_barras
            // 
            txtCodigos_barras.BackColor = SystemColors.InactiveCaption;
            txtCodigos_barras.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCodigos_barras.Location = new Point(338, 165);
            txtCodigos_barras.Multiline = true;
            txtCodigos_barras.Name = "txtCodigos_barras";
            txtCodigos_barras.Size = new Size(291, 204);
            txtCodigos_barras.TabIndex = 13;
            txtCodigos_barras.TextChanged += txtCodigos_barras_TextChanged;
            txtCodigos_barras.KeyDown += txtCodigos_barras_KeyDown;
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = SystemColors.InactiveCaption;
            txtPrecio.Font = new Font("Arial Rounded MT Bold", 14F);
            txtPrecio.Location = new Point(252, 752);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(187, 40);
            txtPrecio.TabIndex = 14;
            // 
            // dgvCategorias
            // 
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.BackgroundColor = SystemColors.InactiveCaption;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle3.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ButtonFace;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvCategorias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvCategorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvCategorias.DefaultCellStyle = dataGridViewCellStyle4;
            dgvCategorias.GridColor = SystemColors.InactiveCaption;
            dgvCategorias.Location = new Point(152, 182);
            dgvCategorias.Name = "dgvCategorias";
            dgvCategorias.RowHeadersWidth = 5;
            dgvCategorias.Size = new Size(428, 531);
            dgvCategorias.TabIndex = 18;
            dgvCategorias.CellClick += dgvCategorias_CellClick;
            dgvCategorias.CellContentClick += dataGridView1_CellContentClick_2;
            // 
            // txtCategoria
            // 
            txtCategoria.Font = new Font("Arial Rounded MT Bold", 18F);
            txtCategoria.Location = new Point(111, 819);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(428, 49);
            txtCategoria.TabIndex = 19;
            // 
            // btnEliminarCategoria
            // 
            btnEliminarCategoria.BackColor = Color.White;
            btnEliminarCategoria.Font = new Font("Arial Rounded MT Bold", 18F);
            btnEliminarCategoria.ForeColor = Color.FromArgb(192, 0, 0);
            btnEliminarCategoria.Location = new Point(148, 964);
            btnEliminarCategoria.Name = "btnEliminarCategoria";
            btnEliminarCategoria.Size = new Size(360, 59);
            btnEliminarCategoria.TabIndex = 22;
            btnEliminarCategoria.Text = "ELIMINAR";
            btnEliminarCategoria.UseVisualStyleBackColor = false;
            btnEliminarCategoria.Click += btnEliminarCategoria_Click;
            // 
            // btnGuardarCategoria
            // 
            btnGuardarCategoria.BackColor = SystemColors.ControlLightLight;
            btnGuardarCategoria.Font = new Font("Arial Rounded MT Bold", 18F);
            btnGuardarCategoria.ForeColor = Color.Blue;
            btnGuardarCategoria.Location = new Point(290, 880);
            btnGuardarCategoria.Name = "btnGuardarCategoria";
            btnGuardarCategoria.Size = new Size(299, 68);
            btnGuardarCategoria.TabIndex = 21;
            btnGuardarCategoria.Text = "ACTUALIZAR";
            btnGuardarCategoria.UseVisualStyleBackColor = false;
            btnGuardarCategoria.Click += btnGuardarCategoria_Click;
            // 
            // btnNuevaCategoria
            // 
            btnNuevaCategoria.BackColor = Color.GhostWhite;
            btnNuevaCategoria.Font = new Font("Arial Rounded MT Bold", 18F);
            btnNuevaCategoria.Location = new Point(26, 880);
            btnNuevaCategoria.Name = "btnNuevaCategoria";
            btnNuevaCategoria.Size = new Size(258, 68);
            btnNuevaCategoria.TabIndex = 20;
            btnNuevaCategoria.Text = "AGREGAR";
            btnNuevaCategoria.UseVisualStyleBackColor = false;
            btnNuevaCategoria.Click += btnNuevaCategoria_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Arial Rounded MT Bold", 10F);
            button1.Location = new Point(87, 529);
            button1.Name = "button1";
            button1.Size = new Size(204, 50);
            button1.TabIndex = 23;
            button1.Text = "MENU:";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Arial Rounded MT Bold", 10F);
            button2.Location = new Point(87, 618);
            button2.Name = "button2";
            button2.Size = new Size(204, 65);
            button2.TabIndex = 24;
            button2.Text = "ADMINISTRADOR:";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.GhostWhite;
            label1.Font = new Font("Arial Rounded MT Bold", 18F);
            label1.Location = new Point(828, 0);
            label1.Name = "label1";
            label1.Size = new Size(429, 42);
            label1.TabIndex = 35;
            label1.Text = "LISTA DE PRODUCTOS";
            label1.Click += label1_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(1383, 54);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(52, 49);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 36;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.GhostWhite;
            label2.Font = new Font("Arial Rounded MT Bold", 18F);
            label2.Location = new Point(26, 109);
            label2.Name = "label2";
            label2.Size = new Size(586, 42);
            label2.TabIndex = 37;
            label2.Text = "INFORMACION DEL PRODUCTO";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.GhostWhite;
            label3.Font = new Font("Arial Rounded MT Bold", 14F);
            label3.Location = new Point(26, 275);
            label3.Name = "label3";
            label3.Size = new Size(140, 32);
            label3.TabIndex = 38;
            label3.Text = "CÓDIGO:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.GhostWhite;
            label5.Font = new Font("Arial Rounded MT Bold", 14F);
            label5.Location = new Point(26, 391);
            label5.Name = "label5";
            label5.Size = new Size(148, 32);
            label5.TabIndex = 39;
            label5.Text = "NOMBRE:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.GhostWhite;
            label6.Font = new Font("Arial Rounded MT Bold", 14F);
            label6.Location = new Point(26, 512);
            label6.Name = "label6";
            label6.Size = new Size(194, 32);
            label6.TabIndex = 40;
            label6.Text = "CATEGORÍA:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.GhostWhite;
            label7.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(378, 397);
            label7.Name = "label7";
            label7.Size = new Size(234, 23);
            label7.TabIndex = 41;
            label7.Text = "FOTO DEL PRODUCTO";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial Rounded MT Bold", 18F);
            label8.Location = new Point(191, 126);
            label8.Name = "label8";
            label8.Size = new Size(263, 42);
            label8.TabIndex = 42;
            label8.Text = "CATEGORÍAS";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = SystemColors.InactiveCaption;
            label9.Font = new Font("Arial Rounded MT Bold", 18F);
            label9.Location = new Point(110, 759);
            label9.Name = "label9";
            label9.Size = new Size(429, 42);
            label9.TabIndex = 43;
            label9.Text = "Nombre de la categoría";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.GhostWhite;
            label12.Font = new Font("Arial Rounded MT Bold", 14F);
            label12.Location = new Point(23, 697);
            label12.Name = "label12";
            label12.Size = new Size(174, 32);
            label12.TabIndex = 46;
            label12.Text = "CANTIDAD:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.GhostWhite;
            label13.Font = new Font("Arial Rounded MT Bold", 14F);
            label13.Location = new Point(26, 759);
            label13.Name = "label13";
            label13.Size = new Size(133, 32);
            label13.TabIndex = 47;
            label13.Text = "PRECIO:";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(pictureBox7);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox9);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button2);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(359, 1133);
            panel1.TabIndex = 48;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(6, 512);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(75, 81);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 55;
            pictureBox7.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(6, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(267, 305);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 54;
            pictureBox2.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(10, 621);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(71, 65);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 36;
            pictureBox9.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.GhostWhite;
            panel2.Controls.Add(borracodigo);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(btnGuardar);
            panel2.Controls.Add(cantidadescaneada);
            panel2.Controls.Add(btnEliminar);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(txtPrecio);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(txtCantidad);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnNuevo);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txtBuscar);
            panel2.Controls.Add(txtNombre);
            panel2.Controls.Add(dgvProductos);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txtCodigo);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(cmbCategoria);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(btnFoto);
            panel2.Controls.Add(txtCodigos_barras);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(359, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1945, 1133);
            panel2.TabIndex = 49;
            panel2.Paint += panel2_Paint;
            // 
            // borracodigo
            // 
            borracodigo.Location = new Point(203, 51);
            borracodigo.Name = "borracodigo";
            borracodigo.Size = new Size(150, 31);
            borracodigo.TabIndex = 57;
            borracodigo.TextChanged += borracodigo_TextChanged;
            borracodigo.KeyPress += borracodigo_KeyPress;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(26, 165);
            label11.Name = "label11";
            label11.Size = new Size(68, 25);
            label11.TabIndex = 56;
            label11.Text = "NUEVA";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(203, 164);
            label10.Name = "label10";
            label10.Size = new Size(100, 25);
            label10.TabIndex = 55;
            label10.Text = "CANTIDAD";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(115, 51);
            label4.Name = "label4";
            label4.Size = new Size(81, 25);
            label4.TabIndex = 54;
            label4.Text = "BORRAR";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.InactiveCaption;
            textBox1.Location = new Point(23, 192);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(99, 31);
            textBox1.TabIndex = 53;
            // 
            // cantidadescaneada
            // 
            cantidadescaneada.BackColor = SystemColors.InactiveCaption;
            cantidadescaneada.Location = new Point(203, 192);
            cantidadescaneada.Name = "cantidadescaneada";
            cantidadescaneada.Size = new Size(105, 31);
            cantidadescaneada.TabIndex = 52;
            cantidadescaneada.TextChanged += cantidadescaneada_TextChanged;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = SystemColors.InactiveCaption;
            panel3.Controls.Add(btnNuevaCategoria);
            panel3.Controls.Add(btnGuardarCategoria);
            panel3.Controls.Add(btnEliminarCategoria);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(dgvCategorias);
            panel3.Controls.Add(txtCategoria);
            panel3.Location = new Point(1962, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(342, 1133);
            panel3.TabIndex = 50;
            // 
            // PRODUCTOS
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2304, 1133);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "PRODUCTOS";
            Text = "PRODUCTOS";
            Load += PRODUCTOS_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvProductos;
        private TextBox txtBuscar;
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private ComboBox cmbCategoria;
        private PictureBox pictureBox1;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnFoto;
        private TextBox txtCantidad;
        private TextBox txtCodigos_barras;
        private TextBox txtPrecio;
        private DataGridView dgvCategorias;
        private TextBox txtCategoria;
        private Button btnEliminarCategoria;
        private Button btnGuardarCategoria;
        private Button btnNuevaCategoria;
        private Button button1;
        private Button button2;
        private Label label1;
        private PictureBox pictureBox3;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label12;
        private Label label13;
        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox9;
        private TextBox cantidadescaneada;
        private TextBox textBox1;
        private Panel panel3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox7;
        private Label label11;
        private Label label10;
        private Label label4;
        private TextBox borracodigo;
    }
}
namespace boutiq
{
    partial class lblNota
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(lblNota));
            lblTotal = new Label();
            dgvProductos = new DataGridView();
            button1 = new Button();
            button3 = new Button();
            lblNot = new Label();
            pictureBox1 = new PictureBox();
            btnCortesia = new Button();
            button2 = new Button();
            DINERO = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Arial Rounded MT Bold", 14F);
            lblTotal.Location = new Point(1315, 228);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(99, 32);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "label1";
            lblTotal.Click += label1_Click;
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(337, 279);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 62;
            dgvProductos.Size = new Size(1164, 309);
            dgvProductos.TabIndex = 1;
            // 
            // button1
            // 
            button1.Font = new Font("Arial Rounded MT Bold", 14F);
            button1.Location = new Point(337, 608);
            button1.Name = "button1";
            button1.Size = new Size(230, 94);
            button1.TabIndex = 2;
            button1.Text = "PAGAR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Arial Rounded MT Bold", 14F);
            button3.Location = new Point(92, 21);
            button3.Name = "button3";
            button3.Size = new Size(212, 71);
            button3.TabIndex = 4;
            button3.Text = "REGRESAR";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // lblNot
            // 
            lblNot.AutoSize = true;
            lblNot.Font = new Font("Arial Rounded MT Bold", 14F);
            lblNot.Location = new Point(337, 221);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(99, 32);
            lblNot.TabIndex = 5;
            lblNot.Text = "label1";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(298, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(71, 71);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnCortesia
            // 
            btnCortesia.Font = new Font("Arial Rounded MT Bold", 14F);
            btnCortesia.Location = new Point(1511, 47);
            btnCortesia.Name = "btnCortesia";
            btnCortesia.Size = new Size(330, 106);
            btnCortesia.TabIndex = 7;
            btnCortesia.Text = "Boton Cortesia ";
            btnCortesia.UseVisualStyleBackColor = true;
            btnCortesia.Click += btnCortesia_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Arial Rounded MT Bold", 14F);
            button2.Location = new Point(1239, 608);
            button2.Name = "button2";
            button2.Size = new Size(262, 98);
            button2.TabIndex = 8;
            button2.Text = "PAGAR SIN TIKET";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // DINERO
            // 
            DINERO.Location = new Point(642, 151);
            DINERO.Name = "DINERO";
            DINERO.Size = new Size(150, 31);
            DINERO.TabIndex = 9;
            DINERO.TextChanged += DINERO_TextChanged;
            DINERO.KeyPress += DINERO_KeyPress;
            // 
            // lblNota
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RoyalBlue;
            ClientSize = new Size(1886, 1176);
            Controls.Add(DINERO);
            Controls.Add(button2);
            Controls.Add(btnCortesia);
            Controls.Add(pictureBox1);
            Controls.Add(lblNot);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(dgvProductos);
            Controls.Add(lblTotal);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "lblNota";
            Text = "PAGAR";
            Load += PAGAR_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotal;
        private DataGridView dgvProductos;
        private Button button1;
        private Button button3;
        private Label lblNot;
        private PictureBox pictureBox1;
        private Button btnCortesia;
        private Button button2;
        private TextBox DINERO;
    }
}
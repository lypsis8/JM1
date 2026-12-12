
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.Drawing.Printing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq;
using System.Net;
using System.Net.Mail;
using IOPath = System.IO.Path;
using System.Text;
using V1;


namespace boutiq

{
    public partial class Form1 : Form
    {
        private PRODUCTOS formularioProductos = null;
        public class ClienteDeuda
        {
            public string Nombre { get; set; }
            public decimal Saldo { get; set; }

            public override string ToString()
            {
                return Nombre;
            }
        }

        public class SeleccionarClienteCreditoForm : Form
        {
            private ComboBox cmbClientes;
            private TextBox txtBuscar;
            private TextBox txtNombre;
            private Label lblSaldo;
            private List<ClienteDeuda> clientes;
            private bool actualizando = false;

            public string ClienteSeleccionado { get; private set; }

            public SeleccionarClienteCreditoForm(List<ClienteDeuda> lista)
            {
                clientes = lista;

                Text = "SELECCIONAR CLIENTE PARA CRÉDITO";
                Size = new Size(600, 430);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                BackColor = Color.White;

                Label titulo = new Label();
                titulo.Text = "REGISTRAR CRÉDITO";
                titulo.Font = new System.Drawing.Font(
                    "Arial", 17, FontStyle.Bold);
                titulo.Location = new Point(25, 20);
                titulo.AutoSize = true;
                Controls.Add(titulo);

                // =====================================
                // 1. COMBOBOX DE CLIENTES CON DEUDA
                // =====================================

                Label lblClientes = new Label();
                lblClientes.Text = "CLIENTES QUE YA TIENEN DEUDA:";
                lblClientes.Location = new Point(25, 75);
                lblClientes.AutoSize = true;
                lblClientes.Font = new System.Drawing.Font(
                    "Arial", 10, FontStyle.Bold);
                Controls.Add(lblClientes);

                cmbClientes = new ComboBox();
                cmbClientes.Location = new Point(25, 105);
                cmbClientes.Size = new Size(530, 30);
                cmbClientes.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbClientes.Font = new System.Drawing.Font("Arial", 11);
                cmbClientes.DisplayMember = "Nombre";
                cmbClientes.SelectedIndexChanged += CmbClientes_SelectedIndexChanged;
                Controls.Add(cmbClientes);

                // =====================================
                // 2. BUSCADOR
                // =====================================

                Label lblBuscar = new Label();
                lblBuscar.Text = "BUSCAR CLIENTE:";
                lblBuscar.Location = new Point(25, 155);
                lblBuscar.AutoSize = true;
                lblBuscar.Font = new System.Drawing.Font(
                    "Arial", 10, FontStyle.Bold);
                Controls.Add(lblBuscar);

                txtBuscar = new TextBox();
                txtBuscar.Location = new Point(25, 185);
                txtBuscar.Size = new Size(530, 30);
                txtBuscar.Font = new System.Drawing.Font("Arial", 11);
                txtBuscar.PlaceholderText = "Escribe para filtrar los clientes...";
                txtBuscar.TextChanged += TxtBuscar_TextChanged;
                Controls.Add(txtBuscar);

                // =====================================
                // 3. NOMBRE DEL CLIENTE
                // =====================================

                Label lblNombre = new Label();
                lblNombre.Text = "NOMBRE DEL CLIENTE:";
                lblNombre.Location = new Point(25, 235);
                lblNombre.AutoSize = true;
                lblNombre.Font = new System.Drawing.Font(
                    "Arial", 10, FontStyle.Bold);
                Controls.Add(lblNombre);

                txtNombre = new TextBox();
                txtNombre.Location = new Point(25, 265);
                txtNombre.Size = new Size(530, 30);
                txtNombre.Font = new System.Drawing.Font("Arial", 12);
                Controls.Add(txtNombre);

                // =====================================
                // SALDO PENDIENTE
                // =====================================

                lblSaldo = new Label();
                lblSaldo.Text = "Saldo pendiente: $0.00";
                lblSaldo.Location = new Point(25, 310);
                lblSaldo.AutoSize = true;
                lblSaldo.Font = new System.Drawing.Font(
                    "Arial", 10, FontStyle.Bold);
                lblSaldo.ForeColor = Color.DarkRed;
                Controls.Add(lblSaldo);

                // =====================================
                // BOTONES
                // =====================================

                Button btnAceptar = new Button();
                btnAceptar.Text = "ACEPTAR";
                btnAceptar.Location = new Point(285, 345);
                btnAceptar.Size = new Size(125, 35);
                btnAceptar.BackColor = Color.SeaGreen;
                btnAceptar.ForeColor = Color.White;
                btnAceptar.FlatStyle = FlatStyle.Flat;
                btnAceptar.Click += BtnAceptar_Click;
                Controls.Add(btnAceptar);

                Button btnCancelar = new Button();
                btnCancelar.Text = "CANCELAR";
                btnCancelar.Location = new Point(430, 345);
                btnCancelar.Size = new Size(125, 35);
                btnCancelar.DialogResult = DialogResult.Cancel;
                Controls.Add(btnCancelar);

                AcceptButton = btnAceptar;
                CancelButton = btnCancelar;

                CargarClientes(clientes);

                Shown += (s, e) => txtBuscar.Focus();
            }

            // =====================================
            // CARGAR CLIENTES EN EL COMBOBOX
            // =====================================

            private void CargarClientes(List<ClienteDeuda> lista)
            {
                actualizando = true;

                cmbClientes.DataSource = null;
                cmbClientes.DataSource = lista;
                cmbClientes.DisplayMember = "Nombre";
                cmbClientes.SelectedIndex = -1;

                actualizando = false;
            }

            // =====================================
            // BUSCAR CLIENTES
            // =====================================
            
            private void TxtBuscar_TextChanged(object sender, EventArgs e)
            {
                string buscar = txtBuscar.Text.Trim();

                List<ClienteDeuda> filtrados = clientes
                    .Where(c => c.Nombre.IndexOf(
                        buscar,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                CargarClientes(filtrados);
            }

            // =====================================
            // SELECCIONAR CLIENTE
            // =====================================

            private void CmbClientes_SelectedIndexChanged(
                object sender, EventArgs e)
            {
                if (actualizando)
                    return;

                ClienteDeuda cliente =
                    cmbClientes.SelectedItem as ClienteDeuda;

                if (cliente == null)
                    return;

                txtNombre.Text = cliente.Nombre;

                lblSaldo.Text =
                    "Saldo pendiente: $" + cliente.Saldo.ToString("N2");
            }

            // =====================================
            // ACEPTAR CLIENTE
            // =====================================

            private void BtnAceptar_Click(object sender, EventArgs e)
            {
                string nombre = txtNombre.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MessageBox.Show(
                        "Selecciona o escribe el nombre del cliente.",
                        "Cliente requerido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtNombre.Focus();
                    return;
                }

                ClienteSeleccionado = nombre;

                DialogResult = DialogResult.OK;
                Close();
            }
        }
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                nombre.Focus();
                nombre.SelectAll();
                idProducto = 0;
            }
        }
        private List<ClienteDeuda> ObtenerClientesConDeuda()
        {
            List<ClienteDeuda> lista = new List<ClienteDeuda>();

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
SELECT
    d.cliente_nombre AS cliente,
    SUM(d.total - IFNULL(a.abonado, 0)) AS saldo
FROM luisdeudas d
LEFT JOIN
(
    SELECT
        deuda_id,
        SUM(monto) AS abonado
    FROM luisdeudas_abonos
    GROUP BY deuda_id
) a ON a.deuda_id = d.id
WHERE d.estado = 'PENDIENTE'
GROUP BY d.cliente_nombre
HAVING SUM(d.total - IFNULL(a.abonado, 0)) > 0
ORDER BY d.cliente_nombre ASC";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        ClienteDeuda cliente = new ClienteDeuda();

                        cliente.Nombre = dr["cliente"].ToString();

                        cliente.Saldo = Convert.ToDecimal(dr["saldo"]);

                        lista.Add(cliente);
                    }
                }
            }

            return lista;
        }

        string carpetaFotos = IOPath.Combine(
     Application.StartupPath,
     "FotosProductos");
        int idNota;
        private void ConfigurarDistribucion()
        {
            // Panel lateral
            panel1.Dock = DockStyle.Left;
            panel1.Width = 270;

            // Panel inferior
            panel4.Dock = DockStyle.Bottom;
            panel4.Height = 400;

            // Panel principal
            panel5.Dock = DockStyle.Fill;

            panel1.AutoScroll = false;
            panel4.AutoScroll = false;
            panel5.AutoScroll = false;
        }

        private bool actualizandoCantidad = false;
        private CultureInfo culturaMX = new CultureInfo("en-US");


        public Form1()
        {
            InitializeComponent();
            this.Shown += Form1_Shown;
            ConfigurarDistribucion();
            this.WindowState = FormWindowState.Maximized;

            ConfigurarCarrito();
            nombre.KeyPress -= nombre_KeyPressConsulta;
            nombre.KeyPress += nombre_KeyPressConsulta;
            dgvCarrito.CellEndEdit -= dgvCarrito_CellEndEdit;
            dgvCarrito.CellEndEdit += dgvCarrito_CellEndEdit;

            nombre.KeyDown -= nombre_KeyDown;
            dgvCarrito.CellValidating -= dgvCarrito_CellValidating;
            dgvCarrito.CellValidating += dgvCarrito_CellValidating;

            dgvCarrito.CellBeginEdit -= dgvCarrito_CellBeginEdit;
            dgvCarrito.CellBeginEdit += dgvCarrito_CellBeginEdit;
            nombre.KeyDown += nombre_KeyDown;
            this.Shown += (s, e) =>
            {
                ActivarRegresoAlEscaner(this);
            };

            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            if (!Directory.Exists(carpetaFotos))
                Directory.CreateDirectory(carpetaFotos);
        }

        private void ProgramarRecargaCarrito()
        {
            if (dgvCarrito.IsDisposed)
                return;

            dgvCarrito.BeginInvoke(new Action(() =>
            {
                if (!dgvCarrito.IsDisposed)
                {
                    CargarCarrito();
                }
            }));
        }
        public Form1(int idNotaRecibido)
        {
            InitializeComponent();

            this.Shown += Form1_Shown;
            ConfigurarCarrito();
            ConfigurarDistribucion();
            this.Shown += (s, e) =>
            {
                ActivarRegresoAlEscaner(this);
            };
            nombre.KeyDown -= nombre_KeyDown;
            nombre.KeyDown += nombre_KeyDown;
            nombre.KeyPress -= nombre_KeyPressConsulta;
            dgvCarrito.CellValidating -= dgvCarrito_CellValidating;
            dgvCarrito.CellValidating += dgvCarrito_CellValidating;

            dgvCarrito.CellBeginEdit -= dgvCarrito_CellBeginEdit; dgvCarrito.CellEndEdit -= dgvCarrito_CellEndEdit;
            dgvCarrito.CellEndEdit += dgvCarrito_CellEndEdit;
            dgvCarrito.CellBeginEdit += dgvCarrito_CellBeginEdit;
            nombre.KeyPress += nombre_KeyPressConsulta;

            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;


            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;


            idNota = idNotaRecibido;

            if (!Directory.Exists(carpetaFotos))
                Directory.CreateDirectory(carpetaFotos);
        }
        private void Form1_Shown(object sender, EventArgs e)
        {


            nombre.Focus();
            nombre.SelectionStart = nombre.Text.Length;
        }

        
        private void PrecargarProductos()
        {
            try
            {
                if (formularioProductos == null || formularioProductos.IsDisposed)
                {
                    formularioProductos = new PRODUCTOS();

                    formularioProductos.NombreUsuario = this.NombreUsuario;
                    formularioProductos.TipoUsuario = this.TipoUsuario;

                    // No mostrar PRODUCTOS en la barra de tareas
                    formularioProductos.ShowInTaskbar = false;

                    // Crear y mostrar una vez para ejecutar su evento Load
                    formularioProductos.Show();

                    // Ocultarlo inmediatamente, pero mantenerlo en memoria
                    formularioProductos.Hide();

                    formularioProductos.ShowInTaskbar = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al precargar PRODUCTOS:\n" + ex.Message,
                    "Precarga",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        int idProducto = 0;
        int idNotaActual = 0;
        int folioActual = 0;
        bool cargandoNotas = false;
        public string NombreUsuario = "";
        public string TipoUsuario = "";
        decimal totalNota = 0;
        private System.Drawing.Font fuenteDescuentoCero;
        private System.Drawing.Font fuenteDescuentoAplicado;
        private void ConfigurarCarrito()
        {
            dgvCarrito.ReadOnly = false;

            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.AllowUserToDeleteRows = false;

            dgvCarrito.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            dgvCarrito.MultiSelect = false;

            dgvCarrito.EditMode =
                DataGridViewEditMode.EditOnKeystrokeOrF2;

            // ==========================================
            // EVENTOS
            // ==========================================

            dgvCarrito.CellBeginEdit -= dgvCarrito_CellBeginEdit;
            dgvCarrito.CellBeginEdit += dgvCarrito_CellBeginEdit;

            dgvCarrito.CellEndEdit -= dgvCarrito_CellEndEdit;
            dgvCarrito.CellEndEdit += dgvCarrito_CellEndEdit;

            dgvCarrito.CellFormatting -= dgvCarrito_CellFormatting;
            dgvCarrito.CellFormatting += dgvCarrito_CellFormatting;

            // ==========================================
            // FUENTE PARA LOS DESCUENTOS
            // ==========================================
            // ==========================================
            // FUENTE PARA LOS DESCUENTOS
            // ==========================================

            System.Drawing.Font fuenteBase =
                dgvCarrito.DefaultCellStyle.Font ?? dgvCarrito.Font;

            if (fuenteDescuentoCero != null)
                fuenteDescuentoCero.Dispose();

            if (fuenteDescuentoAplicado != null)
                fuenteDescuentoAplicado.Dispose();

            // Descuento $0: un poco más pequeño
            fuenteDescuentoCero =
                new System.Drawing.Font(
                    fuenteBase.FontFamily,
                    Math.Max(7f, fuenteBase.Size - 2f),
                    System.Drawing.FontStyle.Regular);

            // Descuento aplicado: ligeramente más grande
            fuenteDescuentoAplicado =
                new System.Drawing.Font(
                    fuenteBase.FontFamily,
                    fuenteBase.Size + 0.5f,
                    System.Drawing.FontStyle.Bold);
        }

        public class ConexionBD
        {
            public static MySqlConnection Conectar()
            {
                string cadena = "Server=localhost;Database=juan;Uid=root;Pwd=luis;CharSet=utf8mb4;";
                MySqlConnection conexion = new MySqlConnection(cadena);
                conexion.Open();
                return conexion;
            }
        }

        private decimal AgregarDeudasYAbonosAlPDF(Document doc)
        {
            iTextSharp.text.Font titulo =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    16);

            iTextSharp.text.Font negrita =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    9);

            iTextSharp.text.Font normal =
                FontFactory.GetFont(
                    FontFactory.HELVETICA,
                    9);

            decimal totalDeudasPendientes = 0;
            decimal totalAbonos = 0;

            doc.Add(new Paragraph("\n"));

            // =====================================================
            // DEUDAS PENDIENTES POR CLIENTE
            // =====================================================

            doc.Add(new Paragraph(
                "DEUDAS PENDIENTES",
                titulo));

            doc.Add(new Paragraph(
                "===================================="));

            DataTable dtDeudas = new DataTable();
            DataTable dtAbonos = new DataTable();

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                // ---------------------------------------------
                // CONSULTAR SALDO PENDIENTE DE CADA CLIENTE
                // ---------------------------------------------

                string sqlDeudas = @"
SELECT
    d.cliente_nombre AS cliente,
    SUM(
        d.total - IFNULL(a.abonado, 0)
    ) AS saldo_pendiente
FROM luisdeudas d
LEFT JOIN
(
    SELECT
        deuda_id,
        SUM(monto) AS abonado
    FROM luisdeudas_abonos
    GROUP BY deuda_id
) a ON a.deuda_id = d.id
WHERE d.estado = 'PENDIENTE'
GROUP BY d.cliente_nombre
HAVING SUM(
    d.total - IFNULL(a.abonado, 0)
) > 0
ORDER BY d.cliente_nombre";

                using (MySqlDataAdapter da =
                    new MySqlDataAdapter(sqlDeudas, con))
                {
                    da.Fill(dtDeudas);
                }

                // ---------------------------------------------
                // CONSULTAR ABONOS RECIBIDOS HOY
                // ---------------------------------------------

                string sqlAbonos = @"
SELECT
    d.cliente_nombre AS cliente,
    n.folio AS numero_nota,
    a.fecha AS fecha_abono,
    a.monto AS monto
FROM luisdeudas_abonos a
INNER JOIN luisdeudas d
    ON d.id = a.deuda_id
LEFT JOIN notas n
    ON n.id_nota = d.id_nota
WHERE DATE(a.fecha) = CURDATE()
ORDER BY a.fecha ASC";

                using (MySqlDataAdapter da =
                    new MySqlDataAdapter(sqlAbonos, con))
                {
                    da.Fill(dtAbonos);
                }
            }

            // =====================================================
            // TABLA DE DEUDAS
            // =====================================================

            PdfPTable tablaDeudas = new PdfPTable(2);

            tablaDeudas.WidthPercentage = 100;

            tablaDeudas.SetWidths(
                new float[] { 3f, 1.5f });

            tablaDeudas.AddCell(
                new Phrase("CLIENTE", negrita));

            tablaDeudas.AddCell(
                new Phrase("TOTAL QUE DEBE", negrita));

            foreach (DataRow row in dtDeudas.Rows)
            {
                string cliente =
                    row["cliente"].ToString();

                decimal saldo =
                    Convert.ToDecimal(row["saldo_pendiente"]);

                totalDeudasPendientes += saldo;

                tablaDeudas.AddCell(
                    new Phrase(cliente, normal));

                PdfPCell celdaSaldo =
                    new PdfPCell(
                        new Phrase("$" + saldo.ToString("N2"), normal));

                celdaSaldo.HorizontalAlignment =
                    Element.ALIGN_RIGHT;

                tablaDeudas.AddCell(celdaSaldo);
            }

            if (dtDeudas.Rows.Count == 0)
            {
                doc.Add(new Paragraph(
                    "No hay deudas pendientes.",
                    normal));
            }
            else
            {
                doc.Add(tablaDeudas);
            }

            doc.Add(new Paragraph("\n"));

            Paragraph totalDeudas =
                new Paragraph(
                    "TOTAL GENERAL DE DEUDAS PENDIENTES: $" +
                    totalDeudasPendientes.ToString("N2"),
                    negrita);

            doc.Add(totalDeudas);

            doc.Add(new Paragraph("\n"));

            // =====================================================
            // ABONOS RECIBIDOS DEL DÍA
            // =====================================================

            doc.Add(new Paragraph(
                "ABONOS RECIBIDOS DEL DÍA",
                titulo));

            doc.Add(new Paragraph(
                "===================================="));

            PdfPTable tablaAbonos = new PdfPTable(4);

            tablaAbonos.WidthPercentage = 100;

            tablaAbonos.SetWidths(
                new float[] { 2.5f, 1f, 1.5f, 1.5f });

            tablaAbonos.AddCell(
                new Phrase("CLIENTE", negrita));

            tablaAbonos.AddCell(
                new Phrase("NOTA", negrita));

            tablaAbonos.AddCell(
                new Phrase("HORA", negrita));

            tablaAbonos.AddCell(
                new Phrase("ABONO", negrita));

            foreach (DataRow row in dtAbonos.Rows)
            {
                string cliente =
                    row["cliente"].ToString();

                string folio =
                    row["numero_nota"] == DBNull.Value
                    ? ""
                    : row["numero_nota"].ToString();

                DateTime fecha =
                    Convert.ToDateTime(row["fecha_abono"]);

                decimal monto =
                    Convert.ToDecimal(row["monto"]);

                totalAbonos += monto;

                tablaAbonos.AddCell(
                    new Phrase(cliente, normal));

                tablaAbonos.AddCell(
                    new Phrase(folio, normal));

                tablaAbonos.AddCell(
                    new Phrase(fecha.ToString("HH:mm"), normal));

                PdfPCell celdaMonto =
                    new PdfPCell(
                        new Phrase("$" + monto.ToString("N2"), normal));

                celdaMonto.HorizontalAlignment =
                    Element.ALIGN_RIGHT;

                tablaAbonos.AddCell(celdaMonto);
            }

            if (dtAbonos.Rows.Count == 0)
            {
                doc.Add(new Paragraph(
                    "No se recibieron abonos durante el día.",
                    normal));
            }
            else
            {
                doc.Add(tablaAbonos);
            }

            doc.Add(new Paragraph("\n"));

            Paragraph totalAbonosPDF =
                new Paragraph(
                    "TOTAL DE ABONOS RECIBIDOS HOY: $" +
                    totalAbonos.ToString("N2"),
                    negrita);

            doc.Add(totalAbonosPDF);

            doc.Add(new Paragraph(
                "===================================="));

            doc.Add(new Paragraph("\n"));

            return totalAbonos;
        }

        private void CobrarVenta(bool imprimirTicketRegalo)
        {
            decimal dineroRecibido;
            decimal cambio;

            if (!ObtenerCambio(
                out dineroRecibido,
                out cambio))
            {
                return;
            }

           

            ProcesarPago(false, imprimirTicketRegalo);
        }

        private void CrearNuevaNota()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(
                @"UPDATE notas 
      SET estado='ESPERA' 
      WHERE estado='ABIERTA'", con);

                cmd.ExecuteNonQuery();

                cmd = new MySqlCommand(
                    "SELECT IFNULL(MAX(folio),0)+1 FROM notas", con);

                folioActual = Convert.ToInt32(cmd.ExecuteScalar());

                cmd = new MySqlCommand(
                @"INSERT INTO notas
    (
        folio,
        estado,
        subtotal,
        total
    )
    VALUES
    (
        @folio,
        'ABIERTA',
        0,
        0
    )", con);

                cmd.Parameters.AddWithValue("@folio", folioActual);

                cmd.ExecuteNonQuery();

                idNotaActual = (int)cmd.LastInsertedId;

                lblNota.Text = "NOTA # " + folioActual;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }


        private void CargarCategorias()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT id_categoria, nombre FROM categorias ORDER BY nombre", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                // TODO
                DataRow todo = dt.NewRow();
                todo["id_categoria"] = 0;
                todo["nombre"] = "Todo";
                dt.Rows.InsertAt(todo, 0);

                comboCategoria.DataSource = dt;

                comboCategoria.DisplayMember = "nombre";
                comboCategoria.ValueMember = "id_categoria";
            }
        }




        private void BuscarProductos()
        {
            string textoBuscar = nombre.Text.Trim();

            if (textoBuscar == "Buscar producto...")
                textoBuscar = "";

            string codigoNormalizado = textoBuscar.TrimStart('0');

            if (string.IsNullOrEmpty(codigoNormalizado))
                codigoNormalizado = "0";

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
SELECT
    p.id_producto,
    LEFT(p.codigo, 5) AS codigo,
    p.nombre,
    c.nombre AS Categoria,
    p.cantidad AS Existencia,
    p.precio AS Precio
FROM productos p
INNER JOIN categorias c
    ON p.id_categoria = c.id_categoria
WHERE
(
    -- CÓDIGO DEL PRODUCTO
    p.codigo LIKE @buscar

    OR TRIM(LEADING '0' FROM p.codigo)
       LIKE @buscarNormalizado

    -- NOMBRE
    OR p.nombre LIKE @buscar

    -- CÓDIGO DE BARRAS EXACTO ORIGINAL
    OR FIND_IN_SET(
        @codigoExacto,
        REPLACE(IFNULL(p.codigos_barras, ''), ' ', '')
    ) > 0

    -- CÓDIGO DE BARRAS IGNORANDO CEROS INICIALES
    OR FIND_IN_SET(
        @codigoNormalizado,
        REGEXP_REPLACE(
            REPLACE(IFNULL(p.codigos_barras, ''), ' ', ''),
            '(^|,)0+',
            '$1'
        )
    ) > 0

    -- CÓDIGOS DE BARRAS PARCIALES
    OR REPLACE(IFNULL(p.codigos_barras, ''), ' ', '')
       LIKE @buscar

    OR REGEXP_REPLACE(
        REPLACE(IFNULL(p.codigos_barras, ''), ' ', ''),
        '(^|,)0+',
        '$1'
    ) LIKE @buscarNormalizado
)
AND
(
    @categoria = 0
    OR p.id_categoria = @categoria
)
ORDER BY
    CASE
        WHEN p.codigo = @codigoExacto THEN 0

        WHEN TRIM(LEADING '0' FROM p.codigo)
             = @codigoNormalizado THEN 1

        WHEN FIND_IN_SET(
            @codigoExacto,
            REPLACE(IFNULL(p.codigos_barras, ''), ' ', '')
        ) > 0 THEN 2

        WHEN FIND_IN_SET(
            @codigoNormalizado,
            REGEXP_REPLACE(
                REPLACE(IFNULL(p.codigos_barras, ''), ' ', ''),
                '(^|,)0+',
                '$1'
            )
        ) > 0 THEN 3

        ELSE 4
    END,
    p.nombre";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                da.SelectCommand.Parameters.AddWithValue(
                    "@buscar", "%" + textoBuscar + "%");

                da.SelectCommand.Parameters.AddWithValue(
                    "@buscarNormalizado", "%" + codigoNormalizado + "%");

                da.SelectCommand.Parameters.AddWithValue(
                    "@codigoExacto", textoBuscar);

                da.SelectCommand.Parameters.AddWithValue(
                    "@codigoNormalizado", codigoNormalizado);

                int categoria = 0;

                if (comboCategoria.SelectedValue != null)
                {
                    int.TryParse(
                        comboCategoria.SelectedValue.ToString(),
                        out categoria);
                }

                da.SelectCommand.Parameters.AddWithValue(
                    "@categoria", categoria);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns.Contains("id_producto"))
                    dataGridView1.Columns["id_producto"].Visible = false;

                dataGridView1.Columns["codigo"].HeaderText = "Código";
                dataGridView1.Columns["nombre"].HeaderText = "Producto";
                dataGridView1.Columns["Categoria"].HeaderText = "Categoría";
                dataGridView1.Columns["Existencia"].HeaderText = "Existencia";
                dataGridView1.Columns["Precio"].HeaderText = "Precio";

                lblResultados.Text =
                    "Productos encontrados: " + dt.Rows.Count;
            }
        }




        //        private void CargarVariantes()
        //        {
        //            using (MySqlConnection con = ConexionBD.Conectar())
        //            {
        //                string sql = @"

        //SELECT
        //id_inventario,

        //talla AS Tamaño,

        //color AS Sabor,

        //cantidad AS Cantidad,

        //precio AS Precio

        //FROM inventario

        //WHERE id_producto=@id

        //AND
        //(
        //talla LIKE @buscar
        //OR color LIKE @buscar
        //OR @buscar='%%'
        //)

        //ORDER BY talla,color";

        //                MySqlDataAdapter da =
        //                    new MySqlDataAdapter(sql, con);

        //                da.SelectCommand.Parameters.AddWithValue(
        //                    "@id",
        //                    idProducto);

        //                da.SelectCommand.Parameters.AddWithValue(
        //                    "@buscar",
        //                    "%" + nombre.Text.Trim() + "%");

        //                DataTable dt = new DataTable();

        //                da.Fill(dt);

        //                //-----------------------------------------------------
        //                // Si no encontró por tamaño o sabor,
        //                // muestra todas las variantes del producto.
        //                //-----------------------------------------------------

        //                if (dt.Rows.Count == 0)
        //                {
        //                    sql = @"SELECT
        //id_inventario,

        //talla AS Tamaño,

        //color AS Sabor,

        //cantidad AS Cantidad,

        //precio AS Precio

        //FROM inventario

        //WHERE id_producto=@id

        //ORDER BY talla,color";

        //                    da = new MySqlDataAdapter(sql, con);

        //                    da.SelectCommand.Parameters.AddWithValue(
        //                        "@id",
        //                        idProducto);

        //                    dt = new DataTable();

        //                    da.Fill(dt);
        //                }

        //                dataGridView2.DataSource = dt;

        //                dataGridView2.Columns["id_inventario"].Visible = false;
        //                dataGridView2.Columns["Precio"].Visible = false;
        //            }
        //        }
        private void RegresarAlEscaner(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                nombre.Focus();
                nombre.SelectionStart = nombre.Text.Length;
                nombre.SelectionLength = 0;

                idProducto = 0;
            }
        }

        private void ActivarRegresoAlEscaner(Control control)
        {
            control.MouseUp -= RegresarAlEscaner;
            control.MouseUp += RegresarAlEscaner;

            foreach (Control hijo in control.Controls)
            {
                ActivarRegresoAlEscaner(hijo);
            }
        }
        private void RecargarCarritoSeguro()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke(new Action(() =>
            {
                if (!IsDisposed)
                    CargarCarrito();
            }));
        }
        private void GenerarPDFInventario(DataTable dt)
        {
            string carpetaFotos = IOPath.Combine(
    Application.StartupPath,
    "FotosProductos");

            string rutaPDF = IOPath.Combine(
                Application.StartupPath,
                "Inventario.pdf");

            Document doc = new Document(PageSize.A4);

            PdfWriter.GetInstance(
                doc,
                new FileStream(rutaPDF, FileMode.Create));

            doc.Open();

            // ============================================================
            // ENCABEZADO
            // ============================================================

            PdfPTable tablaEncabezado =
                new PdfPTable(2);

            tablaEncabezado.WidthPercentage = 100;

            tablaEncabezado.SetWidths(
                new float[] { 1.5f, 3f });

            string rutaLogo = IOPath.Combine(
                Application.StartupPath,
                "FotosProductos",
                "logo.jpg");

            PdfPCell celdaLogo;

            if (File.Exists(rutaLogo))
            {
                iTextSharp.text.Image logo =
                    iTextSharp.text.Image.GetInstance(
                        rutaLogo);

                logo.ScaleToFit(160f, 160f);

                celdaLogo =
                    new PdfPCell(logo);
            }
            else
            {
                celdaLogo =
                    new PdfPCell(new Phrase(""));
            }

            celdaLogo.Border =
                PdfPCell.NO_BORDER;

            celdaLogo.VerticalAlignment =
                Element.ALIGN_MIDDLE;

            celdaLogo.HorizontalAlignment =
                Element.ALIGN_LEFT;

            tablaEncabezado.AddCell(celdaLogo);

            iTextSharp.text.Font titulo =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    18);

            Paragraph encabezado =
                new Paragraph(
                    "Boutique\nJM",
                    titulo);

            encabezado.Alignment =
                Element.ALIGN_LEFT;

            PdfPCell celdaTexto =
                new PdfPCell(encabezado);

            celdaTexto.Border =
                PdfPCell.NO_BORDER;

            celdaTexto.VerticalAlignment =
                Element.ALIGN_MIDDLE;

            tablaEncabezado.AddCell(celdaTexto);

            doc.Add(tablaEncabezado);

            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph(
                "REPORTE GENERAL DE INVENTARIO"));

            doc.Add(new Paragraph(
                "Fecha: " +
                DateTime.Now.ToString(
                    "dd/MM/yyyy HH:mm:ss")));

            doc.Add(new Paragraph(
                "===================================="));

            doc.Add(new Paragraph("\n"));

            // ============================================================
            // INVENTARIO ACTUAL DE PRODUCTOS
            // ============================================================
            // ============================================================
            // INVENTARIO ACTUAL AGRUPADO POR CATEGORÍA
            // ============================================================

            iTextSharp.text.Font tituloCategoria =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    16);

            iTextSharp.text.Font normal =
                FontFactory.GetFont(
                    FontFactory.HELVETICA,
                    9);

            iTextSharp.text.Font negrita =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    9);

            doc.Add(new Paragraph(
                "INVENTARIO ACTUAL POR CATEGORÍA",
                tituloCategoria));

            doc.Add(new Paragraph(
                "===================================="));

            int categoriaActual = -1;
            decimal totalPiezasInventario = 0;

            foreach (DataRow row in dt.Rows)
            {
                int idCategoria = row["id_categoria"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(row["id_categoria"]);

                string categoria = row["Categoria"] == DBNull.Value
                    ? "SIN CATEGORÍA"
                    : row["Categoria"].ToString();

                if (categoriaActual != idCategoria)
                {
                    categoriaActual = idCategoria;

                    doc.Add(new Paragraph("\n"));

                    Paragraph encabezadoCategoria =
                        new Paragraph(
                            categoria.ToUpper(),
                            tituloCategoria);

                    encabezadoCategoria.Alignment =
                        Element.ALIGN_LEFT;

                    doc.Add(encabezadoCategoria);

                    PdfPTable tablaCategoria =
                        new PdfPTable(4);

                    tablaCategoria.WidthPercentage = 100;

                    tablaCategoria.SetWidths(
                        new float[] { 3f, 1.5f, 1.5f, 1.5f });

                    tablaCategoria.AddCell(new Phrase("Producto", negrita));
                    tablaCategoria.AddCell(new Phrase("Código", negrita));
                    tablaCategoria.AddCell(new Phrase("Existencia", negrita));
                    tablaCategoria.AddCell(new Phrase("Precio", negrita));

                    foreach (DataRow producto in dt.Rows)
                    {
                        int id = producto["id_categoria"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(producto["id_categoria"]);

                        if (id != categoriaActual)
                            continue;

                        string nombre = producto["nombre"].ToString();

                        string codigo = producto["codigo"] == DBNull.Value
                            ? ""
                            : producto["codigo"].ToString();

                        int cantidad = producto["cantidad"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(producto["cantidad"]);

                        decimal precio = producto["precio"] == DBNull.Value
                            ? 0
                            : Convert.ToDecimal(producto["precio"]);

                        totalPiezasInventario += cantidad;

                        tablaCategoria.AddCell(new Phrase(nombre, normal));
                        tablaCategoria.AddCell(new Phrase(codigo, normal));
                        tablaCategoria.AddCell(new Phrase(cantidad.ToString(), normal));
                        tablaCategoria.AddCell(new Phrase("$" + precio.ToString("N2"), normal));
                    }

                    doc.Add(tablaCategoria);
                }
            }

            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph(
                "TOTAL GENERAL DE PIEZAS EN INVENTARIO: " +
                totalPiezasInventario.ToString("N0"),
                negrita));

            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph(
                "RESUMEN DEL DÍA"));
            // ============================================================
            // VENTAS AGRUPADAS POR CATEGORÍA
            // ============================================================

            AgregarVentasPorCategoriaAlPDF(doc);
            decimal totalAbonosDia =
    AgregarDeudasYAbonosAlPDF(doc);
            doc.Add(new Paragraph(
                "===================================="));

            string empleado =
                string.IsNullOrWhiteSpace(NombreUsuario)
                ? "No identificado"
                : NombreUsuario;

            doc.Add(new Paragraph(
                "Empleado: " + empleado));

            decimal ventasNormales = 0;
            decimal valorCortesias = 0;
            decimal gastos = 0;
            decimal ganancia = 0;

            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                // ========================================================
                // TOTAL VENTAS NORMALES
                // ========================================================

                MySqlCommand cmdVentas =
                    new MySqlCommand(
                        @"SELECT IFNULL(SUM(total),0)
              FROM ventas
              WHERE DATE(fecha)=CURDATE()
              AND tipo_venta='NORMAL'",
                        con);

                ventasNormales =
                    Convert.ToDecimal(
                        cmdVentas.ExecuteScalar());

                // ========================================================
                // VALOR DE CORTESÍAS
                // ========================================================

                MySqlCommand cmdCortesias =
                    new MySqlCommand(
                        @"SELECT IFNULL(SUM(total),0)
              FROM ventas
              WHERE DATE(fecha)=CURDATE()
              AND tipo_venta='CORTESIA'",
                        con);

                valorCortesias =
                    Convert.ToDecimal(
                        cmdCortesias.ExecuteScalar());

                // ========================================================
                // GASTOS
                // ========================================================

                MySqlCommand cmdGastos =
                    new MySqlCommand(
                        @"SELECT IFNULL(SUM(monto),0)
              FROM gastos
              WHERE DATE(fecha)=CURDATE()",
                        con);

                gastos =
                    Convert.ToDecimal(
                        cmdGastos.ExecuteScalar());

                // ========================================================
                // GANANCIA
                // LAS CORTESÍAS NO CUENTAN COMO DINERO
                // ========================================================

                ganancia =
                    ventasNormales + gastos;

                doc.Add(new Paragraph(
                    "VENTAS NORMALES: $" +
                    ventasNormales.ToString("N2")));

                doc.Add(new Paragraph(
                    "CORTESÍAS: $" +
                    valorCortesias.ToString("N2") +
                    " (NO COBRADAS)"));

                doc.Add(new Paragraph(
                    "GASTOS: $" +
                    gastos.ToString("N2")));

                doc.Add(new Paragraph(
                    "GANANCIA: $" +
                    ganancia.ToString("N2")));

                doc.Add(new Paragraph("\n"));

                // ========================================================
                // VENTAS NORMALES
                // ========================================================

                // ========================================================
                // TOTAL VENTAS NORMALES
                // ========================================================


                // Declarar cmd para las consultas posteriores
                MySqlCommand cmd;

                // ========================================================
                // TOTAL VENTAS NORMALES
                // ========================================================




                doc.Add(new Paragraph("\n"));

                // ========================================================
                // CORTESÍAS
                // ========================================================

                doc.Add(new Paragraph(
                    "CORTESÍAS"));

                doc.Add(new Paragraph(
                    "===================================="));

                doc.Add(new Paragraph(
                    "Productos entregados sin cobro."));

                PdfPTable tablaCortesias =
                    new PdfPTable(7);

                tablaCortesias.WidthPercentage = 100;

                tablaCortesias.SetWidths(
                    new float[]
                    {
            3f,
            1f,
            1.3f,
            1f,
            1.3f,
            1.5f,
            1.3f
                    });

                tablaCortesias.AddCell("Producto");
                tablaCortesias.AddCell("Tamaño");
                tablaCortesias.AddCell("Sabor");
                tablaCortesias.AddCell("Cantidad");
                tablaCortesias.AddCell("Precio");
                tablaCortesias.AddCell("Valor");
                tablaCortesias.AddCell("Total");

                MySqlCommand cmdCortesiaDetalle =
                    new MySqlCommand(
                        @"SELECT
                vd.nombre_producto,
                vd.talla,
                vd.color,
                vd.cantidad,
                vd.precio,
                vd.subtotal

              FROM ventas_detalle vd

              INNER JOIN ventas v
              ON vd.id_venta = v.id_venta

              WHERE DATE(v.fecha)=CURDATE()
              AND v.tipo_venta='CORTESIA'

              ORDER BY vd.nombre_producto",
                        con);

                using (MySqlDataReader dr =
                    cmdCortesiaDetalle.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        tablaCortesias.AddCell(
                            dr["nombre_producto"].ToString());

                        tablaCortesias.AddCell(
                            dr["talla"].ToString());

                        tablaCortesias.AddCell(
                            dr["color"].ToString());

                        tablaCortesias.AddCell(
                            dr["cantidad"].ToString());

                        tablaCortesias.AddCell(
                            "$" +
                            Convert.ToDecimal(
                                dr["precio"])
                            .ToString("N2"));

                        tablaCortesias.AddCell(
                            "$" +
                            Convert.ToDecimal(
                                dr["subtotal"])
                            .ToString("N2"));

                        // NO SE COBRA
                        tablaCortesias.AddCell(
                            "$0.00");
                    }
                }

                doc.Add(tablaCortesias);

                doc.Add(new Paragraph("\n"));

                // ========================================================
                // TOTAL CORTESÍAS
                // ========================================================

                doc.Add(new Paragraph(
                    "TOTAL DE CORTESÍAS: $" +
                    valorCortesias.ToString("N2") +
                    " (VALOR DE PRODUCTOS REGALADOS)"));

                doc.Add(new Paragraph(
                    "TOTAL COBRADO POR CORTESÍAS: $0.00"));

                doc.Add(new Paragraph("\n"));

                // ========================================================
                // GASTOS
                // ========================================================

                doc.Add(new Paragraph(
                    "GASTOS DEL DÍA"));

                PdfPTable tablaGastos =
                    new PdfPTable(3);

                tablaGastos.WidthPercentage = 100;

                tablaGastos.SetWidths(
                    new float[]
                    {
            3f,
            1.5f,
            1.5f
                    });

                tablaGastos.AddCell("Concepto");
                tablaGastos.AddCell("Hora");
                tablaGastos.AddCell("Monto");

                cmd =
                    new MySqlCommand(
                        @"SELECT
                concepto,
                monto,
                fecha

              FROM gastos

              WHERE DATE(fecha)=CURDATE()

              ORDER BY fecha",
                        con);

                using (MySqlDataReader dr =
                    cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        tablaGastos.AddCell(
                            dr["concepto"].ToString());

                        tablaGastos.AddCell(
                            Convert.ToDateTime(
                                dr["fecha"])
                            .ToString("HH:mm"));

                        tablaGastos.AddCell(
                            "$" +
                            Convert.ToDecimal(
                                dr["monto"])
                            .ToString("N2"));
                    }
                }



                doc.Add(tablaGastos);

                // ==========================================
                // HISTORIAL DE MODIFICACIONES DE INVENTARIO
                // ==========================================

                DataTable historial =
                    ObtenerHistorialInventario();

                AgregarHistorialAlPDF(
                    doc,
                    historial);


                doc.Add(new Paragraph("\n"));

                // ========================================================
                // RESUMEN FINAL
                // ========================================================

                doc.Add(new Paragraph(
                    "===================================="));

                doc.Add(new Paragraph(
                    "RESUMEN FINAL"));

                doc.Add(new Paragraph(
                    "Ventas normales cobradas: $" +
                    ventasNormales.ToString("N2")));
                doc.Add(new Paragraph(
    "Abonos recibidos del día: $" +
    totalAbonosDia.ToString("N2")));

                doc.Add(new Paragraph(
                    "TOTAL INGRESADO A CAJA: $" +
                    (ventasNormales + totalAbonosDia).ToString("N2")));

                doc.Add(new Paragraph(
                    "Valor de productos en cortesía: $" +
                    valorCortesias.ToString("N2")));

                doc.Add(new Paragraph(
                    "Cobrado por cortesías: $0.00"));

                doc.Add(new Paragraph(
                    "Gastos: $" +
                    gastos.ToString("N2")));

                doc.Add(new Paragraph(
                    "GANANCIA REAL: $" +
                    ganancia.ToString("N2")));

                doc.Add(new Paragraph(
                    "===================================="));
            }

            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph(
                "Reporte generado automáticamente por L&P Sistemas, " +
                "Fecha del reporte " +
                DateTime.Now.ToString(
                    "dd/MM/yyyy HH:mm:ss")));

            doc.Close();

        }

        private void AgregarVentasPorCategoriaAlPDF(Document doc)
        {
            iTextSharp.text.Font tituloCategoria =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    16);

            iTextSharp.text.Font negrita =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    10);

            iTextSharp.text.Font normal =
                FontFactory.GetFont(
                    FontFactory.HELVETICA,
                    9);

            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph(
                "VENTAS DEL DÍA POR CATEGORÍA",
                tituloCategoria));

            doc.Add(new Paragraph(
                "===================================="));

            decimal totalGeneralVentas = 0;

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
SELECT
    p.id_categoria,
    COALESCE(c.nombre, 'SIN CATEGORÍA') AS Categoria,
    vd.nombre_producto,
    SUM(vd.cantidad) AS cantidad,
    SUM(vd.subtotal) AS total
FROM ventas_detalle vd
INNER JOIN ventas v
    ON vd.id_venta = v.id_venta
LEFT JOIN productos p
    ON vd.id_producto = p.id_producto
LEFT JOIN categorias c
    ON p.id_categoria = c.id_categoria
WHERE DATE(v.fecha) = CURDATE()
AND v.tipo_venta = 'NORMAL'
GROUP BY
    p.id_categoria,
    c.nombre,
    vd.id_producto,
    vd.nombre_producto
ORDER BY
    CASE WHEN p.id_categoria IS NULL THEN 1 ELSE 0 END,
    p.id_categoria ASC,
    vd.nombre_producto ASC";

                DataTable dt = new DataTable();

                using (MySqlDataAdapter da =
                    new MySqlDataAdapter(sql, con))
                {
                    da.Fill(dt);
                }

                int categoriaActual = -1;
                decimal totalCategoria = 0;

                PdfPTable tabla = null;

                foreach (DataRow row in dt.Rows)
                {
                    int idCategoria = row["id_categoria"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(row["id_categoria"]);

                    string categoria = row["Categoria"].ToString();

                    if (categoriaActual != idCategoria)
                    {
                        if (tabla != null)
                        {
                            doc.Add(tabla);

                            doc.Add(new Paragraph(
                                "TOTAL DE CATEGORÍA: $" +
                                totalCategoria.ToString("N2"),
                                negrita));

                            doc.Add(new Paragraph("\n"));
                        }

                        categoriaActual = idCategoria;
                        totalCategoria = 0;

                        Paragraph encabezado =
                            new Paragraph(
                                categoria.ToUpper(),
                                tituloCategoria);

                        encabezado.Alignment =
                            Element.ALIGN_LEFT;

                        doc.Add(encabezado);

                        tabla = new PdfPTable(3);
                        tabla.WidthPercentage = 100;

                        tabla.SetWidths(
                            new float[] { 3f, 1.5f, 2f });

                        tabla.AddCell(new Phrase("Producto", negrita));
                        tabla.AddCell(new Phrase("Vendido", negrita));
                        tabla.AddCell(new Phrase("Importe", negrita));
                    }

                    string nombre = row["nombre_producto"].ToString();

                    int cantidad = Convert.ToInt32(row["cantidad"]);

                    decimal subtotal = Convert.ToDecimal(row["total"]);

                    tabla.AddCell(new Phrase(nombre, normal));
                    tabla.AddCell(new Phrase(cantidad.ToString(), normal));
                    tabla.AddCell(new Phrase("$" + subtotal.ToString("N2"), normal));

                    totalCategoria += subtotal;
                    totalGeneralVentas += subtotal;
                }

                if (tabla != null)
                {
                    doc.Add(tabla);

                    doc.Add(new Paragraph(
                        "TOTAL DE CATEGORÍA: $" +
                        totalCategoria.ToString("N2"),
                        negrita));
                }

                if (dt.Rows.Count == 0)
                {
                    doc.Add(new Paragraph(
                        "No se registraron ventas normales el día de hoy.",
                        normal));
                }
            }

            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph(
                "===================================="));

            doc.Add(new Paragraph(
                "TOTAL GENERAL DE VENTAS: $" +
                totalGeneralVentas.ToString("N2"),
                tituloCategoria));

            doc.Add(new Paragraph(
                "===================================="));
        }
        private void EnviarCorreo()
        {
            string rutaPDF = IOPath.Combine(
                Application.StartupPath,
                "Inventario.pdf");

            if (!File.Exists(rutaPDF))
            {
                throw new Exception(
                    "No se encontró el archivo Inventario.pdf.");
            }

            List<string> lista =
                ObtenerCorreos();

            if (lista.Count == 0)
            {
                throw new Exception(
                    "No hay correos registrados para enviar el reporte.");
            }

            using (MailMessage correo =
                new MailMessage())
            {
                correo.From =
                    new MailAddress(
                        "sistemaslyp6@gmail.com");

                foreach (string c in lista)
                {
                    if (!string.IsNullOrWhiteSpace(c))
                    {
                        correo.To.Add(c.Trim());
                    }
                }

                if (correo.To.Count == 0)
                {
                    throw new Exception(
                        "No hay correos válidos registrados.");
                }

                correo.Subject =
                    "Reporte diario - BOUTIQUE JM";

                correo.Body =
                    "Buen día.\n\n" +
                    "Se adjunta el reporte diario de " +
                    "BOUTIQUE JM.\n\n" +
                    "El reporte contiene:\n" +
                    "- Inventario actual\n" +
                    "- Ventas del día\n" +
                    "- Gastos del día\n" +
                    "- Ganancia del día\n\n" +
                    "Empleado: " +
                    (string.IsNullOrWhiteSpace(NombreUsuario)
                        ? "No identificado"
                        : NombreUsuario) +
                    "\n\n" +
                    "BOUTIQUE JM";

                correo.Attachments.Add(
                    new Attachment(rutaPDF));

                using (SmtpClient smtp =
                    new SmtpClient(
                        "smtp.gmail.com",
                        587))
                {
                    smtp.Credentials =
                        new NetworkCredential(
                            "sistemaslyp6@gmail.com",
                            "xnas jfiw jfkx opvl");

                    smtp.EnableSsl = true;

                    smtp.Send(correo);
                }
            }
        }

        private DataTable ObtenerInventarioCompleto()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
SELECT
    p.id_producto,
    p.id_categoria,
    COALESCE(
        NULLIF(
            TRIM(SUBSTRING_INDEX(IFNULL(p.codigos_barras, ''), ',', 1)),
            ''
        ),
        p.codigo
    ) AS codigo,
    p.nombre,
    p.foto,
    c.nombre AS Categoria,
    p.cantidad,
    p.precio
FROM productos p
LEFT JOIN categorias c
    ON p.id_categoria = c.id_categoria
ORDER BY
    p.id_categoria ASC,
    p.nombre ASC";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }
        private List<string> ObtenerCorreos()
        {
            List<string> lista =
                new List<string>();

            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                string sql =
                    "SELECT correo FROM correos";

                MySqlCommand cmd =
                    new MySqlCommand(
                        sql,
                        con);

                MySqlDataReader dr =
                    cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(
                        dr.GetString("correo"));
                }
            }

            return lista;
        }

        private void CargarCorreos()
        {
            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                string sql =
                    "SELECT id_correo, correo FROM correos";

                MySqlDataAdapter da =
                    new MySqlDataAdapter(
                        sql,
                        con);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource =
                    dt;
            }
        }
        private void AbrirCajaRegistradora()
        {
            string impresora =
                "juan";

            byte[] abrirCaja =
                new byte[]
                {
                27,
                112,
                0,
                25,
                250
                };

            bool ok =
                RawPrinterHelper.SendBytesToPrinter(
                    impresora,
                    abrirCaja);

            if (!ok)
            {

            }
        }
        private void ImprimirTicketRegalo()
        {



            string printer = "juan";

            // ==============================
            // REINICIAR IMPRESORA
            // ==============================

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.ASCII.GetBytes("\x1B\x40"));

            // ==============================
            // NOTA ARRIBA A LA IZQUIERDA
            // ==============================

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.ASCII.GetBytes("\x1B\x61\x00"));

            string encabezadoNota =
                "NOTA #" + idNotaActual + "\n\n";

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.GetEncoding(437)
                    .GetBytes(encabezadoNota));

            // ==============================
            // LOGO
            // ==============================

            Bitmap logo =
                Properties.Resources.ELRAYO;

            Bitmap logoGrande =
                new Bitmap(
                    logo,
                    new Size(450, 300));

            byte[] logoBytes =
                EscPosImage.FromBitmap(
                    logoGrande);

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                logoBytes);

            // ==============================
            // TEXTO
            // ==============================

            StringBuilder t =
                new StringBuilder();

            t.Append("\x1B\x74\x00");

            // ==============================
            // ENCABEZADO CENTRADO
            // ==============================

            t.Append("\x1B\x61\x01");

            t.AppendLine("BOUTIQUE-JM");
            t.AppendLine("José Corona esq. Ignacio Ayala,Huetamo,Michoacan, 61940");
            t.AppendLine("TEL:435 107 3255 Y 435 107 3223");
            t.AppendLine("SIGUENOS EN FACEBOOK");
            t.AppendLine("COMO BOUTIQUE-JM");

            t.AppendLine("");

            // ==============================
            // INFORMACIÓN
            // ==============================

            t.Append("\x1B\x61\x00");

            t.AppendLine(
                "-----------------------------------------------");

            t.AppendLine(
                "Fecha: " +
                DateTime.Now.ToString(
                    "dd/MM/yyyy HH:mm"));

            t.AppendLine(
                "Atendió: " +
                NombreUsuario);

            t.AppendLine(
                "-----------------------------------------------");

            // ==============================
            // ENCABEZADOS
            // ==============================

            t.AppendLine(
                "PRODUCTO".PadRight(35) +
                "PZAS".PadLeft(8));

            t.AppendLine(
                "-----------------------------------------------");

            // ==============================
            // PRODUCTOS
            // ==============================

            // ==============================
            // PRODUCTOS
            // ==============================

            foreach (DataGridViewRow row in dgvCarrito.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string producto =
                    row.Cells["nombre"]
                        .Value?.ToString() ?? "";

                int cantidad =
                    Convert.ToInt32(
                        row.Cells["cantidad"].Value);

                // Nombre del producto a la izquierda
                if (producto.Length > 35)
                {
                    producto = producto.Substring(0, 35);
                }

                // Cantidad alineada debajo de PZAS
                t.AppendLine(
                    producto.PadRight(35) +
                    cantidad.ToString().PadLeft(8));
            }
            // ==============================
            // SIN PRECIOS NI TOTAL
            // ==============================

            t.AppendLine(
                "-----------------------------------------------");

            // ==============================
            // FRASE FINAL
            // ==============================

            t.Append("\x1B\x61\x01");

            t.AppendLine("");
            t.AppendLine("");
            t.AppendLine("TICKET DE REGALO");
            t.AppendLine("");
            t.AppendLine("GRACIAS POR TU PREFERENCIA");
            t.AppendLine("JM - ESTILO Y DISTINCION");
            t.AppendLine("");
            t.AppendLine("");
            t.AppendLine("");

            // ==============================
            // IMPRIMIR
            // ==============================

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.GetEncoding(437)
                    .GetBytes(t.ToString()));

            // ==============================
            // CORTAR PAPEL
            // ==============================

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.ASCII.GetBytes(
                    "\x1D\x56\x41\x10"));


        }
        private void ImprimirTicket(bool cortesia)
        {
            string printer = "juan";

            // ==============================
            // REINICIAR IMPRESORA
            // ==============================

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.ASCII.GetBytes("\x1B\x40"));

            // ==============================
            // NOTA ARRIBA A LA IZQUIERDA
            // ==============================

            // ==============================
            // NOTA ARRIBA A LA IZQUIERDA
            // ==============================

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.ASCII.GetBytes("\x1B\x61\x00"));

            string encabezadoNota = "NOTA #" + idNotaActual + "\n\n";

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.GetEncoding(437)
                .GetBytes(encabezadoNota));

            // ==============================
            // LOGO
            // ==============================

            Bitmap logo =
                Properties.Resources.ELRAYO;

            Bitmap logoGrande =
                new Bitmap(
                    logo,
                    new Size(450, 300));

            byte[] logoBytes =
                EscPosImage.FromBitmap(
                    logoGrande);

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                logoBytes);

            // ==============================
            // TEXTO
            // ==============================

            StringBuilder t =
                new StringBuilder();

            t.Append("\x1B\x74\x00");

            // ==============================
            // ENCABEZADO CENTRADO
            // ==============================

            t.Append("\x1B\x61\x01");

            t.AppendLine("BOUTIQUE-JM");
            t.AppendLine("José Corona esq. Ignacio Ayala,Huetamo,Michoacan, 61940");
            t.AppendLine("TEL:435 107 3255 Y 435 107 3223");
            t.AppendLine("SIGUENOS EN FACEBOOK");
            t.AppendLine("COMO BOUTIQUE-JM");


            if (cortesia)
            {

            }
            else
            {

            }

            t.AppendLine("");

            // ==============================
            // INFORMACIÓN
            // ==============================

            t.Append("\x1B\x61\x00");

            t.AppendLine(
                "-----------------------------------------------");

            t.AppendLine(
                "Fecha: " +
                DateTime.Now.ToString(
                    "dd/MM/yyyy HH:mm"));

            t.AppendLine(
                "Atendió: " +
                NombreUsuario);



            t.AppendLine(
                "-----------------------------------------------");

            // ==============================
            // ENCABEZADOS
            // ==============================

            t.AppendLine(
    "PRODUCTO".PadRight(22) +
    "PZAS".PadLeft(8) +
    "TOTAL".PadLeft(15));

            t.AppendLine(
                "-----------------------------------------------");

            // ==============================
            // PRODUCTOS
            // ==============================
            // ==============================
            // PRODUCTOS
            // ==============================

            foreach (DataGridViewRow row in dgvCarrito.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string producto =
                    row.Cells["nombre"]
                    .Value?.ToString() ?? "";

                int cantidad =
                    Convert.ToInt32(
                        row.Cells["cantidad"].Value);

                decimal subtotal =
                    Convert.ToDecimal(
                        row.Cells["subtotal"].Value);

                if (producto.Length > 22)
                {
                    producto = producto.Substring(0, 22);
                }

                string total = "$" + subtotal.ToString("0.00");

                t.AppendLine(
                    producto.PadRight(22) +
                    cantidad.ToString().PadLeft(8) +
                    total.PadLeft(15));
            }
            // ==============================
            // TOTAL
            // ==============================

            t.AppendLine(
                "-----------------------------------------------");

            if (cortesia)
            {
                t.AppendLine(
                    "VALOR CORTESÍA:"
                    .PadRight(36) +
                    "$" +
                    totalNota
                    .ToString("0.00")
                    .PadLeft(10));

                t.AppendLine(
                    "TOTAL A PAGAR:"
                    .PadRight(36) +
                    "$0.00"
                    .PadLeft(10));
            }
            else
            {
                t.AppendLine(
                    "TOTAL:"
                    .PadRight(36) +
                    "$" +
                    totalNota
                    .ToString("0.00")
                    .PadLeft(10));
            }

            t.AppendLine(
                "-----------------------------------------------");

            // ==============================
            // FRASE FINAL
            // ==============================

            t.Append("\x1B\x61\x01");

            t.AppendLine("");

            if (cortesia)
            {
                t.AppendLine(
                    "PRODUCTOS ENTREGADOS EN CORTESÍA");

                t.AppendLine("");

                t.AppendLine(
                    "NO SE REALIZÓ NINGÚN COBRO");
                t.AppendLine("");


            }
            else
            {
                t.AppendLine("");
                t.AppendLine("");
                t.AppendLine("");
                t.AppendLine("favor de conservar el tiket para cualquier");
                t.AppendLine("devolucion o cambio");
                t.AppendLine("tienes 15 dias para hacerlo");
                t.AppendLine("");
                t.AppendLine("");
                t.AppendLine("");
                t.AppendLine(
                    "¡GRACIAS POR TU COMPRA!");
                t.AppendLine("");
                t.AppendLine("");
                t.AppendLine("GRACIAS POR TU PREFERENCIA");
                t.AppendLine("JM - ESTILO Y DISTINCION");
                t.AppendLine("");
            }

            t.AppendLine("");



            // ==============================
            // IMPRIMIR
            // ==============================

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.GetEncoding(437)
                .GetBytes(t.ToString()));

            // ==============================
            // CORTAR PAPEL
            // ==============================

            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.ASCII.GetBytes(
                    "\x1D\x56\x41\x10"));
        }

        private void ProcesarPago(

    bool cortesia,
    bool imprimirTicketRegalo = false)
        {
            bool ventaExitosa = false;

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlTransaction trans = con.BeginTransaction();

                try
                {
                    // 1. VERIFICAR QUE LA NOTA TENGA PRODUCTOS
                    MySqlCommand cmd = new MySqlCommand(
                        @"SELECT COUNT(*)
                  FROM notas_detalle
                  WHERE id_nota = @nota",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        throw new Exception("La nota no contiene productos.");
                    }

                    // 2. VERIFICAR EXISTENCIAS ACTUALES
                    string sqlExistencias = @"
                SELECT p.nombre
                FROM notas_detalle d
                INNER JOIN productos p
                    ON p.id_producto = d.id_producto
                WHERE d.id_nota = @nota
                  AND (
                      p.cantidad < d.cantidad
                      OR p.cantidad IS NULL
                  )
                LIMIT 1";

                    cmd = new MySqlCommand(sqlExistencias, con, trans);
                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    object productoSinStock = cmd.ExecuteScalar();

                    if (productoSinStock != null)
                    {
                        throw new Exception(
                            "Existencia insuficiente para el producto: " +
                            productoSinStock.ToString() +
                            ". Actualiza el carrito antes de cobrar.");
                    }

                    // 3. GUARDAR LA VENTA
                    cmd = new MySqlCommand(
                        @"INSERT INTO ventas
                    (id_nota, total, tipo_venta)
                  VALUES
                    (@nota, @total, @tipo)",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);
                    cmd.Parameters.AddWithValue("@total", cortesia ? 0 : totalNota);
                    cmd.Parameters.AddWithValue(
                        "@tipo",
                        cortesia ? "CORTESIA" : "NORMAL");

                    cmd.ExecuteNonQuery();

                    int idVenta = Convert.ToInt32(cmd.LastInsertedId);

                    // 4. GUARDAR LOS PRODUCTOS VENDIDOS
                    // Se conservan talla y color vacíos por si esas columnas
                    // todavía existen en ventas_detalle.
                    string sqlDetalle = @"
                INSERT INTO ventas_detalle
                (
                    id_venta,
                    id_producto,
                    nombre_producto,
                    talla,
                    color,
                    cantidad,
                    precio,
                    subtotal
                )
                SELECT
                    @idVenta,
                    p.id_producto,
                    p.nombre,
                    '',
                    '',
                    d.cantidad,
                    d.precio,
                    d.subtotal
                FROM notas_detalle d
                INNER JOIN productos p
                    ON p.id_producto = d.id_producto
                WHERE d.id_nota = @nota";

                    cmd = new MySqlCommand(sqlDetalle, con, trans);
                    cmd.Parameters.AddWithValue("@idVenta", idVenta);
                    cmd.Parameters.AddWithValue("@nota", idNotaActual);
                    cmd.ExecuteNonQuery();

                    // 5. DESCONTAR EXISTENCIAS DIRECTAMENTE DE PRODUCTOS
                    string sqlDescontar = @"
                UPDATE productos p
                INNER JOIN notas_detalle d
                    ON d.id_producto = p.id_producto
                SET p.cantidad = p.cantidad - d.cantidad
                WHERE d.id_nota = @nota";

                    cmd = new MySqlCommand(sqlDescontar, con, trans);
                    cmd.Parameters.AddWithValue("@nota", idNotaActual);
                    cmd.ExecuteNonQuery();

                    // 6. MARCAR LA NOTA COMO PAGADA
                    cmd = new MySqlCommand(
                        @"UPDATE notas
                  SET estado = 'PAGADA'
                  WHERE id_nota = @nota",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);
                    cmd.ExecuteNonQuery();

                    // 7. CONFIRMAR CAMBIOS
                    trans.Commit();
                    ventaExitosa = true;
                }
                catch (Exception ex)
                {
                    try
                    {
                        trans.Rollback();
                    }
                    catch
                    {
                    }

                    MessageBox.Show(
                        ex.Message,
                        "Error al procesar el pago",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

            if (!ventaExitosa)
                return;

            // 8. IMPRIMIR TICKET

            // 8. IMPRIMIR TICKETS
            // 8. IMPRESIÓN OPCIONAL
            if (cortesia)
            {
                DialogResult imprimir = MessageBox.Show(
                    "La cortesía se registró correctamente.\n\n" +
                    "¿Deseas imprimir el ticket de cortesía?",
                    "Imprimir cortesía",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (imprimir == DialogResult.Yes)
                {
                    try
                    {
                        ImprimirTicket(true);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "La cortesía se registró correctamente, pero no se pudo imprimir:\n\n" +
                            ex.Message,
                            "Error de impresión",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
            else
            {
                try
                {
                    // Imprimir ticket normal con precios
                    ImprimirTicket(false);

                    // Imprimir ticket normal con precios


                    // Imprimir ticket adicional sin precios
                    if (imprimirTicketRegalo)
                    {
                        ImprimirTicketRegalo();
                    }

                    // Imprimir comprobante de pago
                    ImprimirComprobantePago();
                    // Imprimir comprobante de pago


                    // Abrir caja registradora
                    AbrirCajaRegistradora();
                }
                catch (Exception exImpresion)
                {
                    
                }
            }


            // 9. MENSAJE FINAL
            if (cortesia)
            {
                MessageBox.Show(
                    "Venta registrada como CORTESÍA.",
                    "Cortesía",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
            
            }

            // 10. PREPARAR LA SIGUIENTE NOTA
            FinalizarVentaYRefrescar();
        }

        private bool ObtenerCambio(out decimal dineroRecibido, out decimal cambio)
        {
            dineroRecibido = 0;
            cambio = 0;

            if (string.IsNullOrWhiteSpace(DINERO.Text))
            {
                MessageBox.Show(
                    "Ingresa con cuánto te pagan.",
                    "Pago",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DINERO.Focus();
                return false;
            }

            if (!decimal.TryParse(DINERO.Text, out dineroRecibido))
            {
                MessageBox.Show(
                    "Ingresa una cantidad válida.",
                    "Pago",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DINERO.Focus();
                return false;
            }

            if (dineroRecibido < totalNota)
            {
                MessageBox.Show(
                    "El dinero recibido es menor al total.\n\n" +
                    "Total: $" + totalNota.ToString("0.00") + "\n" +
                    "Recibido: $" + dineroRecibido.ToString("0.00"),
                    "Pago insuficiente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DINERO.Focus();
                return false;
            }

            cambio = dineroRecibido - totalNota;

            return true;
        }
        private void nombre_KeyPressConsulta(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '*')
            {
                e.Handled = true;

                using (ConsultaProductoForm ventana = new ConsultaProductoForm())
                {
                    ventana.ShowDialog(this);
                }

                nombre.Clear();
                nombre.Focus();
                return;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            nombre.Text =
                "Buscar producto...";

            nombre.ForeColor =
                Color.Gray;

            CargarCategorias();
            BuscarProductos();
       

            lblNota.Text =
                "NOTA # " + folioActual;

            CargarNotasEspera();
            BuscarNotaAbierta();
            // CONFIGURAR MÉTODOS DE PAGO
            metodopago.Items.Clear();

            metodopago.Items.Add("EFECTIVO");
            metodopago.Items.Add("TRANSFERENCIA");
            metodopago.Items.Add("PAGO CON TARJETA");
            metodopago.Items.Add("LAURA");
            metodopago.Items.Add("JUAN");

            metodopago.SelectedIndex = 0;

            nombre.Text =
                "Buscar producto...";

            nombre.ForeColor =
                Color.Gray;

            label6.Text =
                "¡¡Hola!! " + NombreUsuario;

            if (TipoUsuario == "TRABAJADOR")
            {
                button6.Visible = false;
                button7.Visible = false;
            }
            else if (TipoUsuario == "ADMINISTRADOR")
            {
            }
        }

        private void BuscarNotaAbierta()
        {
            idNotaActual = 0;
            folioActual = 0;

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"SELECT id_nota,folio
                       FROM notas
                       WHERE estado='ABIERTA'
                       ORDER BY id_nota DESC
                       LIMIT 1";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    idNotaActual = Convert.ToInt32(dr["id_nota"]);
                    folioActual = Convert.ToInt32(dr["folio"]);
                }
                else
                {
                    dr.Close();
                    CrearNuevaNota();
                }
            }

            lblNota.Text = "NOTA # " + folioActual;
            CargarCarrito();   // <-- ahora SIEMPRE se ejecuta, limpiando la tabla del carrito
        }
        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void nombre_TextChanged(
            object sender,
            EventArgs e)
        {
            idProducto = 0;

        }

        private void talla_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (comboCategoria.SelectedValue != null)
                BuscarProductos();
        }

        private void color_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }

        private void dataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0)
                return;

            idProducto = Convert.ToInt32(
                dataGridView1.Rows[e.RowIndex]
                .Cells["id_producto"].Value);

            CargarFotoProducto();
        }

        private void CargarFotoProducto()
        {
            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                MySqlCommand cmd =
                    new MySqlCommand(
                        "SELECT foto FROM productos WHERE id_producto=@id",
                        con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    idProducto);

                object foto =
                    cmd.ExecuteScalar();

                pictureBox2.Image = null;

                if (foto != DBNull.Value &&
                    foto != null)
                {
                    string ruta =
                        IOPath.Combine(
                            carpetaFotos,
                            foto.ToString());

                    if (File.Exists(ruta))
                    {
                        using (
                            var img =
                            System.Drawing.Image.FromFile(ruta))
                        {
                            pictureBox2.Image =
                                new Bitmap(img);
                        }
                    }
                }
            }
        }

        private void button1_Click(
            object sender,
            EventArgs e)
        {

        }

        private void button2_Click(
            object sender,
            EventArgs e)
        {

        }

        private void CargarNotasEspera()
        {
            cargandoNotas = true;

            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                MySqlDataAdapter da =
                    new MySqlDataAdapter(
                @"SELECT id_nota,
             CONCAT('NOTA #',folio) AS Nota
      FROM notas
      WHERE estado='ESPERA'
      ORDER BY folio",
                        con);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                cmbNotasEspera.DataSource =
                    dt;

                cmbNotasEspera.DisplayMember =
                    "Nota";

                cmbNotasEspera.ValueMember =
                    "id_nota";

                cmbNotasEspera.SelectedIndex =
                    -1;
            }

            cargandoNotas = false;
        }

        private void btnEspera_Click(
            object sender,
            EventArgs e)
        {
            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                MySqlCommand cmd =
                    new MySqlCommand(
                @"UPDATE notas
      SET estado='ESPERA'
      WHERE id_nota=@id",
                        con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    idNotaActual);

                cmd.ExecuteNonQuery();
            }

            CrearNuevaNota();

            lblNota.Text =
                "NOTA # " + folioActual;

            CargarCarrito();
            CargarNotasEspera();
        }

        private void CalcularTotal()
        {
            decimal total = 0;

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(
                    @"SELECT IFNULL(SUM(subtotal),0)
              FROM notas_detalle
              WHERE id_nota=@id", con);

                cmd.Parameters.AddWithValue("@id", idNotaActual);

                total = Convert.ToDecimal(cmd.ExecuteScalar());

                totalNota = total;   // <-- ESTA LÍNEA FALTABA, es la causa del bug
                lblTotal.Text = "$ " + total.ToString("N2", culturaMX);

                cmd = new MySqlCommand(
                    @"UPDATE notas
              SET subtotal=@t, total=@t
              WHERE id_nota=@id", con);

                cmd.Parameters.AddWithValue("@t", total);
                cmd.Parameters.AddWithValue("@id", idNotaActual);

                cmd.ExecuteNonQuery();
            }
        }
        private void FinalizarVentaYRefrescar()
        {
            // Limpia el campo de dinero recibido
            DINERO.Clear();

            // idNotaActual ya quedó marcada como PAGADA en la BD,
            // así que BuscarNotaAbierta() no encontrará ninguna 'ABIERTA'
            // y llamará automáticamente a CrearNuevaNota()
            BuscarNotaAbierta();

            // Refresca combos y listas relacionadas
            CargarNotasEspera();
            BuscarProductos();

            // Limpia selección de producto actual
            idProducto = 0;

            pictureBox2.Image = null;
        }
        private void btnAgregar_Click(
     object sender,
     EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["id_producto"].Value);

            int existencia = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["Existencia"].Value);

            decimal precio = Convert.ToDecimal(
                dataGridView1.CurrentRow.Cells["Precio"].Value);

            if (existencia <= 0)
            {
                MessageBox.Show(
                    "Este producto no tiene existencia disponible.",
                    "Sin existencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(
                    @"SELECT cantidad, precio, subtotal
              FROM notas_detalle
              WHERE id_nota = @nota
              AND id_producto = @producto",
                    con);

                cmd.Parameters.AddWithValue("@nota", idNotaActual);
                cmd.Parameters.AddWithValue("@producto", id);

                int cantidadActual = 0;
                int descuento = 0;
                bool existe = false;

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        existe = true;

                        cantidadActual = Convert.ToInt32(dr["cantidad"]);

                        decimal precioGuardado =
                            Convert.ToDecimal(dr["precio"]);

                        decimal subtotalGuardado =
                            Convert.ToDecimal(dr["subtotal"]);

                        decimal subtotalOriginal =
                            cantidadActual * precioGuardado;

                        if (subtotalOriginal > 0)
                        {
                            decimal descuentoReal =
                                subtotalOriginal - subtotalGuardado;

                            int[] descuentosPesos = { 0, 50, 100, 200 };

                            descuento = descuentosPesos
                                .OrderBy(x => Math.Abs(x - descuentoReal))
                                .First();
                        }
                    }
                }

                if (existe)
                {
                    int nuevaCantidad = cantidadActual + 1;

                    if (nuevaCantidad > existencia)
                    {
                        MessageBox.Show(
                            "No puedes agregar más unidades de las disponibles.",
                            "Existencia insuficiente",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    decimal subtotalOriginal = nuevaCantidad * precio;

                    decimal subtotalFinal =
                        Math.Max(0m, subtotalOriginal - descuento);

                    cmd = new MySqlCommand(
                        @"UPDATE notas_detalle
                  SET cantidad = @cantidad,
                      precio = @precio,
                      subtotal = @subtotal
                  WHERE id_nota = @nota
                  AND id_producto = @producto",
                        con);

                    cmd.Parameters.AddWithValue("@cantidad", nuevaCantidad);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@subtotal", subtotalFinal);
                    cmd.Parameters.AddWithValue("@nota", idNotaActual);
                    cmd.Parameters.AddWithValue("@producto", id);

                    cmd.ExecuteNonQuery();
                }
                else
                {
                    cmd = new MySqlCommand(
                        @"INSERT INTO notas_detalle
                  (id_nota, id_producto, cantidad, precio, subtotal)
                  VALUES
                  (@nota, @producto, 1, @precio, @precio)",
                        con);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);
                    cmd.Parameters.AddWithValue("@producto", id);
                    cmd.Parameters.AddWithValue("@precio", precio);

                    cmd.ExecuteNonQuery();
                }
            }


            CargarCarrito();



            // LIMPIAR PRODUCTO SELECCIONADO
            idProducto = 0;
            pictureBox2.Image = null;

            // LIMPIAR CÓDIGO
            nombre.Clear();

            // RECARGAR TODOS LOS PRODUCTOS
            BuscarProductos();

            // PREPARAR SIGUIENTE ESCANEO
            nombre.Focus();
            nombre.Select();


        }

        private void CargarCarrito()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
SELECT
    nd.id_detalle,
    nd.id_producto,
    p.nombre,
    nd.cantidad,
    nd.precio,
    nd.subtotal
FROM notas_detalle nd
INNER JOIN productos p
    ON nd.id_producto = p.id_producto
WHERE nd.id_nota = @id
ORDER BY nd.id_detalle";

                MySqlDataAdapter da =
                    new MySqlDataAdapter(sql, con);

                da.SelectCommand.Parameters.AddWithValue(
                    "@id",
                    idNotaActual);

                DataTable dt = new DataTable();

                da.Fill(dt);

                // ==========================================
                // COLUMNA TEMPORAL DE DESCUENTO
                // ==========================================

                dt.Columns.Add("descuento", typeof(int));

                foreach (DataRow row in dt.Rows)
                {
                    int cantidad =
                        Convert.ToInt32(row["cantidad"]);

                    decimal precio =
                        Convert.ToDecimal(row["precio"]);

                    decimal subtotal =
                        Convert.ToDecimal(row["subtotal"]);

                    decimal subtotalOriginal =
                        cantidad * precio;

                    decimal descuentoReal =
                        subtotalOriginal - subtotal;

                    int[] descuentosPesos =
                    {
                0, 50, 100, 200
            };

                    int descuento =
                        descuentosPesos
                        .OrderBy(x => Math.Abs(x - descuentoReal))
                        .First();

                    row["descuento"] = descuento;
                }

                // ==========================================
                // CARGAR DATOS
                // ==========================================

                dgvCarrito.DataSource = null;

                dgvCarrito.Columns.Clear();

                dgvCarrito.DataSource = dt;

                // ==========================================
                // OCULTAR IDENTIFICADORES
                // ==========================================

                dgvCarrito.Columns["id_detalle"].Visible = false;

                dgvCarrito.Columns["id_producto"].Visible = false;

                // ==========================================
                // BLOQUEAR COLUMNAS
                // ==========================================

                foreach (DataGridViewColumn columna in dgvCarrito.Columns)
                {
                    columna.ReadOnly = true;
                }

                // Solo permitir editar piezas
                dgvCarrito.Columns["cantidad"].ReadOnly = false;

                // ==========================================
                // ENCABEZADOS
                // ==========================================

                dgvCarrito.Columns["nombre"].HeaderText =
                    "Producto";

                dgvCarrito.Columns["cantidad"].HeaderText =
                    "Piezas";

                dgvCarrito.Columns["precio"].HeaderText =
                    "Precio";

                dgvCarrito.Columns["subtotal"].HeaderText =
                    "Subtotal";

                // ==========================================
                // FORMATO DE PRECIOS
                // ==========================================

                dgvCarrito.Columns["precio"].DefaultCellStyle.Format =
                    "N2";

                dgvCarrito.Columns["precio"].DefaultCellStyle.FormatProvider =
                    culturaMX;

                dgvCarrito.Columns["subtotal"].DefaultCellStyle.Format =
                    "N2";

                dgvCarrito.Columns["subtotal"].DefaultCellStyle.FormatProvider =
                    culturaMX;

                // ==========================================
                // CREAR COMBOBOX DE DESCUENTO
                // ==========================================

                dgvCarrito.Columns.Remove("descuento");

                DataGridViewComboBoxColumn comboDescuento =
                    new DataGridViewComboBoxColumn();

                comboDescuento.Name = "descuento";

                comboDescuento.HeaderText =
                    "Desc. ($)";

                comboDescuento.DataPropertyName =
                    "descuento";

                comboDescuento.Items.AddRange(
                    0,
                    50,
                    100,
                    200);

                comboDescuento.FlatStyle =
                    FlatStyle.Flat;

                comboDescuento.ReadOnly = false;

                // Mantener el tamaño normal de la columna
                comboDescuento.Width = 100;

                dgvCarrito.Columns.Add(comboDescuento);

                // Descuento antes del subtotal
                comboDescuento.DisplayIndex =
                    dgvCarrito.Columns["subtotal"].DisplayIndex;

                // ==========================================
                // PRODUCTO: AJUSTAR AL ESPACIO DISPONIBLE
                // ==========================================

                dgvCarrito.Columns["nombre"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;

                dgvCarrito.Columns["nombre"].MinimumWidth = 150;

                // Solo el nombre del producto puede bajar
                // a otra línea, sin reducir su letra
                dgvCarrito.Columns["nombre"].DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                // Ajustar el alto de la fila al nombre completo
                dgvCarrito.AutoSizeRowsMode =
                    DataGridViewAutoSizeRowsMode.AllCells;

                // ==========================================
                // DESCUENTO
                // ==========================================

                dgvCarrito.Columns["descuento"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                // ==========================================
                // ACTUALIZAR TOTAL
                // ==========================================

                CalcularTotal();
            }
        }
        private void btnVaciar_Click(
            object sender,
            EventArgs e)
        {
            if (MessageBox.Show(
                "¿Desea vaciar el carrito?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)
                == DialogResult.No)
                return;

            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                MySqlCommand cmd =
                    new MySqlCommand(
                    @"DELETE FROM notas_detalle
          WHERE id_nota=@nota",
                        con);

                cmd.Parameters.AddWithValue(
                    "@nota",
                    idNotaActual);

                cmd.ExecuteNonQuery();
            }

            CargarCarrito();
        }

        private void btnQuitar_Click(
            object sender,
            EventArgs e)
        {
            if (dgvCarrito.CurrentRow == null)
                return;

            int idDetalle =
                Convert.ToInt32(
                    dgvCarrito.CurrentRow
                    .Cells["id_detalle"]
                    .Value);

            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                MySqlCommand cmd =
                    new MySqlCommand(
                    @"DELETE FROM notas_detalle
          WHERE id_detalle=@id",
                        con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    idDetalle);

                cmd.ExecuteNonQuery();
            }

            CargarCarrito();
        }

        private void cmbNotasEspera_SelectedIndexChanged_1(
            object sender,
            EventArgs e)
        {
            if (cargandoNotas)
                return;

            if (cmbNotasEspera.SelectedIndex == -1)
                return;

            if (cmbNotasEspera.SelectedValue == null)
                return;

            if (cmbNotasEspera.SelectedValue is DataRowView)
                return;

            int nuevaNota =
                Convert.ToInt32(
                    cmbNotasEspera.SelectedValue);

            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                MySqlCommand cmd;

                cmd =
                    new MySqlCommand(
                @"UPDATE notas
              SET estado='ESPERA'
              WHERE id_nota=@id",
                        con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    idNotaActual);

                cmd.ExecuteNonQuery();

                cmd =
                    new MySqlCommand(
                @"UPDATE notas
              SET estado='ABIERTA'
              WHERE id_nota=@id",
                        con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    nuevaNota);

                cmd.ExecuteNonQuery();

                cmd =
                    new MySqlCommand(
                @"SELECT folio
              FROM notas
              WHERE id_nota=@id",
                        con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    nuevaNota);

                folioActual =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());

                idNotaActual =
                    nuevaNota;
            }

            lblNota.Text =
                "NOTA # " + folioActual;

            CargarCarrito();
            CargarNotasEspera();
        }

        private void btnCobrar_Click(
            object sender,
            EventArgs e)
        {
            CobrarVenta(false);

        }

        private void button3_Click(
            object sender,
            EventArgs e)
        {

        }

        private void lblBusqueda_Click(
            object sender,
            EventArgs e)
        {

        }

        private void nombre_Leave(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                nombre.Text))
            {
                nombre.Text =
                    "Buscar producto...";

                nombre.ForeColor =
                    Color.Gray;
            }
        }

        private void nombre_Enter(
            object sender,
            EventArgs e)
        {
            if (nombre.Text ==
                "Buscar producto...")
            {
                nombre.Text = "";

                nombre.ForeColor =
                    Color.Black;
            }
        }

        private void pictureBox7_Click(
            object sender,
            EventArgs e)
        {

        }

        private void button4_Click(
            object sender,
            EventArgs e)
        {
            LOGIN XSs =
                new LOGIN();

            this.Hide();

            XSs.ShowDialog();

            this.Close();
        }




        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                // Solo crear PRODUCTOS la primera vez que se presiona el botón
                if (formularioProductos == null || formularioProductos.IsDisposed)
                {
                    formularioProductos = new PRODUCTOS();

                    formularioProductos.NombreUsuario = this.NombreUsuario;
                    formularioProductos.TipoUsuario = this.TipoUsuario;
                }

                formularioProductos.WindowState = FormWindowState.Maximized;
                formularioProductos.Show();
                formularioProductos.BringToFront();
                formularioProductos.Activate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "ERROR AL ABRIR PRODUCTOS:\n\n" + ex.ToString(),
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void button7_Click(
            object sender,
            EventArgs e)
        {
            ADMINISTRADOR XSs1 =
                 new ADMINISTRADOR();


            XSs1.NombreUsuario = this.NombreUsuario;
            XSs1.TipoUsuario = this.TipoUsuario;

            this.Hide();
            XSs1.ShowDialog();
            this.Close();

        }

        private void GenerarYEnviarReporte()
        {
            DataTable inventario =
                ObtenerInventarioCompleto();

            if (inventario.Rows.Count == 0)
            {
                throw new Exception(
                    "No hay inventario para generar el reporte.");
            }

            GenerarPDFInventario(
                inventario);

            EnviarCorreo();
        }


        private void button5_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                List<string> correos =
                    ObtenerCorreos();

                if (correos.Count == 0)
                {
                    MessageBox.Show(
                        "No hay correos registrados.",
                        "Reporte",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // 1. ENVIAR REPORTE POR CORREO
                GenerarYEnviarReporte();

                // 2. CONFIRMAR SI DESEA IMPRIMIR
                DialogResult respuesta = MessageBox.Show(
                    "El reporte se envió correctamente.\n\n" +
                    "¿Deseas imprimir el reporte de ventas por categoría?",
                    "Confirmar impresión",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                // 3. IMPRIMIR SOLAMENTE SI SELECCIONA SÍ
                if (respuesta == DialogResult.Yes)
                {
                    ImprimirReporteVentasPorCategoria();

                    MessageBox.Show(
                        "Reporte enviado e impreso correctamente.",
                        "Reporte",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Reporte enviado correctamente.\n\n" +
                        "No se realizó la impresión.",
                        "Reporte",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo enviar el reporte:\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void dataGridView2_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_KeyDown(
            object sender,
            KeyEventArgs e)
        {


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void concepto_TextChanged(object sender, EventArgs e)
        {

        }

        private void cantidad_TextChanged(object sender, EventArgs e)
        {

        }

        private void ingresar_Click(object sender, EventArgs e)
        {
            if (conceptos.Text.Trim() == "" || cantidads.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Completa el concepto y el monto.",
                    "Movimiento",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string concepto = conceptos.Text.Trim();
            string textoMonto = cantidads.Text.Trim();

            decimal monto;

            if (!decimal.TryParse(
                textoMonto,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out monto))
            {
                MessageBox.Show(
                    "El monto no es válido.",
                    "Movimiento",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (monto == 0)
            {
                MessageBox.Show(
                    "El monto no puede ser 0.",
                    "Movimiento",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // ==========================================
            // REGLAS DEL MOVIMIENTO
            //
            // 200   = -200 GASTO
            // -200  = -200 GASTO
            // +200  = +200 ENTRADA
            // ==========================================

            if (!textoMonto.StartsWith("+") &&
                !textoMonto.StartsWith("-"))
            {
                monto = -Math.Abs(monto);
            }

            // ==========================================
            // GUARDAR EN BASE DE DATOS
            // ==========================================

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
            INSERT INTO gastos
            (concepto, monto, fecha)
            VALUES
            (@concepto, @monto, NOW())";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue(
                    "@concepto",
                    concepto);

                cmd.Parameters.AddWithValue(
                    "@monto",
                    monto);

                cmd.ExecuteNonQuery();
            }

            // ==========================================
            // ACTUALIZAR PANTALLA
            // ==========================================


            // ==========================================
            // IMPRIMIR TICKET
            // ==========================================
            // ==========================================
            // PREGUNTAR SI DESEA IMPRIMIR
            // ==========================================

            DialogResult imprimir = MessageBox.Show(
                "El movimiento se registró correctamente.\n\n" +
                "¿Deseas imprimir el comprobante?",
                "Imprimir movimiento",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (imprimir == DialogResult.Yes)
            {
                ImprimirTicketMovimiento(
                    concepto,
                    monto);
            }

            // ==========================================
            // LIMPIAR
            // ==========================================

            conceptos.Clear();
            cantidads.Clear();


        }
        private void ImprimirTicketMovimiento(
    string concepto,
    decimal monto)
        {
            try
            {
                string printer = "juan";

                // ==========================================
                // REINICIAR IMPRESORA
                // ==========================================

                RawPrinterHelper.SendBytesToPrinter(
                    printer,
                    Encoding.ASCII.GetBytes("\x1B\x40"));

                // ==========================================
                // CONFIGURAR CODIFICACIÓN
                // ==========================================

                StringBuilder t =
                    new StringBuilder();

                t.Append("\x1B\x74\x00");

                // ==========================================
                // CENTRADO
                // ==========================================

                t.Append("\x1B\x61\x01");

                t.AppendLine("BOUTIQUE JM");
                t.AppendLine("MOVIMIENTO DE CAJA");
                t.AppendLine("");

                // ==========================================
                // TIPO DE MOVIMIENTO
                // ==========================================

                if (monto < 0)
                {
                    t.AppendLine("******** GASTO ********");
                }
                else
                {
                    t.AppendLine("******** ENTRADA ********");
                }

                t.AppendLine("");

                // ==========================================
                // ALINEACIÓN IZQUIERDA
                // ==========================================

                t.Append("\x1B\x61\x00");

                t.AppendLine(
                    "--------------------------------");

                // ==========================================
                // FECHA
                // ==========================================

                t.AppendLine(
                    "Fecha: " +
                    DateTime.Now.ToString(
                        "dd/MM/yyyy"));

                // ==========================================
                // HORA
                // ==========================================

                t.AppendLine(
                    "Hora: " +
                    DateTime.Now.ToString(
                        "HH:mm:ss"));

                t.AppendLine("");

                // ==========================================
                // CONCEPTO
                // ==========================================

                t.AppendLine("CONCEPTO:");

                // Dividir concepto largo
                string[] partes =
                    concepto.Split(' ');

                StringBuilder linea =
                    new StringBuilder();

                foreach (string palabra in partes)
                {
                    if (linea.Length +
                        palabra.Length + 1 > 32)
                    {
                        t.AppendLine(
                            linea.ToString());

                        linea.Clear();
                    }

                    if (linea.Length > 0)
                        linea.Append(" ");

                    linea.Append(palabra);
                }

                if (linea.Length > 0)
                {
                    t.AppendLine(
                        linea.ToString());
                }

                t.AppendLine("");

                // ==========================================
                // TIPO
                // ==========================================

                string tipo;

                if (monto < 0)
                {
                    tipo = "GASTO";
                }
                else
                {
                    tipo = "ENTRADA";
                }

                t.AppendLine(
                    "Tipo: " + tipo);

                t.AppendLine("");

                // ==========================================
                // MONTO
                // ==========================================

                t.AppendLine(
                    "--------------------------------");

                t.Append("\x1B\x61\x01");

                if (monto < 0)
                {
                    t.AppendLine(
                        "MONTO");

                    t.AppendLine(
                        "-$ " +
                        Math.Abs(monto)
                        .ToString("N2"));
                }
                else
                {
                    t.AppendLine(
                        "MONTO");

                    t.AppendLine(
                        "+$ " +
                        monto.ToString("N2"));
                }

                t.AppendLine("");

                t.Append("\x1B\x61\x00");

                t.AppendLine(
                    "--------------------------------");

                // ==========================================
                // PIE
                // ==========================================

                t.Append("\x1B\x61\x01");

                t.AppendLine("");

                t.AppendLine(
                    "MOVIMIENTO REGISTRADO");

                t.AppendLine("");

                t.AppendLine(
                    "BOUTIQUE JM");

                t.AppendLine("");

                t.AppendLine("");
                t.AppendLine("");
                t.AppendLine("");

                // ==========================================
                // ENVIAR A IMPRESORA
                // ==========================================

                RawPrinterHelper.SendBytesToPrinter(
                    printer,
                    Encoding.GetEncoding(437)
                    .GetBytes(t.ToString()));

                // ==========================================
                // CORTAR PAPEL
                // ==========================================

                RawPrinterHelper.SendBytesToPrinter(
                    printer,
                    Encoding.ASCII.GetBytes(
                        "\x1D\x56\x41\x10"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "El movimiento fue guardado, " +
                    "pero no se pudo imprimir.\n\n" +
                    ex.Message,
                    "Error de impresión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cantidads_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Números
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            // Punto decimal
            if (e.KeyChar == '.')
            {
                if (cantidads.Text.Contains("."))
                {
                    e.Handled = true;
                }

                return;
            }

            // Signo -
            if (e.KeyChar == '-')
            {
                if (cantidads.SelectionStart != 0 ||
                    cantidads.Text.Contains("-") ||
                    cantidads.Text.Contains("+"))
                {
                    e.Handled = true;
                }

                return;
            }

            // Signo +
            if (e.KeyChar == '+')
            {
                if (cantidads.SelectionStart != 0 ||
                    cantidads.Text.Contains("+") ||
                    cantidads.Text.Contains("-"))
                {
                    e.Handled = true;
                }

                return;
            }

            e.Handled = true;

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            decimal dineroRecibido;
            decimal cambio;

            if (!ObtenerCambio(out dineroRecibido, out cambio))
                return;

            DialogResult respuesta =
                MessageBox.Show(
                    "TOTAL: $" + totalNota.ToString("0.00") + "\n\n" +
                    "PAGÓ CON: $" + dineroRecibido.ToString("0.00") + "\n" +
                    "CAMBIO: $" + cambio.ToString("0.00") + "\n\n" +
                    "¿Confirmar pago SIN TICKET?",
                    "Confirmar pago",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            ProcesarPagoSinTicket(dineroRecibido, cambio);
        }
        private void ProcesarPagoSinTicket(decimal dineroRecibido, decimal cambio)
        {

            using (MySqlConnection con = ConexionBD.Conectar())
            using (MySqlTransaction trans = con.BeginTransaction())
            {
                try
                {
                    // ==========================================
                    // 1. VERIFICAR QUE LA NOTA TENGA PRODUCTOS
                    // ==========================================

                    MySqlCommand cmd = new MySqlCommand(
                        @"SELECT COUNT(*)
                  FROM notas_detalle
                  WHERE id_nota = @nota",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                        throw new Exception("La nota no contiene productos.");

                    // ==========================================
                    // 2. VERIFICAR EXISTENCIAS
                    // ==========================================

                    string sqlExistencias = @"
                SELECT p.nombre
                FROM notas_detalle d
                INNER JOIN productos p
                    ON p.id_producto = d.id_producto
                WHERE d.id_nota = @nota
                  AND (
                      p.cantidad < d.cantidad
                      OR p.cantidad IS NULL
                  )
                LIMIT 1";

                    cmd = new MySqlCommand(sqlExistencias, con, trans);
                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    object productoSinStock = cmd.ExecuteScalar();

                    if (productoSinStock != null)
                    {
                        throw new Exception(
                            "Existencia insuficiente para: " +
                            productoSinStock);
                    }

                    // ==========================================
                    // 3. REGISTRAR LA VENTA
                    // ==========================================

                    cmd = new MySqlCommand(
                        @"INSERT INTO ventas
                    (id_nota, total, tipo_venta)
                  VALUES
                    (@nota, @total, 'NORMAL')",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);
                    cmd.Parameters.AddWithValue("@total", totalNota);

                    cmd.ExecuteNonQuery();

                    int idVenta = Convert.ToInt32(cmd.LastInsertedId);

                    // ==========================================
                    // 4. GUARDAR DETALLE DE VENTA
                    // ==========================================

                    string sqlDetalle = @"
                INSERT INTO ventas_detalle
                (
                    id_venta,
                    id_producto,
                    nombre_producto,
                    talla,
                    color,
                    cantidad,
                    precio,
                    subtotal
                )
                SELECT
                    @idVenta,
                    p.id_producto,
                    p.nombre,
                    '',
                    '',
                    d.cantidad,
                    d.precio,
                    d.subtotal
                FROM notas_detalle d
                INNER JOIN productos p
                    ON p.id_producto = d.id_producto
                WHERE d.id_nota = @nota";

                    cmd = new MySqlCommand(sqlDetalle, con, trans);
                    cmd.Parameters.AddWithValue("@idVenta", idVenta);
                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    cmd.ExecuteNonQuery();

                    // ==========================================
                    // 5. DESCONTAR EXISTENCIAS DE PRODUCTOS
                    // ==========================================

                    string sqlDescontar = @"
                UPDATE productos p
                INNER JOIN notas_detalle d
                    ON d.id_producto = p.id_producto
                SET p.cantidad = p.cantidad - d.cantidad
                WHERE d.id_nota = @nota
                  AND p.cantidad >= d.cantidad";

                    cmd = new MySqlCommand(sqlDescontar, con, trans);
                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    int productosActualizados = cmd.ExecuteNonQuery();

                    // Cada producto del detalle debe haberse descontado.
                    cmd = new MySqlCommand(
                        @"SELECT COUNT(*)
                  FROM notas_detalle
                  WHERE id_nota = @nota",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    int productosEnNota = Convert.ToInt32(cmd.ExecuteScalar());

                    if (productosActualizados != productosEnNota)
                    {
                        throw new Exception(
                            "No se pudieron descontar todas las existencias.");
                    }

                    // ==========================================
                    // 6. CERRAR NOTA
                    // ==========================================

                    cmd = new MySqlCommand(
                        @"UPDATE notas
                  SET estado = 'PAGADA'
                  WHERE id_nota = @id",
                        con, trans);

                    cmd.Parameters.AddWithValue("@id", idNotaActual);
                    cmd.ExecuteNonQuery();

                    // ==========================================
                    // 7. CONFIRMAR
                    // ==========================================

                    trans.Commit();

                    MessageBox.Show(
                        "Pago realizado correctamente.\n\n" +
                        "TOTAL: $" + totalNota.ToString("N2") + "\n" +
                        "PAGÓ CON: $" + dineroRecibido.ToString("N2") + "\n" +
                        "CAMBIO: $" + cambio.ToString("N2") + "\n\n" +
                        "SIN TICKET",
                        "Pago realizado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    FinalizarVentaYRefrescar();
                }
                catch (Exception ex)
                {
                    try
                    {
                        trans.Rollback();
                    }
                    catch
                    {
                    }

                    MessageBox.Show(
                        ex.Message,
                        "Error al realizar el pago",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

        }
        private void DINERO_TextChanged(object sender, EventArgs e)
        {

        }
        private void AgregarHistorialAlPDF(
    Document doc,
    DataTable historial)
        {
            iTextSharp.text.Font subtitulo =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    14);

            iTextSharp.text.Font normal =
                FontFactory.GetFont(
                    FontFactory.HELVETICA,
                    9);

            doc.Add(new Paragraph("\n"));

            doc.Add(
                new Paragraph(
                    "MODIFICACIONES DE INVENTARIO",
                    subtitulo));

            doc.Add(
                new Paragraph(
                    "Cambios realizados en productos e inventario",
                    normal));

            doc.Add(new Paragraph("\n"));

            if (historial.Rows.Count == 0)
            {
                doc.Add(
                    new Paragraph(
                        "No se han registrado modificaciones.",
                        normal));

                return;
            }

            foreach (DataRow row in historial.Rows)
            {
                string tipo =
                    row["tipo_cambio"] == DBNull.Value
                    ? ""
                    : row["tipo_cambio"].ToString();

                string producto =
                    row["producto"] == DBNull.Value
                    ? ""
                    : row["producto"].ToString();

                string codigo =
                    row["codigo_producto"] == DBNull.Value
                    ? ""
                    : row["codigo_producto"].ToString();

                string tamaño =
                    row["talla"] == DBNull.Value
                    ? ""
                    : row["talla"].ToString();

                string sabor =
                    row["color"] == DBNull.Value
                    ? ""
                    : row["color"].ToString();

                string campo =
                    row["campo_modificado"] == DBNull.Value
                    ? ""
                    : row["campo_modificado"].ToString();

                string anterior =
                    row["valor_anterior"] == DBNull.Value
                    ? ""
                    : row["valor_anterior"].ToString();

                string nuevo =
                    row["valor_nuevo"] == DBNull.Value
                    ? ""
                    : row["valor_nuevo"].ToString();

                string usuario =
                    row["usuario"] == DBNull.Value
                    ? ""
                    : row["usuario"].ToString();

                DateTime fecha =
                    Convert.ToDateTime(row["fecha"]);

                PdfPTable tabla =
                    new PdfPTable(2);

                tabla.WidthPercentage = 100;

                tabla.SetWidths(
                    new float[]
                    {
                1.5f,
                4.5f
                    });

                tabla.AddCell(
                    new Phrase(
                        "Fecha:",
                        normal));

                tabla.AddCell(
                    new Phrase(
                        fecha.ToString(
                            "dd/MM/yyyy HH:mm:ss"),
                        normal));

                tabla.AddCell(
                    new Phrase(
                        "Tipo de cambio:",
                        normal));

                tabla.AddCell(
                    new Phrase(
                        tipo,
                        normal));

                if (codigo != "")
                {
                    tabla.AddCell(
                        new Phrase(
                            "Código:",
                            normal));

                    tabla.AddCell(
                        new Phrase(
                            codigo,
                            normal));
                }

                if (producto != "")
                {
                    tabla.AddCell(
                        new Phrase(
                            "Producto:",
                            normal));

                    tabla.AddCell(
                        new Phrase(
                            producto,
                            normal));
                }

                if (tamaño != "")
                {
                    tabla.AddCell(
                        new Phrase(
                            "Tamaño:",
                            normal));

                    tabla.AddCell(
                        new Phrase(
                            tamaño,
                            normal));
                }

                if (sabor != "")
                {
                    tabla.AddCell(
                        new Phrase(
                            "Sabor:",
                            normal));

                    tabla.AddCell(
                        new Phrase(
                            sabor,
                            normal));
                }

                if (campo != "")
                {
                    tabla.AddCell(
                        new Phrase(
                            "Campo modificado:",
                            normal));

                    tabla.AddCell(
                        new Phrase(
                            campo,
                            normal));
                }

                if (anterior != "")
                {
                    tabla.AddCell(
                        new Phrase(
                            "Valor anterior:",
                            normal));

                    tabla.AddCell(
                        new Phrase(
                            anterior,
                            normal));
                }

                if (nuevo != "")
                {
                    tabla.AddCell(
                        new Phrase(
                            "Valor nuevo:",
                            normal));

                    tabla.AddCell(
                        new Phrase(
                            nuevo,
                            normal));
                }

                if (usuario != "")
                {
                    tabla.AddCell(
                        new Phrase(
                            "Usuario:",
                            normal));

                    tabla.AddCell(
                        new Phrase(
                            usuario,
                            normal));
                }

                doc.Add(tabla);

                doc.Add(
                    new Paragraph("\n"));
            }
        }
        private DataTable ObtenerHistorialInventario()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"SELECT fecha, tipo_cambio, codigo_producto, producto, talla, color, campo_modificado, valor_anterior, valor_nuevo, usuario 
                       FROM historial_inventario 
                       WHERE DATE(fecha) = CURDATE() 
                       ORDER BY fecha DESC;";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }



        private void ImprimirComprobantePago()
        {
            string printer = "juan";

            string metodo = metodopago.Text.Trim().ToUpper();

            string vendedor = string.IsNullOrWhiteSpace(NombreUsuario)
                ? "NO IDENTIFICADO"
                : NombreUsuario.Trim().ToUpper();

            // REINICIAR IMPRESORA
            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.ASCII.GetBytes("\x1B\x40"));

            // MARGEN SUPERIOR Y ESPACIADO MÍNIMOS
            byte[] configuracion = new byte[]
            {
        0x1B, 0x33, 0x00,  // ESPACIADO DE LÍNEA MÍNIMO
        0x1D, 0x4C, 0x00, 0x00 // MARGEN IZQUIERDO
            };

            RawPrinterHelper.SendBytesToPrinter(printer, configuracion);

            StringBuilder t = new StringBuilder();

            // CENTRAR TODO
            t.Append("\x1B\x61\x01");

            // TAMAÑO PEQUEÑO
            t.Append("\x1D\x21\x00");

            t.AppendLine(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            t.AppendLine("PEDIDO #" + idNotaActual);
            t.AppendLine("$" + totalNota.ToString("N2", culturaMX));
            t.AppendLine(metodo);
            t.AppendLine(vendedor);

            // IMPRIMIR
            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.GetEncoding(437).GetBytes(t.ToString()));

            // CORTAR
            RawPrinterHelper.SendBytesToPrinter(
                printer,
                Encoding.ASCII.GetBytes("\x1D\x56\x41\x10"));
        }



        private void button2_Click_1(object sender, EventArgs e)
        {
            DialogResult respuesta =
        MessageBox.Show(
            "¿Deseas registrar esta nota completa como CORTESÍA?\n\n" +
            "El producto se descontará del inventario, " +
            "pero no contará como venta.",
            "Confirmar cortesía",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            ProcesarPago(true);
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                btnAgregar_Click(sender, EventArgs.Empty);
            }
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void dgvCarrito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvCarrito_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (actualizandoCantidad)
                return;

            string columna =
                dgvCarrito.Columns[e.ColumnIndex].Name;

            if (columna != "cantidad" &&
                columna != "descuento")
                return;

            actualizandoCantidad = true;

            try
            {
                DataGridViewRow fila =
                    dgvCarrito.Rows[e.RowIndex];

                int idDetalle =
                    Convert.ToInt32(
                        fila.Cells["id_detalle"].Value);

                int nuevaCantidad;

                if (!int.TryParse(
                    fila.Cells["cantidad"].Value?.ToString(),
                    out nuevaCantidad) ||
                    nuevaCantidad <= 0)
                {
                    ProgramarRecargaCarrito();
                    return;
                }

                int descuento =
                    Convert.ToInt32(
                        fila.Cells["descuento"].Value ?? 0);

                if (descuento != 0 &&
                    descuento != 50 &&
                    descuento != 100 &&
                    descuento != 200)
                {
                    ProgramarRecargaCarrito();
                    return;
                }

                using (MySqlConnection con =
                    ConexionBD.Conectar())
                {
                    int existencia = 0;
                    decimal precio = 0;

                    string sqlConsulta = @"
SELECT
    p.cantidad,
    nd.precio
FROM notas_detalle nd
INNER JOIN productos p
    ON nd.id_producto = p.id_producto
WHERE nd.id_detalle = @detalle
AND nd.id_nota = @nota";

                    using (MySqlCommand cmd =
                        new MySqlCommand(sqlConsulta, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@detalle",
                            idDetalle);

                        cmd.Parameters.AddWithValue(
                            "@nota",
                            idNotaActual);

                        using (MySqlDataReader dr =
                            cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                existencia =
                                    Convert.ToInt32(
                                        dr["cantidad"]);

                                precio =
                                    Convert.ToDecimal(
                                        dr["precio"]);
                            }
                            else
                            {
                                ProgramarRecargaCarrito();
                                return;
                            }
                        }
                    }

                    if (nuevaCantidad > existencia)
                    {
                        MessageBox.Show(
                            "No puedes agregar más piezas " +
                            "de las disponibles.",
                            "Existencia insuficiente",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        ProgramarRecargaCarrito();
                        return;
                    }

                    decimal subtotalOriginal =
                        nuevaCantidad * precio;

                    decimal subtotalFinal =
                        Math.Max(
                            0m,
                            subtotalOriginal - descuento);

                    string sqlActualizar = @"
UPDATE notas_detalle
SET cantidad = @cantidad,
    subtotal = @subtotal
WHERE id_detalle = @detalle
AND id_nota = @nota";

                    using (MySqlCommand cmd =
                        new MySqlCommand(sqlActualizar, con))

                    {

                        cmd.Parameters.AddWithValue(
                            "@cantidad",
                            nuevaCantidad);

                        cmd.Parameters.AddWithValue(
                            "@subtotal",
                            subtotalFinal);

                        cmd.Parameters.AddWithValue(
                            "@detalle",
                            idDetalle);

                        cmd.Parameters.AddWithValue(
                            "@nota",
                            idNotaActual);

                        cmd.ExecuteNonQuery();
                    }
                }

                // Recargar después de terminar CellEndEdit
                ProgramarRecargaCarrito();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar el producto: " +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                ProgramarRecargaCarrito();
            }
            finally
            {
                actualizandoCantidad = false;
            }
        }




        private void ImprimirReporteVentasPorCategoria()
        {
            string printer = "juan";

            try
            {
                // ==========================================
                // CONSULTAR VENTAS AGRUPADAS POR CATEGORÍA
                // ==========================================

                DataTable dt = new DataTable();
                DataTable dtGastos = new DataTable();

                using (MySqlConnection con = ConexionBD.Conectar())
                {
                    string sql = @"
SELECT
    p.id_categoria,
    COALESCE(c.nombre, 'SIN CATEGORÍA') AS categoria,
    vd.nombre_producto,
    SUM(vd.cantidad) AS cantidad,
    SUM(vd.subtotal) AS total
FROM ventas_detalle vd
INNER JOIN ventas v
    ON vd.id_venta = v.id_venta
LEFT JOIN productos p
    ON vd.id_producto = p.id_producto
LEFT JOIN categorias c
    ON p.id_categoria = c.id_categoria
WHERE DATE(v.fecha) = CURDATE()
AND v.tipo_venta = 'NORMAL'
GROUP BY
    p.id_categoria,
    c.nombre,
    vd.id_producto,
    vd.nombre_producto
ORDER BY
    CASE WHEN p.id_categoria IS NULL THEN 1 ELSE 0 END,
    p.id_categoria ASC,
    vd.nombre_producto ASC";

                    using (MySqlDataAdapter da =
                        new MySqlDataAdapter(sql, con))
                    {
                        da.Fill(dt);
                        // ==========================================
                        // CONSULTAR GASTOS Y MOVIMIENTOS DEL DÍA
                        // ==========================================

                        string sqlGastos = @"
SELECT
    concepto,
    monto,
    fecha
FROM gastos
WHERE DATE(fecha) = CURDATE()
ORDER BY fecha";

                        using (MySqlDataAdapter daGastos =
                            new MySqlDataAdapter(sqlGastos, con))
                        {
                            daGastos.Fill(dtGastos);
                        }
                    }
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No hay ventas registradas para imprimir hoy.",
                        "Reporte de ventas",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // ==========================================
                // REINICIAR IMPRESORA
                // ==========================================

                RawPrinterHelper.SendBytesToPrinter(
                    printer,
                    Encoding.ASCII.GetBytes("\x1B\x40"));

                // ==========================================
                // LOGO
                // ==========================================

                Bitmap logoOriginal = Properties.Resources.ELRAYO;

                using (Bitmap logo = new Bitmap(
                    logoOriginal,
                    new Size(450, 300)))
                {
                    byte[] logoBytes = EscPosImage.FromBitmap(logo);

                    RawPrinterHelper.SendBytesToPrinter(
                        printer,
                        logoBytes);
                }

                // ==========================================
                // CONFIGURAR TICKET
                // ==========================================

                StringBuilder t = new StringBuilder();

                t.Append("\x1B\x74\x00");

                // Centrar encabezado
                t.Append("\x1B\x61\x01");

                t.AppendLine("BOUTIQUE JM");
                t.AppendLine("REPORTE DE VENTAS");
                t.AppendLine("VENTAS POR CATEGORIA");

                // Regresar alineación izquierda
                t.Append("\x1B\x61\x00");

                t.AppendLine("-----------------------------------------------");
                t.AppendLine("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy"));
                t.AppendLine("Hora: " + DateTime.Now.ToString("HH:mm:ss"));
                t.AppendLine("-----------------------------------------------");

                decimal totalGeneral = 0;
                int piezasGenerales = 0;

                int categoriaActual = -1;
                decimal totalCategoria = 0;
                int piezasCategoria = 0;

                // ==========================================
                // RECORRER PRODUCTOS POR CATEGORÍA
                // ==========================================

                foreach (DataRow row in dt.Rows)
                {
                    int idCategoria = row["id_categoria"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(row["id_categoria"]);

                    string categoria = row["categoria"].ToString();

                    if (categoriaActual != idCategoria)
                    {
                        // Cerrar categoría anterior
                        if (categoriaActual != -1)
                        {
                            t.AppendLine("-----------------------------------------------");

                            t.AppendLine(
                                "PIEZAS: " +
                                piezasCategoria.ToString());

                            t.AppendLine(
                                "TOTAL CATEGORIA:".PadRight(29) +
                                "$" + totalCategoria.ToString("N2").PadLeft(16));

                            t.AppendLine("");
                        }

                        categoriaActual = idCategoria;
                        totalCategoria = 0;
                        piezasCategoria = 0;

                        // ==================================
                        // TÍTULO GRANDE DE CATEGORÍA
                        // ==================================

                        t.Append("\x1B\x61\x01");
                        t.Append("\x1D\x21\x10");

                        t.AppendLine(categoria.ToUpper());

                        t.Append("\x1D\x21\x00");
                        t.Append("\x1B\x61\x00");

                        t.AppendLine("-----------------------------------------------");

                        t.AppendLine(
                            "PRODUCTO".PadRight(27) +
                            "CANT".PadLeft(6) +
                            "TOTAL".PadLeft(14));

                        t.AppendLine("-----------------------------------------------");
                    }

                    string producto = row["nombre_producto"].ToString();

                    int cantidad = Convert.ToInt32(row["cantidad"]);

                    decimal subtotal = Convert.ToDecimal(row["total"]);

                    // Ajustar nombre para que no se salga del ticket
                    if (producto.Length > 26)
                        producto = producto.Substring(0, 26);

                    t.AppendLine(
                        producto.PadRight(27) +
                        cantidad.ToString().PadLeft(6) +
                        subtotal.ToString("0.00").PadLeft(14));

                    totalCategoria += subtotal;
                    piezasCategoria += cantidad;

                    totalGeneral += subtotal;
                    piezasGenerales += cantidad;
                }

                // ==========================================
                // TOTAL DE LA ÚLTIMA CATEGORÍA
                // ==========================================

                t.AppendLine("-----------------------------------------------");

                t.AppendLine(
                    "PIEZAS: " +
                    piezasCategoria.ToString());

                t.AppendLine(
                    "TOTAL CATEGORIA:".PadRight(29) +
                    "$" + totalCategoria.ToString("N2").PadLeft(16));

                // ==========================================
                // TOTAL GENERAL
                // ==========================================

                t.AppendLine("");
                t.AppendLine("===============================================");

                t.Append("\x1B\x45\x01");

                t.AppendLine("RESUMEN GENERAL");

                t.AppendLine(
                    "PIEZAS VENDIDAS: " +
                    piezasGenerales.ToString());

                t.AppendLine(
                    "TOTAL DE VENTAS:".PadRight(29) +
                    "$" + totalGeneral.ToString("N2").PadLeft(16));

                t.Append("\x1B\x45\x00");

                t.AppendLine("===============================================");
                // ==========================================
                // GASTOS DEL DÍA
                // ==========================================

                t.AppendLine("");
                t.AppendLine("===============================================");

                t.Append("\x1B\x61\x01");
                t.Append("\x1D\x21\x10");
                t.AppendLine("GASTOS DEL DIA");
                t.Append("\x1D\x21\x00");
                t.Append("\x1B\x61\x00");

                decimal totalGastos = 0;
                decimal totalEntradas = 0;
                decimal movimientosNetos = 0;

                if (dtGastos.Rows.Count > 0)
                {
                    foreach (DataRow gasto in dtGastos.Rows)
                    {
                        string concepto = gasto["concepto"].ToString();

                        decimal monto = Convert.ToDecimal(gasto["monto"]);

                        DateTime fechaGasto =
                            Convert.ToDateTime(gasto["fecha"]);

                        movimientosNetos += monto;

                        if (monto < 0)
                        {
                            totalGastos += Math.Abs(monto);

                            if (concepto.Length > 29)
                                concepto = concepto.Substring(0, 29);

                            t.AppendLine(
                                concepto.PadRight(30) +
                                ("-$" + Math.Abs(monto).ToString("N2")).PadLeft(17));

                            t.AppendLine(
                                ("Hora: " + fechaGasto.ToString("HH:mm")));
                        }
                        else if (monto > 0)
                        {
                            totalEntradas += monto;

                            if (concepto.Length > 29)
                                concepto = concepto.Substring(0, 29);

                            t.AppendLine(
                                concepto.PadRight(30) +
                                ("+$" + monto.ToString("N2")).PadLeft(17));

                            t.AppendLine(
                                ("Hora: " + fechaGasto.ToString("HH:mm")));
                        }
                    }
                }
                else
                {
                    t.AppendLine("NO HUBO GASTOS REGISTRADOS");
                }

                // ==========================================
                // RESUMEN DE GASTOS Y ENTRADAS
                // ==========================================

                t.AppendLine("-----------------------------------------------");

                t.AppendLine(
                    "TOTAL GASTOS:".PadRight(29) +
                    ("$" + totalGastos.ToString("N2")).PadLeft(18));

                t.AppendLine(
                    "TOTAL ENTRADAS:".PadRight(29) +
                    ("$" + totalEntradas.ToString("N2")).PadLeft(18));

                t.AppendLine("-----------------------------------------------");

                // ==========================================
                // TOTAL NETO DESPUÉS DE MOVIMIENTOS
                // MISMA LÓGICA DEL REPORTE POR CORREO
                // ==========================================

                decimal totalNeto = totalGeneral + movimientosNetos;

                t.Append("\x1B\x45\x01");

                t.AppendLine("TOTAL DE VENTAS:".PadRight(29) +
                    ("$" + totalGeneral.ToString("N2")).PadLeft(18));

                t.AppendLine("GASTOS:".PadRight(29) +
                    ("-$" + totalGastos.ToString("N2")).PadLeft(18));

                t.AppendLine("ENTRADAS:".PadRight(29) +
                    ("+$" + totalEntradas.ToString("N2")).PadLeft(18));

                t.AppendLine("-----------------------------------------------");

                t.Append("\x1D\x21\x10");
                t.AppendLine("TOTAL NETO");
                t.AppendLine("$" + totalNeto.ToString("N2"));
                t.Append("\x1D\x21\x00");

                t.Append("\x1B\x45\x00");

                t.AppendLine("===============================================");
                // ==========================================
                // MENSAJE FINAL
                // ==========================================

                t.Append("\x1B\x61\x01");

                t.AppendLine("");
                t.AppendLine("REPORTE DE VENTAS DEL DIA");
                t.AppendLine("BOUTIQUE JM");
                t.AppendLine("");
                t.AppendLine("");
                t.AppendLine("");

                // ==========================================
                // ENVIAR A IMPRESORA
                // ==========================================

                RawPrinterHelper.SendBytesToPrinter(
                    printer,
                    Encoding.GetEncoding(437).GetBytes(t.ToString()));

                // ==========================================
                // CORTAR PAPEL
                // ==========================================

                RawPrinterHelper.SendBytesToPrinter(
                    printer,
                    Encoding.ASCII.GetBytes("\x1D\x56\x41\x10"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo imprimir el reporte de ventas:\n\n" + ex.Message,
                    "Error de impresión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvCarrito_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columna =
                dgvCarrito.Columns[e.ColumnIndex].Name;

            if (columna != "cantidad" &&
                columna != "descuento")
            {
                e.Cancel = true;
            }

        }

        private void nombre_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode != Keys.Enter)
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            // Actualizar resultados de búsqueda
            BuscarProductos();

            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No se encontró ningún producto con ese código.",
                    "Producto no encontrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                nombre.Clear();
                nombre.Focus();
                return;
            }

            // Seleccionar automáticamente el primer resultado
            dataGridView1.ClearSelection();

            dataGridView1.CurrentCell =
                dataGridView1.Rows[0].Cells["codigo"];

            dataGridView1.Rows[0].Selected = true;

            // Obtener producto seleccionado
            idProducto = Convert.ToInt32(
                dataGridView1.Rows[0].Cells["id_producto"].Value);

            // Cargar fotografía
            CargarFotoProducto();

            // Agregar automáticamente a la nota
            btnAgregar_Click(sender, EventArgs.Empty);

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void metodopago_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DINERO_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                btnCobrar.PerformClick();

            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            CobrarVenta(true);
        }
        public class ConsultaProductoForm : Form
        {
            TextBox txtCodigo;
            Label lblNombre;
            Label lblPrecio;
            Label lblExistencia;



            public ConsultaProductoForm()
            {
                this.SuspendLayout();

                this.Text = "CONSULTA DE PRODUCTOS";
                this.AutoScaleMode = AutoScaleMode.Dpi;
                this.ClientSize = new Size(900, 600);
                this.MinimumSize = new Size(900, 600);
                this.StartPosition = FormStartPosition.CenterParent;
                this.FormBorderStyle = FormBorderStyle.Sizable;
                this.MaximizeBox = true;
                this.MinimizeBox = false;
                this.BackColor = Color.White;
                this.KeyPreview = true;
                this.AutoScroll = true;

                Label titulo = new Label();
                titulo.Text = "CONSULTA RÁPIDA";
                titulo.Font = new System.Drawing.Font("Arial", 17, FontStyle.Bold);
                titulo.Location = new Point(25, 20);
                titulo.AutoSize = true;
                titulo.MaximumSize = new Size(590, 0);
                titulo.ForeColor = Color.Black;
                this.Controls.Add(titulo);

                Label lblCodigo = new Label();
                lblCodigo.Text = "ESCANEA EL CÓDIGO DEL PRODUCTO";
                lblCodigo.Location = new Point(25, 75);
                lblCodigo.AutoSize = true;
                lblCodigo.MaximumSize = new Size(590, 0);
                lblCodigo.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                this.Controls.Add(lblCodigo);

                txtCodigo = new TextBox();
                txtCodigo.Location = new Point(25, 115);
                txtCodigo.Size = new Size(570, 35);
                txtCodigo.Anchor = AnchorStyles.Top |
                                   AnchorStyles.Left |
                                   AnchorStyles.Right;
                txtCodigo.Font = new System.Drawing.Font("Arial", 15);
                this.Controls.Add(txtCodigo);

                txtCodigo.KeyDown += txtCodigo_KeyDown;

                Label lblInformacion = new Label();
                lblInformacion.Text = "INFORMACIÓN DEL PRODUCTO";
                lblInformacion.Location = new Point(25, 175);
                lblInformacion.AutoSize = true;
                lblInformacion.MaximumSize = new Size(590, 0);
                lblInformacion.Font = new System.Drawing.Font("Arial", 11, FontStyle.Bold);
                this.Controls.Add(lblInformacion);

                // ==========================================
                // NOMBRE DEL PRODUCTO
                // ==========================================

                lblNombre = new Label();
                lblNombre.Text = "Nombre: Esperando producto...";
                lblNombre.Location = new Point(25, 215);
                lblNombre.AutoSize = true;
                lblNombre.MaximumSize = new Size(820, 0);
                lblNombre.Font = new System.Drawing.Font("Arial", 11);
                this.Controls.Add(lblNombre);

                // ==========================================
                // PRECIO
                // ==========================================

                lblPrecio = new Label();
                lblPrecio.Text = "Precio: $0.00";
                lblPrecio.Location = new Point(25, 265);
                lblPrecio.AutoSize = true;
                lblPrecio.Font = new System.Drawing.Font("Arial", 12, FontStyle.Bold);
                lblPrecio.ForeColor = Color.DarkGreen;
                this.Controls.Add(lblPrecio);

                // ==========================================
                // EXISTENCIA
                // ==========================================

                lblExistencia = new Label();
                lblExistencia.Text = "Existencia: 0";
                lblExistencia.Location = new Point(25, 305);
                lblExistencia.AutoSize = true;
                lblExistencia.Font = new System.Drawing.Font("Arial", 11);
                this.Controls.Add(lblExistencia);

                // ==========================================
                // AJUSTAR POSICIONES AUTOMÁTICAMENTE
                // ==========================================

                AjustarPosicionesInformacion();
                lblNombre.SizeChanged += (s, e) =>
                {
                    AjustarPosicionesInformacion();
                };

                Button btnEscanearOtro = new Button();
                btnEscanearOtro.Text = "ESCANEAR OTRO";
                btnEscanearOtro.Size = new Size(350, 55);
                btnEscanearOtro.Location = new Point(25, 480);

                btnEscanearOtro.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
                btnEscanearOtro.BackColor = Color.SeaGreen;
                btnEscanearOtro.ForeColor = Color.White;
                btnEscanearOtro.FlatStyle = FlatStyle.Flat;
                btnEscanearOtro.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                btnEscanearOtro.Click += btnEscanearOtro_Click;
                this.Controls.Add(btnEscanearOtro);

                Button btnCerrar = new Button();
                btnCerrar.Text = "CERRAR";
                btnCerrar.Size = new Size(350, 55);
                btnCerrar.Location = new Point(525, 480);
                btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                btnCerrar.BackColor = Color.Firebrick;
                btnCerrar.ForeColor = Color.White;
                btnCerrar.FlatStyle = FlatStyle.Flat;
                btnCerrar.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                btnCerrar.Click += (s, e) => this.Close();
                this.Controls.Add(btnCerrar);

                this.ResumeLayout(false);
                this.PerformLayout();

                this.Shown += (s, e) => txtCodigo.Focus();
            }


            private void AjustarPosicionesInformacion()
            {
                lblPrecio.Location = new Point(
                    25,
                    lblNombre.Bottom + 20
                );

                lblExistencia.Location = new Point(
                    25,
                    lblPrecio.Bottom + 12
                );
            }
            private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
            {
                if (e.KeyCode != Keys.Enter)
                    return;

                e.Handled = true;
                e.SuppressKeyPress = true;

                BuscarProducto();
            }


            private void BuscarProducto()
            {
                string codigo = txtCodigo.Text.Trim();

                if (string.IsNullOrWhiteSpace(codigo))
                {
                    MessageBox.Show(
                        "Escanea primero un código de producto.",
                        "Consulta de productos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtCodigo.Focus();
                    return;
                }

                string codigoNormalizado = codigo.TrimStart('0');

                if (string.IsNullOrEmpty(codigoNormalizado))
                    codigoNormalizado = "0";

                try
                {
                    using (MySqlConnection con = Form1.ConexionBD.Conectar())
                    {
                        string sql = @"
SELECT
    id_producto,
    codigo,
    nombre,
    precio,
    cantidad
FROM productos
WHERE
(
    -- CÓDIGO EXACTO
    codigo = @codigo

    -- CÓDIGO IGNORANDO CEROS INICIALES
    OR TRIM(LEADING '0' FROM codigo) = @codigoNormalizado

    -- CÓDIGO DE BARRAS EXACTO
    OR FIND_IN_SET(
        @codigo,
        REPLACE(IFNULL(codigos_barras, ''), ' ', '')
    ) > 0

    -- CÓDIGO DE BARRAS IGNORANDO CEROS INICIALES
    OR FIND_IN_SET(
        @codigoNormalizado,
        REGEXP_REPLACE(
            REPLACE(IFNULL(codigos_barras, ''), ' ', ''),
            '(^|,)0+',
            '$1'
        )
    ) > 0

    -- COINCIDENCIAS PARCIALES
    OR codigo LIKE @buscar
    OR TRIM(LEADING '0' FROM codigo) LIKE @buscarNormalizado
    OR REPLACE(IFNULL(codigos_barras, ''), ' ', '') LIKE @buscar
    OR REGEXP_REPLACE(
        REPLACE(IFNULL(codigos_barras, ''), ' ', ''),
        '(^|,)0+',
        '$1'
    ) LIKE @buscarNormalizado
)
ORDER BY
    CASE
        WHEN codigo = @codigo THEN 0

        WHEN TRIM(LEADING '0' FROM codigo)
             = @codigoNormalizado THEN 1

        WHEN FIND_IN_SET(
            @codigo,
            REPLACE(IFNULL(codigos_barras, ''), ' ', '')
        ) > 0 THEN 2

        WHEN FIND_IN_SET(
            @codigoNormalizado,
            REGEXP_REPLACE(
                REPLACE(IFNULL(codigos_barras, ''), ' ', ''),
                '(^|,)0+',
                '$1'
            )
        ) > 0 THEN 3

        ELSE 4
    END
LIMIT 1";

                        using (MySqlCommand cmd = new MySqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@codigo", codigo);

                            cmd.Parameters.AddWithValue(
                                "@codigoNormalizado",
                                codigoNormalizado);

                            cmd.Parameters.AddWithValue(
                                "@buscar",
                                "%" + codigo + "%");

                            cmd.Parameters.AddWithValue(
                                "@buscarNormalizado",
                                "%" + codigoNormalizado + "%");

                            using (MySqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    lblNombre.Text =
                                        "Nombre: " + dr["nombre"].ToString();

                                    decimal precio =
                                        Convert.ToDecimal(dr["precio"]);

                                    int existencia =
                                        Convert.ToInt32(dr["cantidad"]);

                                    lblPrecio.Text =
                                        "Precio: $" + precio.ToString("N2");

                                    lblExistencia.Text =
                                        "Existencia: " + existencia;
                                }
                                else
                                {
                                    MessageBox.Show(
                                        "No se encontró ningún producto con ese código.",
                                        "Producto no encontrado",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);

                                    LimpiarConsulta();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ocurrió un error al consultar el producto:\n\n" + ex.Message,
                        "Error de consulta",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    LimpiarConsulta();
                }
            }


            private void btnEscanearOtro_Click(object sender, EventArgs e)
            {
                LimpiarConsulta();
            }



            private void LimpiarConsulta()
            {
                txtCodigo.Clear();

                lblNombre.Text = "Nombre: Esperando producto...";
                lblPrecio.Text = "Precio: $0.00";
                lblExistencia.Text = "Existencia: 0";

                txtCodigo.Focus();
            }
        }

        private void dgvCarrito_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columna =
                dgvCarrito.Columns[e.ColumnIndex].Name;

            if (columna != "descuento" || e.Value == null)
                return;

            int descuento = 0;

            int.TryParse(
                e.Value.ToString(),
                out descuento);

            if (descuento == 0)
            {
                // $0: letra pequeña
                e.CellStyle.Font = fuenteDescuentoCero;
            }
            else
            {
                // Descuento aplicado: un poco más grande
                e.CellStyle.Font = fuenteDescuentoAplicado;

            }
        }

        private void dgvCarrito_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columna =
                dgvCarrito.Columns[e.ColumnIndex].Name;

            if (columna != "cantidad")
                return;

            string valor =
                e.FormattedValue?.ToString().Trim() ?? "";

            // Detectar código de barras largo
            if (valor.Length >= 8 &&
                valor.All(char.IsDigit))
            {
                e.Cancel = true;

                // Ejecutar después de terminar la validación
                dgvCarrito.BeginInvoke(new Action(() =>
                {
                    dgvCarrito.CancelEdit();

                    MessageBox.Show(
                        "ESTÁ ESCANEANDO EN CANTIDAD.\n\n" +
                        "Por favor, regrese al campo de escaneo " +
                        "y escanee el producto de forma correcta.",
                        "ESCANEO INCORRECTO",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    nombre.Focus();
                    nombre.SelectAll();
                }));

                return;
            }

            // Permitir únicamente cantidades enteras
            int cantidad;

            if (!int.TryParse(valor, out cantidad) ||
                cantidad <= 0)
            {
                e.Cancel = true;

            }
        }

        private void RegistrarCredito()
        {
            if (totalNota <= 0)
            {
                MessageBox.Show("La nota no contiene productos.");
                return;
            }

            // ==========================================
            // SELECCIONAR O REGISTRAR CLIENTE
            // ==========================================

            List<ClienteDeuda> clientes = ObtenerClientesConDeuda();

            string cliente = "";

            using (SeleccionarClienteCreditoForm ventana =
                new SeleccionarClienteCreditoForm(clientes))
            {
                if (ventana.ShowDialog(this) != DialogResult.OK)
                    return;

                cliente = ventana.ClienteSeleccionado.Trim();
            }

            using (MySqlConnection con = ConexionBD.Conectar())
            using (MySqlTransaction trans = con.BeginTransaction())
            {
                try
                {
                    MySqlCommand cmd;

                    // 1. VERIFICAR QUE LA NOTA TENGA PRODUCTOS
                    cmd = new MySqlCommand(
                        @"SELECT COUNT(*), IFNULL(SUM(subtotal),0)
                  FROM notas_detalle
                  WHERE id_nota=@nota",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    decimal totalCredito = 0;

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read() || Convert.ToInt32(dr[0]) == 0)
                            throw new Exception("La nota no contiene productos.");

                        totalCredito = Convert.ToDecimal(dr[1]);
                    }

                    if (totalCredito <= 0)
                        throw new Exception("El total del crédito no es válido.");

                    // 2. EVITAR REGISTRAR DOS VECES EL MISMO CRÉDITO
                    cmd = new MySqlCommand(
                        @"SELECT COUNT(*)
                  FROM luisdeudas
                  WHERE id_nota=@nota",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        throw new Exception("Esta nota ya tiene un crédito registrado.");

                    // 3. VERIFICAR EXISTENCIAS
                    cmd = new MySqlCommand(
                        @"SELECT p.nombre
                  FROM productos p
                  INNER JOIN
                  (
                      SELECT id_producto, SUM(cantidad) AS cantidad
                      FROM notas_detalle
                      WHERE id_nota=@nota
                      GROUP BY id_producto
                  ) d ON d.id_producto=p.id_producto
                  WHERE p.cantidad < d.cantidad
                     OR p.cantidad IS NULL
                  LIMIT 1",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    object sinExistencia = cmd.ExecuteScalar();

                    if (sinExistencia != null)
                    {
                        throw new Exception(
                            "No hay existencia suficiente del producto: " +
                            sinExistencia);
                    }

                    // 4. REGISTRAR LA DEUDA
                    cmd = new MySqlCommand(
                        @"INSERT INTO luisdeudas
                  (id_nota, cliente_nombre, total, estado)
                  VALUES
                  (@nota, @cliente, @total, 'PENDIENTE')",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);
                    cmd.Parameters.AddWithValue("@cliente", cliente);
                    cmd.Parameters.AddWithValue("@total", totalCredito);

                    cmd.ExecuteNonQuery();

                    int idDeuda = Convert.ToInt32(cmd.LastInsertedId);

                    // 5. GUARDAR LOS PRODUCTOS DEL CRÉDITO
                    cmd = new MySqlCommand(
                        @"INSERT INTO luisdeudas_detalle
                  (
                      deuda_id,
                      id_producto,
                      producto,
                      cantidad,
                      precio_unitario,
                      total
                  )
                  SELECT
                      @deuda,
                      d.id_producto,
                      COALESCE(p.nombre, 'Producto eliminado'),
                      d.cantidad,
                      d.precio,
                      d.subtotal
                  FROM notas_detalle d
                  LEFT JOIN productos p
                      ON p.id_producto=d.id_producto
                  WHERE d.id_nota=@nota",
                        con, trans);

                    cmd.Parameters.AddWithValue("@deuda", idDeuda);
                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    cmd.ExecuteNonQuery();

                    // 6. DESCONTAR EXISTENCIAS
                    cmd = new MySqlCommand(
                        @"UPDATE productos p
                  INNER JOIN
                  (
                      SELECT id_producto, SUM(cantidad) AS cantidad
                      FROM notas_detalle
                      WHERE id_nota=@nota
                      GROUP BY id_producto
                  ) d ON d.id_producto=p.id_producto
                  SET p.cantidad=p.cantidad-d.cantidad",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    cmd.ExecuteNonQuery();

                    // 7. MARCAR LA NOTA COMO CRÉDITO
                    cmd = new MySqlCommand(
                        @"UPDATE notas
                  SET estado='CREDITO',
                      subtotal=@total,
                      total=@total
                  WHERE id_nota=@nota",
                        con, trans);

                    cmd.Parameters.AddWithValue("@total", totalCredito);
                    cmd.Parameters.AddWithValue("@nota", idNotaActual);

                    cmd.ExecuteNonQuery();

                    // IMPORTANTE:
                    // AQUÍ NO SE INSERTA NADA EN VENTAS.
                    // LA VENTA SE REGISTRARÁ CONFORME SE RECIBAN ABONOS.

                    trans.Commit();
                   
                    MessageBox.Show(
                        "CRÉDITO REGISTRADO CORRECTAMENTE\n\n" +
                        "Cliente: " + cliente + "\n" +
                        "Total: $" + totalCredito.ToString("N2") + "\n" +
                        "Saldo pendiente: $" + totalCredito.ToString("N2"),
                        "Crédito registrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    FinalizarVentaYRefrescar();
                }
                catch (Exception ex)
                {
                    try
                    {
                        trans.Rollback();
                    }
                    catch
                    {
                    }

                    MessageBox.Show(
                        ex.Message,
                        "Error al registrar crédito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void dgvCarrito_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
          
        }

        private void button9_Click(object sender, EventArgs e)
        {
          

        }
    }

}


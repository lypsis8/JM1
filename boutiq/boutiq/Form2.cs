
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace boutiq
{
    public partial class Form2 : Form
    {
        public string NombreUsuario = "";
        public string TipoUsuario = "";
        private bool cargandoCombo = false;
        private bool filtrarPorFecha = false;

        private int idDeudaSeleccionada = 0;
        private int idNotaSeleccionada = 0;

        private decimal totalSeleccionado = 0;
        private decimal abonadoSeleccionado = 0;
        private decimal saldoSeleccionado = 0;

        public Form2()
        {
            InitializeComponent();

            this.Load += Form2_Load;

            dataGridView1.CellClick += dataGridView1_CellClick;

            ConfigurarTablas();
        }

        // ==========================================
        // CONFIGURAR FORMULARIO
        // ==========================================

        private void Form2_Load(object sender, EventArgs e)
        {
            monthCalendar1.MaxSelectionCount = 1;

            CargarClientes();
            CargarCreditos();
        }

        private void ConfigurarTablas()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView2.ReadOnly = true;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.MultiSelect = false;
            dataGridView2.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ==========================================
        // CARGAR CLIENTES CON CRÉDITOS PENDIENTES
        // ==========================================

        private void CargarClientes()
        {
            cargandoCombo = true;

            comboBox1.Items.Clear();
            comboBox1.Items.Add("TODOS");

            using (MySql.Data.MySqlClient.MySqlConnection con =
                Form1.ConexionBD.Conectar())
            {
                string sql = @"
                    SELECT DISTINCT cliente_nombre
                    FROM luisdeudas
                    WHERE estado='PENDIENTE'
                    ORDER BY cliente_nombre";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        comboBox1.Items.Add(
                            dr["cliente_nombre"].ToString());
                    }
                }
            }

            comboBox1.SelectedIndex = 0;

            cargandoCombo = false;
        }

        // ==========================================
        // BUSCAR CRÉDITOS
        // ==========================================

        private void CargarCreditos()
        {
            using (MySql.Data.MySqlClient.MySqlConnection con =
                Form1.ConexionBD.Conectar())
            {
                string cliente = "";

                if (comboBox1.SelectedIndex > 0)
                {
                    cliente = comboBox1.SelectedItem.ToString();
                }

                string busqueda = textBox2.Text.Trim();

                string sql = @"
                    SELECT
                        d.id AS id_deuda,
                        n.folio AS numero_nota,
                        d.fecha AS fecha_credito,
                        d.cliente_nombre AS cliente,
                        d.total AS total,
                        IFNULL(SUM(a.monto),0) AS abonado,
                        d.total - IFNULL(SUM(a.monto),0) AS saldo

                    FROM luisdeudas d

                    LEFT JOIN notas n
                        ON n.id_nota=d.id_nota

                    LEFT JOIN luisdeudas_abonos a
                        ON a.deuda_id=d.id

                    WHERE d.estado='PENDIENTE'

                    AND (
                        @cliente=''
                        OR d.cliente_nombre=@cliente
                    )

                    AND (
                        @buscar=''
                        OR d.cliente_nombre LIKE CONCAT('%',@buscar,'%')
                    )

                    AND (
                        @usarFecha=0
                        OR DATE(d.fecha)=@fecha
                    )

                    GROUP BY
                        d.id,
                        n.folio,
                        d.fecha,
                        d.cliente_nombre,
                        d.total

                    ORDER BY d.fecha DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@cliente", cliente);
                    cmd.Parameters.AddWithValue("@buscar", busqueda);
                    cmd.Parameters.AddWithValue(
                        "@usarFecha",
                        filtrarPorFecha ? 1 : 0);

                    cmd.Parameters.AddWithValue(
                        "@fecha",
                        monthCalendar1.SelectionStart.Date);

                    DataTable dt = new DataTable();

                    using (MySqlDataAdapter da =
                        new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    dataGridView1.DataSource = dt;
                }
            }

            ConfigurarColumnasCreditos();

            LimpiarSeleccion();
        }

        private void ConfigurarColumnasCreditos()
        {
            if (dataGridView1.Columns.Count == 0)
                return;

            dataGridView1.Columns["id_deuda"].Visible = false;

            dataGridView1.Columns["numero_nota"].HeaderText =
                "Número de nota";

            dataGridView1.Columns["fecha_credito"].HeaderText =
                "Fecha del crédito";

            dataGridView1.Columns["cliente"].HeaderText =
                "Cliente";

            dataGridView1.Columns["total"].HeaderText =
                "Total";

            dataGridView1.Columns["abonado"].HeaderText =
                "Abonado";

            dataGridView1.Columns["saldo"].HeaderText =
                "Saldo pendiente";

            dataGridView1.Columns["fecha_credito"].DefaultCellStyle.Format =
                "dd/MM/yyyy";

            string[] columnasPrecio =
            {
                "total",
                "abonado",
                "saldo"
            };

            foreach (string columna in columnasPrecio)
            {
                dataGridView1.Columns[columna].DefaultCellStyle.Format =
                    "C2";
            }
        }

        // ==========================================
        // COMBOBOX: FILTRAR POR CLIENTE
        // ==========================================

        private void comboBox1_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (cargandoCombo)
                return;

            CargarCreditos();
        }

        // ==========================================
        // BUSCADOR POR NOMBRE
        // ==========================================

        private void textBox2_TextChanged(
            object sender,
            EventArgs e)
        {
            CargarCreditos();
        }

        // ==========================================
        // SELECCIONAR CRÉDITO
        // ==========================================

        private void dataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila =
                dataGridView1.Rows[e.RowIndex];

            idDeudaSeleccionada =
                Convert.ToInt32(fila.Cells["id_deuda"].Value);

            totalSeleccionado =
                Convert.ToDecimal(fila.Cells["total"].Value);

            abonadoSeleccionado =
                Convert.ToDecimal(fila.Cells["abonado"].Value);

            saldoSeleccionado =
                Convert.ToDecimal(fila.Cells["saldo"].Value);

            CargarProductosDeuda();
            ActualizarTotal();
        }

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            // La selección se maneja en CellClick.
        }

        // ==========================================
        // CARGAR PRODUCTOS DEL CRÉDITO
        // ==========================================

        private void CargarProductosDeuda()
        {
            using (MySql.Data.MySqlClient.MySqlConnection con =
                Form1.ConexionBD.Conectar())
            {
                string sql = @"
                    SELECT
                        producto AS Producto,
                        cantidad AS Cantidad,
                        precio_unitario AS Precio,
                        total AS Subtotal

                    FROM luisdeudas_detalle

                    WHERE deuda_id=@id

                    ORDER BY producto ASC";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@id",
                        idDeudaSeleccionada);

                    DataTable dt = new DataTable();

                    using (MySqlDataAdapter da =
                        new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    dataGridView2.DataSource = dt;
                }
            }

            if (dataGridView2.Columns.Count > 0)
            {
                dataGridView2.Columns["Producto"].HeaderText =
                    "Producto";

                dataGridView2.Columns["Cantidad"].HeaderText =
                    "Cantidad";

                dataGridView2.Columns["Precio"].HeaderText =
                    "Precio";

                dataGridView2.Columns["Subtotal"].HeaderText =
                    "Subtotal";

                dataGridView2.Columns["Precio"].DefaultCellStyle.Format =
                    "C2";

                dataGridView2.Columns["Subtotal"].DefaultCellStyle.Format =
                    "C2";
            }
        }

        // ==========================================
        // MOSTRAR TOTAL, ABONADO Y SALDO
        // ==========================================

        private void ActualizarTotal()
        {
            label1.Text =
                "TOTAL: $" + totalSeleccionado.ToString("N2") +
                "    ABONADO: $" + abonadoSeleccionado.ToString("N2") +
                "    SALDO: $" + saldoSeleccionado.ToString("N2");
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ActualizarTotal();
        }

        // ==========================================
        // CANTIDAD A ABONAR
        // ==========================================

        private void textBox1_TextChanged(
            object sender,
            EventArgs e)
        {
            decimal monto;

            if (!decimal.TryParse(
                textBox1.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out monto))
            {
                return;
            }

            if (monto > saldoSeleccionado)
            {
                textBox1.BackColor = Color.MistyRose;
            }
            else
            {
                textBox1.BackColor = Color.White;
            }
        }

        // ==========================================
        // REGISTRAR ABONO
        // ==========================================

        private void button1_Click(object sender, EventArgs e)
        {

            if (idDeudaSeleccionada <= 0)
            {
                MessageBox.Show("Selecciona un crédito.");
                return;
            }

            decimal montoAbono;

            if (!decimal.TryParse(
                textBox1.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out montoAbono))
            {
                MessageBox.Show("Escribe una cantidad válida.");
                return;
            }

            if (montoAbono <= 0)
            {
                MessageBox.Show("El abono debe ser mayor a cero.");
                return;
            }

            if (montoAbono > saldoSeleccionado)
            {
                MessageBox.Show(
                    "El abono no puede ser mayor al saldo pendiente.");
                return;
            }

            DialogResult confirmar = MessageBox.Show(
                "¿Deseas registrar este abono?\n\n" +
                "Cliente: " + comboBox1.Text + "\n" +
                "Abono: $" + montoAbono.ToString("N2") + "\n" +
                "Saldo anterior: $" + saldoSeleccionado.ToString("N2"),
                "Confirmar abono",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            using (MySqlConnection con = Form1.ConexionBD.Conectar())
            using (MySqlTransaction trans = con.BeginTransaction())
            {
                try
                {
                    MySqlCommand cmd;

                    // 1. BLOQUEAR Y CONSULTAR EL CRÉDITO
                    cmd = new MySqlCommand(
                        @"SELECT id_nota, total
                  FROM luisdeudas
                  WHERE id=@id
                  AND estado='PENDIENTE'
                  FOR UPDATE",
                        con, trans);

                    cmd.Parameters.AddWithValue("@id", idDeudaSeleccionada);

                    int idNota = 0;
                    decimal totalDeuda = 0;

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                            throw new Exception("El crédito ya no está pendiente.");

                        idNota = Convert.ToInt32(dr["id_nota"]);
                        totalDeuda = Convert.ToDecimal(dr["total"]);
                    }

                    // 2. CALCULAR CUÁNTO SE HA ABONADO
                    cmd = new MySqlCommand(
                        @"SELECT IFNULL(SUM(monto),0)
                  FROM luisdeudas_abonos
                  WHERE deuda_id=@deuda",
                        con, trans);

                    cmd.Parameters.AddWithValue("@deuda", idDeudaSeleccionada);

                    decimal abonadoAnterior =
                        Convert.ToDecimal(cmd.ExecuteScalar());

                    decimal nuevoAbonado = abonadoAnterior + montoAbono;
                    decimal nuevoSaldo = totalDeuda - nuevoAbonado;

                    if (nuevoSaldo < -0.01m)
                        throw new Exception("El abono supera el saldo de la deuda.");

                    if (nuevoSaldo < 0)
                        nuevoSaldo = 0;

                    // 3. REGISTRAR EL ABONO EN SU HISTORIAL
                    cmd = new MySqlCommand(
                        @"INSERT INTO luisdeudas_abonos
                  (deuda_id, monto)
                  VALUES
                  (@deuda, @monto)",
                        con, trans);

                    cmd.Parameters.AddWithValue("@deuda", idDeudaSeleccionada);
                    cmd.Parameters.AddWithValue("@monto", montoAbono);

                    cmd.ExecuteNonQuery();

                    // 4. REGISTRAR EL DINERO RECIBIDO EN VENTAS
                    // CADA ABONO SE REGISTRA COMO UNA ENTRADA DE CAJA.
                    // NO SE INSERTAN PRODUCTOS EN ventas_detalle.

                    cmd = new MySqlCommand(
                        @"INSERT INTO ventas
                  (id_nota, total, tipo_venta)
                  VALUES
                  (@nota, @monto, 'NORMAL')",
                        con, trans);

                    cmd.Parameters.AddWithValue("@nota", idNota);
                    cmd.Parameters.AddWithValue("@monto", montoAbono);

                    cmd.ExecuteNonQuery();

                    // 5. SI YA SE LIQUIDÓ, CERRAR EL CRÉDITO
                    if (nuevoSaldo <= 0)
                    {
                        cmd = new MySqlCommand(
                            @"UPDATE luisdeudas
                      SET estado='PAGADA'
                      WHERE id=@deuda",
                            con, trans);

                        cmd.Parameters.AddWithValue(
                            "@deuda",
                            idDeudaSeleccionada);

                        cmd.ExecuteNonQuery();

                        cmd = new MySqlCommand(
                            @"UPDATE notas
                      SET estado='PAGADA'
                      WHERE id_nota=@nota",
                            con, trans);

                        cmd.Parameters.AddWithValue("@nota", idNota);

                        cmd.ExecuteNonQuery();
                    }

                    // 6. CONFIRMAR TODO
                    trans.Commit();

                    MessageBox.Show(
                        "ABONO REGISTRADO CORRECTAMENTE\n\n" +
                        "Abono recibido: $" + montoAbono.ToString("N2") + "\n" +
                        "Total abonado: $" + nuevoAbonado.ToString("N2") + "\n" +
                        "Saldo pendiente: $" + nuevoSaldo.ToString("N2") +
                        (nuevoSaldo == 0 ? "\n\n¡CRÉDITO LIQUIDADO!" : ""),
                        "Abono registrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // 7. ACTUALIZAR PANTALLA
                    CargarClientes();
                    CargarCreditos();

                    LimpiarSeleccion();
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
                        "Error al registrar abono",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }


        }

        // ==========================================
        // FILTRAR CRÉDITOS POR FECHA
        // ==========================================

        private void monthCalendar1_DateChanged(
            object sender,
            DateRangeEventArgs e)
        {
            filtrarPorFecha = true;

            CargarCreditos();
        }

        // ==========================================
        // PRODUCTOS DEL CRÉDITO
        // ==========================================

        private void dataGridView2_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            // Solo consulta de productos.
        }

        // ==========================================
        // LIMPIAR SELECCIÓN
        // ==========================================

        private void LimpiarSeleccion()
        {
            idDeudaSeleccionada = 0;
            idNotaSeleccionada = 0;

            totalSeleccionado = 0;
            abonadoSeleccionado = 0;
            saldoSeleccionado = 0;

            dataGridView2.DataSource = null;

            label1.Text =
                "Selecciona un crédito para consultar su total.";

            textBox1.Clear();
            textBox1.BackColor = Color.White;
        }

        private void Form2_Load_1(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form1 s = new Form1();
            s.NombreUsuario = this.NombreUsuario;
            s.TipoUsuario = this.TipoUsuario;
            this.Hide();
            s.ShowDialog();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            PRODUCTOS XS = new PRODUCTOS();
            XS.NombreUsuario = this.NombreUsuario;
            XS.TipoUsuario = this.TipoUsuario;
            this.Hide();
            XS.ShowDialog();
            this.Hide();

            this.Close();
        }

     
    }
}

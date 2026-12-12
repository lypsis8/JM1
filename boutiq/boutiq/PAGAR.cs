
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using V1;

namespace boutiq
{
    public partial class lblNota : Form
    {
        public lblNota()
        {
            InitializeComponent();
        }

        int idNota;
        decimal totalNota;

        public string NombreUsuario = "";
        public string TipoUsuario = "";

        public lblNota(int idNotaRecibido, decimal totalRecibido)
        {
            InitializeComponent();

            idNota = idNotaRecibido;
            totalNota = totalRecibido;
        }

        private void PAGAR_Load(object sender, EventArgs e)
        {
            lblNot.Text = "Nota #: " + idNota;

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string query =
                    "SELECT SUM(precio * cantidad) " +
                    "FROM notas_detalle " +
                    "WHERE id_nota = @id";

                MySqlCommand cmd =
                    new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    idNota);

                object result =
                    cmd.ExecuteScalar();

                decimal total =
                    result != DBNull.Value
                    ? Convert.ToDecimal(result)
                    : 0;

                totalNota = total;

                lblTotal.Text =
                    "$ " + total.ToString("0.00");
            }

            CargarProductos();
        }


        private void ImprimirTicket(bool cortesia)
        {
            string printer = "fs";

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
                "NOTA #" + idNota + "\n\n";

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
                    new Size(450, 250));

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

            t.AppendLine("DULCERÍA EL RAYO");
            t.AppendLine("Dulces, sabores y mucho más");

            t.AppendLine("");

            if (cortesia)
            {
                t.AppendLine("******** CORTESÍA ********");
            }
            else
            {
                t.AppendLine("******** VENTA NORMAL ********");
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
                "Tipo: " +
                (cortesia ? "CORTESÍA" : "NORMAL"));

            t.AppendLine(
                "-----------------------------------------------");

            // ==============================
            // ENCABEZADOS
            // ==============================

            t.AppendLine(
                "PRODUCTO".PadRight(36) +
                "TOTAL".PadLeft(11));

            t.AppendLine(
                "-----------------------------------------------");

            // ==============================
            // PRODUCTOS
            // ==============================

            foreach (
                DataGridViewRow row
                in dgvProductos.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string producto =
                    row.Cells["producto"]
                    .Value?.ToString() ?? "";

                decimal subtotal =
                    Convert.ToDecimal(
                        row.Cells["subtotal"]
                        .Value);

                if (producto.Length > 34)
                {
                    producto =
                        producto.Substring(0, 34);
                }

                string precio =
                    "$" +
                    subtotal.ToString("0.00");

                t.AppendLine(
                    producto.PadRight(36) +
                    precio.PadLeft(11));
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
            }
            else
            {
                t.AppendLine(
                    "¡GRACIAS POR TU COMPRA!");

                t.AppendLine("");

                t.AppendLine(
                    "¡Que disfrutes tus dulces!");
            }

            t.AppendLine("");

            t.AppendLine(
                "DULCERÍA EL RAYO");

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


        void CargarProductos()
        {
            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                string query = @"
SELECT 
    p.nombre AS producto,

    i.talla AS Tamaño,

    i.color AS Sabor,

    d.cantidad,

    d.precio,

    d.subtotal

FROM notas_detalle d

INNER JOIN inventario i
    ON d.id_inventario = i.id_inventario

INNER JOIN productos p
    ON i.id_producto = p.id_producto

WHERE d.id_nota = @id";

                MySqlCommand cmd =
                    new MySqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    idNota);

                MySqlDataAdapter da =
                    new MySqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvProductos.DataSource =
                    dt;

                // ==============================
                // ENCABEZADOS VISUALES
                // ==============================

                if (dgvProductos.Columns.Contains("producto"))
                    dgvProductos.Columns["producto"]
                        .HeaderText = "Producto";

                if (dgvProductos.Columns.Contains("Tamaño"))
                    dgvProductos.Columns["Tamaño"]
                        .HeaderText = "Tamaño";

                if (dgvProductos.Columns.Contains("Sabor"))
                    dgvProductos.Columns["Sabor"]
                        .HeaderText = "Sabor";

                if (dgvProductos.Columns.Contains("cantidad"))
                    dgvProductos.Columns["cantidad"]
                        .HeaderText = "Cantidad";

                if (dgvProductos.Columns.Contains("precio"))
                    dgvProductos.Columns["precio"]
                        .HeaderText = "Precio";

                if (dgvProductos.Columns.Contains("subtotal"))
                    dgvProductos.Columns["subtotal"]
                        .HeaderText = "Subtotal";
            }
        }

        private void label1_Click(
            object sender,
            EventArgs e)
        {

        }

        public class ConexionBD
        {
            public static MySqlConnection Conectar()
            {
                string cadena =
                    "server=localhost; database=elrayo; user=root; password=luis;";

                MySqlConnection conexion =
                    new MySqlConnection(cadena);

                conexion.Open();

                return conexion;
            }
        }

        private void button2_Click(
            object sender,
            EventArgs e)
        {
            using (MySqlConnection con =
                ConexionBD.Conectar())
            {
                MySqlCommand cmd =
                    new MySqlCommand(
                        "UPDATE notas " +
                        "SET estado = 'PAGADA' " +
                        "WHERE id_nota = @id",
                        con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    idNota);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show(
                "Pago realizado sin ticket");

            this.Close();
        }

        private void AbrirCajaRegistradora()
        {
            string impresora =
                "fs";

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

        private void button1_Click(
            object sender,
            EventArgs e)
        {
            decimal dineroRecibido;
            decimal cambio;

            if (!ObtenerCambio(out dineroRecibido, out cambio))
                return;

            MessageBox.Show(
                "TOTAL: $" + totalNota.ToString("0.00") + "\n\n" +
                "PAGÓ CON: $" + dineroRecibido.ToString("0.00") + "\n" +
                "CAMBIO: $" + cambio.ToString("0.00"),
                "Pago",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ProcesarPago(false);
        }

        private void button3_Click(
            object sender,
            EventArgs e)
        {
            this.DialogResult =
                DialogResult.Cancel;

            this.Close();
        }

        private void pictureBox1_Click(
            object sender,
            EventArgs e)
        {
            Form1 frm =
                new Form1(idNota);

            frm.Show();

            this.Close();
        }
        private void ProcesarPago(bool cortesia)
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlTransaction trans = con.BeginTransaction();

                try
                {
                    // ==========================
                    // 1. GUARDAR LA VENTA
                    // ==========================

                    MySqlCommand cmdVenta =
                        new MySqlCommand(
                            @"INSERT INTO ventas
                    (id_nota,total,tipo_venta)
                    VALUES(@nota,@total,@tipo)",
                            con,
                            trans);

                    cmdVenta.Parameters.AddWithValue(
                        "@nota",
                        idNota);

                    cmdVenta.Parameters.AddWithValue(
                        "@total",
                        totalNota);

                    cmdVenta.Parameters.AddWithValue(
                        "@tipo",
                        cortesia ? "CORTESIA" : "NORMAL");

                    cmdVenta.ExecuteNonQuery();

                    int idVenta =
                        Convert.ToInt32(
                            cmdVenta.LastInsertedId);


                    // ==========================
                    // 2. GUARDAR EL DETALLE
                    // ==========================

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
    i.talla,
    i.color,
    d.cantidad,
    d.precio,
    d.subtotal
FROM notas_detalle d
INNER JOIN inventario i
    ON d.id_inventario = i.id_inventario
INNER JOIN productos p
    ON i.id_producto = p.id_producto
WHERE d.id_nota = @idNota";

                    MySqlCommand cmdDetalle =
                        new MySqlCommand(
                            sqlDetalle,
                            con,
                            trans);

                    cmdDetalle.Parameters.AddWithValue(
                        "@idVenta",
                        idVenta);

                    cmdDetalle.Parameters.AddWithValue(
                        "@idNota",
                        idNota);

                    cmdDetalle.ExecuteNonQuery();


                    // ==========================
                    // 3. DESCONTAR INVENTARIO
                    // ==========================

                    string sqlInventario = @"
UPDATE inventario i
INNER JOIN notas_detalle d
    ON i.id_inventario = d.id_inventario
SET
    i.cantidad = i.cantidad - d.cantidad
WHERE d.id_nota = @idNota";

                    MySqlCommand cmdInventario =
                        new MySqlCommand(
                            sqlInventario,
                            con,
                            trans);

                    cmdInventario.Parameters.AddWithValue(
                        "@idNota",
                        idNota);

                    cmdInventario.ExecuteNonQuery();


                    // ==========================
                    // 4. MARCAR NOTA COMO PAGADA
                    // ==========================

                    MySqlCommand cerrarNota =
                        new MySqlCommand(
                            @"UPDATE notas
                      SET estado='PAGADA'
                      WHERE id_nota=@id",
                            con,
                            trans);

                    cerrarNota.Parameters.AddWithValue(
                        "@id",
                        idNota);

                    cerrarNota.ExecuteNonQuery();


                    // ==========================
                    // 5. CONFIRMAR
                    // ==========================

                    trans.Commit();


                    // ==========================
                    // 6. IMPRIMIR TICKET
                    // ==========================

                    ImprimirTicket(cortesia);


                    // ==========================
                    // 7. ABRIR CAJÓN
                    // ==========================

                    if (!cortesia)
                    {
                        AbrirCajaRegistradora();
                    }


                    // ==========================
                    // MENSAJE
                    // ==========================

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
                        MessageBox.Show(
                            "Pago realizado correctamente.");
                    }


                    this.DialogResult =
                        DialogResult.OK;

                    this.Close();
                }
                catch (Exception ex)
                {
                    trans.Rollback();

                    MessageBox.Show(
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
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
        private void btnCortesia_Click(object sender, EventArgs e)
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

        private void DINERO_TextChanged(object sender, EventArgs e)
        {
            //INGRESAR CUANTO TE DAN
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

            decimal dineroRecibido;
            decimal cambio;

            if (!ObtenerCambio(out dineroRecibido, out cambio))
                return;

          

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlTransaction trans = con.BeginTransaction();

                try
                {
                    // GUARDAR VENTA
                    MySqlCommand cmdVenta = new MySqlCommand(
                        @"INSERT INTO ventas
                (id_nota, total, tipo_venta)
                VALUES(@nota, @total, 'NORMAL')",
                        con,
                        trans);

                    cmdVenta.Parameters.AddWithValue("@nota", idNota);
                    cmdVenta.Parameters.AddWithValue("@total", totalNota);

                    cmdVenta.ExecuteNonQuery();

                    int idVenta = Convert.ToInt32(cmdVenta.LastInsertedId);

                    // GUARDAR DETALLE
                    MySqlCommand cmdDetalle = new MySqlCommand(
                        @"INSERT INTO ventas_detalle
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
                    i.talla,
                    i.color,
                    d.cantidad,
                    d.precio,
                    d.subtotal
                FROM notas_detalle d
                INNER JOIN inventario i
                    ON d.id_inventario = i.id_inventario
                INNER JOIN productos p
                    ON i.id_producto = p.id_producto
                WHERE d.id_nota = @idNota",
                        con,
                        trans);

                    cmdDetalle.Parameters.AddWithValue("@idVenta", idVenta);
                    cmdDetalle.Parameters.AddWithValue("@idNota", idNota);

                    cmdDetalle.ExecuteNonQuery();

                    // DESCONTAR INVENTARIO
                    MySqlCommand cmdInventario = new MySqlCommand(
                        @"UPDATE inventario i
                INNER JOIN notas_detalle d
                    ON i.id_inventario = d.id_inventario
                SET i.cantidad = i.cantidad - d.cantidad
                WHERE d.id_nota = @idNota",
                        con,
                        trans);

                    cmdInventario.Parameters.AddWithValue("@idNota", idNota);

                    cmdInventario.ExecuteNonQuery();

                    // CERRAR NOTA
                    MySqlCommand cerrarNota = new MySqlCommand(
                        @"UPDATE notas
                SET estado = 'PAGADA'
                WHERE id_nota = @id",
                        con,
                        trans);

                    cerrarNota.Parameters.AddWithValue("@id", idNota);

                    cerrarNota.ExecuteNonQuery();

                    trans.Commit();

                    // ABRIR CAJÓN
                    AbrirCajaRegistradora();

                    MessageBox.Show(
                        "PAGO REALIZADO\n\n" +
                        "Total: $" + totalNota.ToString("0.00") + "\n" +
                        "Recibido: $" + dineroRecibido.ToString("0.00") + "\n" +
                        "Cambio: $" + cambio.ToString("0.00"),
                        "Pago realizado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    trans.Rollback();

                    MessageBox.Show(
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }


            //PAGAR SIN TIKET
        }

        private void DINERO_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && DINERO.Text.Contains("."))
            {
                e.Handled = true;
            }
        
    }
    }
}

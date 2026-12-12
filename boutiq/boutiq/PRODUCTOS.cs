
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Threading.Tasks;

namespace boutiq
{
    public partial class PRODUCTOS : Form
    {
        private string ultimoTextoCodigos = "";
        private bool procesandoCodigos = false;
        int idProducto = 0;

        int idCategoria = 0;
        string rutaFoto = "";
        private bool procesandoEliminacion = false;
        string carpetaFotos =
        Path.Combine(Application.StartupPath, "FotosProductos");
        public PRODUCTOS()
        {
            InitializeComponent();

            this.Load -= PRODUCTOS_Load;
            this.Load += PRODUCTOS_Load;

            this.Shown += PRODUCTOS_Shown;
            this.WindowState = FormWindowState.Maximized;

            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.EditMode = DataGridViewEditMode.EditProgrammatically;

            borracodigo.TextChanged += borracodigo_TextChanged;
            borracodigo.KeyPress += borracodigo_KeyPress;

            dgvCategorias.ReadOnly = true;
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.AllowUserToDeleteRows = false;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.MultiSelect = false;
            dgvCategorias.EditMode = DataGridViewEditMode.EditProgrammatically;
        }


        private void PRODUCTOS_Shown(object sender, EventArgs e)
        {
            txtCodigo.Focus();
            txtCodigo.SelectionStart = txtCodigo.Text.Length;
        }
        public class ConexionBD
        {
            public static MySqlConnection Conectar()
            {
                string cadena =
                "server=localhost;database=juan;user=root;password=luis;";

                MySqlConnection con = new MySqlConnection(cadena);

                con.Open();

                return con;
            }
        }
        private void RegistrarHistorial(
    MySqlConnection con,
    string tipoCambio,
    int? idProducto,
    int? idInventario,
    string codigoProducto,
    string producto,
    string tamaño,
    string sabor,
    string campoModificado,
    string valorAnterior,
    string valorNuevo,
MySqlTransaction transaccion = null)
        {
            string sql = @"
INSERT INTO historial_inventario
(
    tipo_cambio,
    id_producto,
    id_inventario,
    codigo_producto,
    producto,
    talla,
    color,
    campo_modificado,
    valor_anterior,
    valor_nuevo,
    usuario
)
VALUES
(
    @tipo,
    @idProducto,
    @idInventario,
    @codigo,
    @producto,
    @talla,
    @color,
    @campo,
    @anterior,
    @nuevo,
    @usuario
)";

            using (MySqlCommand cmd = new MySqlCommand(sql, con, transaccion))
            {
                cmd.Parameters.AddWithValue("@tipo", tipoCambio);
                cmd.Parameters.AddWithValue(
                    "@idProducto",
                    idProducto.HasValue ? (object)idProducto.Value : DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@idInventario",
                    idInventario.HasValue ? (object)idInventario.Value : DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@codigo",
                    string.IsNullOrWhiteSpace(codigoProducto)
                        ? (object)DBNull.Value
                        : codigoProducto);

                cmd.Parameters.AddWithValue(
                    "@producto",
                    string.IsNullOrWhiteSpace(producto)
                        ? (object)DBNull.Value
                        : producto);

                cmd.Parameters.AddWithValue(
                    "@talla",
                    string.IsNullOrWhiteSpace(tamaño)
                        ? (object)DBNull.Value
                        : tamaño);

                cmd.Parameters.AddWithValue(
                    "@color",
                    string.IsNullOrWhiteSpace(sabor)
                        ? (object)DBNull.Value
                        : sabor);

                cmd.Parameters.AddWithValue(
                    "@campo",
                    string.IsNullOrWhiteSpace(campoModificado)
                        ? (object)DBNull.Value
                        : campoModificado);

                cmd.Parameters.AddWithValue(
                    "@anterior",
                    string.IsNullOrWhiteSpace(valorAnterior)
                        ? (object)DBNull.Value
                        : valorAnterior);

                cmd.Parameters.AddWithValue(
                    "@nuevo",
                    string.IsNullOrWhiteSpace(valorNuevo)
                        ? (object)DBNull.Value
                        : valorNuevo);

                cmd.Parameters.AddWithValue(
    "@usuario",
    string.IsNullOrWhiteSpace(NombreUsuario)
        ? "USUARIO NO IDENTIFICADO"
        : NombreUsuario);

                cmd.ExecuteNonQuery();
            }
        }
        private async Task CargarDatosInicialesAsync()
        {
            DataTable dtCategorias = null;
            DataTable dtProductos = null;

            await Task.Run(() =>
            {
                using (MySqlConnection con = ConexionBD.Conectar())
                {
                    string sqlCategorias = @"
                SELECT id_categoria, nombre
                FROM categorias
                ORDER BY nombre";

                    using (MySqlDataAdapter da =
                        new MySqlDataAdapter(sqlCategorias, con))
                    {
                        dtCategorias = new DataTable();
                        da.Fill(dtCategorias);
                    }

                    string sqlProductos = @"
                SELECT
                    p.id_producto,
                    p.codigo,
                    p.codigos_barras,
                    p.nombre,
                    c.nombre AS Categoria,
                    p.cantidad AS Existencia,
                    p.precio AS Precio
                FROM productos p
                INNER JOIN categorias c
                    ON p.id_categoria = c.id_categoria
                ORDER BY p.nombre";

                    using (MySqlDataAdapter da =
                        new MySqlDataAdapter(sqlProductos, con))
                    {
                        dtProductos = new DataTable();
                        da.Fill(dtProductos);
                    }
                }
            });

            // =====================================
            // CARGAR CATEGORÍAS
            // =====================================

            cmbCategoria.DataSource = dtCategorias.Copy();
            cmbCategoria.DisplayMember = "nombre";
            cmbCategoria.ValueMember = "id_categoria";

            dgvCategorias.DataSource = dtCategorias;

            dgvCategorias.Columns["id_categoria"].Visible = false;
            dgvCategorias.Columns["nombre"].HeaderText = "Categoría";

            // =====================================
            // CARGAR PRODUCTOS
            // =====================================

            dgvProductos.DataSource = dtProductos;

            dgvProductos.Columns["id_producto"].Visible = false;
            dgvProductos.Columns["codigo"].Visible = false;
            dgvProductos.Columns["codigos_barras"].Visible = false;

            dgvProductos.Columns["nombre"].HeaderText = "Producto";
            dgvProductos.Columns["Categoria"].HeaderText = "Categoría";
            dgvProductos.Columns["Existencia"].HeaderText = "Existencia";
            dgvProductos.Columns["Precio"].HeaderText = "Precio";

            dgvProductos.Columns["nombre"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dgvProductos.Columns["nombre"].DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvProductos.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.DisplayedCells;
        }
        private bool CodigoExiste(MySqlConnection con, string codigo, int idActual)
        {
            string sql = @"
        SELECT nombre
        FROM productos
        WHERE codigo = @codigo
          AND id_producto <> @id
        LIMIT 1";

            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@id", idActual);

                object resultado = cmd.ExecuteScalar();

                if (resultado != null && resultado != DBNull.Value)
                {
                    MessageBox.Show(
                        "Este código ya está registrado.\n\n" +
                        "Código: " + codigo + "\n" +
                        "Producto existente: " + resultado.ToString() +
                        "\n\nNo se guardaron los cambios. " +
                        "Tu información sigue en pantalla.",
                        "Código duplicado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return true;
                }
            }

            return false;
        }

        private void CargarCatalogos()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
            SELECT id_categoria, nombre
            FROM categorias
            ORDER BY nombre";

                DataTable dt = new DataTable();

                using (MySqlDataAdapter da = new MySqlDataAdapter(sql, con))
                {
                    da.Fill(dt);
                }

                // COMBOBOX
                cmbCategoria.DataSource = dt.Copy();
                cmbCategoria.DisplayMember = "nombre";
                cmbCategoria.ValueMember = "id_categoria";

                // GRID DE CATEGORIAS
                dgvCategorias.DataSource = dt;

                dgvCategorias.Columns["id_categoria"].Visible = false;
                dgvCategorias.Columns["nombre"].HeaderText = "Categoría";
            }
        }

        private DataRow ObtenerProductoAnterior(
    MySqlConnection con,
    int idProducto)
        {
            DataTable tabla = new DataTable();

            using (MySqlCommand cmd = new MySqlCommand(
                @"SELECT
              p.codigo,
              p.codigos_barras,
              p.nombre,
              p.id_categoria,
              p.cantidad,
              p.precio,
              c.nombre AS categoria
          FROM productos p
          LEFT JOIN categorias c
              ON p.id_categoria = c.id_categoria
          WHERE p.id_producto = @id",
                con))
            {
                cmd.Parameters.AddWithValue("@id", idProducto);

                using (MySqlDataAdapter adapter =
                    new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(tabla);
                }
            }

            if (tabla.Rows.Count == 0)
                return null;

            return tabla.Rows[0];
        }
        private void CargarCategorias()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlDataAdapter da =
                new MySqlDataAdapter(
                "SELECT id_categoria,nombre FROM categorias ORDER BY nombre",
                con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmbCategoria.DataSource = dt;
                cmbCategoria.DisplayMember = "nombre";
                cmbCategoria.ValueMember = "id_categoria";
            }
        }

        private void CargarProductos()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
SELECT
    p.id_producto,
    p.codigo,
    p.codigos_barras,
    p.nombre,
    c.nombre AS Categoria,
    p.cantidad AS Existencia,
    p.precio AS Precio
FROM productos p
INNER JOIN categorias c
    ON p.id_categoria = c.id_categoria
ORDER BY p.nombre";

                MySqlDataAdapter da =
                    new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvProductos.DataSource = null;
                dgvProductos.DataSource = dt;

                // ==========================================
                // OCULTAR IDENTIFICADORES
                // ==========================================

                // ==========================================
                // OCULTAR COLUMNAS QUE NO QUIERES MOSTRAR
                // ==========================================

                if (dgvProductos.Columns.Contains("id_producto"))
                    dgvProductos.Columns["id_producto"].Visible = false;

                if (dgvProductos.Columns.Contains("codigo"))
                    dgvProductos.Columns["codigo"].Visible = false;

                if (dgvProductos.Columns.Contains("codigos_barras"))
                    dgvProductos.Columns["codigos_barras"].Visible = false;
                // ==========================================
                // ENCABEZADOS
                // ==========================================

        

                dgvProductos.Columns["nombre"].HeaderText =
                    "Producto";

                dgvProductos.Columns["Categoria"].HeaderText =
                    "Categoría";

                dgvProductos.Columns["Existencia"].HeaderText =
                    "Existencia";

                dgvProductos.Columns["Precio"].HeaderText =
                    "Precio";

                // ==========================================
                // NOMBRE COMPLETO DEL PRODUCTO
                // ==========================================

                // El nombre ocupa el espacio disponible
                dgvProductos.Columns["nombre"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;

                // Permitir que el nombre baje a otra línea
                dgvProductos.Columns["nombre"].DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                // Ajustar la altura de la fila al nombre
                dgvProductos.AutoSizeRowsMode =
     DataGridViewAutoSizeRowsMode.DisplayedCells;
            }
        }


        private void BuscarProductos()
        {
            string textoBuscar = txtBuscar.Text.Trim();

            string codigoNormalizado = textoBuscar.TrimStart('0');

            if (string.IsNullOrEmpty(codigoNormalizado))
                codigoNormalizado = "0";

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
SELECT
    p.id_producto,
    p.codigo,
    p.codigos_barras,
    p.nombre,
    c.nombre AS Categoria,
    p.cantidad AS Existencia,
    p.precio AS Precio
FROM productos p
INNER JOIN categorias c
    ON p.id_categoria = c.id_categoria
WHERE
(
    -- CÓDIGO EXACTO
    p.codigo LIKE @buscar

    -- CÓDIGO IGNORANDO CEROS INICIALES
    OR TRIM(LEADING '0' FROM p.codigo)
       LIKE @buscarNormalizado

    -- NOMBRE
    OR p.nombre LIKE @buscar

    -- CÓDIGOS DE BARRAS ORIGINALES
    OR REPLACE(IFNULL(p.codigos_barras, ''), ' ', '')
       LIKE @buscar

    -- CÓDIGOS DE BARRAS IGNORANDO CEROS INICIALES
    OR REGEXP_REPLACE(
        REPLACE(IFNULL(p.codigos_barras, ''), ' ', ''),
        '(^|,)0+',
        '$1'
    ) LIKE @buscarNormalizado
)
ORDER BY
    CASE
        WHEN @textoBuscar = '' THEN 4

        -- PRIORIDAD 1: CÓDIGO EXACTO
        WHEN p.codigo = @codigoExacto THEN 0

        -- PRIORIDAD 2: CÓDIGO SIN CEROS INICIALES
        WHEN TRIM(LEADING '0' FROM p.codigo)
             = @codigoNormalizado THEN 1

        -- PRIORIDAD 3: CÓDIGO DE BARRAS EXACTO
        WHEN FIND_IN_SET(
            @codigoExacto,
            REPLACE(IFNULL(p.codigos_barras, ''), ' ', '')
        ) > 0 THEN 2

        -- PRIORIDAD 4: CÓDIGO DE BARRAS NORMALIZADO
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

                MySqlDataAdapter da =
                    new MySqlDataAdapter(sql, con);

                da.SelectCommand.Parameters.AddWithValue(
                    "@buscar",
                    "%" + textoBuscar + "%");

                da.SelectCommand.Parameters.AddWithValue(
                    "@buscarNormalizado",
                    "%" + codigoNormalizado + "%");

                da.SelectCommand.Parameters.AddWithValue(
                    "@codigoExacto",
                    textoBuscar);

                da.SelectCommand.Parameters.AddWithValue(
                    "@codigoNormalizado",
                    codigoNormalizado);

                da.SelectCommand.Parameters.AddWithValue(
                    "@textoBuscar",
                    textoBuscar);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvProductos.DataSource = dt;

                if (dgvProductos.Columns.Contains("id_producto"))
                    dgvProductos.Columns["id_producto"].Visible = false;

                if (dgvProductos.Columns.Contains("codigos_barras"))
                    dgvProductos.Columns["codigos_barras"].Visible = false;

                dgvProductos.Columns["codigo"].HeaderText = "Código";
                dgvProductos.Columns["nombre"].HeaderText = "Producto";
                dgvProductos.Columns["Categoria"].HeaderText = "Categoría";
                dgvProductos.Columns["Existencia"].HeaderText = "Existencia";
                dgvProductos.Columns["Precio"].HeaderText = "Precio";
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];

            idProducto = Convert.ToInt32(
                fila.Cells["id_producto"].Value);

            txtCodigo.Text = fila.Cells["codigo"].Value.ToString();
            txtNombre.Text = fila.Cells["nombre"].Value.ToString();
            txtCodigos_barras.Text =
    fila.Cells["codigos_barras"].Value == DBNull.Value
    ? ""
    : fila.Cells["codigos_barras"].Value.ToString();

            txtCantidad.Text =
                fila.Cells["Existencia"].Value == DBNull.Value
                ? "0"
                : fila.Cells["Existencia"].Value.ToString();

            txtPrecio.Text =
                fila.Cells["Precio"].Value == DBNull.Value
                ? "0.00"
                : fila.Cells["Precio"].Value.ToString();

            if (fila.Cells["Categoria"].Value != null)
                cmbCategoria.Text = fila.Cells["Categoria"].Value.ToString();

            CargarFoto();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {


        }


        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void CargarCategoriasGrid()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"SELECT id_categoria, nombre
                   FROM categorias
                   ORDER BY nombre";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvCategorias.DataSource = dt;

                dgvCategorias.Columns["id_categoria"].Visible = false;
                dgvCategorias.Columns["nombre"].HeaderText = "Categoría";
            }
        }
        public string NombreUsuario = "";
        public string TipoUsuario = "";
        private async void PRODUCTOS_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Directory.Exists(carpetaFotos))
                    Directory.CreateDirectory(carpetaFotos);

                await CargarDatosInicialesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los productos:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void CargarVariantes()
        {

        }
        private string NormalizarCodigosBarras(string texto)
        {
            string[] codigos = texto.Split(
                new char[] { '\r', '\n', ',', ';' },
                StringSplitOptions.RemoveEmptyEntries);

            List<string> resultado = new List<string>();

            foreach (string codigo in codigos)
            {
                string limpio = codigo.Trim();

                if (limpio != "" && !resultado.Contains(limpio))
                    resultado.Add(limpio);
            }

            return string.Join(",", resultado);
        }
        private void CargarFoto()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(

                "SELECT foto FROM productos WHERE id_producto=@id", con);

                cmd.Parameters.AddWithValue("@id", idProducto);

                object foto = cmd.ExecuteScalar();

                pictureBox1.Image = null;

                if (foto != null && foto != DBNull.Value)
                {
                    string ruta = Path.Combine(
                    carpetaFotos,
                    foto.ToString());

                    if (File.Exists(ruta))
                    {
                        using (var img = Image.FromFile(ruta))
                        {
                            pictureBox1.Image = new Bitmap(img);
                        }
                    }
                }
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            BuscarProductos();
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text.Trim() == "" ||
                txtNombre.Text.Trim() == "" ||
                txtCantidad.Text.Trim() == "" ||
                txtPrecio.Text.Trim() == "")
            {
                MessageBox.Show("Completa todos los datos.");
                return;
            }

            string codigoNuevo = txtCodigo.Text.Trim();
            string nombreNuevo = txtNombre.Text.Trim();
            string codigosBarrasNuevos =
    NormalizarCodigosBarras(txtCodigos_barras.Text);
            // ==========================================
            // VALIDAR LÍMITE DE 100 CARACTERES
            // ==========================================

            if (nombreNuevo.Length > 100)
            {
                MessageBox.Show(
                    "Excediste el límite de 100 caracteres para el nombre.\n\n" +
                    "Prueba con un nombre más corto.\n\n" +
                    "Caracteres actuales: " + nombreNuevo.Length,
                    "Nombre demasiado largo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombre.Focus();
                txtNombre.SelectAll();
                return;
            }

            if (codigoNuevo.Length > 100)
            {
                MessageBox.Show(
                    "Excediste el límite de 100 caracteres para el código.\n\n" +
                    "Prueba con un código más corto.\n\n" +
                    "Caracteres actuales: " + codigoNuevo.Length,
                    "Código demasiado largo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCodigo.Focus();
                txtCodigo.SelectAll();
                return;
            }

            int cantidadNueva;
            decimal precioNuevo;

            if (!int.TryParse(txtCantidad.Text.Trim(), out cantidadNueva) ||
                cantidadNueva < 0)
            {
                MessageBox.Show("Ingresa una cantidad válida.");
                return;
            }

            if (!decimal.TryParse(
                txtPrecio.Text.Trim(),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.CurrentCulture,
                out precioNuevo) || precioNuevo < 0)
            {
                MessageBox.Show("Ingresa un precio válido.");
                return;
            }

            if (cmbCategoria.SelectedValue == null)
            {
                MessageBox.Show("Selecciona una categoría.");
                return;
            }

            int categoriaNueva =
                Convert.ToInt32(cmbCategoria.SelectedValue);

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                // Verificar si el código ya pertenece a otro producto
                if (CodigoExiste(con, codigoNuevo, idProducto))
                {
                    return;
                }

                MySqlCommand cmd;

                // =====================================================
                // PRODUCTO NUEVO
                // =====================================================

                if (idProducto == 0)
                {
                    cmd = new MySqlCommand(
                        @"INSERT INTO productos
        (codigo, codigos_barras, nombre, id_categoria, cantidad, precio)
        VALUES
        (@codigo, @codigosBarras, @nombre, @categoria, @cantidad, @precio)",
                        con);

                    cmd.Parameters.AddWithValue("@codigo", codigoNuevo);

                    cmd.Parameters.AddWithValue(
                        "@codigosBarras",
                        string.IsNullOrWhiteSpace(codigosBarrasNuevos)
                            ? (object)DBNull.Value
                            : codigosBarrasNuevos);

                    cmd.Parameters.AddWithValue("@nombre", nombreNuevo);
                    cmd.Parameters.AddWithValue("@categoria", categoriaNueva);
                    cmd.Parameters.AddWithValue("@cantidad", cantidadNueva);
                    cmd.Parameters.AddWithValue("@precio", precioNuevo);

                    cmd.ExecuteNonQuery();

                    idProducto = (int)cmd.LastInsertedId;

                    RegistrarHistorial(
                        con,
                        "PRODUCTO AGREGADO",
                        idProducto,
                        null,
                        codigoNuevo,
                        nombreNuevo,
                        "",
                        "",
                        "Producto",
                        "",
                        nombreNuevo);

                    RegistrarHistorial(
                        con,
                        "PRODUCTO AGREGADO",
                        idProducto,
                        null,
                        codigoNuevo,
                        nombreNuevo,
                        "",
                        "",
                        "Cantidad",
                        "",
                        cantidadNueva.ToString());

                    RegistrarHistorial(
                        con,
                        "PRODUCTO AGREGADO",
                        idProducto,
                        null,
                        codigoNuevo,
                        nombreNuevo,
                        "",
                        "",
                        "Precio",
                        "",
                        precioNuevo.ToString("0.00"));

                }
                else
                {
                    // =================================================
                    // OBTENER DATOS ANTERIORES
                    // =================================================

                    DataRow anterior =
                        ObtenerProductoAnterior(con, idProducto);

                    if (anterior == null)
                    {
                        MessageBox.Show("No se encontró el producto.");
                        return;
                    }

                    string codigoAnterior =
     anterior["codigo"].ToString();

                    string nombreAnterior =
                        anterior["nombre"].ToString();

                    int categoriaAnterior =
                        anterior["id_categoria"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(anterior["id_categoria"]);

                    int cantidadAnterior =
                        anterior["cantidad"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(anterior["cantidad"]);

                    decimal precioAnterior =
                        anterior["precio"] == DBNull.Value
                            ? 0m
                            : Convert.ToDecimal(anterior["precio"]);

                    string nombreCategoriaAnterior =
                        anterior["categoria"] == DBNull.Value
                            ? ""
                            : anterior["categoria"].ToString();

                    string nombreCategoriaNuevo = "";
                    anterior["categoria"].ToString();



                    using (MySqlCommand cmdCategoria =
                        new MySqlCommand(
                            "SELECT nombre FROM categorias WHERE id_categoria=@id",
                            con))
                    {
                        cmdCategoria.Parameters.AddWithValue(
                            "@id", categoriaNueva);

                        object resultado = cmdCategoria.ExecuteScalar();

                        if (resultado != null)
                            nombreCategoriaNuevo = resultado.ToString();
                    }

                    // ================================================
                    // CAMBIO DE CÓDIGO
                    // ================================================

                    if (codigoAnterior != codigoNuevo)
                    {
                        RegistrarHistorial(
                            con,
                            "PRODUCTO MODIFICADO",
                            idProducto,
                            null,
                            codigoNuevo,
                            nombreNuevo,
                            "",
                            "",
                            "Código",
                            codigoAnterior,
                            codigoNuevo);
                    }

                    // ================================================
                    // CAMBIO DE NOMBRE
                    // ================================================

                    if (nombreAnterior != nombreNuevo)
                    {
                        RegistrarHistorial(
                            con,
                            "NOMBRE MODIFICADO",
                            idProducto,
                            null,
                            codigoNuevo,
                            nombreNuevo,
                            "",
                            "",
                            "Nombre",
                            nombreAnterior,
                            nombreNuevo);
                    }

                    // ================================================
                    // CAMBIO DE CATEGORÍA
                    // ================================================

                    if (categoriaAnterior != categoriaNueva)
                    {
                        RegistrarHistorial(
                            con,
                            "CATEGORIA MODIFICADA",
                            idProducto,
                            null,
                            codigoNuevo,
                            nombreNuevo,
                            "",
                            "",
                            "Categoría",
                            nombreCategoriaAnterior,
                            nombreCategoriaNuevo);
                    }

                    // ================================================
                    // CAMBIO DE CANTIDAD
                    // ================================================

                    if (cantidadAnterior != cantidadNueva)
                    {
                        RegistrarHistorial(
                            con,
                            "CANTIDAD MODIFICADA",
                            idProducto,
                            null,
                            codigoNuevo,
                            nombreNuevo,
                            "",
                            "",
                            "Cantidad",
                            cantidadAnterior.ToString(),
                            cantidadNueva.ToString());
                    }

                    // ================================================
                    // CAMBIO DE PRECIO
                    // ================================================

                    if (precioAnterior != precioNuevo)
                    {
                        RegistrarHistorial(
                            con,
                            "PRECIO MODIFICADO",
                            idProducto,
                            null,
                            codigoNuevo,
                            nombreNuevo,
                            "",
                            "",
                            "Precio",
                            precioAnterior.ToString("0.00"),
                            precioNuevo.ToString("0.00"));
                    }

                    // ================================================
                    // ACTUALIZAR PRODUCTO
                    // ================================================

                    cmd = new MySqlCommand(
     @"UPDATE productos
      SET codigo = @codigo,
          codigos_barras = @codigosBarras,
          nombre = @nombre,
          id_categoria = @categoria,
          cantidad = @cantidad,
          precio = @precio
      WHERE id_producto = @id",
     con);

                    cmd.Parameters.AddWithValue("@id", idProducto);
                    cmd.Parameters.AddWithValue("@codigo", codigoNuevo);

                    cmd.Parameters.AddWithValue(
                        "@codigosBarras",
                        string.IsNullOrWhiteSpace(codigosBarrasNuevos)
                            ? (object)DBNull.Value
                            : codigosBarrasNuevos);

                    cmd.Parameters.AddWithValue("@nombre", nombreNuevo);
                    cmd.Parameters.AddWithValue("@categoria", categoriaNueva);
                    cmd.Parameters.AddWithValue("@cantidad", cantidadNueva);
                    cmd.Parameters.AddWithValue("@precio", precioNuevo);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Producto guardado correctamente.");

            CargarProductos();

            // =========================================================
            // FOTO
            // =========================================================

            if (pictureBox1.Image != null &&
                rutaFoto != "")
            {
                string nombreArchivo =
                    "Producto_" + idProducto + ".jpg";

                string destino =
                    Path.Combine(carpetaFotos, nombreArchivo);

                pictureBox1.Image.Save(
                    destino,
                    System.Drawing.Imaging.ImageFormat.Jpeg);

                using (MySqlConnection con = ConexionBD.Conectar())
                {
                    MySqlCommand cmd = new MySqlCommand(
                        @"UPDATE productos
                  SET foto = @foto
                  WHERE id_producto = @id",
                        con);

                    cmd.Parameters.AddWithValue("@foto", nombreArchivo);
                    cmd.Parameters.AddWithValue("@id", idProducto);

                    cmd.ExecuteNonQuery();
                }
            }
        }


        private void btnNuevo_Click(object sender, EventArgs e)
        {
            idProducto = 0;

            txtCodigo.Clear();
            txtCodigos_barras.Clear();
            txtNombre.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();

            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;

            pictureBox1.Image = null;



            txtCodigo.Focus(); if (pictureBox1.Image != null && rutaFoto != "")
            {
                string nombreArchivo = "Producto_" + idProducto + ".jpg";

                string destino = Path.Combine(carpetaFotos, nombreArchivo);

                pictureBox1.Image.Save(destino, System.Drawing.Imaging.ImageFormat.Jpeg);

                using (MySqlConnection con = ConexionBD.Conectar())
                {
                    MySqlCommand cmd = new MySqlCommand(
                        "UPDATE productos SET foto=@foto WHERE id_producto=@id", con);

                    cmd.Parameters.AddWithValue("@foto", nombreArchivo);
                    cmd.Parameters.AddWithValue("@id", idProducto);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            if (idProducto == 0)
                return;

            if (MessageBox.Show(
                "¿Eliminar este producto?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
                return;

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    // =====================================================
                    // OBTENER PRODUCTO
                    // =====================================================

                    DataRow producto =
                        ObtenerProductoAnterior(con, idProducto);

                    if (producto == null)
                    {
                        MessageBox.Show("No se encontró el producto.");
                        transaccion.Rollback();
                        return;
                    }

                    string codigo = producto["codigo"].ToString();
                    string nombre = producto["nombre"].ToString();

                    string cantidad =
                        producto["cantidad"] == DBNull.Value
                            ? "0"
                            : producto["cantidad"].ToString();

                    string precio =
                        producto["precio"] == DBNull.Value
                            ? "0.00"
                            : Convert.ToDecimal(producto["precio"])
                                .ToString("0.00");

                    // =====================================================
                    // REGISTRAR PRODUCTO ELIMINADO
                    // =====================================================

                    RegistrarHistorial(
                        con,
                        "PRODUCTO ELIMINADO",
                        idProducto,
                        null,
                        codigo,
                        nombre,
                        "",
                        "",
                        "Producto",
                        nombre,
                        "ELIMINADO");

                    // =====================================================
                    // REGISTRAR CANTIDAD ANTERIOR
                    // =====================================================

                    RegistrarHistorial(
                        con,
                        "PRODUCTO ELIMINADO",
                        idProducto,
                        null,
                        codigo,
                        nombre,
                        "",
                        "",
                        "Cantidad",
                        cantidad,
                        "ELIMINADO");

                    // =====================================================
                    // REGISTRAR PRECIO ANTERIOR
                    // =====================================================

                    RegistrarHistorial(
                        con,
                        "PRODUCTO ELIMINADO",
                        idProducto,
                        null,
                        codigo,
                        nombre,
                        "",
                        "",
                        "Precio",
                        precio,
                        "ELIMINADO");

                    // =====================================================
                    // ELIMINAR PRODUCTO
                    // =====================================================

                    using (MySqlCommand cmd = new MySqlCommand(
                        @"DELETE FROM productos
                  WHERE id_producto = @id",
                        con,
                        transaccion))
                    {
                        cmd.Parameters.AddWithValue("@id", idProducto);
                        cmd.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaccion.Rollback();
                    }
                    catch
                    {
                        // La transacción pudo haberse cerrado.
                    }

                    MessageBox.Show(
                        "No se pudo eliminar el producto.\n\n" + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }
            }

            MessageBox.Show("Producto eliminado correctamente.");

            btnNuevo.PerformClick();
            CargarProductos();

        }

        private void btnAgregarVariante_Click(object sender, EventArgs e)
        {

        }

        private void btnModificarVariante_Click(object sender, EventArgs e)
        {



        }
        private void LimpiarVariantes()
        {



            txtCodigos_barras.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();



        }
        private void btnEliminarVariante_Click(object sender, EventArgs e)
        {



        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();

            abrir.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                rutaFoto = abrir.FileName;

                using (var img = Image.FromFile(rutaFoto))
                {
                    pictureBox1.Image = new Bitmap(img);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();

            if (this.Owner != null)
            {
                this.Owner.Show();
                this.Owner.WindowState = FormWindowState.Maximized;
                this.Owner.Activate();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ADMINISTRADOR sA = new ADMINISTRADOR();

            sA.NombreUsuario = this.NombreUsuario;
            sA.TipoUsuario = this.TipoUsuario;

            this.Hide();
            sA.ShowDialog();
            this.Close();


        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {


            if (e.RowIndex < 0)
                return;

            idCategoria = Convert.ToInt32(
                dgvCategorias.Rows[e.RowIndex].Cells["id_categoria"].Value);

            txtCategoria.Text =
                dgvCategorias.Rows[e.RowIndex].Cells["nombre"].Value.ToString();

        }

        private void btnNuevaCategoria_Click(object sender, EventArgs e)
        {

            if (txtCategoria.Text.Trim() == "")
                return;

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO categorias(nombre) VALUES(@nombre)", con);

                cmd.Parameters.AddWithValue("@nombre", txtCategoria.Text.Trim());

                cmd.ExecuteNonQuery();
            }

            txtCategoria.Clear();

            CargarCategorias();
            CargarCategoriasGrid();

        }

        private void btnGuardarCategoria_Click(object sender, EventArgs e)
        {

            if (idCategoria == 0)
                return;

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(
                "UPDATE categorias SET nombre=@nombre WHERE id_categoria=@id", con);

                cmd.Parameters.AddWithValue("@nombre", txtCategoria.Text.Trim());
                cmd.Parameters.AddWithValue("@id", idCategoria);

                cmd.ExecuteNonQuery();
            }

            CargarCategorias();
            CargarCategoriasGrid();

        }

        private void btnEliminarCategoria_Click(object sender, EventArgs e)
        {

            if (idCategoria == 0)
                return;

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlCommand cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM productos WHERE id_categoria=@id", con);

                cmd.Parameters.AddWithValue("@id", idCategoria);

                int total = Convert.ToInt32(cmd.ExecuteScalar());

                if (total > 0)
                {
                    MessageBox.Show("No puedes eliminar esta categoría porque tiene productos.");
                    return;
                }

                cmd = new MySqlCommand(
                "DELETE FROM categorias WHERE id_categoria=@id", con);

                cmd.Parameters.AddWithValue("@id", idCategoria);

                cmd.ExecuteNonQuery();
            }

            idCategoria = 0;
            txtCategoria.Clear();

            CargarCategorias();
            CargarCategoriasGrid();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void txtCodigos_barras_TextChanged(object sender, EventArgs e)
        {

            string codigos = txtCodigos_barras.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigos))
            {
                cantidadescaneada.Text = "0";
                return;
            }

            int cantidad = codigos
                .Split(',')
                .Count(codigo => !string.IsNullOrWhiteSpace(codigo.Trim()));

            cantidadescaneada.Text = cantidad.ToString();
        }



        private void txtCodigos_barras_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                string codigo = txtCodigos_barras.Text.Trim();

                if (codigo != "" && !codigo.EndsWith(","))
                {
                    txtCodigos_barras.Text += ",";
                    txtCodigos_barras.SelectionStart =
                        txtCodigos_barras.Text.Length;
                }
            }
        }

        private void cantidadescaneada_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCaducidad_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void borracodigo_TextChanged(object sender, EventArgs e)
        {
           

        }

        private void borracodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            if (e.KeyChar == '-')
            {
                e.Handled = true;

                string codigoEliminar = borracodigo.Text.Trim();

                if (string.IsNullOrWhiteSpace(codigoEliminar))
                    return;

                List<string> codigos = txtCodigos_barras.Text
                    .Split(',')
                    .Select(c => c.Trim())
                    .Where(c => c != "")
                    .ToList();

                int indice = codigos.FindIndex(c =>
                    string.Equals(c, codigoEliminar, StringComparison.Ordinal));

                if (indice >= 0)
                {
                    codigos.RemoveAt(indice);

                    txtCodigos_barras.Text = string.Join(",", codigos);

                    borracodigo.Clear();

                    MessageBox.Show(
                        "Código eliminado correctamente.",
                        "Código eliminado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "El código no se encuentra registrado.",
                        "Código no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    borracodigo.Clear();
                
            }
        }
    }
    }
}


using iTextSharp.text;
using iTextSharp.text.pdf;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
namespace boutiq
{
    public partial class ADMINISTRADOR : Form
    {
        private DateTime fechaSeleccionada = DateTime.Today;
        public ADMINISTRADOR()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

            dataGridView2.ReadOnly = true;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.MultiSelect = false;
            dataGridView2.EditMode = DataGridViewEditMode.EditProgrammatically;

            dgvVentas.ReadOnly = true;
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.MultiSelect = false;
            dgvVentas.EditMode = DataGridViewEditMode.EditProgrammatically;

            dgvGastos.ReadOnly = true;
            dgvGastos.AllowUserToAddRows = false;
            dgvGastos.AllowUserToDeleteRows = false;
            dgvGastos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGastos.MultiSelect = false;
            dgvGastos.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        public class ConexionBD
        {
            public static MySqlConnection Conectar()
            {
                string cadena = "server=localhost; database=juan; user=root; password=luis;";
                MySqlConnection conexion = new MySqlConnection(cadena);
                conexion.Open();
                return conexion;
            }
        }
        public string NombreUsuario = "";
        public string TipoUsuario = "";
        private void button1_Click(object sender, EventArgs e)
        {
            // Verificar que haya al menos un correo registrado
            List<string> correos = ObtenerCorreos();

            if (correos.Count == 0)
            {
                MessageBox.Show("No hay correos registrados para enviar el reporte.");
                return;
            }

            // Obtener el inventario
            DataTable dt = ObtenerInventarioCompleto();

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No hay inventario.");
                return;
            }

            GenerarPDFInventario(dt, fechaSeleccionada);

            // Enviar a todos los correos registrados
            EnviarCorreo();

            MessageBox.Show("Inventario enviado correctamente.");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //ingresare el coreo del cliente 
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //aqui se veran los correos a donde llegaran los pdf
        }
        private DataTable ObtenerProductosVendidosMensual(DateTime inicioMes, DateTime finMes)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
            SELECT
                COALESCE(c.nombre, 'SIN CATEGORIA') AS categoria,
                vd.nombre_producto AS producto,
                SUM(vd.cantidad) AS cantidad_vendida
            FROM ventas v
            INNER JOIN ventas_detalle vd ON vd.id_venta = v.id_venta
            LEFT JOIN productos p ON p.id_producto = vd.id_producto
            LEFT JOIN categorias c ON c.id_categoria = p.id_categoria
            WHERE v.tipo_venta = 'NORMAL'
              AND v.fecha >= @inicio
              AND v.fecha <= @fin
            GROUP BY c.id_categoria, c.nombre, vd.nombre_producto
            ORDER BY categoria ASC, producto ASC";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@inicio", inicioMes);
                cmd.Parameters.AddWithValue("@fin", finMes);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }

        private string GenerarPDFProductosVendidos(DateTime inicioMes, DateTime finMes)
        {
            string rutaPDF = Path.Combine(
                Application.StartupPath,
                "ReporteProductosVendidos.pdf");

            // ==========================================
            // REPORTE ORIGINAL DE PRODUCTOS
            // ==========================================

            DataTable dt = ObtenerProductosVendidosMensual(inicioMes, finMes);

            Document doc = new Document(PageSize.A4);

            PdfWriter.GetInstance(
                doc,
                new FileStream(rutaPDF, FileMode.Create));

            doc.Open();

            iTextSharp.text.Font titulo = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD, 20);

            iTextSharp.text.Font subtitulo = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD, 13);

            iTextSharp.text.Font normal = FontFactory.GetFont(
                FontFactory.HELVETICA, 11);

            iTextSharp.text.Font negrita = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD, 11);

            // ==========================================
            // LOGO
            // ==========================================

            string rutaLogo = Path.Combine(
                Application.StartupPath,
                "FotosProductos",
                "logo.jpg");

            if (File.Exists(rutaLogo))
            {
                iTextSharp.text.Image logo =
                    iTextSharp.text.Image.GetInstance(rutaLogo);

                logo.ScaleToFit(80f, 80f);
                logo.Alignment = Element.ALIGN_CENTER;

                doc.Add(logo);
            }

            // ==========================================
            // ENCABEZADO
            // ==========================================

            Paragraph encabezado = new Paragraph(
                "BOUTIQUE JM",
                titulo);

            encabezado.Alignment = Element.ALIGN_CENTER;
            doc.Add(encabezado);

            Paragraph tituloReporte = new Paragraph(
                "PRODUCTOS VENDIDOS POR CATEGORIA",
                subtitulo);

            tituloReporte.Alignment = Element.ALIGN_CENTER;
            doc.Add(tituloReporte);

            doc.Add(new Paragraph("\n"));

            Paragraph periodo = new Paragraph(
                "PERIODO: " +
                inicioMes.ToString("dd/MM/yyyy") +
                " AL " +
                finMes.ToString("dd/MM/yyyy HH:mm"),
                normal);

            periodo.Alignment = Element.ALIGN_CENTER;
            doc.Add(periodo);

            doc.Add(new Paragraph("\n"));

            // ==========================================
            // PRODUCTOS AGRUPADOS POR CATEGORIA
            // ==========================================

            string categoriaActual = "";
            int totalCategoria = 0;

            foreach (DataRow row in dt.Rows)
            {
                string categoria = row["categoria"].ToString();
                string producto = row["producto"].ToString();

                int cantidad = Convert.ToInt32(
                    row["cantidad_vendida"]);

                // ==========================================
                // NUEVA CATEGORIA
                // ==========================================

                if (categoriaActual != categoria)
                {
                    if (categoriaActual != "")
                    {
                        iTextSharp.text.Font totalFont =
                            FontFactory.GetFont(
                                FontFactory.HELVETICA_BOLD,
                                11);

                        Paragraph totalAnterior = new Paragraph(
                            "TOTAL DE ESTA CATEGORIA: " +
                            totalCategoria.ToString("N0") +
                            " PRODUCTOS",
                            totalFont);

                        totalAnterior.Alignment = Element.ALIGN_RIGHT;
                        totalAnterior.SpacingBefore = 5f;
                        totalAnterior.SpacingAfter = 10f;

                        doc.Add(totalAnterior);

                        doc.Add(new Paragraph("\n"));

                        totalCategoria = 0;
                    }

                    Paragraph tituloCategoria = new Paragraph(
                        "CATEGORIA: " + categoria.ToUpper(),
                        subtitulo);

                    tituloCategoria.SpacingBefore = 10f;
                    tituloCategoria.SpacingAfter = 5f;

                    doc.Add(tituloCategoria);

                    PdfPTable tabla = new PdfPTable(2);
                    tabla.WidthPercentage = 100;
                    tabla.SetWidths(new float[] { 75f, 25f });

                    PdfPCell celdaProducto = new PdfPCell(
                        new Phrase("PRODUCTO", negrita));

                    celdaProducto.BackgroundColor = BaseColor.LIGHT_GRAY;

                    PdfPCell celdaCantidad = new PdfPCell(
                        new Phrase("CANTIDAD", negrita));

                    celdaCantidad.BackgroundColor = BaseColor.LIGHT_GRAY;
                    celdaCantidad.HorizontalAlignment = Element.ALIGN_CENTER;

                    tabla.AddCell(celdaProducto);
                    tabla.AddCell(celdaCantidad);

                    tabla.AddCell(new Phrase(producto, normal));

                    PdfPCell cantidadCelda = new PdfPCell(
                        new Phrase(cantidad.ToString("N0"), normal));

                    cantidadCelda.HorizontalAlignment = Element.ALIGN_CENTER;
                    tabla.AddCell(cantidadCelda);

                    doc.Add(tabla);

                    categoriaActual = categoria;
                }
                else
                {
                    PdfPTable tablaProducto = new PdfPTable(2);
                    tablaProducto.WidthPercentage = 100;
                    tablaProducto.SetWidths(new float[] { 75f, 25f });

                    tablaProducto.AddCell(new Phrase(producto, normal));

                    PdfPCell cantidadCelda = new PdfPCell(
                        new Phrase(cantidad.ToString("N0"), normal));

                    cantidadCelda.HorizontalAlignment = Element.ALIGN_CENTER;

                    tablaProducto.AddCell(cantidadCelda);

                    doc.Add(tablaProducto);
                }

                totalCategoria += cantidad;
            }

            // ==========================================
            // TOTAL DE LA ULTIMA CATEGORIA
            // ==========================================

            if (dt.Rows.Count > 0)
            {
                iTextSharp.text.Font totalFont =
                    FontFactory.GetFont(
                        FontFactory.HELVETICA_BOLD,
                        11);

                Paragraph totalFinal = new Paragraph(
                    "TOTAL DE ESTA CATEGORIA: " +
                    totalCategoria.ToString("N0") +
                    " PRODUCTOS",
                    totalFont);

                totalFinal.Alignment = Element.ALIGN_RIGHT;
                totalFinal.SpacingBefore = 5f;
                totalFinal.SpacingAfter = 10f;

                doc.Add(totalFinal);
            }

            if (dt.Rows.Count == 0)
            {
                Paragraph sinVentas = new Paragraph(
                    "NO SE REGISTRARON PRODUCTOS VENDIDOS EN ESTE PERIODO.",
                    normal);

                sinVentas.Alignment = Element.ALIGN_CENTER;
                doc.Add(sinVentas);
            }

            // =====================================================
            // NUEVO APARTADO AL FINAL
            // RESUMEN DE JUGUETES Y MAQUILLAJE DEL DIA 1 AL 10
            // =====================================================

            doc.Add(new Paragraph("\n"));

            Paragraph tituloResumen = new Paragraph(
                "RESUMEN DE VENTAS: JUGUETES Y MAQUILLAJE",
                subtitulo);

            tituloResumen.Alignment = Element.ALIGN_CENTER;
            tituloResumen.SpacingBefore = 15f;
            tituloResumen.SpacingAfter = 10f;

            doc.Add(tituloResumen);

            Paragraph periodoResumen = new Paragraph(
                "PERIODO: " +
                inicioMes.ToString("dd/MM/yyyy") +
                " AL " +
                inicioMes.AddDays(9).ToString("dd/MM/yyyy"),
                normal);

            periodoResumen.Alignment = Element.ALIGN_CENTER;
            doc.Add(periodoResumen);

            doc.Add(new Paragraph("\n"));

            // ==========================================
            // CONSULTAR VENTAS POR DIA
            // SOLAMENTE JUGUETES Y MAQUILLAJE
            // ==========================================

            DataTable dtResumen = new DataTable();

            DateTime finResumen = inicioMes.AddDays(10);

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
            SELECT
                DATE(v.fecha) AS dia,

                SUM(
                    CASE
                        WHEN UPPER(TRIM(c.nombre)) = 'JUGUETES'
                        THEN vd.cantidad
                        ELSE 0
                    END
                ) AS piezas_juguetes,

                SUM(
                    CASE
                        WHEN UPPER(TRIM(c.nombre)) = 'JUGUETES'
                        THEN vd.subtotal
                        ELSE 0
                    END
                ) AS total_juguetes,

                SUM(
                    CASE
                        WHEN UPPER(TRIM(c.nombre)) = 'MAQUILLAJE'
                        THEN vd.cantidad
                        ELSE 0
                    END
                ) AS piezas_maquillaje,

                SUM(
                    CASE
                        WHEN UPPER(TRIM(c.nombre)) = 'MAQUILLAJE'
                        THEN vd.subtotal
                        ELSE 0
                    END
                ) AS total_maquillaje

            FROM ventas v

            INNER JOIN ventas_detalle vd
                ON vd.id_venta = v.id_venta

            INNER JOIN productos p
                ON p.id_producto = vd.id_producto

            INNER JOIN categorias c
                ON c.id_categoria = p.id_categoria

            WHERE v.tipo_venta = 'NORMAL'
                AND v.fecha >= @inicio
                AND v.fecha < @fin
                AND UPPER(TRIM(c.nombre)) IN
                    ('JUGUETES', 'MAQUILLAJE')

            GROUP BY DATE(v.fecha)

            ORDER BY DATE(v.fecha) ASC";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@inicio", inicioMes);
                    cmd.Parameters.AddWithValue("@fin", finResumen);

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dtResumen);
                    }
                }
            }

            // ==========================================
            // TABLA DE RESUMEN DIARIO
            // ==========================================

            PdfPTable tablaResumen = new PdfPTable(6);

            tablaResumen.WidthPercentage = 100;

            tablaResumen.SetWidths(new float[]
            {
        1.2f,
        1.2f,
        1.6f,
        1.2f,
        1.6f,
        1.8f
            });

            tablaResumen.HeaderRows = 1;

            string[] encabezadosResumen =
            {
        "DIA",
        "PIEZAS JUG.",
        "JUGUETES",
        "PIEZAS MAQ.",
        "MAQUILLAJE",
        "TOTAL DIA"
    };

            foreach (string encabezadoColumna in encabezadosResumen)
            {
                PdfPCell celda = new PdfPCell(
                    new Phrase(encabezadoColumna, negrita));

                celda.BackgroundColor = BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.VerticalAlignment = Element.ALIGN_MIDDLE;
                celda.Padding = 5f;

                tablaResumen.AddCell(celda);
            }

            // ==========================================
            // ACUMULADOS GENERALES
            // ==========================================

            int acumuladoPiezasJuguetes = 0;
            int acumuladoPiezasMaquillaje = 0;

            decimal acumuladoJuguetes = 0;
            decimal acumuladoMaquillaje = 0;

            // ==========================================
            // RECORRER LOS 10 DIAS
            // ==========================================

            for (int i = 0; i < 10; i++)
            {
                DateTime fecha = inicioMes.AddDays(i);

                int piezasJuguetes = 0;
                int piezasMaquillaje = 0;

                decimal totalJuguetes = 0;
                decimal totalMaquillaje = 0;

                // Buscar las ventas del día correspondiente
                foreach (DataRow fila in dtResumen.Rows)
                {
                    DateTime diaRegistro = Convert.ToDateTime(
                        fila["dia"]).Date;

                    if (diaRegistro == fecha.Date)
                    {
                        piezasJuguetes = Convert.ToInt32(
                            fila["piezas_juguetes"]);

                        totalJuguetes = Convert.ToDecimal(
                            fila["total_juguetes"]);

                        piezasMaquillaje = Convert.ToInt32(
                            fila["piezas_maquillaje"]);

                        totalMaquillaje = Convert.ToDecimal(
                            fila["total_maquillaje"]);

                        break;
                    }
                }

                decimal totalDia = totalJuguetes + totalMaquillaje;

                acumuladoPiezasJuguetes += piezasJuguetes;
                acumuladoPiezasMaquillaje += piezasMaquillaje;

                acumuladoJuguetes += totalJuguetes;
                acumuladoMaquillaje += totalMaquillaje;

                // ==========================================
                // AGREGAR FILA DEL DIA
                // ==========================================

                PdfPCell celdaDia = new PdfPCell(
                    new Phrase(fecha.ToString("dd/MM"), normal));

                celdaDia.HorizontalAlignment = Element.ALIGN_CENTER;
                tablaResumen.AddCell(celdaDia);

                PdfPCell celdaPiezasJug = new PdfPCell(
                    new Phrase(piezasJuguetes.ToString("N0"), normal));

                celdaPiezasJug.HorizontalAlignment = Element.ALIGN_CENTER;
                tablaResumen.AddCell(celdaPiezasJug);

                PdfPCell celdaTotalJug = new PdfPCell(
                    new Phrase(totalJuguetes.ToString("C2"), normal));

                celdaTotalJug.HorizontalAlignment = Element.ALIGN_RIGHT;
                tablaResumen.AddCell(celdaTotalJug);

                PdfPCell celdaPiezasMaq = new PdfPCell(
                    new Phrase(piezasMaquillaje.ToString("N0"), normal));

                celdaPiezasMaq.HorizontalAlignment = Element.ALIGN_CENTER;
                tablaResumen.AddCell(celdaPiezasMaq);

                PdfPCell celdaTotalMaq = new PdfPCell(
                    new Phrase(totalMaquillaje.ToString("C2"), normal));

                celdaTotalMaq.HorizontalAlignment = Element.ALIGN_RIGHT;
                tablaResumen.AddCell(celdaTotalMaq);

                PdfPCell celdaTotalDia = new PdfPCell(
                    new Phrase(totalDia.ToString("C2"), negrita));

                celdaTotalDia.HorizontalAlignment = Element.ALIGN_RIGHT;
                tablaResumen.AddCell(celdaTotalDia);
            }

            doc.Add(tablaResumen);

            // ==========================================
            // TOTALES ACUMULADOS DEL PERIODO
            // ==========================================

            doc.Add(new Paragraph("\n"));

            Paragraph tituloTotales = new Paragraph(
                "TOTALES ACUMULADOS DEL PERIODO",
                subtitulo);

            tituloTotales.Alignment = Element.ALIGN_CENTER;
            tituloTotales.SpacingBefore = 10f;
            tituloTotales.SpacingAfter = 10f;

            doc.Add(tituloTotales);

            decimal totalGeneral =
                acumuladoJuguetes + acumuladoMaquillaje;

            PdfPTable tablaTotales = new PdfPTable(2);
            tablaTotales.WidthPercentage = 75;
            tablaTotales.HorizontalAlignment = Element.ALIGN_CENTER;

            tablaTotales.SetWidths(new float[] { 65f, 35f });

            // Total de juguetes
            tablaTotales.AddCell(new PdfPCell(
                new Phrase(
                    "JUGUETES (" +
                    acumuladoPiezasJuguetes.ToString("N0") +
                    " PIEZAS)",
                    negrita)));

            PdfPCell valorJuguetes = new PdfPCell(
                new Phrase(acumuladoJuguetes.ToString("C2"), negrita));

            valorJuguetes.HorizontalAlignment = Element.ALIGN_RIGHT;
            tablaTotales.AddCell(valorJuguetes);

            // Total de maquillaje
            tablaTotales.AddCell(new PdfPCell(
                new Phrase(
                    "MAQUILLAJE (" +
                    acumuladoPiezasMaquillaje.ToString("N0") +
                    " PIEZAS)",
                    negrita)));

            PdfPCell valorMaquillaje = new PdfPCell(
                new Phrase(acumuladoMaquillaje.ToString("C2"), negrita));

            valorMaquillaje.HorizontalAlignment = Element.ALIGN_RIGHT;
            tablaTotales.AddCell(valorMaquillaje);

            // Total general
            PdfPCell celdaGeneral = new PdfPCell(
                new Phrase("TOTAL GENERAL", negrita));

            celdaGeneral.BackgroundColor = BaseColor.LIGHT_GRAY;
            tablaTotales.AddCell(celdaGeneral);

            PdfPCell valorGeneral = new PdfPCell(
                new Phrase(totalGeneral.ToString("C2"), negrita));

            valorGeneral.BackgroundColor = BaseColor.LIGHT_GRAY;
            valorGeneral.HorizontalAlignment = Element.ALIGN_RIGHT;

            tablaTotales.AddCell(valorGeneral);

            doc.Add(tablaTotales);

            // ==========================================
            // PIE DEL REPORTE
            // ==========================================

            doc.Add(new Paragraph("\n"));

            Paragraph pie = new Paragraph(
                "Reporte generado el " +
                DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                normal);

            pie.Alignment = Element.ALIGN_CENTER;
            doc.Add(pie);

            doc.Close();

            return rutaPDF;
        }

        
        private void GenerarPDFInventario(DataTable dt, DateTime fecha)
        {
            string carpetaFotos = Path.Combine(Application.StartupPath, "FotosProductos");
            string rutaPDF = Path.Combine(Application.StartupPath, "Inventario.pdf");

            Document doc = new Document(PageSize.A4);
            PdfWriter.GetInstance(doc, new FileStream(rutaPDF, FileMode.Create));

            doc.Open();



            //==========================================
            // ENCABEZADO
            //==========================================
            // Crear tabla de 2 columnas
            PdfPTable tablaEncabezado = new PdfPTable(2);
            tablaEncabezado.WidthPercentage = 100;
            tablaEncabezado.SetWidths(new float[] { 1f, 3f }); // logo más pequeño, texto más ancho

            // ===== LOGO =====
            string rutaLogo = Path.Combine(Application.StartupPath, "FotosProductos", "logo.jpg");

            PdfPCell celdaLogo;

            if (File.Exists(rutaLogo))
            {
                iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(rutaLogo);
                logo.ScaleToFit(80f, 80f);

                celdaLogo = new PdfPCell(logo);
            }
            else
            {
                celdaLogo = new PdfPCell(new Phrase("")); // vacío si no hay imagen
            }

            celdaLogo.Border = PdfPCell.NO_BORDER;
            celdaLogo.VerticalAlignment = Element.ALIGN_MIDDLE;
            celdaLogo.HorizontalAlignment = Element.ALIGN_LEFT;

            // ===== TEXTO =====
            iTextSharp.text.Font titulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);

            Paragraph encabezado = new Paragraph("BOUTIQUE JM", titulo);
            encabezado.Alignment = Element.ALIGN_LEFT;

            PdfPCell celdaTexto = new PdfPCell(encabezado);
            celdaTexto.Border = PdfPCell.NO_BORDER;
            celdaTexto.VerticalAlignment = Element.ALIGN_MIDDLE;

            // ===== AGREGAR A LA TABLA =====
            tablaEncabezado.AddCell(celdaLogo);
            tablaEncabezado.AddCell(celdaTexto);

            // Agregar al documento
            doc.Add(tablaEncabezado);

            // Fecha y hora
            iTextSharp.text.Font fechaFont = FontFactory.GetFont(FontFactory.HELVETICA, 11);


            Paragraph fechaPDF = new Paragraph(
 "Fecha del reporte: " + fecha.ToString("dd/MM/yyyy"),
 fechaFont);

            fechaPDF.Alignment = Element.ALIGN_CENTER;
            doc.Add(fechaPDF);



            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("REPORTE GENERAL DE INVENTARIO\n"));
            doc.Add(new Paragraph("===================================================="));
            doc.Add(new Paragraph("\n"));

            string categoriaActual = "";

            foreach (DataRow row in dt.Rows)
            {
                string categoria =
                    row["Categoria"].ToString();

                string nombre =
                    row["nombre"].ToString();

                decimal stock =
                    Convert.ToDecimal(
                        row["cantidad"]);

                // ==========================================
                // NUEVA CATEGORÍA
                // ==========================================

                if (categoriaActual != categoria)
                {
                    doc.Add(
                        new Paragraph("\n"));

                    doc.Add(
                        new Paragraph(
                            "===================================="));

                    doc.Add(
                        new Paragraph(
                            "CATEGORÍA: " + categoria));

                    doc.Add(
                        new Paragraph(
                            "===================================="));

                    categoriaActual = categoria;
                }

                // ==========================================
                // PRODUCTO
                // ==========================================

                doc.Add(
                    new Paragraph(
                        "Producto: " +
                        nombre));

                doc.Add(
                    new Paragraph(
                        "Código: " +
                        row["codigo"].ToString()));

                doc.Add(
                    new Paragraph(
                        "Stock total: " +
                        stock.ToString("N0")));

                // ==========================================
                // FOTO
                // ==========================================

                if (row["foto"] != DBNull.Value)
                {
                    string rutaImagen =
                        Path.Combine(
                            carpetaFotos,
                            row["foto"].ToString());

                    if (File.Exists(rutaImagen))
                    {
                        iTextSharp.text.Image img =
                            iTextSharp.text.Image.GetInstance(
                                rutaImagen);

                        img.ScaleToFit(
                            70f,
                            70f);

                        doc.Add(img);
                    }
                }

                doc.Add(
                    new Paragraph(
                        "------------------------------------"));


                // 📊 VARIANTES
                // 📊 VARIANTES
                // Después
                doc.Add(new Paragraph(
                    "Tamaño: " + row["talla"] +
                    " | sabor: " + row["color"] +
                    " | Stock: " + row["cantidad"]
                ));
            }//----------------------------------------
             // TOTALES// ==========================================
             // HISTORIAL DE MODIFICACIONES
             // ==========================================

            DataTable historial =
        ObtenerHistorialInventario(fecha);

            AgregarHistorialAlPDF(
                doc,
                historial);



            //----------------------------------------
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("===================================="));
            doc.Add(new Paragraph("RESUMEN DEL DIA"));
            doc.Add(new Paragraph("REPORTE ENVIADO POR TRABAJOR1 EN TURNO"));
            // ========================================
            // RESUMEN DEL DIA
            // ========================================

            decimal ventasReporte = 0;
            decimal valorCortesiasReporte = 0;
            decimal gastosReporte = 0;
            decimal gananciaReporte = 0;

            DataTable dtCortesiasHoy = new DataTable();

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                MySqlCommand cmdVentas = new MySqlCommand(
                    @"SELECT IFNULL(SUM(v.total),0)
  FROM ventas v
  WHERE DATE(v.fecha)=CURDATE()
  AND v.tipo_venta='NORMAL'
  AND NOT EXISTS
  (
      SELECT 1
      FROM luisdeudas d
      WHERE d.id_nota = v.id_nota
  )", con);

                ventasReporte = Convert.ToDecimal(
                    cmdVentas.ExecuteScalar());


                MySqlCommand cmdCortesias = new MySqlCommand(
                    @"SELECT IFNULL(SUM(total),0)
      FROM ventas
      WHERE DATE(fecha)=CURDATE()
      AND tipo_venta='CORTESIA'", con);

                valorCortesiasReporte = Convert.ToDecimal(
                    cmdCortesias.ExecuteScalar());


                MySqlCommand cmdGastos = new MySqlCommand(
                    @"SELECT IFNULL(SUM(monto),0)
      FROM gastos
      WHERE DATE(fecha)=CURDATE()", con);

                gastosReporte = Convert.ToDecimal(
                    cmdGastos.ExecuteScalar());


                // ==========================================
                // DETALLE DE CORTESÍAS DEL DÍA
                // ==========================================

                string sqlCortesiaDetalle = @"
        SELECT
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
        ORDER BY vd.nombre_producto";

                MySqlDataAdapter daCortesias =
                    new MySqlDataAdapter(sqlCortesiaDetalle, con);

                daCortesias.Fill(dtCortesiasHoy);


            }

            // Las cortesías NO cuentan como dinero
            gananciaReporte = ventasReporte + gastosReporte;


            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("===================================="));
            doc.Add(new Paragraph("RESUMEN DEL DIA"));
            doc.Add(new Paragraph("REPORTE ENVIADO POR TRABAJADOR1 EN TURNO"));

            doc.Add(new Paragraph("Ventas: $ " + ventasReporte.ToString("N2")));
            doc.Add(new Paragraph("Cortesías (no cobradas): $ " + valorCortesiasReporte.ToString("N2")));
            doc.Add(new Paragraph("Gastos: $ " + gastosReporte.ToString("N2")));
            doc.Add(new Paragraph("Ganancia: $ " + gananciaReporte.ToString("N2")));


            //----------------------------------------
            // TABLA DE VENTAS
            //----------------------------------------
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("VENTAS DEL DIA\n"));

            PdfPTable tablaVentas = new PdfPTable(dgvVentas.Columns.Count);
            tablaVentas.WidthPercentage = 100;

            foreach (DataGridViewColumn col in dgvVentas.Columns)
            {
                tablaVentas.AddCell(new Phrase(col.HeaderText));
            }

            foreach (DataGridViewRow row in dgvVentas.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        tablaVentas.AddCell(cell.Value?.ToString() ?? "");
                    }
                }
            }

            doc.Add(tablaVentas);

            doc.Add(tablaVentas);

            //----------------------------------------
            // TABLA DE CORTESÍAS
            //----------------------------------------
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("CORTESÍAS DEL DIA\n"));
            doc.Add(new Paragraph("Productos entregados sin cobro."));

            if (dtCortesiasHoy.Rows.Count > 0)
            {
                PdfPTable tablaCortesias = new PdfPTable(6);
                tablaCortesias.WidthPercentage = 100;

                tablaCortesias.SetWidths(new float[]
                {
        3f,
        1f,
        1.3f,
        1f,
        1.3f,
        1.5f
                });

                tablaCortesias.AddCell("Producto");
                tablaCortesias.AddCell("Talla");
                tablaCortesias.AddCell("Color");
                tablaCortesias.AddCell("Cantidad");
                tablaCortesias.AddCell("Precio");
                tablaCortesias.AddCell("Valor");

                foreach (DataRow row in dtCortesiasHoy.Rows)
                {
                    tablaCortesias.AddCell(row["nombre_producto"].ToString());
                    tablaCortesias.AddCell(row["talla"].ToString());
                    tablaCortesias.AddCell(row["color"].ToString());
                    tablaCortesias.AddCell(row["cantidad"].ToString());
                    tablaCortesias.AddCell("$" + Convert.ToDecimal(row["precio"]).ToString("N2"));
                    tablaCortesias.AddCell("$" + Convert.ToDecimal(row["subtotal"]).ToString("N2"));
                }

                doc.Add(tablaCortesias);

                doc.Add(new Paragraph(
                    "TOTAL DE CORTESÍAS: $ " + valorCortesiasReporte.ToString("N2") +
                    " (VALOR DE PRODUCTOS REGALADOS, NO COBRADO)"));
            }
            else
            {
                doc.Add(new Paragraph("No hubo cortesías registradas hoy."));
            }

            doc.Add(new Paragraph("\n"));

            //----------------------------------------
            // TABLA DE GASTOS
            //----------------------------------------
            //----------------------------------------
            // TABLA DE GASTOS
            //----------------------------------------
            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("GASTOS DEL DIA\n"));

            PdfPTable tablaGastos = new PdfPTable(dgvGastos.Columns.Count);
            tablaGastos.WidthPercentage = 100;

            foreach (DataGridViewColumn col in dgvGastos.Columns)
            {
                tablaGastos.AddCell(new Phrase(col.HeaderText));
            }

            foreach (DataGridViewRow row in dgvGastos.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        tablaGastos.AddCell(cell.Value?.ToString() ?? "");
                    }
                }
            }

            doc.Add(tablaGastos);

            doc.Close();
        }
        private void EnviarCorreo()
        {
            string rutaPDF = Path.Combine(
                Application.StartupPath,
                "Inventario.pdf");

            MailMessage correo = new MailMessage();

            correo.From = new MailAddress(
                "sistemaslyp6@gmail.com");

            List<string> lista = ObtenerCorreos();

            foreach (string c in lista)
            {
                correo.To.Add(c);
            }

            correo.Subject = "Inventario completo";

            correo.Body =
                "Aquí está el inventario actualizado.";

            correo.Attachments.Add(
                new Attachment(rutaPDF));

            // Usar la configuración de correo existente
            SmtpClient smtp = CrearSMTP();

            smtp.Send(correo);
        }
        private DataTable ObtenerInventarioCompleto()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
SELECT 
    c.nombre AS Categoria,
    p.id_producto,
    p.codigo,
    p.nombre,
    p.foto,
    i.talla,
    i.color,
    SUM(i.cantidad) AS cantidad

FROM productos p
INNER JOIN categorias c ON p.id_categoria = c.id_categoria
INNER JOIN inventario i ON p.id_producto = i.id_producto

GROUP BY
    c.id_categoria,
    c.nombre,
    p.id_producto,
    p.codigo,
    p.nombre,
    p.foto,
    i.talla,
    i.color

ORDER BY
    c.nombre ASC,
    p.nombre ASC,
    i.talla ASC,
    i.color ASC";

                MySqlDataAdapter da =
                    new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }
        private DataTable ObtenerHistorialInventario(DateTime fechaFiltro)
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
SELECT
    fecha,
    tipo_cambio,
    codigo_producto,
    producto,
    talla,
    color,
    campo_modificado,
    valor_anterior,
    valor_nuevo,
    usuario
FROM historial_inventario
WHERE DATE(fecha) = @fecha
ORDER BY fecha DESC";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@fecha", fechaFiltro.ToString("yyyy-MM-dd"));

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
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
        private void CargarCorreos()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = "SELECT id_correo, correo FROM correos";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }
        private void CargarTrabajadores()
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"SELECT
                        id_usuario,
                        nombre,
                        contraseña
                       FROM usuarios
                       WHERE tipo='TRABAJADOR'";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView2.DataSource = dt;
            }
        }

        private void ADMINISTRADOR_Load(object sender, EventArgs e)
        {

            CargarCorreos();
            CargarTrabajadores();
            CargarVentas(DateTime.Today);
            CargarGastos(DateTime.Today);
            CalcularTotales(DateTime.Today);
            timerReporteAnual.Interval = 60000; timerReporteAnual.Start();
            // También revisar inmediatamente // por si el programa se abrió exactamente // el 1 de enero. RevisarReporteAnualAutomatico();

            // Enviar informe del mes anterior
            // solamente el día 1
            if (DateTime.Today.Day == 1)
            {
                try
                {
                    EnviarReporteMensual();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo enviar el informe mensual:\n\n" +
                        ex.Message,
                        "Informe mensual",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("Escribe un correo.");
                return;
            }

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = "INSERT INTO correos(correo) VALUES(@correo)";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@correo", textBox1.Text);

                cmd.ExecuteNonQuery();
            }

            textBox1.Clear();

            CargarCorreos();
        }
        private List<string> ObtenerCorreos()
        {
            List<string> lista = new List<string>();

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = "SELECT correo FROM correos";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                MySqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(dr.GetString("correo"));
                }
            }

            return lista;
        }
        private void button5_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow == null)
                return;

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id_correo"].Value);

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = "DELETE FROM correos WHERE id_correo=@id";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            CargarCorreos();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox2.Text.Trim() == "" || textBox3.Text.Trim() == "")
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                // Verificar si ya existe
                string verificar = "SELECT COUNT(*) FROM usuarios WHERE usuario=@usuario";

                MySqlCommand cmdVerificar = new MySqlCommand(verificar, con);
                cmdVerificar.Parameters.AddWithValue("@usuario", textBox2.Text.Trim());

                int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (existe > 0)
                {
                    MessageBox.Show("Ese trabajador ya está registrado.");
                    return;
                }

                // Insertar
                string sql = @"INSERT INTO usuarios
                       (nombre,usuario,contraseña,tipo)
                       VALUES
                       (@nombre,@usuario,@contraseña,'TRABAJADOR')";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@nombre", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@usuario", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@contraseña", textBox3.Text.Trim());

                cmd.ExecuteNonQuery();
            }

            textBox2.Clear();
            textBox3.Clear();

            CargarTrabajadores();

            MessageBox.Show("Trabajador agregado correctamente.");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
                return;

            int id = Convert.ToInt32(
                dataGridView2.CurrentRow.Cells["id_usuario"].Value);

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = "DELETE FROM usuarios WHERE id_usuario=@id";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            CargarTrabajadores();

            MessageBox.Show("Trabajador eliminado.");
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox2.Text = dataGridView2.Rows[e.RowIndex].Cells["nombre"].Value.ToString();
                textBox3.Text = dataGridView2.Rows[e.RowIndex].Cells["contraseña"].Value.ToString();
            }
        }

        private void CargarVentas(DateTime fecha)
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
SELECT
    nombre_producto AS Producto,
    cantidad AS Cantidad,
    precio AS Precio,
    subtotal AS Subtotal
FROM ventas_detalle vd
INNER JOIN ventas v ON vd.id_venta = v.id_venta
WHERE DATE(v.fecha)= @fecha
AND v.tipo_venta = 'NORMAL'
ORDER BY nombre_producto";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvVentas.DataSource = dt;
            }
        }

        private void CargarGastos(DateTime fecha)
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"

SELECT

concepto AS Concepto,
monto AS Monto

FROM gastos

WHERE DATE(fecha)=@fecha

ORDER BY fecha";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvGastos.DataSource = dt;
            }
        }
        private void CalcularTotales(DateTime fecha)
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                decimal ventas = 0;
                decimal gastos = 0;

                MySqlCommand cmd1 = new MySqlCommand(
     "SELECT IFNULL(SUM(total),0) FROM ventas WHERE DATE(fecha)=@fecha AND tipo_venta='NORMAL'",
     con);

                cmd1.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));

                ventas = Convert.ToDecimal(cmd1.ExecuteScalar());


                MySqlCommand cmd2 = new MySqlCommand(
                    "SELECT IFNULL(SUM(monto),0) FROM gastos WHERE DATE(fecha)=@fecha",
                    con);

                cmd2.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));

                gastos = Convert.ToDecimal(cmd2.ExecuteScalar());


                lblVentas.Text = "$ " + ventas.ToString("N2");

                lblGastos.Text = "$ " + gastos.ToString("N2");

                // Los gastos ya tienen su signo:
                // 200  -> se guarda como -200
                // -200 -> se guarda como -200
                // +200 -> se guarda como +200
                lblGanancia.Text = "$ " + (ventas + gastos).ToString("N2");
            }
        }
        private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
        {
            fechaSeleccionada = e.Start.Date;

            CargarVentas(fechaSeleccionada);
            CargarGastos(fechaSeleccionada);
            CalcularTotales(fechaSeleccionada);

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

            if (textBox4.Text.Trim() == "" || textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Completa el concepto y el monto.");
                return;
            }

            string textoMonto = textBox5.Text.Trim();

            decimal monto;

            if (!decimal.TryParse(textoMonto, out monto))
            {
                MessageBox.Show("El monto no es válido.");
                return;
            }

            // ==========================================
            // REGLAS:
            //
            // 200   = -200
            // -200  = -200
            // +200  = +200
            // ==========================================

            if (!textoMonto.StartsWith("+") && !textoMonto.StartsWith("-"))
            {
                monto = -Math.Abs(monto);
            }

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"INSERT INTO gastos
                      (concepto, monto, fecha)
                      VALUES
                      (@concepto, @monto, NOW())";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@concepto", textBox4.Text.Trim());
                cmd.Parameters.AddWithValue("@monto", monto);

                cmd.ExecuteNonQuery();
            }

            textBox4.Clear();
            textBox5.Clear();

            CargarGastos(DateTime.Today);
            CalcularTotales(DateTime.Today);

            MessageBox.Show("Movimiento agregado correctamente.");

        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {

            // Permitir teclas de control
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Permitir números
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            // Permitir punto decimal
            if (e.KeyChar == '.')
            {
                if (textBox5.Text.Contains("."))
                {
                    e.Handled = true;
                }

                return;
            }

            // Permitir signo -
            if (e.KeyChar == '-')
            {
                // Solo al inicio
                if (textBox5.SelectionStart != 0)
                {
                    e.Handled = true;
                    return;
                }

                // No permitir otro -
                if (textBox5.Text.Contains("-"))
                {
                    e.Handled = true;
                }

                return;
            }

            // Permitir signo +
            if (e.KeyChar == '+')
            {
                // Solo al inicio
                if (textBox5.SelectionStart != 0)
                {
                    e.Handled = true;
                    return;
                }

                // No permitir otro +
                if (textBox5.Text.Contains("+"))
                {
                    e.Handled = true;
                }

                return;
            }

            // Cualquier otro carácter no se permite
            e.Handled = true;


        }
        private SmtpClient CrearSMTP()
        {
            SmtpClient smtp = new SmtpClient(
                "smtp.gmail.com",
                587);

            smtp.Credentials = new NetworkCredential(
                "sistemaslyp6@gmail.com",
                "xnas jfiw jfkx opvl");

            smtp.EnableSsl = true;

            return smtp;
        }
        private void RegistrarReporteMensual(int anio, int mes)
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
            INSERT INTO reportes_mensuales
            (anio, mes, fecha_envio)
            VALUES
            (@anio, @mes, NOW())";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@anio", anio);
                cmd.Parameters.AddWithValue("@mes", mes);

                cmd.ExecuteNonQuery();
            }
        }
        private string GenerarPDFMensual(DateTime inicioMes, DateTime finMes)
        {
            string rutaPDF = Path.Combine(
                Application.StartupPath,
                "InformeMensual.pdf");

            decimal ventas = 0;
            decimal movimientos = 0;
            decimal gastosReales = 0;
            decimal entradas = 0;

            DataTable dtGastos = new DataTable();

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                // ==========================================
                // VENTAS DEL MES
                // ==========================================

                string sqlVentas = @"
    SELECT IFNULL(SUM(total),0)
    FROM ventas
    WHERE fecha >= @inicio
    AND fecha < @fin
    AND tipo_venta='NORMAL'";

                MySqlCommand cmdVentas =
                    new MySqlCommand(sqlVentas, con);

                cmdVentas.Parameters.AddWithValue(
                    "@inicio",
                    inicioMes);

                cmdVentas.Parameters.AddWithValue(
                    "@fin",
                    finMes);

                ventas = Convert.ToDecimal(
                    cmdVentas.ExecuteScalar());


                // ==========================================
                // MOVIMIENTOS DEL MES
                // ==========================================

                string sqlMovimientos = @"
            SELECT IFNULL(SUM(monto),0)
            FROM gastos
            WHERE fecha >= @inicio
            AND fecha < @fin";

                MySqlCommand cmdMovimientos =
                    new MySqlCommand(sqlMovimientos, con);

                cmdMovimientos.Parameters.AddWithValue(
                    "@inicio",
                    inicioMes);

                cmdMovimientos.Parameters.AddWithValue(
                    "@fin",
                    finMes);

                movimientos = Convert.ToDecimal(
                    cmdMovimientos.ExecuteScalar());


                // ==========================================
                // GASTOS NEGATIVOS
                // ==========================================

                string sqlGastos = @"
            SELECT IFNULL(SUM(ABS(monto)),0)
            FROM gastos
            WHERE fecha >= @inicio
            AND fecha < @fin
            AND monto < 0";

                MySqlCommand cmdGastos =
                    new MySqlCommand(sqlGastos, con);

                cmdGastos.Parameters.AddWithValue(
                    "@inicio",
                    inicioMes);

                cmdGastos.Parameters.AddWithValue(
                    "@fin",
                    finMes);

                gastosReales = Convert.ToDecimal(
                    cmdGastos.ExecuteScalar());


                // ==========================================
                // ENTRADAS POSITIVAS
                // ==========================================

                string sqlEntradas = @"
            SELECT IFNULL(SUM(monto),0)
            FROM gastos
            WHERE fecha >= @inicio
            AND fecha < @fin
            AND monto > 0";

                MySqlCommand cmdEntradas =
                    new MySqlCommand(sqlEntradas, con);

                cmdEntradas.Parameters.AddWithValue(
                    "@inicio",
                    inicioMes);

                cmdEntradas.Parameters.AddWithValue(
                    "@fin",
                    finMes);

                entradas = Convert.ToDecimal(
                    cmdEntradas.ExecuteScalar());


                // ==========================================
                // DETALLE DE GASTOS
                // ==========================================

                string sqlDetalle = @"
            SELECT
                fecha AS Fecha,
                concepto AS Concepto,
                monto AS Monto
            FROM gastos
            WHERE fecha >= @inicio
            AND fecha < @fin
            ORDER BY fecha ASC";

                MySqlCommand cmdDetalle =
                    new MySqlCommand(sqlDetalle, con);

                cmdDetalle.Parameters.AddWithValue(
                    "@inicio",
                    inicioMes);

                cmdDetalle.Parameters.AddWithValue(
                    "@fin",
                    finMes);

                MySqlDataAdapter da =
                    new MySqlDataAdapter(cmdDetalle);

                da.Fill(dtGastos);
            }


            // ==========================================
            // CREAR PDF
            // ==========================================

            Document doc = new Document(PageSize.A4);

            PdfWriter.GetInstance(
                doc,
                new FileStream(
                    rutaPDF,
                    FileMode.Create));

            doc.Open();


            iTextSharp.text.Font titulo = FontFactory.GetFont(
    FontFactory.HELVETICA_BOLD,
    20);

            iTextSharp.text.Font subtitulo = FontFactory.GetFont(
                FontFactory.HELVETICA_BOLD,
                14);

            iTextSharp.text.Font normal = FontFactory.GetFont(
                FontFactory.HELVETICA,
                11);

            // ==========================================
            // ENCABEZADO
            // ==========================================

            // ==========================================
            // LOGO
            // ==========================================

            string rutaLogo =
                Path.Combine(
                    Application.StartupPath,
                    "FotosProductos",
                    "logo.jpg");

            if (File.Exists(rutaLogo))
            {
                iTextSharp.text.Image logo =
                    iTextSharp.text.Image.GetInstance(
                        rutaLogo);

                logo.ScaleToFit(80f, 80f);
                logo.Alignment =
                    Element.ALIGN_CENTER;

                doc.Add(logo);
            }

            Paragraph encabezado =
                new Paragraph(
                    "BOUTIQUE JM",
                    titulo);

            encabezado.Alignment =
                Element.ALIGN_CENTER;

            doc.Add(encabezado);

            doc.Add(new Paragraph(
                "INFORME MENSUAL",
                subtitulo));
            string nombreMes =
                inicioMes.ToString("MMMM yyyy")
                .ToUpper();

            Paragraph periodo =
                new Paragraph(
                    "PERIODO: " + nombreMes,
                    normal);

            periodo.Alignment =
                Element.ALIGN_CENTER;

            doc.Add(periodo);

            doc.Add(new Paragraph("\n"));


            // ==========================================
            // RESUMEN
            // ==========================================

            doc.Add(new Paragraph(
                "RESUMEN DEL MES",
                subtitulo));

            doc.Add(new Paragraph(
                "Ventas del mes: $ " +
                ventas.ToString("N2"),
                normal));

            doc.Add(new Paragraph(
                "Gastos del mes: $ " +
                gastosReales.ToString("N2"),
                normal));

            doc.Add(new Paragraph(
                "Entradas adicionales: $ " +
                entradas.ToString("N2"),
                normal));

            doc.Add(new Paragraph(
                "Movimiento neto de gastos: $ " +
                movimientos.ToString("N2"),
                normal));


            // ==========================================
            // GANANCIA
            // ==========================================

            decimal ganancia =
                ventas + movimientos;

            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph(
                "GANANCIA DEL MES: $ " +
                ganancia.ToString("N2"),
                subtitulo));


            // ==========================================
            // TABLA DE MOVIMIENTOS
            // ==========================================

            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph(
                "MOVIMIENTOS DEL MES",
                subtitulo));

            PdfPTable tabla =
                new PdfPTable(3);

            tabla.WidthPercentage = 100;

            tabla.AddCell("Fecha");
            tabla.AddCell("Concepto");
            tabla.AddCell("Monto");


            foreach (DataRow row in dtGastos.Rows)
            {
                DateTime fecha =
                    Convert.ToDateTime(row["Fecha"]);

                decimal monto =
                    Convert.ToDecimal(row["Monto"]);

                tabla.AddCell(
                    fecha.ToString("dd/MM/yyyy"));

                tabla.AddCell(
                    row["Concepto"].ToString());

                tabla.AddCell(
                    "$ " + monto.ToString("N2"));
            }

            doc.Add(tabla);


            // ==========================================
            // PIE
            // ==========================================

            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph(
                "Informe generado automáticamente el " +
                DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                normal));


            doc.Close();

            return rutaPDF;
        }
        private void EnviarReporteMensual()
        {
            DateTime hoy = DateTime.Today;

            // Solamente el día 1
            if (hoy.Day != 1)
                return;


            // ==========================================
            // OBTENER MES ANTERIOR
            // ==========================================

            DateTime mesAnterior =
                hoy.AddMonths(-1);

            DateTime inicioMes =
                new DateTime(
                    mesAnterior.Year,
                    mesAnterior.Month,
                    1);

            DateTime finMes =
                inicioMes.AddMonths(1);


            int anio = inicioMes.Year;
            int mes = inicioMes.Month;


            // ==========================================
            // VERIFICAR SI YA FUE ENVIADO
            // ==========================================

            if (YaSeEnvioReporteMensual(anio, mes))
            {
                return;
            }


            // ==========================================
            // OBTENER CORREOS
            // ==========================================

            List<string> lista =
                ObtenerCorreos();

            if (lista.Count == 0)
            {
                return;
            }


            // ==========================================
            // GENERAR PDF
            // ==========================================

            string rutaPDF =
                GenerarPDFMensual(
                    inicioMes,
                    finMes);


            // ==========================================
            // CREAR CORREO
            // ==========================================

            MailMessage correo =
                new MailMessage();

            correo.From =
                new MailAddress(
                    "sistemaslyp6@gmail.com");


            foreach (string c in lista)
            {
                correo.To.Add(c);
            }


            string nombreMes =
                inicioMes.ToString("MMMM yyyy")
                .ToUpper();


            correo.Subject =
                "Informe mensual - " +
                nombreMes;


            correo.Body =
                "Buen día.\n\n" +
                "Se adjunta el informe mensual " +
                "correspondiente a " +
                nombreMes +
                ".\n\n" +
                "Este informe contiene las ventas, " +
                "gastos, movimientos y ganancia " +
                "del mes anterior.\n\n" +
                "BOUTIQUE JM";


            correo.Attachments.Add(
                new Attachment(rutaPDF));


            // ==========================================
            // ENVIAR
            // ==========================================
            SmtpClient smtp = CrearSMTP();

            smtp.Send(correo);


            // ==========================================
            // MARCAR COMO ENVIADO
            // ==========================================

            RegistrarReporteMensual(
                anio,
                mes);
        }
        private bool YaSeEnvioReporteMensual(int anio, int mes)
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
            SELECT COUNT(*)
            FROM reportes_mensuales
            WHERE anio=@anio
            AND mes=@mes";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@anio", anio);
                cmd.Parameters.AddWithValue("@mes", mes);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());

                return cantidad > 0;
            }
        }
        private void EnviarReporteMensualManual()
        {
            DateTime hoy = DateTime.Today;

            // ==========================================
            // MES ACTUAL
            // ==========================================

            DateTime inicioMes = new DateTime(
                hoy.Year,
                hoy.Month,
                1);

            // Hasta el momento actual
            DateTime finMes = DateTime.Now;

            // ==========================================
            // OBTENER CORREOS
            // ==========================================

            List<string> lista = ObtenerCorreos();

            if (lista.Count == 0)
            {
                MessageBox.Show(
                    "No hay correos registrados para enviar el reporte.",
                    "Reporte mensual",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // ==========================================
            // GENERAR PDF
            // ==========================================

            string rutaPDF = GenerarPDFMensual(
                inicioMes,
                finMes);

            // ==========================================
            // CREAR CORREO
            // ==========================================

            MailMessage correo = new MailMessage();

            correo.From = new MailAddress(
                "sistemaslyp6@gmail.com");

            foreach (string c in lista)
            {
                correo.To.Add(c);
            }

            string nombreMes =
                inicioMes.ToString("MMMM yyyy")
                .ToUpper();

            correo.Subject =
                "Informe mensual - " + nombreMes;

            correo.Body =
                "Buen día.\n\n" +
                "Se adjunta el informe mensual correspondiente a " +
                nombreMes + ".\n\n" +
                "El reporte contiene las ventas, gastos, " +
                "movimientos y ganancia acumulada hasta la fecha.\n\n" +
                "BOUTIQUE JM";

            correo.Attachments.Add(
                new Attachment(rutaPDF));

            // ==========================================
            // ENVIAR
            // ==========================================

            SmtpClient smtp = CrearSMTP();

            smtp.Send(correo);

            MessageBox.Show(
                "Reporte mensual enviado correctamente.\n\n" +
                "Periodo: " +
                inicioMes.ToString("dd/MM/yyyy") +
                " al " +
                hoy.ToString("dd/MM/yyyy"),
                "Reporte mensual",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

            try
            {
                EnviarReporteMensualManual();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo enviar el reporte mensual.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

            }
        }

        private bool YaSeEnvioReporteAnual(int anio)
        {
            using (MySqlConnection con = ConexionBD.Conectar())
            {
                string sql = @"
        SELECT COUNT(*)
        FROM reportes_mensuales
        WHERE anio = @anio
        AND mes = 0";

                MySqlCommand cmd =
                    new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue(
                    "@anio",
                    anio);

                int cantidad =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());

                return cantidad > 0;
            }
        }
        private void RegistrarReporteAnual(int anio) { using (MySqlConnection con = ConexionBD.Conectar()) { string sql = @" INSERT INTO reportes_mensuales (anio, mes, fecha_envio) VALUES (@anio, 0, NOW())"; MySqlCommand cmd = new MySqlCommand(sql, con); cmd.Parameters.AddWithValue("@anio", anio); cmd.ExecuteNonQuery(); } }

        private void button9_Click(object sender, EventArgs e)
        {

            try
            {
                int anio = DateTime.Today.Year;

                // Si estamos en enero, podemos generar
                // el reporte del año anterior.
                if (DateTime.Today.Month == 1)
                {
                    anio = DateTime.Today.Year - 1;
                }

                List<string> lista = ObtenerCorreos();

                if (lista.Count == 0)
                {
                    MessageBox.Show(
                        "No hay correos registrados para enviar el reporte.",
                        "Reporte anual",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // ==========================================
                // GENERAR PDF
                // ==========================================

                string rutaPDF = GenerarPDFAnual(anio);

                // ==========================================
                // CREAR CORREO
                // ==========================================

                MailMessage correo = new MailMessage();

                correo.From = new MailAddress(
                    "sistemaslyp6@gmail.com");

                foreach (string c in lista)
                {
                    correo.To.Add(c);
                }

                correo.Subject =
                    "Reporte financiero anual " + anio;

                correo.Body =
                    "Buen día.\n\n" +
                    "Se adjunta el reporte financiero anual " +
                    "correspondiente al año " + anio + ".\n\n" +
                    "El reporte contiene:\n" +
                    "- Ventas de los 12 meses\n" +
                    "- Gastos de los 12 meses\n" +
                    "- Entradas adicionales\n" +
                    "- Ganancia mensual\n" +
                    "- Ganancia total del año\n" +
                    "- Gráfica anual\n" +
                    "- Detalle de gastos por mes\n\n" +
                    "BOUTIQUE JM";

                correo.Attachments.Add(
                    new Attachment(rutaPDF));

                // ==========================================
                // ENVIAR
                // ==========================================

                SmtpClient smtp = CrearSMTP();

                smtp.Send(correo);

                // ==========================================
                // REGISTRAR COMO ENVIADO
                // ==========================================

                RegistrarReporteAnual(anio);

                MessageBox.Show(
                    "Reporte anual enviado correctamente.\n\n" +
                    "Año: " + anio,
                    "Reporte anual",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo enviar el reporte anual.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }



        }

        private void RevisarReporteAnualAutomatico()
        {
            DateTime ahora = DateTime.Now;

            // ==========================================
            // SOLAMENTE EL 1 DE ENERO
            // ==========================================

            if (ahora.Month != 1 ||
                ahora.Day != 1)
            {
                return;
            }

            // ==========================================
            // SOLAMENTE A LAS 12:00 AM
            // ==========================================
            //
            // Como el Timer revisa cada minuto,
            // aceptamos desde 00:00 hasta 00:01.
            //

            if (ahora.Hour != 0 ||
                ahora.Minute > 1)
            {
                return;
            }

            // ==========================================
            // AÑO ANTERIOR
            // ==========================================

            int anioAnterior =
                ahora.Year - 1;

            // ==========================================
            // VERIFICAR SI YA SE ENVIÓ
            // ==========================================

            if (YaSeEnvioReporteAnual(anioAnterior))
            {
                return;
            }

            try
            {
                // ======================================
                // OBTENER CORREOS
                // ======================================

                List<string> lista =
                    ObtenerCorreos();

                if (lista.Count == 0)
                {
                    return;
                }

                // ======================================
                // GENERAR PDF
                // ======================================

                string rutaPDF =
                    GenerarPDFAnual(
                        anioAnterior);

                // ======================================
                // CREAR CORREO
                // ======================================

                MailMessage correo =
                    new MailMessage();

                correo.From =
                    new MailAddress(
                        "sistemaslyp6@gmail.com");

                foreach (string c in lista)
                {
                    correo.To.Add(c);
                }

                correo.Subject =
                    "Reporte financiero anual " +
                    anioAnterior;

                correo.Body =
                    "Buen día.\n\n" +
                    "Se adjunta el reporte financiero anual " +
                    "correspondiente al año " +
                    anioAnterior +
                    ".\n\n" +
                    "El reporte contiene:\n" +
                    "- Ventas mensuales\n" +
                    "- Gastos mensuales\n" +
                    "- Entradas adicionales\n" +
                    "- Ganancia mensual\n" +
                    "- Ganancia total del año\n" +
                    "- Gráfica anual\n" +
                    "- Detalle de gastos por mes\n\n" +
                    "BOUTIQUE JM";

                correo.Attachments.Add(
                    new Attachment(rutaPDF));

                // ======================================
                // ENVIAR
                // ======================================

                SmtpClient smtp =
                    CrearSMTP();

                smtp.Send(correo);

                // ======================================
                // REGISTRAR
                // ======================================

                RegistrarReporteAnual(
                    anioAnterior);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo enviar el reporte anual automáticamente.\n\n" +
                    ex.Message,
                    "Reporte anual",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        private void RevisarReporteMensualAutomatico()
        {
            DateTime ahora = DateTime.Now;

            // ==========================================
            // SOLAMENTE EL DÍA 1 DE CADA MES
            // ==========================================

            if (ahora.Day != 1)
            {
                return;
            }

            // ==========================================
            // SOLAMENTE A LAS 12:00 AM
            // ==========================================

            // El Timer revisa cada minuto.
            // Permitimos 00:00 y 00:01 por seguridad.

            if (ahora.Hour != 0 ||
                ahora.Minute > 1)
            {
                return;
            }

            // ==========================================
            // MES ANTERIOR
            // ==========================================

            DateTime mesAnterior =
                ahora.AddMonths(-1);

            int anio = mesAnterior.Year;
            int mes = mesAnterior.Month;

            // ==========================================
            // VERIFICAR SI YA SE ENVIÓ
            // ==========================================

            if (YaSeEnvioReporteMensual(anio, mes))
            {
                return;
            }

            try
            {
                // ======================================
                // OBTENER CORREOS
                // ======================================

                List<string> lista =
                    ObtenerCorreos();

                if (lista.Count == 0)
                {
                    return;
                }

                // ======================================
                // INICIO Y FIN DEL MES ANTERIOR
                // ======================================

                DateTime inicioMes =
                    new DateTime(
                        anio,
                        mes,
                        1);

                DateTime finMes =
                    inicioMes.AddMonths(1);

                // ======================================
                // GENERAR PDF
                // ======================================

                string rutaPDF =
                    GenerarPDFMensual(
                        inicioMes,
                        finMes);

                // ======================================
                // CREAR CORREO
                // ======================================

                MailMessage correo =
                    new MailMessage();

                correo.From =
                    new MailAddress(
                        "sistemaslyp6@gmail.com");

                foreach (string c in lista)
                {
                    correo.To.Add(c);
                }

                string nombreMes =
                    inicioMes.ToString("MMMM yyyy")
                    .ToUpper();

                correo.Subject =
                    "Informe mensual - " +
                    nombreMes;

                correo.Body =
                    "Buen día.\n\n" +
                    "Se adjunta el informe mensual " +
                    "correspondiente a " +
                    nombreMes +
                    ".\n\n" +
                    "Este informe contiene las ventas, " +
                    "gastos, movimientos y ganancia " +
                    "del mes anterior.\n\n" +
                    "DULCERIA EL RAYO";

                correo.Attachments.Add(
                    new Attachment(rutaPDF));

                // ======================================
                // ENVIAR
                // ======================================

                SmtpClient smtp =
                    CrearSMTP();

                smtp.Send(correo);

                // ======================================
                // REGISTRAR
                // ======================================

                RegistrarReporteMensual(
                    anio,
                    mes);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo enviar el reporte mensual automáticamente.\n\n" +
                    ex.Message,
                    "Reporte mensual",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        private string GenerarPDFAnual(int anio)
        {
            string rutaPDF = Path.Combine(
                Application.StartupPath,
                "ReporteAnual_" + anio + ".pdf");

            decimal totalVentas = 0;
            decimal totalGastos = 0;
            decimal totalEntradas = 0;
            decimal totalMovimientos = 0;

            DataTable dtMensual = new DataTable();
            DataTable dtGastos = new DataTable();

            using (MySqlConnection con = ConexionBD.Conectar())
            {
                // ==========================================
                // RESUMEN MENSUAL
                // ==========================================

                dtMensual.Columns.Add("Mes");
                dtMensual.Columns.Add("Ventas", typeof(decimal));
                dtMensual.Columns.Add("Gastos", typeof(decimal));
                dtMensual.Columns.Add("Entradas", typeof(decimal));
                dtMensual.Columns.Add("Movimiento", typeof(decimal));
                dtMensual.Columns.Add("Ganancia", typeof(decimal));

                for (int mes = 1; mes <= 12; mes++)
                {
                    DateTime inicioMes =
                        new DateTime(anio, mes, 1);

                    DateTime finMes =
                        inicioMes.AddMonths(1);

                    // ======================================
                    // VENTAS
                    // ======================================

                    string sqlVentas = @"
    SELECT IFNULL(SUM(total),0)
    FROM ventas
    WHERE fecha >= @inicio
    AND fecha < @fin
    AND tipo_venta='NORMAL'";

                    MySqlCommand cmdVentas =
                        new MySqlCommand(sqlVentas, con);

                    cmdVentas.Parameters.AddWithValue(
                        "@inicio",
                        inicioMes);

                    cmdVentas.Parameters.AddWithValue(
                        "@fin",
                        finMes);

                    decimal ventas =
                        Convert.ToDecimal(
                            cmdVentas.ExecuteScalar());


                    // ======================================
                    // GASTOS NEGATIVOS
                    // ======================================

                    string sqlGastos = @"
                SELECT IFNULL(SUM(ABS(monto)),0)
                FROM gastos
                WHERE fecha >= @inicio
                AND fecha < @fin
                AND monto < 0";

                    MySqlCommand cmdGastos =
                        new MySqlCommand(sqlGastos, con);

                    cmdGastos.Parameters.AddWithValue(
                        "@inicio",
                        inicioMes);

                    cmdGastos.Parameters.AddWithValue(
                        "@fin",
                        finMes);

                    decimal gastos =
                        Convert.ToDecimal(
                            cmdGastos.ExecuteScalar());


                    // ======================================
                    // ENTRADAS POSITIVAS
                    // ======================================

                    string sqlEntradas = @"
                SELECT IFNULL(SUM(monto),0)
                FROM gastos
                WHERE fecha >= @inicio
                AND fecha < @fin
                AND monto > 0";

                    MySqlCommand cmdEntradas =
                        new MySqlCommand(sqlEntradas, con);

                    cmdEntradas.Parameters.AddWithValue(
                        "@inicio",
                        inicioMes);

                    cmdEntradas.Parameters.AddWithValue(
                        "@fin",
                        finMes);

                    decimal entradas =
                        Convert.ToDecimal(
                            cmdEntradas.ExecuteScalar());


                    // ======================================
                    // MOVIMIENTO NETO
                    // ======================================

                    decimal movimiento =
                        entradas - gastos;


                    // ======================================
                    // GANANCIA
                    // ======================================

                    decimal ganancia =
                        ventas + movimiento;


                    string nombreMes =
                        inicioMes.ToString("MMMM",
                        new System.Globalization.CultureInfo("es-MX"));

                    dtMensual.Rows.Add(
                        nombreMes.ToUpper(),
                        ventas,
                        gastos,
                        entradas,
                        movimiento,
                        ganancia);


                    totalVentas += ventas;
                    totalGastos += gastos;
                    totalEntradas += entradas;
                    totalMovimientos += movimiento;
                }


                // ==========================================
                // DETALLE DE GASTOS DEL AÑO
                // ==========================================

                string sqlDetalle = @"
            SELECT
                fecha AS Fecha,
                concepto AS Concepto,
                monto AS Monto
            FROM gastos
            WHERE fecha >= @inicioAnio
            AND fecha < @finAnio
            ORDER BY fecha ASC";

                MySqlCommand cmdDetalle =
                    new MySqlCommand(sqlDetalle, con);

                DateTime inicioAnio =
                    new DateTime(anio, 1, 1);

                DateTime finAnio =
                    inicioAnio.AddYears(1);

                cmdDetalle.Parameters.AddWithValue(
                    "@inicioAnio",
                    inicioAnio);

                cmdDetalle.Parameters.AddWithValue(
                    "@finAnio",
                    finAnio);

                MySqlDataAdapter da =
                    new MySqlDataAdapter(cmdDetalle);

                da.Fill(dtGastos);
            }


            // ==========================================
            // CREAR PDF
            // ==========================================

            Document doc =
                new Document(
                    PageSize.A4,
                    35,
                    35,
                    40,
                    40);

            PdfWriter.GetInstance(
                doc,
                new FileStream(
                    rutaPDF,
                    FileMode.Create));

            doc.Open();


            // ==========================================
            // FUENTES
            // ==========================================

            iTextSharp.text.Font titulo =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    20);

            iTextSharp.text.Font subtitulo =
                FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    14);

            iTextSharp.text.Font normal =
                FontFactory.GetFont(
                    FontFactory.HELVETICA,
                    10);

            iTextSharp.text.Font pequeño =
                FontFactory.GetFont(
                    FontFactory.HELVETICA,
                    8);


            // ==========================================
            // ENCABEZADO
            // ==========================================

            string rutaLogo =
                Path.Combine(
                    Application.StartupPath,
                    "FotosProductos",
                    "logo.jpg");

            if (File.Exists(rutaLogo))
            {
                iTextSharp.text.Image logo =
                    iTextSharp.text.Image.GetInstance(
                        rutaLogo);

                logo.ScaleToFit(40f, 40f);
                logo.Alignment =
                    Element.ALIGN_CENTER;

                doc.Add(logo);
            }

            Paragraph encabezado =
                new Paragraph(
                    "BOUTIQUE JM",
                    titulo);

            encabezado.Alignment =
                Element.ALIGN_CENTER;

            doc.Add(encabezado);


            Paragraph reporte =
                new Paragraph(
                    "REPORTE FINANCIERO ANUAL",
                    subtitulo);

            reporte.Alignment =
                Element.ALIGN_CENTER;

            doc.Add(reporte);


            Paragraph periodo =
                new Paragraph(
                    "AÑO " + anio,
                    normal);

            periodo.Alignment =
                Element.ALIGN_CENTER;

            doc.Add(periodo);

            doc.Add(
                new Paragraph("\n"));


            // ==========================================
            // RESUMEN ANUAL
            // ==========================================

            doc.Add(
                new Paragraph(
                    "RESUMEN DEL AÑO",
                    subtitulo));

            doc.Add(
                new Paragraph(
                    "Ventas totales: $ " +
                    totalVentas.ToString("N2"),
                    normal));

            doc.Add(
                new Paragraph(
                    "Gastos totales: $ " +
                    totalGastos.ToString("N2"),
                    normal));

            doc.Add(
                new Paragraph(
                    "Entradas adicionales: $ " +
                    totalEntradas.ToString("N2"),
                    normal));

            doc.Add(
                new Paragraph(
                    "Movimiento neto: $ " +
                    totalMovimientos.ToString("N2"),
                    normal));


            decimal gananciaAnual =
    totalVentas +
    totalMovimientos;

            doc.Add(new Paragraph("\n"));

            doc.Add(
                new Paragraph(
                    "GANANCIA TOTAL DEL AÑO: $ " +
                    gananciaAnual.ToString("N2"),
                    subtitulo));

            // ==========================================
            // TABLA MENSUAL
            // ==========================================

            doc.Add(
                new Paragraph("\n"));

            doc.Add(
                new Paragraph(
                    "RESUMEN MENSUAL",
                    subtitulo));

            PdfPTable tablaMensual =
                new PdfPTable(6);

            tablaMensual.WidthPercentage = 100;

            tablaMensual.SetWidths(
                new float[]
                {
            1.3f,
            1.3f,
            1.3f,
            1.3f,
            1.3f,
            1.4f
                });


            tablaMensual.AddCell(
                new Phrase("Mes", pequeño));

            tablaMensual.AddCell(
                new Phrase("Ventas", pequeño));

            tablaMensual.AddCell(
                new Phrase("Gastos", pequeño));

            tablaMensual.AddCell(
                new Phrase("Entradas", pequeño));

            tablaMensual.AddCell(
                new Phrase("Movimiento", pequeño));

            tablaMensual.AddCell(
                new Phrase("Ganancia", pequeño));


            foreach (DataRow row in dtMensual.Rows)
            {
                tablaMensual.AddCell(
                    new Phrase(
                        row["Mes"].ToString(),
                        pequeño));

                tablaMensual.AddCell(
                    new Phrase(
                        "$ " +
                        Convert.ToDecimal(
                            row["Ventas"])
                        .ToString("N2"),
                        pequeño));

                tablaMensual.AddCell(
                    new Phrase(
                        "$ " +
                        Convert.ToDecimal(
                            row["Gastos"])
                        .ToString("N2"),
                        pequeño));

                tablaMensual.AddCell(
                    new Phrase(
                        "$ " +
                        Convert.ToDecimal(
                            row["Entradas"])
                        .ToString("N2"),
                        pequeño));

                tablaMensual.AddCell(
                    new Phrase(
                        "$ " +
                        Convert.ToDecimal(
                            row["Movimiento"])
                        .ToString("N2"),
                        pequeño));

                tablaMensual.AddCell(
                    new Phrase(
                        "$ " +
                        Convert.ToDecimal(
                            row["Ganancia"])
                        .ToString("N2"),
                        pequeño));
            }

            doc.Add(tablaMensual);


            // ==========================================
            // DETALLE DE MOVIMIENTOS
            // ==========================================

            doc.Add(
                new Paragraph("\n"));

            doc.Add(
                new Paragraph(
                    "DETALLE DE MOVIMIENTOS DEL AÑO",
                    subtitulo));


            if (dtGastos.Rows.Count > 0)
            {
                PdfPTable tablaGastos =
                    new PdfPTable(3);

                tablaGastos.WidthPercentage =
                    100;

                tablaGastos.SetWidths(
                    new float[]
                    {
                1.5f,
                4f,
                2f
                    });


                tablaGastos.AddCell(
                    new Phrase("Fecha", pequeño));

                tablaGastos.AddCell(
                    new Phrase("Concepto", pequeño));

                tablaGastos.AddCell(
                    new Phrase("Monto", pequeño));


                foreach (DataRow row in dtGastos.Rows)
                {
                    DateTime fecha =
                        Convert.ToDateTime(
                            row["Fecha"]);

                    decimal monto =
                        Convert.ToDecimal(
                            row["Monto"]);


                    tablaGastos.AddCell(
                        new Phrase(
                            fecha.ToString(
                                "dd/MM/yyyy"),
                            pequeño));

                    tablaGastos.AddCell(
                        new Phrase(
                            row["Concepto"].ToString(),
                            pequeño));

                    tablaGastos.AddCell(
                        new Phrase(
                            "$ " +
                            monto.ToString("N2"),
                            pequeño));
                }

                doc.Add(tablaGastos);
            }
            else
            {
                doc.Add(
                    new Paragraph(
                        "No hubo movimientos registrados durante este año.",
                        normal));
            }


            // ==========================================
            // PIE DEL DOCUMENTO
            // ==========================================

            doc.Add(
                new Paragraph("\n"));

            doc.Add(
                new Paragraph(
                    "Reporte generado automáticamente el " +
                    DateTime.Now.ToString(
                        "dd/MM/yyyy HH:mm:ss"),
                    normal));

            doc.Add(
                new Paragraph(
                    "S",
                    normal));


            doc.Close();

            return rutaPDF;
        }
        private void timerReporteAnual_Tick(object sender, EventArgs e)
        {
            RevisarReporteAnualAutomatico();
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
        private void EnviarReporteProductosVendidos()
        {
            DateTime hoy = DateTime.Today;

            DateTime inicioMes = new DateTime(
                hoy.Year,
                hoy.Month,
                1);

            DateTime finMes = DateTime.Now;

            try
            {
                List<string> lista = ObtenerCorreos();

                if (lista.Count == 0)
                {
                    MessageBox.Show(
                        "No hay correos registrados para enviar el reporte.");

                    return;
                }

                // ==========================================
                // GENERAR PDF
                // ==========================================

                string rutaPDF = GenerarPDFProductosVendidos(
                    inicioMes,
                    finMes);

                // ==========================================
                // ENVIAR CORREO
                // ==========================================

                using (MailMessage correo = new MailMessage())
                {
                    correo.From = new MailAddress(
                        "sistemaslyp6@gmail.com");

                    foreach (string c in lista)
                    {
                        correo.To.Add(c);
                    }

                    string nombreMes = inicioMes.ToString("MMMM yyyy").ToUpper();

                    correo.Subject =
                        "Productos vendidos por categoria - " + nombreMes;

                    correo.Body =
                        "Buen día.\n\n" +
                        "Se adjunta el reporte de productos vendidos " +
                        "por categoria correspondiente a " + nombreMes + ".\n\n" +
                        "El documento contiene los nombres de las categorias, " +
                        "productos y cantidades vendidas.\n\n" +
                        "BOUTIQUE JM";

                    correo.Attachments.Add(
                        new Attachment(rutaPDF));

                    using (SmtpClient smtp = CrearSMTP())
                    {
                        smtp.Send(correo);
                    }
                }

                MessageBox.Show(
                    "Reporte de productos vendidos enviado correctamente.\n\n" +
                    "Periodo: " + inicioMes.ToString("dd/MM/yyyy") +
                    " al " + hoy.ToString("dd/MM/yyyy"),
                    "Reporte de productos vendidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo enviar el reporte.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            EnviarReporteProductosVendidos();
        }
    }
}

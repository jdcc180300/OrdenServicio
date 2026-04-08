using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using OrdenServicio.DataAcces;
using static NPOI.HSSF.Util.HSSFColor;
using System.Windows.Forms;

namespace OrdenServicio
{
    public class ExportPDF
    {
        public static void GenerateEternityOS(string pathFile, DataTable dt1, DataTable dt2, DataTable dt3, string subtotal, string iva, string total, string subtotalUSD, string ivaUSD, string totalUSD, string r_isr, string r_iva, string r_isrUSD, string r_ivaUSD, string totalsub, string moneda)
        {
            
            string TitleHead1 = "Eternity Limited, S. A. de C. V.";
            string Subtitle1 = "Service Order (Orden de Servicio)";
            string Info1 = "Calle 21 número 59";
            string Info2 = "Maxcanú, Yucatán.";
            string Info3 = "CP.97800";
            string Info4 = "RFC: ELI140829EZ0";
            string Fullpath = pathFile + ".pdf";
            using (FileStream HeadCount = new FileStream(Fullpath, FileMode.Create))
            {
                using (Document HCDoc = new Document(PageSize.LETTER, 25.0f, 25.0f, 15.0f, 15.0f))
                {
                    PdfWriter writer = PdfWriter.GetInstance(HCDoc, HeadCount);
                    HCDoc.Open();
                    //Registrar fuentes de formato
                    string arialB = "Arial Bold", arialC = "Arial Cursive", arialCB = "Arial Cursive Bold", arial = "Arial";
                    string temp1 = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory)) + "\\Fuentes";
                    string arialBPath = Path.Combine(temp1, "arialbd.ttf");
                    string arialPath = Path.Combine(temp1, "arial.ttf");
                    FontFactory.Register(arialPath, arial);
                    FontFactory.Register(arialBPath, arialB);
                    //Crear fuentes
                    iTextSharp.text.Font Arial8 = FontFactory.GetFont(arial, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial8N = FontFactory.GetFont(arialB, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial10 = FontFactory.GetFont(arial, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial10N = FontFactory.GetFont(arialB, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial12NS = FontFactory.GetFont(arialB, 12, iTextSharp.text.Font.UNDERLINE, BaseColor.BLACK);
                    iTextSharp.text.Font Arial16N = FontFactory.GetFont(arialB, 16, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    //Columnas con espacios en blanco
                    PdfPCell space1 = new PdfPCell(); //1 Column Title blank
                    space1.BorderWidth = 0.0f;
                    space1.Colspan = 1;
                    PdfPCell space2 = new PdfPCell(); //2 Column Title blank
                    space2.BorderWidth = 0.0f;
                    space2.Colspan = 2;
                    PdfPCell space3 = new PdfPCell(); //3 Column Title blank
                    space3.BorderWidth = 0.0f;
                    space3.Colspan = 3;
                    PdfPCell space4 = new PdfPCell(); //4 Column Title blank
                    space4.BorderWidth = 0.0f;
                    space4.Colspan = 4;
                    PdfPCell space5 = new PdfPCell(); //5 Column Title blank
                    space5.BorderWidth = 0.0f;
                    space5.Colspan = 5;
                    PdfPCell space12 = new PdfPCell(); //12 Column Title blank
                    space12.BorderWidth = 0.0f;
                    space12.MinimumHeight = 5;
                    space12.Colspan = 12;

                    //Celda de titulos
                    PdfPTable TBP1 = new PdfPTable(12);
                    TBP1.WidthPercentage = 100;
                    TBP1.SetWidths(new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f });
                    TBP1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP1.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //Titulo del documento
                    
                    PdfPCell Cell_0_0 = new PdfPCell(new Phrase(TitleHead1, Arial16N));
                    Cell_0_0.BorderWidth = 0.0f;
                    Cell_0_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_0_0.Colspan = 6;
                    TBP1.AddCell(Cell_0_0);

                    //Subtitulo derecha
                    PdfPCell Cell_0_1 = new PdfPCell(new Phrase(Subtitle1, Arial12NS));
                    Cell_0_1.BorderWidth = 0.0f;
                    Cell_0_1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    Cell_0_1.Colspan = 6;
                    TBP1.AddCell(Cell_0_1);

                    //Apartado de informacion Compañia lado izquierda (L) e informacion de Orden Servicio Derecha (R)
                    //Direcion compañia (L)
                    PdfPCell Cell_1_0 = new PdfPCell(new Phrase(Info1, Arial10));
                    Cell_1_0.BorderWidth = 0.0f;
                    Cell_1_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_1_0.Colspan = 7;
                    TBP1.AddCell(Cell_1_0);

                    //Folio Orden servicio (R)
                    Chunk Info1p1 = new Chunk("No: ", Arial10); Chunk Info1p2 = new Chunk(dt1.Rows[0].Field<string>("FolioOS"), Arial10N);
                    Phrase p1 = new Phrase(); p1.Add(Info1p1); p1.Add(Info1p2);
                    PdfPCell Cell_1_1 = new PdfPCell(new Phrase(p1));
                    Cell_1_1.BorderWidth = 0.0f;
                    Cell_1_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_1_1.Colspan = 5;
                    TBP1.AddCell(Cell_1_1);

                    //Entidad compañia (L)
                    PdfPCell Cell_2_0 = new PdfPCell(new Phrase(Info2, Arial10));
                    Cell_2_0.BorderWidth = 0.0f;
                    Cell_2_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_2_0.Colspan = 7;
                    TBP1.AddCell(Cell_2_0);

                    //Fecha Creado Orden Servicio (R)
                    PdfPCell Cell_2_1 = new PdfPCell(new Phrase("Date (fecha): " + dt1.Rows[0].Field<DateTime>("DateOS").ToString("dd-MMMM-yyyy", new CultureInfo("es-ES")), Arial10));
                    Cell_2_1.BorderWidth = 0.0f;
                    Cell_2_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_2_1.Colspan = 5;
                    TBP1.AddCell(Cell_2_1);

                    //CP compañia (L)
                    PdfPCell Cell_3_0 = new PdfPCell(new Phrase(Info3, Arial10));
                    Cell_3_0.BorderWidth = 0.0f;
                    Cell_3_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_3_0.Colspan = 7;
                    TBP1.AddCell(Cell_3_0);

                    //Budget Orden Servicio (R)
                    PdfPCell Cell_3_1 = new PdfPCell(new Phrase("Budget (presupuesto): " + dt1.Rows[0].Field<string>("BudgetOS").ToString(), Arial10));
                    Cell_3_1.BorderWidth = 0.0f;
                    Cell_3_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_3_1.Colspan = 5;
                    TBP1.AddCell(Cell_3_1);

                    //RFC Compañia (L)
                    PdfPCell Cell_4_0 = new PdfPCell(new Phrase(Info4, Arial10));
                    Cell_4_0.BorderWidth = 0.0f;
                    Cell_4_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_4_0.Colspan = 7;
                    TBP1.AddCell(Cell_4_0);
                    //Blanco
                    TBP1.AddCell(space5);
                    TBP1.AddCell(space12);
                    //Fin primera parte
                    HCDoc.Add(TBP1);

                    //TAbla de descripcion de la orden de servicio
                    PdfPTable TBP2 = new PdfPTable(10);
                    TBP2.WidthPercentage = 100;
                    TBP2.SetWidths(new float[] { 1.0f, 1.0f, 1.1f, 1.0f, 0.9f, 1.0f, 1.1f, 1.1f, 0.9f, 0.9f });
                    TBP2.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP2.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    //Encabezados 
                    PdfPCell Cell_T1_0 = new PdfPCell(new Phrase("Supplier information\r\n(Datos del Proveedor del Servicio)\r\n", Arial10N));
                    Cell_T1_0.BorderWidth = 0.0f; Cell_T1_0.BorderWidthTop = 0.5f;
                    Cell_T1_0.BorderWidthLeft = 0.6f; Cell_T1_0.BorderWidthRight = 0.6f;
                    Cell_T1_0.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_0.MinimumHeight = 23; Cell_T1_0.Colspan = 5;
                    Cell_T1_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_0);

                    PdfPCell Cell_T1_1 = new PdfPCell(new Phrase("Delivery or Service Place and Time\r\n(Lugar y Fecha de Entrega o Realización del Servicio)\r\n", Arial10N));
                    Cell_T1_1.BorderWidth = 0.0f; Cell_T1_1.BorderWidthTop = 0.5f;
                    Cell_T1_1.BorderWidthLeft = 0.6f; Cell_T1_1.BorderWidthRight = 0.6f;
                    Cell_T1_1.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_1.MinimumHeight = 23; Cell_T1_1.Colspan = 5;
                    Cell_T1_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_1);

                    //Informacion Proveedor y compañia
                    Chunk d1c1 = new Chunk("Supplier ", Arial10N); Chunk d1c2 = new Chunk("(Proveedor): ", Arial10); Chunk d1c3 = new Chunk(dt1.Rows[0].Field<string>("NameSupp").ToUpper(), Arial10);
                    Phrase dp1c1 = new Phrase(); dp1c1.Add(d1c1); dp1c1.Add(d1c2); dp1c1.Add(d1c3);
                    PdfPCell Cell_T1_0_1 = new PdfPCell(new Phrase(dp1c1));
                    Cell_T1_0_1.BorderWidth = 0.0f; Cell_T1_0_1.BorderWidthTop = 0.5f;
                    Cell_T1_0_1.BorderWidthLeft = 0.6f; Cell_T1_0_1.BorderWidthRight = 0.6f;
                    Cell_T1_0_1.MinimumHeight = 23; Cell_T1_0_1.Colspan = 5;
                    Cell_T1_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_1.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_1);

                    Chunk d2c1 = new Chunk("Receiver ", Arial10N); Chunk d2c2 = new Chunk("(Receptor): ", Arial10); Chunk d2c3 = new Chunk(dt1.Rows[0].Field<string>("NameComp").ToUpper(), Arial10);
                    Phrase dp1c2 = new Phrase(); dp1c2.Add(d2c1); dp1c2.Add(d2c2); dp1c2.Add(d2c3);
                    PdfPCell Cell_T1_0_2 = new PdfPCell(new Phrase(dp1c2));
                    Cell_T1_0_2.BorderWidth = 0.0f; Cell_T1_0_2.BorderWidthTop = 0.5f;
                    Cell_T1_0_2.BorderWidthLeft = 0.6f; Cell_T1_0_2.BorderWidthRight = 0.6f;
                    Cell_T1_0_2.MinimumHeight = 23; Cell_T1_0_2.Colspan = 5;
                    Cell_T1_0_2.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_2.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_2);

                    Chunk d3c1 = new Chunk("Address ", Arial10N); Chunk d3c2 = new Chunk("(Direccion): ", Arial10); Chunk d3c3 = new Chunk(dt1.Rows[0].Field<string>("AddresSupp").ToUpper(), Arial10);
                    Phrase dp1c3 = new Phrase(); dp1c3.Add(d3c1); dp1c3.Add(d3c2); dp1c3.Add(d3c3);
                    PdfPCell Cell_T1_0_3 = new PdfPCell(new Phrase(dp1c3));
                    Cell_T1_0_3.BorderWidth = 0.0f;
                    Cell_T1_0_3.BorderWidthLeft = 0.6f; Cell_T1_0_3.BorderWidthRight = 0.6f;
                    Cell_T1_0_3.MinimumHeight = 23; Cell_T1_0_3.Colspan = 5;
                    Cell_T1_0_3.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_3.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_3);

                    Chunk d4c1 = new Chunk("Address ", Arial10N); Chunk d4c2 = new Chunk("(Direccion): ", Arial10); Chunk d4c3 = new Chunk(dt1.Rows[0].Field<string>("AddresComp").ToUpper(), Arial10);
                    Phrase dp1c4 = new Phrase(); dp1c4.Add(d4c1); dp1c4.Add(d4c2); dp1c4.Add(d4c3);
                    PdfPCell Cell_T1_0_4 = new PdfPCell(new Phrase(dp1c4));
                    Cell_T1_0_4.BorderWidth = 0.0f;
                    Cell_T1_0_4.BorderWidthLeft = 0.6f; Cell_T1_0_4.BorderWidthRight = 0.6f;
                    Cell_T1_0_4.MinimumHeight = 23; Cell_T1_0_4.Colspan = 5;
                    Cell_T1_0_4.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_4.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_4);

                    Chunk d5c1 = new Chunk("City ", Arial10N); Chunk d5c2 = new Chunk("(Ciudad): ", Arial10); Chunk d5c3 = new Chunk(dt1.Rows[0].Field<string>("DirectionSupp").ToUpper(), Arial10);
                    Phrase dp1c5 = new Phrase(); dp1c5.Add(d5c1); dp1c5.Add(d5c2); dp1c5.Add(d5c3);
                    PdfPCell Cell_T1_0_5 = new PdfPCell(new Phrase(dp1c5));
                    Cell_T1_0_5.BorderWidth = 0.0f;
                    Cell_T1_0_5.BorderWidthLeft = 0.6f; Cell_T1_0_5.BorderWidthRight = 0.6f;
                    Cell_T1_0_5.MinimumHeight = 23; Cell_T1_0_5.Colspan = 5;
                    Cell_T1_0_5.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_5.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_5);

                    Chunk d6c1 = new Chunk("City ", Arial10N); Chunk d6c2 = new Chunk("(Ciudad): ", Arial10); Chunk d6c3 = new Chunk(dt1.Rows[0].Field<string>("DirectionComp").ToUpper(), Arial10);
                    Phrase dp1c6 = new Phrase(); dp1c6.Add(d6c1); dp1c6.Add(d6c2); dp1c6.Add(d6c3);
                    PdfPCell Cell_T1_0_6 = new PdfPCell(new Phrase(dp1c6));
                    Cell_T1_0_6.BorderWidth = 0.0f;
                    Cell_T1_0_6.BorderWidthLeft = 0.6f; Cell_T1_0_6.BorderWidthRight = 0.6f;
                    Cell_T1_0_6.MinimumHeight = 23; Cell_T1_0_6.Colspan = 5;
                    Cell_T1_0_6.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_6.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_6);

                    Chunk d7c1 = new Chunk("Attention ", Arial10N); Chunk d7c2 = new Chunk("(Atención): ", Arial10); Chunk d7c3 = new Chunk(dt1.Rows[0].Field<string>("AttentionSupp").ToUpper(), Arial10);
                    Phrase dp1c7 = new Phrase(); dp1c7.Add(d7c1); dp1c7.Add(d7c2); dp1c7.Add(d7c3);
                    PdfPCell Cell_T1_0_7 = new PdfPCell(new Phrase(dp1c7));
                    Cell_T1_0_7.BorderWidth = 0.0f;
                    Cell_T1_0_7.BorderWidthLeft = 0.6f; Cell_T1_0_7.BorderWidthRight = 0.6f;
                    Cell_T1_0_7.MinimumHeight = 23; Cell_T1_0_7.Colspan = 5;
                    Cell_T1_0_7.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_7.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_7);

                    Chunk d8c1 = new Chunk("Attention ", Arial10N); Chunk d8c2 = new Chunk("(Atención): ", Arial10); Chunk d8c3 = new Chunk(dt1.Rows[0].Field<string>("AttentionComp").ToUpper(), Arial10);
                    Phrase dp1c8 = new Phrase(); dp1c8.Add(d8c1); dp1c8.Add(d8c2); dp1c8.Add(d8c3);
                    PdfPCell Cell_T1_0_8 = new PdfPCell(new Phrase(dp1c8));
                    Cell_T1_0_8.BorderWidth = 0.0f;
                    Cell_T1_0_8.BorderWidthLeft = 0.6f; Cell_T1_0_8.BorderWidthRight = 0.6f;
                    Cell_T1_0_8.MinimumHeight = 23; Cell_T1_0_8.Colspan = 5;
                    Cell_T1_0_8.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_8.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_8);

                    Chunk d9c1 = new Chunk("Phone & Fax ", Arial10N); Chunk d9c2 = new Chunk("(Tel y Fax): ", Arial10); Chunk d9c3 = new Chunk(dt1.Rows[0].Field<string>("Phone").ToUpper(), Arial10);
                    Phrase dp1c9 = new Phrase(); dp1c9.Add(d9c1); dp1c9.Add(d9c2); dp1c9.Add(d9c3);
                    PdfPCell Cell_T1_0_9 = new PdfPCell(new Phrase(dp1c9));
                    Cell_T1_0_9.BorderWidth = 0.0f;
                    Cell_T1_0_9.BorderWidthLeft = 0.6f; Cell_T1_0_9.BorderWidthRight = 0.6f;
                    Cell_T1_0_9.MinimumHeight = 23; Cell_T1_0_9.Colspan = 5;
                    Cell_T1_0_9.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_9.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_9);

                    Chunk d10c1 = new Chunk("Phone & Fax ", Arial10N); Chunk d10c2 = new Chunk("(Tel y Fax): ", Arial10); Chunk d10c3 = new Chunk(dt1.Rows[0].Field<string>("PhoneComp").ToUpper(), Arial10);
                    Phrase dp1c10 = new Phrase(); dp1c10.Add(d10c1); dp1c10.Add(d10c2); dp1c10.Add(d10c3);
                    PdfPCell Cell_T1_0_10 = new PdfPCell(new Phrase(dp1c10));
                    Cell_T1_0_10.BorderWidth = 0.0f;
                    Cell_T1_0_10.BorderWidthLeft = 0.6f; Cell_T1_0_10.BorderWidthRight = 0.6f;
                    Cell_T1_0_10.MinimumHeight = 23; Cell_T1_0_10.Colspan = 5;
                    Cell_T1_0_10.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_10.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_10);

                    //Descripcion de servicios/productos
                    //Encabezados 
                    PdfPCell Cell_T1_2_0 = new PdfPCell(new Phrase("Description of Service\r\nDescipciones y Especificaciones del Servicio)\r\n", Arial10N));
                    Cell_T1_2_0.BorderWidth = 0.0f; Cell_T1_2_0.BorderWidthTop = 0.5f;
                    Cell_T1_2_0.BorderWidthLeft = 0.6f; Cell_T1_2_0.BorderWidthRight = 0.6f;
                    Cell_T1_2_0.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_2_0.MinimumHeight = 25; Cell_T1_2_0.Colspan = 5;
                    Cell_T1_2_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_2_0);

                    PdfPCell Cell_T1_2_1 = new PdfPCell(new Phrase("Quantity\r\n(Cantidad)\r\n", Arial10N));
                    Cell_T1_2_1.BorderWidth = 0.0f; Cell_T1_2_1.BorderWidthTop = 0.5f;
                    Cell_T1_2_1.BorderWidthLeft = 0.6f; Cell_T1_2_1.BorderWidthRight = 0.6f;
                    Cell_T1_2_1.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_2_1.MinimumHeight = 25; Cell_T1_2_1.Colspan = 2;
                    Cell_T1_2_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_2_1);

                    PdfPCell Cell_T1_2_2 = new PdfPCell(new Phrase("Price\r\n(Precio)\r\n", Arial10N));
                    Cell_T1_2_2.BorderWidth = 0.0f; Cell_T1_2_2.BorderWidthTop = 0.5f;
                    Cell_T1_2_2.BorderWidthLeft = 0.6f; Cell_T1_2_2.BorderWidthRight = 0.6f;
                    Cell_T1_2_2.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_2_2.MinimumHeight = 25; Cell_T1_2_2.Colspan = 1;
                    Cell_T1_2_2.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_2_2);

                    PdfPCell Cell_T1_2_3 = new PdfPCell(new Phrase("Total\r\n(Total)\r\n", Arial10N));
                    Cell_T1_2_3.BorderWidth = 0.0f; Cell_T1_2_3.BorderWidthTop = 0.5f;
                    Cell_T1_2_3.BorderWidthLeft = 0.6f; Cell_T1_2_3.BorderWidthRight = 0.6f;
                    Cell_T1_2_3.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_2_3.MinimumHeight = 25; Cell_T1_2_3.Colspan = 2;
                    Cell_T1_2_3.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_2_3);


                    PdfPCell Cell_T1_3_0 = new PdfPCell(new Phrase("", Arial10));
                    Cell_T1_3_0.BorderWidth = 0.0f; Cell_T1_3_0.BorderWidthTop = 0.5f;
                    Cell_T1_3_0.BorderWidthLeft = 0.6f; Cell_T1_3_0.BorderWidthRight = 0.6f;
                    Cell_T1_3_0.MinimumHeight = 3; Cell_T1_3_0.Colspan = 5;
                    Cell_T1_3_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_3_0);
                    PdfPCell Cell_T1_3_1 = new PdfPCell(new Phrase("", Arial10));
                    Cell_T1_3_1.BorderWidth = 0.0f; Cell_T1_3_1.BorderWidthTop = 0.5f;
                    Cell_T1_3_1.BorderWidthLeft = 0.6f; Cell_T1_3_1.BorderWidthRight = 0.6f;
                    Cell_T1_3_1.MinimumHeight = 3; Cell_T1_3_1.Colspan = 2;
                    Cell_T1_3_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_3_1);
                    PdfPCell Cell_T1_3_2 = new PdfPCell(new Phrase("", Arial10));
                    Cell_T1_3_2.BorderWidth = 0.0f; Cell_T1_3_2.BorderWidthTop = 0.5f;
                    Cell_T1_3_2.BorderWidthLeft = 0.6f; Cell_T1_3_2.BorderWidthRight = 0.6f;
                    Cell_T1_3_2.MinimumHeight = 3; Cell_T1_3_2.Colspan = 1;
                    Cell_T1_3_2.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_3_2);
                    TBP2.AddCell(Cell_T1_3_1);

                    //Crearta dinamica de descripcion y servicio
                    string[] datah1 = { "DescriptionOS", "QuantityOS", "UnitPrice", "TotalPrice" };
                    Cell_T1_3_0.MinimumHeight = 12; Cell_T1_3_1.MinimumHeight = 12; Cell_T1_3_2.MinimumHeight = 12;
                    Cell_T1_3_0.BorderWidthTop = 0.0f;
                    Cell_T1_3_1.BorderWidthTop = 0.0f;
                    Cell_T1_3_2.BorderWidthTop = 0.0f;
                    foreach (DataRow dr in dt2.Rows)
                    {
                        foreach (string col in datah1)
                        {
                            string val = dr[col].ToString();
                            double numVal = 0;
                            string colVal = "";
                            Phrase _phrase;

                            if (col == "DescriptionOS")
                            {
                                colVal = val.ToString();
                            }
                            else if (col == "QuantityOS")
                            {
                                if (string.IsNullOrEmpty(val)) { colVal = val.ToString(); } else { numVal = double.Parse(val); colVal = numVal.ToString("N2"); }
                            }
                            else if (col == "UnitPrice")
                            {
                                if (string.IsNullOrEmpty(val)) { colVal = val.ToString(); } else { numVal = double.Parse(val); colVal = numVal.ToString("C2"); }
                            }
                            else if (col == "TotalPrice")
                            {
                                if (string.IsNullOrEmpty(val)) { colVal = val.ToString(); } else { numVal = double.Parse(val); colVal = numVal.ToString("C2") + " " + moneda; }
                            }
                            _phrase = new Phrase(colVal, Arial10);
                            PdfPCell ValCell = new PdfPCell(_phrase);
                            ValCell.BorderWidth = 0; ValCell.MinimumHeight = 15;
                            ValCell.BorderWidthLeft = 0.6f; ValCell.BorderWidthRight = 0.6f;
                            if (col == "DescriptionOS")
                            {
                                ValCell.HorizontalAlignment = Element.ALIGN_LEFT;
                                ValCell.Colspan = 5;
                            }
                            else if (col == "QuantityOS")
                            {
                                ValCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                ValCell.Colspan = 2; 
                            }
                            else if (col == "UnitPrice")
                            {
                                ValCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                ValCell.Colspan = 1;
                            }
                            else if (col == "TotalPrice")
                            {
                                ValCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                ValCell.Colspan = 2;
                            }
                            TBP2.AddCell(ValCell);
                        }
                        TBP2.AddCell(Cell_T1_3_0);
                        TBP2.AddCell(Cell_T1_3_1);
                        TBP2.AddCell(Cell_T1_3_2);
                        TBP2.AddCell(Cell_T1_3_1);
                    }

                    PdfPCell Cell_T1_3_3 = new PdfPCell(new Phrase("", Arial10));
                    Cell_T1_3_3.BorderWidth = 0.0f; Cell_T1_3_3.BorderWidthTop = 0.8f;
                    Cell_T1_3_3.MinimumHeight = 7; Cell_T1_3_3.Colspan =10;
                    Cell_T1_3_3.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_3_3);

                    //Crear Tercera parte de la Tabla
                    //Subdividir las tablas en 3
                    PdfPTable TBM1 = new PdfPTable(1);
                    TBM1.WidthPercentage = 100;
                    TBM1.SetWidths(new float[] { 1.0f});
                    TBM1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM1.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    PdfPTable TBM2 = new PdfPTable(5);
                    TBM2.WidthPercentage = 100;
                    TBM2.SetWidths(new float[] { 0.6f, 0.3f, 2.6f, 0.3f, 1.2f });
                    TBM2.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM2.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;


                    PdfPTable TBM3 = new PdfPTable(2);
                    TBM3.WidthPercentage = 100;
                    TBM3.SetWidths(new float[] { 1.15f, 1.85f });
                    TBM3.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM3.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    //Agregar primera subtabla 1/3
                    Chunk S1c1 = new Chunk("Cost or expense assigned to\r\n ", Arial10N); Chunk S1c2 = new Chunk("(Costo o gasto asignado a): ", Arial10);
                    Phrase dps1c1 = new Phrase(); dps1c1.Add(S1c1); dps1c1.Add(S1c2);

                    PdfPCell CellS1_0_0 = new PdfPCell(new Phrase(dps1c1));
                    CellS1_0_0.BorderWidth = 0.5f; 
                    CellS1_0_0.MinimumHeight = 25; CellS1_0_0.Colspan = 1;
                    CellS1_0_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM1.AddCell(CellS1_0_0);
                    PdfPCell CellS1_0_1 = new PdfPCell(new Phrase("", Arial10));
                    CellS1_0_1.BorderWidth = 0.0f; CellS1_0_1.Colspan = 1;
                    CellS1_0_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM1.AddCell(CellS1_0_1);
                    //Agregar Subtabla a un celda para determinar rangos y luego agregarla a la tabla principal
                    PdfPCell CellSub1 = new PdfPCell(TBM1);
                    CellSub1.Colspan = 3; CellSub1.BorderWidth = 0.0f;
                    CellSub1.PaddingRight = 10;
                    TBP2.AddCell(CellSub1);

                    //Segunda Subtabla
                    PdfPCell CellS2_0_0 = new PdfPCell(new Phrase("",Arial10));
                    CellS2_0_0.BorderWidth = 0.0f; CellS2_0_0.Colspan = 4;
                    CellS2_0_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM2.AddCell(CellS2_0_0);
                    PdfPCell CellS2_0_1 = new PdfPCell(new Phrase("%", Arial10));
                    CellS2_0_1.BorderWidth = 0.0f; CellS2_0_1.Colspan = 1;
                    CellS2_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM2.AddCell(CellS2_0_1);

                    //Datos de asigned
                    int rowcount = dt3.Rows.Count;
                    if (rowcount < 5)
                    {
                        int blanks = 5 - rowcount;

                        for (int i = 1; i <= blanks; i++)
                        {
                            DataRow row = dt3.NewRow();
                            row["Asigned"] = " ";
                            dt3.Rows.Add(row);
                        }
                    }
                    foreach (DataRow dr in dt3.Rows)
                    {
                        //MessageBox.Show(dt3.Rows.Count.ToString());
                        string val = dr["Asigned"].ToString();
                        Phrase _phrase;
                        PdfPCell CellBorder1 = new PdfPCell(new Phrase("", Arial10));
                        CellBorder1.BorderWidth = 0.5f; CellBorder1.Colspan = 1;
                        CellBorder1.Padding = 0;
                        CellBorder1.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell CellBlank1 = new PdfPCell(new Phrase("", Arial10));
                        CellBlank1.BorderWidth = 0.0f; CellBlank1.Colspan = 1;
                        CellBlank1.Padding = 0;
                        CellBlank1.HorizontalAlignment = Element.ALIGN_CENTER;

                        PdfPCell CellBlank5 = new PdfPCell(new Phrase("", Arial10));
                        CellBlank5.BorderWidth = 0.0f; CellBlank5.Colspan = 5;
                        CellBlank5.MinimumHeight = 10;
                        CellBlank5.Padding = 0;
                        CellBlank5.HorizontalAlignment = Element.ALIGN_CENTER;
                        _phrase = new Phrase(val, Arial10N);
                        PdfPCell ValCell = new PdfPCell(_phrase);
                        ValCell.BorderWidth = 0.5f; ValCell.Padding = 0;
                        ValCell.Colspan = 1; ValCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        ValCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        TBM2.AddCell(CellBorder1);
                        TBM2.AddCell(CellBlank1);
                        TBM2.AddCell(ValCell);
                        TBM2.AddCell(CellBlank1);
                        TBM2.AddCell(CellBorder1);
                        TBM2.AddCell(CellBlank5);
                    }
                    //Agregar Subtabla a un celda para determinar rangos y luego agregarla a la tabla principal
                    PdfPCell CellSub2 = new PdfPCell(TBM2);
                    CellSub2.Colspan = 4; CellSub2.BorderWidth = 0.0f;
                    TBP2.AddCell(CellSub2);

                    //UltimaParte
                    PdfPCell CellS3_0_0 = new PdfPCell(new Phrase("Subtotal\r\n", Arial10));
                    CellS3_0_0.BorderWidth = 0.0f; CellS3_0_0.Colspan = 1;
                    CellS3_0_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM3.AddCell(CellS3_0_0);
                    PdfPCell CellS3_0_1 = new PdfPCell(new Phrase("  $" + subtotal, Arial10));
                    CellS3_0_1.BorderWidth = 0.0f; CellS3_0_1.Colspan = 1;
                    CellS3_0_1.BorderWidthTop = 0.5f; CellS3_0_1.BorderWidthLeft = 0.5f;
                    CellS3_0_1.BorderWidthRight = 0.5f;
                    CellS3_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM3.AddCell(CellS3_0_1);

                    PdfPCell CellS3_0_0_1 = new PdfPCell(new Phrase("Tax / IVA", Arial10));
                    CellS3_0_0_1.BorderWidth = 0.0f; CellS3_0_0_1.Colspan = 1;
                    CellS3_0_0_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM3.AddCell(CellS3_0_0_1);
                    PdfPCell CellS3_0_1_1 = new PdfPCell(new Phrase("  $" + iva, Arial10));
                    CellS3_0_1_1.BorderWidth = 0.0f; CellS3_0_1_1.Colspan = 1;
                    CellS3_0_1_1.BorderWidthLeft = 0.5f;
                    CellS3_0_1_1.BorderWidthRight = 0.5f; CellS3_0_1_1.MinimumHeight = 18;
                    CellS3_0_1_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM3.AddCell(CellS3_0_1_1);

                    PdfPCell CellS3_2_0 = new PdfPCell(new Phrase("Total", Arial10));
                    CellS3_2_0.BorderWidth = 0.0f; CellS3_2_0.Colspan = 1;
                    CellS3_2_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM3.AddCell(CellS3_2_0);
                    PdfPCell CellS3_2_1 = new PdfPCell(new Phrase("  $" + totalsub, Arial10));
                    CellS3_2_1.BorderWidth = 0.0f; CellS3_2_1.Colspan = 1; CellS3_2_1.BorderWidthTop = 0.5f;
                    CellS3_2_1.BorderWidthBottom = 0.5f; CellS3_2_1.BorderWidthLeft = 0.5f;
                    CellS3_2_1.BorderWidthRight = 0.5f; CellS3_2_1.MinimumHeight = 20;
                    CellS3_2_1.HorizontalAlignment = Element.ALIGN_LEFT; CellS3_2_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                    TBM3.AddCell(CellS3_2_1);

                    PdfPCell CellS3_3_0 = new PdfPCell(new Phrase("-10% ISR", Arial10));
                    CellS3_3_0.BorderWidth = 0.0f; CellS3_3_0.Colspan = 1;
                    CellS3_3_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    CellS3_3_0.MinimumHeight = 15;
                    TBM3.AddCell(CellS3_3_0);
                    PdfPCell CellS3_3_1 = new PdfPCell(new Phrase(string.IsNullOrEmpty(r_isr)? "": "  $"+r_isr, Arial10));
                    CellS3_3_1.BorderWidth = 0.0f; CellS3_3_1.Colspan = 1;
                    CellS3_3_1.BorderWidthTop = 0.5f; CellS3_3_1.BorderWidthLeft = 0.5f;
                    CellS3_3_1.BorderWidthRight = 0.5f; CellS3_3_1.MinimumHeight = 10;
                    CellS3_3_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM3.AddCell(CellS3_3_1);

                    PdfPCell CellS3_4_0 = new PdfPCell(new Phrase("- 2/3 IVA\r\n", Arial10));
                    CellS3_4_0.BorderWidth = 0.0f; CellS3_4_0.Colspan = 1;
                    CellS3_4_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    CellS3_4_0.MinimumHeight = 15;
                    TBM3.AddCell(CellS3_4_0);
                    PdfPCell CellS3_4_1 = new PdfPCell(new Phrase(string.IsNullOrEmpty(r_iva) ? "" : "  $" + r_iva, Arial10));
                    CellS3_4_1.BorderWidth = 0.0f; CellS3_4_1.Colspan = 1;
                    CellS3_4_1.BorderWidthLeft = 0.5f;
                    CellS3_4_1.BorderWidthRight = 0.5f; CellS3_4_1.MinimumHeight = 10;
                    CellS3_4_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM3.AddCell(CellS3_4_1);


                    PdfPCell CellS3_5_0 = new PdfPCell(new Phrase("Total", Arial10));
                    CellS3_5_0.BorderWidth = 0.0f; CellS3_5_0.Colspan = 1;
                    CellS3_5_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM3.AddCell(CellS3_5_0);
                    PdfPCell CellS3_5_1 = new PdfPCell(new Phrase("  $" + total, Arial10));
                    CellS3_5_1.BorderWidth = 0.5f; CellS3_5_1.Colspan = 1;
                    CellS3_5_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    CellS3_5_1.MinimumHeight = 20;
                    TBM3.AddCell(CellS3_5_1);
                    PdfPCell CellS3_5_2 = new PdfPCell(new Phrase("", Arial10));
                    CellS3_5_2.BorderWidth = 0.0f; CellS3_5_2.Colspan = 2;
                    CellS3_5_2.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM3.AddCell(CellS3_5_2);

                    //Agregar Subtabla a un celda para determinar rangos y luego agregarla a la tabla principal
                    PdfPCell CellSub3 = new PdfPCell(TBM3);
                    CellSub3.Colspan = 3; CellSub3.BorderWidth = 0.0f;
                    TBP2.AddCell(CellSub3);
                    //Fin segunda parte
                    HCDoc.Add(TBP2);

                    //Cuarta parte Tabla de firmas
                    PdfPTable TBP4 = new PdfPTable(8);
                    TBP4.WidthPercentage = 100;
                    TBP4.SetWidths(new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f });
                    TBP4.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //Encabezados 
                    PdfPCell Cell_T4_0_0 = new PdfPCell(new Phrase("Payment Terms\r\n(Términos de pago):\r\n", Arial10N));
                    Cell_T4_0_0.BorderWidth = 0.0f; Cell_T4_0_0.BorderWidthTop = 0.5f;
                    Cell_T4_0_0.BorderWidthLeft = 0.6f; Cell_T4_0_0.BorderWidthRight = 0.6f;
                    Cell_T4_0_0.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_0_0.MinimumHeight = 25; Cell_T4_0_0.Colspan = 4;
                    Cell_T4_0_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_0_0);

                    PdfPCell Cell_T4_0_1 = new PdfPCell(new Phrase("Reception Remarks\r\n(Comentarios de Recepción del Servicio):\r\n", Arial10N));
                    Cell_T4_0_1.BorderWidth = 0.0f; Cell_T4_0_1.BorderWidthTop = 0.5f;
                    Cell_T4_0_1.BorderWidthLeft = 0.6f; Cell_T4_0_1.BorderWidthRight = 0.6f;
                    Cell_T4_0_1.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_0_1.MinimumHeight = 25; Cell_T4_0_1.Colspan = 4;
                    Cell_T4_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_0_1);
                    //Datos de forma de pago y comentarios
                    PdfPCell Cell_T4_1_0 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("PayTerm").ToString(), Arial10));
                    Cell_T4_1_0.BorderWidth = 0.0f; Cell_T4_1_0.BorderWidthTop = 0.5f;
                    Cell_T4_1_0.BorderWidthLeft = 0.6f; Cell_T4_1_0.BorderWidthRight = 0.6f;
                    Cell_T4_1_0.MinimumHeight = 56; Cell_T4_1_0.Colspan = 4;
                    Cell_T4_1_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_1_0.VerticalAlignment = Element.ALIGN_MIDDLE;
                    TBP4.AddCell(Cell_T4_1_0);

                    PdfPCell Cell_T4_1_1 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("Remarks").ToString(), Arial10));
                    Cell_T4_1_1.BorderWidth = 0.0f; Cell_T4_1_1.BorderWidthTop = 0.5f;
                    Cell_T4_1_1.BorderWidthLeft = 0.6f; Cell_T4_1_1.BorderWidthRight = 0.6f;
                    Cell_T4_1_1.MinimumHeight = 56; Cell_T4_1_1.Colspan = 4;
                    Cell_T4_1_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_1_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                    TBP4.AddCell(Cell_T4_1_1);

                    //Encabezados 
                    PdfPCell Cell_T4_2_0 = new PdfPCell(new Phrase("Requested by\r\n(Servicio solicitado por):\r\n", Arial10N));
                    Cell_T4_2_0.BorderWidth = 0.0f; Cell_T4_2_0.BorderWidthTop = 0.5f;
                    Cell_T4_2_0.BorderWidthLeft = 0.6f; Cell_T4_2_0.BorderWidthRight = 0.6f;
                    Cell_T4_2_0.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_2_0.MinimumHeight = 25; Cell_T4_2_0.Colspan = 2;
                    Cell_T4_2_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_2_0);

                    PdfPCell Cell_T4_2_1 = new PdfPCell(new Phrase("Authorized by\r\n(Autorizado por):\r\n", Arial10N));
                    Cell_T4_2_1.BorderWidth = 0.0f; Cell_T4_2_1.BorderWidthTop = 0.5f;
                    Cell_T4_2_1.BorderWidthLeft = 0.6f; Cell_T4_2_1.BorderWidthRight = 0.6f;
                    Cell_T4_2_1.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_2_1.MinimumHeight = 25; Cell_T4_2_1.Colspan = 2;
                    Cell_T4_2_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_2_1);

                    PdfPCell Cell_T4_2_2 = new PdfPCell(new Phrase("Received by\r\n(Servicio recibido por):\r\n", Arial10N));
                    Cell_T4_2_2.BorderWidth = 0.0f; Cell_T4_2_2.BorderWidthTop = 0.5f;
                    Cell_T4_2_2.BorderWidthLeft = 0.6f; Cell_T4_2_2.BorderWidthRight = 0.6f;
                    Cell_T4_2_2.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_2_2.MinimumHeight = 25; Cell_T4_2_2.Colspan = 2;
                    Cell_T4_2_2.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_2_2);

                    PdfPCell Cell_T4_2_3 = new PdfPCell(new Phrase("Payment approved by\r\n(Vo. Bo. Pago Final por):\r\n", Arial10N));
                    Cell_T4_2_3.BorderWidth = 0.0f; Cell_T4_2_3.BorderWidthTop = 0.5f;
                    Cell_T4_2_3.BorderWidthLeft = 0.6f; Cell_T4_2_3.BorderWidthRight = 0.6f;
                    Cell_T4_2_3.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_2_3.MinimumHeight = 25; Cell_T4_2_3.Colspan = 2;
                    Cell_T4_2_3.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_2_3);

                    //Datos de firma
                    PdfPCell Cell_T4_3_0 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("RequestBy").ToString(), Arial10));
                    Cell_T4_3_0.BorderWidth = 0.0f; Cell_T4_3_0.BorderWidthTop = 0.5f;
                    Cell_T4_3_0.BorderWidthLeft = 0.6f; Cell_T4_3_0.BorderWidthRight = 0.6f;
                    Cell_T4_3_0.MinimumHeight = 32; Cell_T4_3_0.Colspan = 2;
                    Cell_T4_3_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_3_0.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP4.AddCell(Cell_T4_3_0);

                    PdfPCell Cell_T4_3_1 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("AuthorizedBy").ToString(), Arial10));
                    Cell_T4_3_1.BorderWidth = 0.0f; Cell_T4_3_1.BorderWidthTop = 0.5f;
                    Cell_T4_3_1.BorderWidthLeft = 0.6f; Cell_T4_3_1.BorderWidthRight = 0.6f;
                    Cell_T4_3_1.MinimumHeight = 32; Cell_T4_3_1.Colspan = 2;
                    Cell_T4_3_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_3_1.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP4.AddCell(Cell_T4_3_1);

                    PdfPCell Cell_T4_3_2 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("ReceivedBy").ToString(), Arial10));
                    Cell_T4_3_2.BorderWidth = 0.0f; Cell_T4_3_2.BorderWidthTop = 0.5f;
                    Cell_T4_3_2.BorderWidthLeft = 0.6f; Cell_T4_3_2.BorderWidthRight = 0.6f;
                    Cell_T4_3_2.MinimumHeight = 32; Cell_T4_3_2.Colspan = 2;
                    Cell_T4_3_2.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_3_2.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP4.AddCell(Cell_T4_3_2);

                    PdfPCell Cell_T4_3_3 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("ApprovedBy").ToString(), Arial10));
                    Cell_T4_3_3.BorderWidth = 0.0f; Cell_T4_3_3.BorderWidthTop = 0.5f;
                    Cell_T4_3_3.BorderWidthLeft = 0.6f; Cell_T4_3_3.BorderWidthRight = 0.6f;
                    Cell_T4_3_3.MinimumHeight = 32; Cell_T4_3_3.Colspan = 2;
                    Cell_T4_3_3.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_3_3.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP4.AddCell(Cell_T4_3_3);
                    //Encabezado
                    PdfPCell Cell_T4_4_0 = new PdfPCell(new Phrase("Name, Signature and Date\r\n(Nombre, firma y Fecha):\r\n", Arial10N));
                    Cell_T4_4_0.BorderWidth = 0.0f; Cell_T4_4_0.BorderWidthTop = 0.5f;
                    Cell_T4_4_0.BorderWidthLeft = 0.6f; Cell_T4_4_0.BorderWidthRight = 0.6f;
                    Cell_T4_4_0.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_4_0.MinimumHeight = 25; Cell_T4_4_0.Colspan = 2;
                    Cell_T4_4_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_4_0);
                    TBP4.AddCell(Cell_T4_4_0);
                    TBP4.AddCell(Cell_T4_4_0);
                    TBP4.AddCell(Cell_T4_4_0);

                    PdfPCell Cell_T4_4_4 = new PdfPCell(new Phrase("", Arial10N));
                    Cell_T4_4_4.BorderWidth = 0.0f; Cell_T4_4_4.BorderWidthTop = 0.5f;
                    Cell_T4_4_4.MinimumHeight = 5; Cell_T4_4_4.Colspan = 8;
                    Cell_T4_4_4.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_4_4);
                    //Agregar parte 4
                    HCDoc.Add(TBP4);

                    //Crear Tabla de terminos
                    PdfPTable TBP5 = new PdfPTable(13);
                    TBP5.WidthPercentage = 100;
                    TBP5.SetWidths(new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f });
                    TBP5.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    //Titulos
                    PdfPCell Cell_T5_0_0 = new PdfPCell(new Phrase("Terms of Service Order:", Arial8N));
                    Cell_T5_0_0.BorderWidth = 0.0f; Cell_T5_0_0.Colspan = 6;
                    Cell_T5_0_0.MinimumHeight = 1; Cell_T5_0_0.Padding = 0;
                    Cell_T5_0_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_0_0);

                    PdfPCell Cell_T5_0_1 = new PdfPCell(new Phrase("Condiciones de la Orden de Servicio:", Arial8N));
                    Cell_T5_0_1.BorderWidth = 0.0f; Cell_T5_0_1.Colspan = 7;
                    Cell_T5_0_1.MinimumHeight = 1; Cell_T5_0_1.Padding = 0;
                    Cell_T5_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_0_1);

                    PdfPCell Cell_T5_1_0 = new PdfPCell(new Phrase("1.- The Service Order Number should appear on the invoice.", Arial8));
                    Cell_T5_1_0.BorderWidth = 0.0f; Cell_T5_1_0.Colspan = 6;
                    Cell_T5_1_0.MinimumHeight = 1; Cell_T5_1_0.Padding = 0;
                    Cell_T5_1_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_1_0);

                    PdfPCell Cell_T5_1_1 = new PdfPCell(new Phrase("El número de la orden de servicio debe aparecer en la factura correspondiente.", Arial8));
                    Cell_T5_1_1.BorderWidth = 0.0f; Cell_T5_1_1.Colspan = 7;
                    Cell_T5_1_1.MinimumHeight = 1; Cell_T5_1_1.Padding = 0;
                    Cell_T5_1_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_1_1);

                    PdfPCell Cell_T5_2_0 = new PdfPCell(new Phrase("2.- The Original Servicer Order Should be attached to the invoice.", Arial8));
                    Cell_T5_2_0.BorderWidth = 0.0f; Cell_T5_2_0.Colspan = 6;
                    Cell_T5_2_0.MinimumHeight = 1; Cell_T5_2_0.Padding = 0;
                    Cell_T5_2_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_2_0);

                    PdfPCell Cell_T5_2_1 = new PdfPCell(new Phrase("El original de esta Orden de Servicio debe adjuntarse en la factura.", Arial8));
                    Cell_T5_2_1.BorderWidth = 0.0f; Cell_T5_2_1.Colspan = 7;
                    Cell_T5_2_1.MinimumHeight = 1; Cell_T5_2_1.Padding = 0;
                    Cell_T5_2_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_2_1);

                    PdfPCell Cell_T5_3_0 = new PdfPCell(new Phrase("3.-The Service Order is valid only with the authorized signatures.", Arial8));
                    Cell_T5_3_0.BorderWidth = 0.0f; Cell_T5_3_0.Colspan = 6;
                    Cell_T5_3_0.MinimumHeight = 1; Cell_T5_3_0.Padding = 0;
                    Cell_T5_3_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_3_0);

                    PdfPCell Cell_T5_3_1 = new PdfPCell(new Phrase("Esta Orden de Servicio solamente será valida si cuenta con las firmas autorizadas correspondientes", Arial8));
                    Cell_T5_3_1.BorderWidth = 0.0f; Cell_T5_3_1.Colspan = 7;
                    Cell_T5_3_1.MinimumHeight = 1; Cell_T5_3_1.Padding = 0;
                    Cell_T5_3_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_3_1);

                    HCDoc.Add(TBP5);

                    //Cerrar documento
                    HCDoc.Close();
                    writer.Close();
                }
            }
        }

        public static void GenerateMontyOS(string pathFile, DataTable dt1, DataTable dt2, DataTable dt3, string subtotal, string iva, string total, string subtotalUSD, string ivaUSD, string totalUSD, string compid, string r_isr, string r_iva, string r_isrUSD, string r_ivaUSD, string moneda)
        {
            bool valida = false;
            string TitleHead1 = string.Empty;
            string Subtitle1 = string.Empty;
            string Info1 = string.Empty;
            string Info2 = string.Empty;
            string Info3 = string.Empty;
            string Info4 = string.Empty;
            string regimen = string.Empty;
            if (compid == "3")
            {

                TitleHead1 = "Cielo Manufacturing S.A. de C.V.";
                Subtitle1 = "Service Order (Orden de Servicio)";
                Info1 = "Col. Aviación, Tizimin, Yucatán";
                Info2 = "C.P.97702";
                Info3 = "R.F.C: CMA160227667";
                Info4 = "Calle 51 No 701 sin cruzamientos";
            }
            else 
            {
                TitleHead1 = "Monty Industries, S.A. de C.V.";
                Subtitle1 = "Service Order (Orden de Servicio)";
                Info1 = "Calle 27 No. 400 x 50 y 52";
                Info2 = "Parque Industrial, Motul Yucatán, México";
                Info3 = "CP.97430";
                Info4 = "RFC: MIN-950110-1Y8";
                regimen = "Régimen Fiscal: General de la ley";
            }
            if (!string.IsNullOrEmpty(r_isr) | !string.IsNullOrEmpty(r_iva))
            {
                valida = true;
            }
            string Fullpath = pathFile + ".pdf";
            using (FileStream HeadCount = new FileStream(Fullpath, FileMode.Create))
            {
                using (Document HCDoc = new Document(PageSize.LETTER, 25.0f, 25.0f, 15.0f, 15.0f))
                {
                    PdfWriter writer = PdfWriter.GetInstance(HCDoc, HeadCount);
                    HCDoc.Open();
                    //Registrar fuentes de formato
                    string arialB = "Arial Bold", arialC = "Arial Cursive", arialCB = "Arial Cursive Bold", arial = "Arial";
                    string temp1 = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory)) + "\\Fuentes";
                    string arialBPath = Path.Combine(temp1, "arialbd.ttf");
                    string arialPath = Path.Combine(temp1, "arial.ttf");
                    FontFactory.Register(arialPath, arial);
                    FontFactory.Register(arialBPath, arialB);
                    //Crear fuentes
                    iTextSharp.text.Font Arial8 = FontFactory.GetFont(arial, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial8N = FontFactory.GetFont(arialB, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial9 = FontFactory.GetFont(arial, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial9N = FontFactory.GetFont(arialB, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial10 = FontFactory.GetFont(arial, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial10N = FontFactory.GetFont(arialB, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial10NR = FontFactory.GetFont(arialB, 10, iTextSharp.text.Font.NORMAL, BaseColor.RED);
                    iTextSharp.text.Font Arial12NS = FontFactory.GetFont(arialB, 12, iTextSharp.text.Font.UNDERLINE, BaseColor.BLACK);
                    iTextSharp.text.Font Arial16N = FontFactory.GetFont(arialB, 16, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    //Columnas con espacios en blanco
                    PdfPCell space1 = new PdfPCell(); //1 Column Title blank
                    space1.BorderWidth = 0.0f;
                    space1.Colspan = 1;
                    PdfPCell space2 = new PdfPCell(); //2 Column Title blank
                    space2.BorderWidth = 0.0f;
                    space2.Colspan = 2;
                    PdfPCell space3 = new PdfPCell(); //3 Column Title blank
                    space3.BorderWidth = 0.0f;
                    space3.Colspan = 3;
                    PdfPCell space4 = new PdfPCell(); //4 Column Title blank
                    space4.BorderWidth = 0.0f;
                    space4.Colspan = 4;
                    PdfPCell space5 = new PdfPCell(); //5 Column Title blank
                    space5.BorderWidth = 0.0f;
                    space5.Colspan = 5;
                    PdfPCell space12 = new PdfPCell(); //12 Column Title blank
                    space12.BorderWidth = 0.0f;
                    space12.MinimumHeight = 5;
                    space12.Colspan = 12;

                    //Celda de titulos
                    PdfPTable TBP1 = new PdfPTable(12);
                    TBP1.WidthPercentage = 100;
                    TBP1.SetWidths(new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.5f, 1.0f, 1.0f, 0.5f });
                    TBP1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP1.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //Titulo del documento

                    PdfPCell Cell_0_0 = new PdfPCell(new Phrase(TitleHead1, Arial16N));
                    Cell_0_0.BorderWidth = 0.0f;
                    Cell_0_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_0_0.Colspan = 6;
                    TBP1.AddCell(Cell_0_0);

                    //Subtitulo derecha
                    PdfPCell Cell_0_1 = new PdfPCell(new Phrase(Subtitle1, Arial12NS));
                    Cell_0_1.BorderWidth = 0.0f;
                    Cell_0_1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    Cell_0_1.Colspan = 6;
                    TBP1.AddCell(Cell_0_1);

                    //Apartado de informacion Compañia lado izquierda (L) e informacion de Orden Servicio Derecha (R)
                    //RFC Compañia (L)
                    PdfPCell Cell_4_0 = new PdfPCell(new Phrase(Info4, Arial10));
                    Cell_4_0.BorderWidth = 0.0f;
                    Cell_4_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_4_0.Colspan = 7;
                    TBP1.AddCell(Cell_4_0);

                    //Folio Orden servicio (R)
                    Chunk Info1p1 = new Chunk("FOLIO    ", Arial10); Chunk Info1p2 = new Chunk(dt1.Rows[0].Field<string>("FolioOS"), Arial10NR);
                    Phrase p1 = new Phrase(); p1.Add(Info1p1); p1.Add(Info1p2);
                    PdfPCell Cell_1_1 = new PdfPCell(new Phrase(p1));
                    Cell_1_1.BorderWidth = 0.0f;
                    Cell_1_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_1_1.Colspan = 5;
                    TBP1.AddCell(Cell_1_1);

                    //Direcion compañia (L)
                    PdfPCell Cell_1_0 = new PdfPCell(new Phrase(Info1, Arial10));
                    Cell_1_0.BorderWidth = 0.0f;
                    Cell_1_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_1_0.Colspan = 7;
                    TBP1.AddCell(Cell_1_0);


                    //Blanco
                    TBP1.AddCell(space5);

                    //Entidad compañia (L)
                    PdfPCell Cell_2_0 = new PdfPCell(new Phrase(Info2, Arial10));
                    Cell_2_0.BorderWidth = 0.0f;
                    Cell_2_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_2_0.Colspan = 7;
                    TBP1.AddCell(Cell_2_0);

                    //Fecha Creado Orden Servicio (R)
                    PdfPCell Cell_2_1 = new PdfPCell(new Phrase("Date (fecha): ", Arial10));
                    Cell_2_1.BorderWidth = 0.0f;
                    Cell_2_1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    Cell_2_1.Colspan = 2;
                    TBP1.AddCell(Cell_2_1);
                    PdfPCell Cell_2_2 = new PdfPCell(new Phrase(dt1.Rows[0].Field<DateTime>("DateOS").ToString("dd-MM-yyyy", new CultureInfo("es-ES")), Arial10));
                    Cell_2_2.BorderWidth = 0.0f;
                    Cell_2_2.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_2_2.Colspan = 3;
                    TBP1.AddCell(Cell_2_2);
                    
                    //CP compañia (L)
                    PdfPCell Cell_3_0 = new PdfPCell(new Phrase(Info3, Arial10));
                    Cell_3_0.BorderWidth = 0.0f;
                    Cell_3_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_3_0.Colspan = 7;
                    TBP1.AddCell(Cell_3_0);

                    //Budget Orden Servicio (R)
                    PdfPCell Cell_3_1 = new PdfPCell(new Phrase("Budget (presupuesto): ", Arial10));
                    Cell_3_1.BorderWidth = 0.0f;
                    Cell_3_1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    Cell_3_1.Colspan = 2;
                    TBP1.AddCell(Cell_3_1);
                    PdfPCell Cell_3_2 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("BudgetOS").ToString(), Arial10));
                    Cell_3_2.BorderWidth = 0.0f;
                    Cell_3_2.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_3_2.Colspan = 3;
                    TBP1.AddCell(Cell_3_2);
                    //Budget Orden Servicio (R)
                    PdfPCell Cell_4_1 = new PdfPCell(new Phrase(regimen, Arial10));
                    Cell_4_1.BorderWidth = 0.0f;
                    Cell_4_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_4_1.Colspan = 12;
                    TBP1.AddCell(Cell_4_1);
                    //Fin primera parte
                    HCDoc.Add(TBP1);

                    //TAbla de descripcion de la orden de servicio
                    PdfPTable TBP2 = new PdfPTable(10);
                    TBP2.WidthPercentage = 100;
                    TBP2.SetWidths(new float[] { 1.0f, 1.0f, 1.1f, 1.0f, 0.9f, 1.0f, 1.1f, 1.1f, 0.9f, 0.9f });
                    TBP2.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP2.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    //Encabezados 
                    PdfPCell Cell_T1_0 = new PdfPCell(new Phrase("Supplier information\r\n(Datos del Proveedor del Servicio)\r\n", Arial10N));
                    Cell_T1_0.BorderWidth = 0.0f; Cell_T1_0.BorderWidthTop = 0.5f;
                    Cell_T1_0.BorderWidthLeft = 0.6f; Cell_T1_0.BorderWidthRight = 0.6f;
                    Cell_T1_0.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_0.MinimumHeight = 23; Cell_T1_0.Colspan = 5;
                    Cell_T1_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_0);

                    PdfPCell Cell_T1_1 = new PdfPCell(new Phrase("Delivery or Service Place and Time\r\n(Lugar y Fecha de Entrega o Realización del Servicio)\r\n", Arial10N));
                    Cell_T1_1.BorderWidth = 0.0f; Cell_T1_1.BorderWidthTop = 0.5f;
                    Cell_T1_1.BorderWidthLeft = 0.6f; Cell_T1_1.BorderWidthRight = 0.6f;
                    Cell_T1_1.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_1.MinimumHeight = 23; Cell_T1_1.Colspan = 5;
                    Cell_T1_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_1);

                    //Informacion Proveedor y compañia
                    Chunk d1c1 = new Chunk("Supplier ", Arial10N); Chunk d1c2 = new Chunk("(Proveedor): ", Arial10); Chunk d1c3 = new Chunk(dt1.Rows[0].Field<string>("NameSupp").ToUpper(), Arial10);
                    Phrase dp1c1 = new Phrase(); dp1c1.Add(d1c1); dp1c1.Add(d1c2); dp1c1.Add(d1c3);
                    PdfPCell Cell_T1_0_1 = new PdfPCell(new Phrase(dp1c1));
                    Cell_T1_0_1.BorderWidth = 0.0f; Cell_T1_0_1.BorderWidthTop = 0.5f;
                    Cell_T1_0_1.BorderWidthLeft = 0.6f; Cell_T1_0_1.BorderWidthRight = 0.6f;
                    Cell_T1_0_1.MinimumHeight = 23; Cell_T1_0_1.Colspan = 5;
                    Cell_T1_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_1.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_1);

                    Chunk d2c1 = new Chunk("Receiver ", Arial10N); Chunk d2c2 = new Chunk("(Receptor): ", Arial10); Chunk d2c3 = new Chunk(dt1.Rows[0].Field<string>("NameComp").ToUpper(), Arial10);
                    Phrase dp1c2 = new Phrase(); dp1c2.Add(d2c1); dp1c2.Add(d2c2); dp1c2.Add(d2c3);
                    PdfPCell Cell_T1_0_2 = new PdfPCell(new Phrase(dp1c2));
                    Cell_T1_0_2.BorderWidth = 0.0f; Cell_T1_0_2.BorderWidthTop = 0.5f;
                    Cell_T1_0_2.BorderWidthLeft = 0.6f; Cell_T1_0_2.BorderWidthRight = 0.6f;
                    Cell_T1_0_2.MinimumHeight = 23; Cell_T1_0_2.Colspan = 5;
                    Cell_T1_0_2.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_2.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_2);

                    Chunk d3c1 = new Chunk("Address ", Arial10N); Chunk d3c2 = new Chunk("(Direccion): ", Arial10); Chunk d3c3 = new Chunk(dt1.Rows[0].Field<string>("AddresSupp").ToUpper(), Arial10);
                    Phrase dp1c3 = new Phrase(); dp1c3.Add(d3c1); dp1c3.Add(d3c2); dp1c3.Add(d3c3);
                    PdfPCell Cell_T1_0_3 = new PdfPCell(new Phrase(dp1c3));
                    Cell_T1_0_3.BorderWidth = 0.0f;
                    Cell_T1_0_3.BorderWidthLeft = 0.6f; Cell_T1_0_3.BorderWidthRight = 0.6f;
                    Cell_T1_0_3.MinimumHeight = 23; Cell_T1_0_3.Colspan = 5;
                    Cell_T1_0_3.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_3.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_3);

                    Chunk d4c1 = new Chunk("Address ", Arial10N); Chunk d4c2 = new Chunk("(Direccion): ", Arial10); Chunk d4c3 = new Chunk(dt1.Rows[0].Field<string>("AddresComp").ToUpper(), Arial10);
                    Phrase dp1c4 = new Phrase(); dp1c4.Add(d4c1); dp1c4.Add(d4c2); dp1c4.Add(d4c3);
                    PdfPCell Cell_T1_0_4 = new PdfPCell(new Phrase(dp1c4));
                    Cell_T1_0_4.BorderWidth = 0.0f;
                    Cell_T1_0_4.BorderWidthLeft = 0.6f; Cell_T1_0_4.BorderWidthRight = 0.6f;
                    Cell_T1_0_4.MinimumHeight = 23; Cell_T1_0_4.Colspan = 5;
                    Cell_T1_0_4.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_4.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_4);

                    Chunk d5c1 = new Chunk("City ", Arial10N); Chunk d5c2 = new Chunk("(Ciudad): ", Arial10); Chunk d5c3 = new Chunk(dt1.Rows[0].Field<string>("DirectionSupp").ToUpper(), Arial10);
                    Phrase dp1c5 = new Phrase(); dp1c5.Add(d5c1); dp1c5.Add(d5c2); dp1c5.Add(d5c3);
                    PdfPCell Cell_T1_0_5 = new PdfPCell(new Phrase(dp1c5));
                    Cell_T1_0_5.BorderWidth = 0.0f;
                    Cell_T1_0_5.BorderWidthLeft = 0.6f; Cell_T1_0_5.BorderWidthRight = 0.6f;
                    Cell_T1_0_5.MinimumHeight = 23; Cell_T1_0_5.Colspan = 5;
                    Cell_T1_0_5.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_5.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_5);

                    Chunk d6c1 = new Chunk("City ", Arial10N); Chunk d6c2 = new Chunk("(Ciudad): ", Arial10); Chunk d6c3 = new Chunk(dt1.Rows[0].Field<string>("DirectionComp").ToUpper(), Arial10);
                    Phrase dp1c6 = new Phrase(); dp1c6.Add(d6c1); dp1c6.Add(d6c2); dp1c6.Add(d6c3);
                    PdfPCell Cell_T1_0_6 = new PdfPCell(new Phrase(dp1c6));
                    Cell_T1_0_6.BorderWidth = 0.0f;
                    Cell_T1_0_6.BorderWidthLeft = 0.6f; Cell_T1_0_6.BorderWidthRight = 0.6f;
                    Cell_T1_0_6.MinimumHeight = 23; Cell_T1_0_6.Colspan = 5;
                    Cell_T1_0_6.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_6.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_6);

                    Chunk d7c1 = new Chunk("Attention ", Arial10N); Chunk d7c2 = new Chunk("(Atención): ", Arial10); Chunk d7c3 = new Chunk(dt1.Rows[0].Field<string>("AttentionSupp").ToUpper(), Arial10);
                    Phrase dp1c7 = new Phrase(); dp1c7.Add(d7c1); dp1c7.Add(d7c2); dp1c7.Add(d7c3);
                    PdfPCell Cell_T1_0_7 = new PdfPCell(new Phrase(dp1c7));
                    Cell_T1_0_7.BorderWidth = 0.0f;
                    Cell_T1_0_7.BorderWidthLeft = 0.6f; Cell_T1_0_7.BorderWidthRight = 0.6f;
                    Cell_T1_0_7.MinimumHeight = 23; Cell_T1_0_7.Colspan = 5;
                    Cell_T1_0_7.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_7.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_7);

                    Chunk d8c1 = new Chunk("Phone & Fax ", Arial10N); Chunk d8c2 = new Chunk("(Tel y Fax): ", Arial10); Chunk d8c3 = new Chunk(dt1.Rows[0].Field<string>("PhoneComp").ToUpper(), Arial10);
                    Phrase dp1c8 = new Phrase(); dp1c8.Add(d8c1); dp1c8.Add(d8c2); dp1c8.Add(d8c3);
                    PdfPCell Cell_T1_0_8 = new PdfPCell(new Phrase(dp1c8));
                    Cell_T1_0_8.BorderWidth = 0.0f;
                    Cell_T1_0_8.BorderWidthLeft = 0.6f; Cell_T1_0_8.BorderWidthRight = 0.6f;
                    Cell_T1_0_8.MinimumHeight = 23; Cell_T1_0_8.Colspan = 5;
                    Cell_T1_0_8.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_8.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_8);

                    Chunk d9c1 = new Chunk("Phone & Fax ", Arial10N); Chunk d9c2 = new Chunk("(Tel y Fax): ", Arial10); Chunk d9c3 = new Chunk(dt1.Rows[0].Field<string>("Phone").ToUpper(), Arial10);
                    Phrase dp1c9 = new Phrase(); dp1c9.Add(d9c1); dp1c9.Add(d9c2); dp1c9.Add(d9c3);
                    PdfPCell Cell_T1_0_9 = new PdfPCell(new Phrase(dp1c9));
                    Cell_T1_0_9.BorderWidth = 0.0f;
                    Cell_T1_0_9.BorderWidthLeft = 0.6f; Cell_T1_0_9.BorderWidthRight = 0.6f;
                    Cell_T1_0_9.MinimumHeight = 23; Cell_T1_0_9.Colspan = 5;
                    Cell_T1_0_9.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_9.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_9);

                    Chunk d10c1 = new Chunk("Delivery Date ", Arial10N); Chunk d10c2 = new Chunk("(Fecha Entrega): ", Arial10); Chunk d10c3 = new Chunk(dt1.Rows[0].Field<DateTime>("DeliveryDateOS").ToString("dd-MM-yyyy", new CultureInfo("es-ES")), Arial10);
                    Phrase dp1c10 = new Phrase(); dp1c10.Add(d10c1); dp1c10.Add(d10c2); //dp1c10.Add(d10c3);
                    PdfPCell Cell_T1_0_10 = new PdfPCell(new Phrase(dp1c10));
                    Cell_T1_0_10.BorderWidth = 0.0f;
                    Cell_T1_0_10.BorderWidthLeft = 0.6f; Cell_T1_0_10.BorderWidthRight = 0.6f;
                    Cell_T1_0_10.MinimumHeight = 23; Cell_T1_0_10.Colspan = 5;
                    Cell_T1_0_10.HorizontalAlignment = Element.ALIGN_LEFT;
                    Cell_T1_0_10.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP2.AddCell(Cell_T1_0_10);

                    //Descripcion de servicios/productos
                    //Encabezados 
                    PdfPCell Cell_T1_2_0 = new PdfPCell(new Phrase("Description of Service\r\nDescipciones y Especificaciones del Servicio)\r\n", Arial10N));
                    Cell_T1_2_0.BorderWidth = 0.0f; Cell_T1_2_0.BorderWidthTop = 0.5f;
                    Cell_T1_2_0.BorderWidthLeft = 0.6f; Cell_T1_2_0.BorderWidthRight = 0.6f;
                    Cell_T1_2_0.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_2_0.MinimumHeight = 25; Cell_T1_2_0.Colspan = 5;
                    Cell_T1_2_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_2_0);

                    PdfPCell Cell_T1_2_1 = new PdfPCell(new Phrase("Quantity\r\n(Cantidad)\r\n", Arial10N));
                    Cell_T1_2_1.BorderWidth = 0.0f; Cell_T1_2_1.BorderWidthTop = 0.5f;
                    Cell_T1_2_1.BorderWidthLeft = 0.6f; Cell_T1_2_1.BorderWidthRight = 0.6f;
                    Cell_T1_2_1.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_2_1.MinimumHeight = 25; Cell_T1_2_1.Colspan = 2;
                    Cell_T1_2_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_2_1);

                    PdfPCell Cell_T1_2_2 = new PdfPCell(new Phrase("Price\r\n(Precio)\r\n", Arial10N));
                    Cell_T1_2_2.BorderWidth = 0.0f; Cell_T1_2_2.BorderWidthTop = 0.5f;
                    Cell_T1_2_2.BorderWidthLeft = 0.6f; Cell_T1_2_2.BorderWidthRight = 0.6f;
                    Cell_T1_2_2.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_2_2.MinimumHeight = 25; Cell_T1_2_2.Colspan = 1;
                    Cell_T1_2_2.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_2_2);

                    PdfPCell Cell_T1_2_3 = new PdfPCell(new Phrase("Total\r\n(Total)\r\n", Arial10N));
                    Cell_T1_2_3.BorderWidth = 0.0f; Cell_T1_2_3.BorderWidthTop = 0.5f;
                    Cell_T1_2_3.BorderWidthLeft = 0.6f; Cell_T1_2_3.BorderWidthRight = 0.6f;
                    Cell_T1_2_3.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T1_2_3.MinimumHeight = 25; Cell_T1_2_3.Colspan = 2;
                    Cell_T1_2_3.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_2_3);


                    PdfPCell Cell_T1_3_0 = new PdfPCell(new Phrase("", Arial10));
                    Cell_T1_3_0.BorderWidth = 0.0f; Cell_T1_3_0.BorderWidthTop = 0.5f;
                    Cell_T1_3_0.BorderWidthLeft = 0.6f; Cell_T1_3_0.BorderWidthRight = 0.6f;
                    Cell_T1_3_0.MinimumHeight = 5; Cell_T1_3_0.Colspan = 5;
                    Cell_T1_3_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_3_0);
                    PdfPCell Cell_T1_3_1 = new PdfPCell(new Phrase("", Arial10));
                    Cell_T1_3_1.BorderWidth = 0.0f; Cell_T1_3_1.BorderWidthTop = 0.5f;
                    Cell_T1_3_1.BorderWidthLeft = 0.6f; Cell_T1_3_1.BorderWidthRight = 0.6f;
                    Cell_T1_3_1.MinimumHeight = 5; Cell_T1_3_1.Colspan = 2;
                    Cell_T1_3_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_3_1);
                    PdfPCell Cell_T1_3_2 = new PdfPCell(new Phrase("", Arial10));
                    Cell_T1_3_2.BorderWidth = 0.0f; Cell_T1_3_2.BorderWidthTop = 0.5f;
                    Cell_T1_3_2.BorderWidthLeft = 0.6f; Cell_T1_3_2.BorderWidthRight = 0.6f;
                    Cell_T1_3_2.MinimumHeight = 5; Cell_T1_3_2.Colspan = 1;
                    Cell_T1_3_2.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_3_2);
                    TBP2.AddCell(Cell_T1_3_1);

                    //Crearta dinamica de descripcion y servicio
                    string[] datah1 = { "DescriptionOS", "QuantityOS", "UnitPrice", "TotalPrice" };
                    if (valida)
                    {
                        Cell_T1_3_0.MinimumHeight = 12; Cell_T1_3_1.MinimumHeight = 12; Cell_T1_3_2.MinimumHeight = 12;
                    }
                    else
                    {
                        Cell_T1_3_0.MinimumHeight = 13; Cell_T1_3_1.MinimumHeight = 13; Cell_T1_3_2.MinimumHeight = 13;
                    }
                    Cell_T1_3_0.BorderWidthTop = 0.0f;
                    Cell_T1_3_1.BorderWidthTop = 0.0f;
                    Cell_T1_3_2.BorderWidthTop = 0.0f;
                    foreach (DataRow dr in dt2.Rows)
                    {
                        foreach (string col in datah1)
                        {
                            string val = dr[col].ToString();
                            double numVal = 0;
                            string colVal = "";
                            Phrase _phrase;

                            if (col == "DescriptionOS")
                            {
                                colVal = val.ToString();
                            }
                            else if (col == "QuantityOS")
                            {
                                if (string.IsNullOrEmpty(val)) { colVal = val.ToString(); } else { numVal = double.Parse(val); colVal = numVal.ToString("N2"); }
                            }
                            else if (col == "UnitPrice")
                            {
                                if (string.IsNullOrEmpty(val)) { colVal = val.ToString(); } else { numVal = double.Parse(val); colVal = numVal.ToString("C2"); }
                            }
                            else if (col == "TotalPrice")
                            {
                                if (string.IsNullOrEmpty(val)) { colVal = val.ToString(); } else { numVal = double.Parse(val); colVal = numVal.ToString("C2") + " "+moneda; }
                            }
                            _phrase = new Phrase(colVal, Arial10);
                            PdfPCell ValCell = new PdfPCell(_phrase);
                            if (valida)
                            {
                                ValCell.MinimumHeight = 12;
                            }
                            else
                            {
                                ValCell.MinimumHeight = 15;
                            }
                            ValCell.BorderWidth = 0; 
                            ValCell.BorderWidthLeft = 0.6f; ValCell.BorderWidthRight = 0.6f;
                            if (col == "DescriptionOS")
                            {
                                ValCell.HorizontalAlignment = Element.ALIGN_LEFT;
                                ValCell.Colspan = 5;
                            }
                            else if (col == "QuantityOS")
                            {
                                ValCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                ValCell.Colspan = 2;
                            }
                            else if (col == "UnitPrice")
                            {
                                ValCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                ValCell.Colspan = 1;
                            }
                            else if (col == "TotalPrice")
                            {
                                ValCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                ValCell.Colspan = 2;
                            }
                            TBP2.AddCell(ValCell);
                        }
                        if(dt2.Rows.Count < 7)
                        {
                            TBP2.AddCell(Cell_T1_3_0);
                            TBP2.AddCell(Cell_T1_3_1);
                            TBP2.AddCell(Cell_T1_3_2);
                            TBP2.AddCell(Cell_T1_3_1);
                        }
                        
                    }

                    PdfPCell Cell_T1_3_3 = new PdfPCell(new Phrase("", Arial10));
                    Cell_T1_3_3.BorderWidth = 0.0f; Cell_T1_3_3.BorderWidthTop = 0.8f;
                    Cell_T1_3_3.MinimumHeight = 7; Cell_T1_3_3.Colspan = 10;
                    Cell_T1_3_3.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBP2.AddCell(Cell_T1_3_3);

                    //Crear Tercera parte de la Tabla
                    //Subdividir las tablas en 3
                    PdfPTable TBM1 = new PdfPTable(1);
                    TBM1.WidthPercentage = 100;
                    TBM1.SetWidths(new float[] { 1.0f });
                    TBM1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM1.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    PdfPTable TBM2 = new PdfPTable(2);
                    TBM2.WidthPercentage = 100;
                    TBM2.SetWidths(new float[] { 1.15f, 1.85f });
                    TBM2.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM2.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    //Agregar primera subtabla 1/2
                    Chunk S1c1 = new Chunk("Cost Allocation ", Arial10N); Chunk S1c2 = new Chunk("(Asignacion de costo): ", Arial10);
                    Phrase dps1c1 = new Phrase(); dps1c1.Add(S1c1); dps1c1.Add(S1c2);

                    PdfPCell CellS1_0_0 = new PdfPCell(new Phrase(dps1c1));
                    CellS1_0_0.BorderWidth = 0.0f; CellS1_0_0.BorderWidthLeft = 0.5f;
                    CellS1_0_0.BorderWidthTop = 0.5f; CellS1_0_0.BorderWidthRight = 0.5f;
                    CellS1_0_0.MinimumHeight = 15; CellS1_0_0.Colspan = 1;
                    CellS1_0_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM1.AddCell(CellS1_0_0);
                    string allocation = string.Empty;
                    foreach (DataRow dr in dt3.Rows)
                    {
                        string val = dr["Asigned"].ToString();
                        allocation += val + ",";
                    }
                    PdfPCell CellS1_0_1 = new PdfPCell(new Phrase(string.IsNullOrEmpty(allocation) ? "" : allocation.Substring(0, allocation.Length - 1),Arial10));
                    CellS1_0_1.BorderWidth = 0.0f; CellS1_0_1.BorderWidthLeft = 0.5f;
                    CellS1_0_1.BorderWidthBottom = 0.5f; CellS1_0_1.BorderWidthRight = 0.5f;
                    CellS1_0_1.MinimumHeight = 40; CellS1_0_1.Colspan = 1;
                    CellS1_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM1.AddCell(CellS1_0_1);
                    PdfPCell CellS1_0_2 = new PdfPCell(new Phrase("", Arial10));
                    CellS1_0_2.BorderWidth = 0.0f; CellS1_0_2.Colspan = 1;
                    CellS1_0_2.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM1.AddCell(CellS1_0_2);
                    //Agregar Subtabla a un celda para determinar rangos y luego agregarla a la tabla principal
                    PdfPCell CellSub1 = new PdfPCell(TBM1);
                    CellSub1.Colspan = 7; CellSub1.BorderWidth = 0.0f;
                    CellSub1.PaddingRight = 2;
                    TBP2.AddCell(CellSub1);

                    //UltimaParte
                    PdfPCell CellS2_0_0 = new PdfPCell(new Phrase("Sub Total", Arial10));
                    CellS2_0_0.BorderWidth = 0.0f; CellS2_0_0.Colspan = 1;
                    CellS2_0_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM2.AddCell(CellS2_0_0);

                    PdfPCell CellS2_0_1 = new PdfPCell(new Phrase("  $" + subtotal, Arial10));
                    CellS2_0_1.BorderWidth = 0.0f; CellS2_0_1.Colspan = 1;
                    CellS2_0_1.BorderWidthTop = 0.5f; CellS2_0_1.BorderWidthLeft = 0.5f;
                    CellS2_0_1.BorderWidthRight = 0.5f;
                    CellS2_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM2.AddCell(CellS2_0_1);

                    PdfPCell CellS2_1_0 = new PdfPCell(new Phrase("TAX (I.V.A)", Arial10));
                    CellS2_1_0.BorderWidth = 0.0f; CellS2_1_0.Colspan = 1;
                    CellS2_1_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM2.AddCell(CellS2_1_0);
                    PdfPCell CellS2_1_1 = new PdfPCell(new Phrase("  $" + iva, Arial10));
                    CellS2_1_1.BorderWidth = 0.0f; CellS2_1_1.Colspan = 1;
                    if (!valida)
                    {
                        CellS2_1_1.BorderWidthBottom = 0.5f;
                        CellS2_1_1.MinimumHeight = 20;
                    }
                    else
                    {
                        CellS2_1_1.MinimumHeight = 15;
                    }
                    CellS2_1_1.BorderWidthLeft = 0.5f;
                    CellS2_1_1.BorderWidthRight = 0.5f; 
                    CellS2_1_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM2.AddCell(CellS2_1_1);

                    if (valida)
                    {
                        PdfPCell CellS2_2_0 = new PdfPCell(new Phrase("- 10% ISR", Arial10));
                        CellS2_2_0.BorderWidth = 0.0f; CellS2_2_0.Colspan = 1;
                        CellS2_2_0.HorizontalAlignment = Element.ALIGN_CENTER;
                        TBM2.AddCell(CellS2_2_0);
                        PdfPCell CellS2_2_1 = new PdfPCell(new Phrase(string.IsNullOrEmpty(r_isr)? "" : "  $" + r_isr, Arial10));
                        CellS2_2_1.BorderWidth = 0.0f; CellS2_2_1.Colspan = 1;
                        CellS2_2_1.BorderWidthLeft = 0.5f;
                        CellS2_2_1.BorderWidthRight = 0.5f; CellS2_2_1.MinimumHeight = 15;
                        CellS2_2_1.HorizontalAlignment = Element.ALIGN_LEFT;
                        TBM2.AddCell(CellS2_2_1);
                        PdfPCell CellS2_3_0 = new PdfPCell(new Phrase("- 2/3 IVA", Arial10));
                        CellS2_3_0.BorderWidth = 0.0f; CellS2_3_0.Colspan = 1;
                        CellS2_3_0.HorizontalAlignment = Element.ALIGN_CENTER;
                        TBM2.AddCell(CellS2_3_0);
                        PdfPCell CellS2_3_1 = new PdfPCell(new Phrase(string.IsNullOrEmpty(r_iva) ? "" : "  $" + r_iva, Arial10));
                        CellS2_3_1.BorderWidth = 0.0f; CellS2_3_1.Colspan = 1;
                        CellS2_3_1.BorderWidthLeft = 0.5f;
                        CellS2_3_1.BorderWidthRight = 0.5f; CellS2_3_1.MinimumHeight = 15;
                        CellS2_3_1.HorizontalAlignment = Element.ALIGN_LEFT;
                        TBM2.AddCell(CellS2_3_1);
                    }
                    
                    PdfPCell CellS2_4_0 = new PdfPCell(new Phrase("Total", Arial10));
                    CellS2_4_0.BorderWidth = 0.0f; CellS2_4_0.Colspan = 1;
                    CellS2_4_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM2.AddCell(CellS2_4_0);

                    PdfPCell CellS2_4_1 = new PdfPCell(new Phrase("  $" + total, Arial10));
                    CellS2_4_1.BorderWidth = 0.5f; CellS2_4_1.Colspan = 1;
                    CellS2_4_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    CellS2_4_1.MinimumHeight = 20;
                    TBM2.AddCell(CellS2_4_1);

                    PdfPCell CellS2_5_0 = new PdfPCell(new Phrase("", Arial10));
                    CellS2_5_0.BorderWidth = 0.0f; CellS2_5_0.Colspan = 2;
                    CellS2_5_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    CellS2_5_0.MinimumHeight = 5;
                    TBM2.AddCell(CellS2_5_0);

                    //Agregar Subtabla a un celda para determinar rangos y luego agregarla a la tabla principal
                    PdfPCell CellSub2 = new PdfPCell(TBM2);
                    CellSub2.Colspan = 3; CellSub2.BorderWidth = 0.0f;
                    TBP2.AddCell(CellSub2);
                    //Fin segunda parte
                    HCDoc.Add(TBP2);

                    //Cuarta parte Tabla de firmas
                    PdfPTable TBP4 = new PdfPTable(8);
                    TBP4.WidthPercentage = 100;
                    TBP4.SetWidths(new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f });
                    TBP4.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //Encabezados 
                    PdfPCell Cell_T4_0_0 = new PdfPCell(new Phrase("Payments Conditions\r\n(Condiciones de pago):\r\n", Arial10N));
                    Cell_T4_0_0.BorderWidth = 0.0f; Cell_T4_0_0.BorderWidthTop = 0.5f;
                    Cell_T4_0_0.BorderWidthLeft = 0.6f; Cell_T4_0_0.BorderWidthRight = 0.6f;
                    Cell_T4_0_0.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_0_0.MinimumHeight = 25; Cell_T4_0_0.Colspan = 4;
                    Cell_T4_0_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_0_0);

                    PdfPCell Cell_T4_0_1 = new PdfPCell(new Phrase("Reception Remarks\r\n(Comentarios de Recepción del Servicio):\r\n", Arial10N));
                    Cell_T4_0_1.BorderWidth = 0.0f; Cell_T4_0_1.BorderWidthTop = 0.5f;
                    Cell_T4_0_1.BorderWidthLeft = 0.6f; Cell_T4_0_1.BorderWidthRight = 0.6f;
                    Cell_T4_0_1.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_0_1.MinimumHeight = 25; Cell_T4_0_1.Colspan = 4;
                    Cell_T4_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_0_1);
                    //Datos de forma de pago y comentarios
                    //Subdividir la tabla de forma de pago
                    PdfPTable TBM3 = new PdfPTable(1);
                    TBM3.WidthPercentage = 100;
                    TBM3.SetWidths(new float[] { 1.0f });
                    TBM3.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBM3.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    Chunk S2c1 = new Chunk("Way To Pay ", Arial9N); Chunk S2c2 = new Chunk("(Forma de Pago): ", Arial9); Chunk S2c3 = new Chunk(string.IsNullOrEmpty(dt1.Rows[0].Field<string>("WayToPay").ToString()) ? "": dt1.Rows[0].Field<string>("WayToPay").ToString(), Arial9N);
                    Phrase dpc1 = new Phrase(); dpc1.Add(S2c1); dpc1.Add(S2c2); dpc1.Add(S2c3);
                    Chunk S3c1 = new Chunk("Payment Method ", Arial9N); Chunk S3c2 = new Chunk("(Metodo de Pago): ", Arial9); Chunk S3c3 = new Chunk(string.IsNullOrEmpty(dt1.Rows[0].Field<string>("PaymentMethod").ToString())? "": dt1.Rows[0].Field<string>("PaymentMethod").ToString(), Arial9N);
                    Phrase dpc2 = new Phrase(); dpc2.Add(S3c1); dpc2.Add(S3c2); dpc1.Add(S3c3);
                    Chunk S4c1 = new Chunk("User of the CFDI ", Arial9N); Chunk S4c2 = new Chunk("(Uso del CFDI): ", Arial9); Chunk S4c3 = new Chunk(string.IsNullOrEmpty(dt1.Rows[0].Field<string>("CFDI").ToString()) ? "" : dt1.Rows[0].Field<string>("CFDI").ToString(), Arial9N);
                    Phrase dpc3 = new Phrase(); dpc3.Add(S4c1); dpc3.Add(S4c2); dpc1.Add(S4c3);
                    PdfPCell CellST1_0_0 = new PdfPCell(new Phrase(dpc1));
                    CellST1_0_0.BorderWidth = 0.0f;
                    CellST1_0_0.MinimumHeight = 10; CellST1_0_0.Colspan = 1;
                    CellST1_0_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    PdfPCell CellST1_0_1 = new PdfPCell(new Phrase(dpc2));
                    CellST1_0_1.BorderWidth = 0.0f;
                    CellST1_0_1.MinimumHeight = 10; CellST1_0_1.Colspan = 1;
                    CellST1_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    PdfPCell CellST1_0_2 = new PdfPCell(new Phrase(dpc3));
                    CellST1_0_2.BorderWidth = 0.0f;
                    CellST1_0_2.MinimumHeight = 10; CellST1_0_2.Colspan = 1;
                    CellST1_0_2.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell CellST1_0_3 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("PayTerm").ToUpper(), Arial9N));
                    CellST1_0_3.BorderWidth = 0.0f;
                    CellST1_0_3.MinimumHeight = 10; CellST1_0_3.Colspan = 1;
                    CellST1_0_3.HorizontalAlignment = Element.ALIGN_CENTER;
                    TBM3.AddCell(CellST1_0_0);
                    TBM3.AddCell(CellST1_0_1);
                    TBM3.AddCell(CellST1_0_2);
                    TBM3.AddCell(CellST1_0_3);
                    PdfPCell Cell_T4_1_0 = new PdfPCell(TBM3);
                    Cell_T4_1_0.BorderWidth = 0.0f; Cell_T4_1_0.BorderWidthTop = 0.5f;
                    Cell_T4_1_0.BorderWidthLeft = 0.6f; Cell_T4_1_0.BorderWidthRight = 0.6f;
                    Cell_T4_1_0.MinimumHeight = 66; Cell_T4_1_0.Colspan = 4;
                    Cell_T4_1_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_1_0.VerticalAlignment = Element.ALIGN_MIDDLE;
                    TBP4.AddCell(Cell_T4_1_0);

                    PdfPCell Cell_T4_1_1 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("Remarks").ToString(), Arial10));
                    Cell_T4_1_1.BorderWidth = 0.0f; Cell_T4_1_1.BorderWidthTop = 0.5f;
                    Cell_T4_1_1.BorderWidthLeft = 0.6f; Cell_T4_1_1.BorderWidthRight = 0.6f;
                    Cell_T4_1_1.MinimumHeight = 66; Cell_T4_1_1.Colspan = 4;
                    Cell_T4_1_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_1_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                    TBP4.AddCell(Cell_T4_1_1);

                    //Encabezados 
                    PdfPCell Cell_T4_2_0 = new PdfPCell(new Phrase("Requested by\r\n(Servicio solicitado por):\r\n", Arial10N));
                    Cell_T4_2_0.BorderWidth = 0.0f; Cell_T4_2_0.BorderWidthTop = 0.5f;
                    Cell_T4_2_0.BorderWidthLeft = 0.6f; Cell_T4_2_0.BorderWidthRight = 0.6f;
                    Cell_T4_2_0.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_2_0.MinimumHeight = 25; Cell_T4_2_0.Colspan = 2;
                    Cell_T4_2_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_2_0);

                    PdfPCell Cell_T4_2_1 = new PdfPCell(new Phrase("Authorized by\r\n(Autorizado por):\r\n", Arial10N));
                    Cell_T4_2_1.BorderWidth = 0.0f; Cell_T4_2_1.BorderWidthTop = 0.5f;
                    Cell_T4_2_1.BorderWidthLeft = 0.6f; Cell_T4_2_1.BorderWidthRight = 0.6f;
                    Cell_T4_2_1.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_2_1.MinimumHeight = 25; Cell_T4_2_1.Colspan = 2;
                    Cell_T4_2_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_2_1);

                    PdfPCell Cell_T4_2_2 = new PdfPCell(new Phrase("Received by\r\n(Servicio recibido por):\r\n", Arial10N));
                    Cell_T4_2_2.BorderWidth = 0.0f; Cell_T4_2_2.BorderWidthTop = 0.5f;
                    Cell_T4_2_2.BorderWidthLeft = 0.6f; Cell_T4_2_2.BorderWidthRight = 0.6f;
                    Cell_T4_2_2.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_2_2.MinimumHeight = 25; Cell_T4_2_2.Colspan = 2;
                    Cell_T4_2_2.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_2_2);

                    PdfPCell Cell_T4_2_3 = new PdfPCell(new Phrase("Payment approved by\r\n(Vo. Bo. Pago Final por):\r\n", Arial10N));
                    Cell_T4_2_3.BorderWidth = 0.0f; Cell_T4_2_3.BorderWidthTop = 0.5f;
                    Cell_T4_2_3.BorderWidthLeft = 0.6f; Cell_T4_2_3.BorderWidthRight = 0.6f;
                    Cell_T4_2_3.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_2_3.MinimumHeight = 25; Cell_T4_2_3.Colspan = 2;
                    Cell_T4_2_3.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_2_3);

                    //Datos de firma
                    PdfPCell Cell_T4_3_0 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("RequestBy").ToString(), Arial10));
                    Cell_T4_3_0.BorderWidth = 0.0f; Cell_T4_3_0.BorderWidthTop = 0.5f;
                    Cell_T4_3_0.BorderWidthLeft = 0.6f; Cell_T4_3_0.BorderWidthRight = 0.6f;
                    Cell_T4_3_0.MinimumHeight = 50; Cell_T4_3_0.Colspan = 2;
                    Cell_T4_3_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_3_0.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP4.AddCell(Cell_T4_3_0);

                    PdfPCell Cell_T4_3_1 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("AuthorizedBy").ToString(), Arial10));
                    Cell_T4_3_1.BorderWidth = 0.0f; Cell_T4_3_1.BorderWidthTop = 0.5f;
                    Cell_T4_3_1.BorderWidthLeft = 0.6f; Cell_T4_3_1.BorderWidthRight = 0.6f;
                    Cell_T4_3_1.MinimumHeight = 50; Cell_T4_3_1.Colspan = 2;
                    Cell_T4_3_1.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_3_1.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP4.AddCell(Cell_T4_3_1);

                    PdfPCell Cell_T4_3_2 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("ReceivedBy").ToString(), Arial10));
                    Cell_T4_3_2.BorderWidth = 0.0f; Cell_T4_3_2.BorderWidthTop = 0.5f;
                    Cell_T4_3_2.BorderWidthLeft = 0.6f; Cell_T4_3_2.BorderWidthRight = 0.6f;
                    Cell_T4_3_2.MinimumHeight = 50; Cell_T4_3_2.Colspan = 2;
                    Cell_T4_3_2.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_3_2.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP4.AddCell(Cell_T4_3_2);

                    PdfPCell Cell_T4_3_3 = new PdfPCell(new Phrase(dt1.Rows[0].Field<string>("ApprovedBy").ToString(), Arial10));
                    Cell_T4_3_3.BorderWidth = 0.0f; Cell_T4_3_3.BorderWidthTop = 0.5f;
                    Cell_T4_3_3.BorderWidthLeft = 0.6f; Cell_T4_3_3.BorderWidthRight = 0.6f;
                    Cell_T4_3_3.MinimumHeight = 50; Cell_T4_3_3.Colspan = 2;
                    Cell_T4_3_3.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell_T4_3_3.VerticalAlignment = Element.ALIGN_BOTTOM;
                    TBP4.AddCell(Cell_T4_3_3);
                    //Encabezado
                    PdfPCell Cell_T4_4_0 = new PdfPCell(new Phrase("Name, Signature and Date\r\n(Nombre, firma y Fecha):\r\n", Arial10N));
                    Cell_T4_4_0.BorderWidth = 0.0f; Cell_T4_4_0.BorderWidthTop = 0.5f;
                    Cell_T4_4_0.BorderWidthLeft = 0.6f; Cell_T4_4_0.BorderWidthRight = 0.6f;
                    Cell_T4_4_0.BackgroundColor = new BaseColor(204, 204, 204);
                    Cell_T4_4_0.MinimumHeight = 25; Cell_T4_4_0.Colspan = 2;
                    Cell_T4_4_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_4_0);
                    TBP4.AddCell(Cell_T4_4_0);
                    TBP4.AddCell(Cell_T4_4_0);
                    TBP4.AddCell(Cell_T4_4_0);

                    PdfPCell Cell_T4_4_4 = new PdfPCell(new Phrase("", Arial10N));
                    Cell_T4_4_4.BorderWidth = 0.0f; Cell_T4_4_4.BorderWidthTop = 0.5f;
                    Cell_T4_4_4.MinimumHeight = 5; Cell_T4_4_4.Colspan = 8;
                    Cell_T4_4_4.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP4.AddCell(Cell_T4_4_4);
                    //Agregar parte 4
                    HCDoc.Add(TBP4);

                    //Crear Tabla de terminos
                    PdfPTable TBP5 = new PdfPTable(13);
                    TBP5.WidthPercentage = 100;
                    TBP5.SetWidths(new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f });
                    TBP5.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;

                    //Titulos
                    PdfPCell Cell_T5_0_0 = new PdfPCell(new Phrase("Terms of Service Order:", Arial8N));
                    Cell_T5_0_0.BorderWidth = 0.0f; Cell_T5_0_0.Colspan = 6;
                    Cell_T5_0_0.MinimumHeight = 1; Cell_T5_0_0.Padding = 0;
                    Cell_T5_0_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_0_0);

                    PdfPCell Cell_T5_0_1 = new PdfPCell(new Phrase("Condiciones de la Orden de Servicio:", Arial8N));
                    Cell_T5_0_1.BorderWidth = 0.0f; Cell_T5_0_1.Colspan = 7;
                    Cell_T5_0_1.MinimumHeight = 1; Cell_T5_0_1.Padding = 0;
                    Cell_T5_0_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_0_1);

                    PdfPCell Cell_T5_1_0 = new PdfPCell(new Phrase("1.- The Service Order Number should appear on the invoice.", Arial8));
                    Cell_T5_1_0.BorderWidth = 0.0f; Cell_T5_1_0.Colspan = 6;
                    Cell_T5_1_0.MinimumHeight = 1; Cell_T5_1_0.Padding = 0;
                    Cell_T5_1_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_1_0);

                    PdfPCell Cell_T5_1_1 = new PdfPCell(new Phrase("El número de la orden de servicio debe aparecer en la factura correspondiente.", Arial8));
                    Cell_T5_1_1.BorderWidth = 0.0f; Cell_T5_1_1.Colspan = 7;
                    Cell_T5_1_1.MinimumHeight = 1; Cell_T5_1_1.Padding = 0;
                    Cell_T5_1_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_1_1);

                    PdfPCell Cell_T5_2_0 = new PdfPCell(new Phrase("2.- The Original Servicer Order Should be attached to the invoice.", Arial8));
                    Cell_T5_2_0.BorderWidth = 0.0f; Cell_T5_2_0.Colspan = 6;
                    Cell_T5_2_0.MinimumHeight = 1; Cell_T5_2_0.Padding = 0;
                    Cell_T5_2_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_2_0);

                    PdfPCell Cell_T5_2_1 = new PdfPCell(new Phrase("El original de esta Orden de Servicio debe adjuntarse en la factura.", Arial8));
                    Cell_T5_2_1.BorderWidth = 0.0f; Cell_T5_2_1.Colspan = 7;
                    Cell_T5_2_1.MinimumHeight = 1; Cell_T5_2_1.Padding = 0;
                    Cell_T5_2_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_2_1);

                    PdfPCell Cell_T5_3_0 = new PdfPCell(new Phrase("3.-The Service Order is valid only with the authorized signatures.", Arial8));
                    Cell_T5_3_0.BorderWidth = 0.0f; Cell_T5_3_0.Colspan = 6;
                    Cell_T5_3_0.MinimumHeight = 1; Cell_T5_3_0.Padding = 0;
                    Cell_T5_3_0.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_3_0);

                    PdfPCell Cell_T5_3_1 = new PdfPCell(new Phrase("Esta Orden de Servicio solamente será valida si cuenta con las firmas autorizadas correspondientes", Arial8));
                    Cell_T5_3_1.BorderWidth = 0.0f; Cell_T5_3_1.Colspan = 7;
                    Cell_T5_3_1.MinimumHeight = 1; Cell_T5_3_1.Padding = 0;
                    Cell_T5_3_1.HorizontalAlignment = Element.ALIGN_LEFT;
                    TBP5.AddCell(Cell_T5_3_1);

                    HCDoc.Add(TBP5);

                    //Cerrar documento
                    HCDoc.Close();
                    writer.Close();
                }
            }
        }
    }
}

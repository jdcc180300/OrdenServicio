using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using OrdenServicio.DataAcces;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace OrdenServicio
{
    public class ExportXLSX
    {
        public static void GenerateFOS(string fileName, DataTable dt1, DataTable dt2, DataTable dt3, string subtotal, string subtotalUSD, string iva, string ivaUSD, string total, string totalUSD)
        {
            IWorkbook workbook = new XSSFWorkbook();
            //Ruta de plantilla
            string tempfile = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory));
            string fileExcel = @"PlantillaExport.xlsx";
            string pathfilename = Path.Combine(tempfile, fileExcel);
            string viewFile = pathfilename;
            //System.Windows.Forms.MessageBox.Show(viewFile);
            using (FileStream file = new FileStream(viewFile, FileMode.Open, FileAccess.Read))
            {
                workbook = new XSSFWorkbook(file);
                file.Close();
            }
            ISheet sheet = workbook.GetSheetAt(0);
            
            NPOI.SS.UserModel.ICell excelCell;
            //letras
            IFont Arial14B = workbook.CreateFont(); Arial14B.FontHeightInPoints = (short)14; Arial14B.FontName = "Arial Narrow"; Arial14B.IsBold = true;
            IFont Arial16B = workbook.CreateFont(); Arial16B.FontHeightInPoints = (short)16; Arial16B.FontName = "Arial Narrow"; Arial16B.IsBold = true;
            IFont Arial18B = workbook.CreateFont(); Arial18B.FontHeightInPoints = (short)18; Arial18B.FontName = "Arial Narrow"; Arial18B.IsBold = true;
            IFont Arial20B = workbook.CreateFont(); Arial20B.FontHeightInPoints = (short)20; Arial20B.FontName = "Arial Narrow"; Arial20B.IsBold = true;
            //estilo
            var dataFormat = workbook.CreateDataFormat();

            ICellStyle Bajo14 = workbook.CreateCellStyle();
            Bajo14.VerticalAlignment = VerticalAlignment.Bottom; Bajo14.WrapText = false; Bajo14.SetFont(Arial14B);

            ICellStyle Bajo16 = workbook.CreateCellStyle();
            Bajo16.VerticalAlignment = VerticalAlignment.Bottom; Bajo16.WrapText = false; Bajo16.SetFont(Arial16B);

            ICellStyle Bajo16C = workbook.CreateCellStyle(); Bajo16C.WrapText = false; Bajo16C.Alignment = HorizontalAlignment.Center;
            Bajo16C.VerticalAlignment = VerticalAlignment.Bottom; Bajo16C.SetFont(Arial16B);

            ICellStyle Centro16C = workbook.CreateCellStyle(); Centro16C.WrapText = true; Centro16C.Alignment = HorizontalAlignment.Center;
            Centro16C.VerticalAlignment = VerticalAlignment.Center; Centro16C.SetFont(Arial16B);

            ICellStyle Bajo18 = workbook.CreateCellStyle(); Bajo18.WrapText = false;
            Bajo18.VerticalAlignment = VerticalAlignment.Bottom; Bajo18.SetFont(Arial18B);

            ICellStyle Bajo18C = workbook.CreateCellStyle(); Bajo18C.WrapText = false; Bajo18C.Alignment = HorizontalAlignment.Center;
            Bajo18C.VerticalAlignment = VerticalAlignment.Bottom; Bajo18C.SetFont(Arial18B);
            Bajo18C.DataFormat = dataFormat.GetFormat("#,##0.00");

            ICellStyle Bajo18CM = workbook.CreateCellStyle(); Bajo18CM.WrapText = false; Bajo18CM.Alignment = HorizontalAlignment.Center;
            Bajo18CM.VerticalAlignment = VerticalAlignment.Bottom; Bajo18CM.SetFont(Arial18B);
            Bajo18CM.DataFormat = dataFormat.GetFormat("$#,##0.00");

            ICellStyle Bajo18CN = workbook.CreateCellStyle(); Bajo18CN.WrapText = false; Bajo18CN.Alignment = HorizontalAlignment.Center;
            Bajo18CN.VerticalAlignment = VerticalAlignment.Bottom; Bajo18CN.SetFont(Arial18B);
            Bajo18CN.DataFormat = dataFormat.GetFormat("#,##0");

            ICellStyle Centro18C = workbook.CreateCellStyle(); Centro18C.WrapText = true; Centro18C.Alignment = HorizontalAlignment.Center;
            Centro18C.VerticalAlignment = VerticalAlignment.Center; Centro18C.SetFont(Arial18B);

            ICellStyle Centro20C = workbook.CreateCellStyle(); Centro20C.WrapText = true; Centro20C.Alignment = HorizontalAlignment.Center;
            Centro20C.VerticalAlignment = VerticalAlignment.Center; Centro20C.SetFont(Arial20B);

            IRow row = sheet.CreateRow(0);
            row.Height = 1;
            int rowIndex = 1;
            row = sheet.CreateRow(rowIndex);
            excelCell = row.CreateCell(16);
            excelCell.SetCellValue(dt1.Rows[0].Field<DateTime>("DateOS").ToString("dd-MMM-yy"));
            excelCell.SetCellType(CellType.String);
            excelCell.CellStyle = Bajo16C;
            rowIndex = 9;
            row = sheet.CreateRow(rowIndex);
            excelCell = row.CreateCell(4);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("NameSupp"));
            excelCell.CellStyle = Bajo16;

            excelCell = row.CreateCell(14);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("NameComp"));
            excelCell.CellStyle = Bajo16;

            rowIndex = 11;
            row = sheet.CreateRow(rowIndex);
            excelCell = row.CreateCell(4);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("AddresSupp"));
            excelCell.CellStyle = Bajo16;

            excelCell = row.CreateCell(14);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("AddresComp"));
            excelCell.CellStyle = Bajo16;

            rowIndex = 13;
            row = sheet.CreateRow(rowIndex);
            excelCell = row.CreateCell(4);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("DirectionSupp"));
            excelCell.CellStyle = Bajo16;

            excelCell = row.CreateCell(14);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("DirectionComp"));
            excelCell.CellStyle = Bajo16;

            rowIndex = 15;
            row = sheet.CreateRow(rowIndex);
            excelCell = row.CreateCell(4);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("AttentionSupp"));
            excelCell.CellStyle = Bajo16;

            excelCell = row.CreateCell(14);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("PhoneComp"));
            excelCell.CellStyle = Bajo16;

            rowIndex = 16;
            row = sheet.CreateRow(rowIndex);
            excelCell = row.CreateCell(4);
            excelCell.SetCellValue(""); //PhoneFax supp
            excelCell.CellStyle = Bajo16;

            excelCell = row.CreateCell(14);
            excelCell.SetCellValue(""); //Date Delivery Comp
            excelCell.CellStyle = Bajo16;

            // Cargar Datos
            rowIndex = 26;
            string[] ColNamesDesc = { "DescriptionOS", "QuantityOs", "UnitPrice", "TotalPrice" };
            int cell1 = 1, cell2 = 10, cell3 = 13, cell4 = 15;
            foreach (DataRow DtRow in dt2.Rows)
            {
                row = sheet.CreateRow(rowIndex);
                foreach (string col in ColNamesDesc)
                {
                    string val = DtRow[col].ToString();

                    if (col == "DescriptionOS")
                    {
                        excelCell = row.CreateCell(cell1);
                        excelCell.SetCellValue(val);
                        excelCell.SetCellType(CellType.String);
                        excelCell.CellStyle = Bajo18;
                    }
                    else if (col == "QuantityOs")
                    {
                        if (string.IsNullOrEmpty(val))
                        {
                            excelCell = row.CreateCell(cell2);
                            excelCell.SetCellValue(val);
                            excelCell.SetCellType(CellType.String);
                            excelCell.CellStyle = Bajo18C;
                        }
                        else
                        {
                            double celVal = double.Parse(val);
                            excelCell = row.CreateCell(cell2);
                            excelCell.SetCellValue(celVal);
                            excelCell.SetCellType(CellType.Numeric);
                            excelCell.CellStyle = Bajo18CN;
                        }
                    }
                    else if (col == "UnitPrice")
                    {
                        if (string.IsNullOrEmpty(val))
                        {
                            excelCell = row.CreateCell(cell3);
                            excelCell.SetCellValue(val);
                            excelCell.SetCellType(CellType.String);
                            excelCell.CellStyle = Bajo18C;
                        }
                        else
                        {
                            double celVal = double.Parse(val);
                            excelCell = row.CreateCell(cell3);
                            excelCell.SetCellValue(celVal);
                            excelCell.SetCellType(CellType.Numeric);
                            excelCell.CellStyle = Bajo18CM;
                        }
                    }
                    else if (col == "TotalPrice")
                    {
                        if (string.IsNullOrEmpty(val))
                        {
                            excelCell = row.CreateCell(cell4);
                            excelCell.SetCellValue(val);
                            excelCell.SetCellType(CellType.String);
                            excelCell.CellStyle = Bajo18C;
                        }
                        else
                        {
                            double celVal = double.Parse(val);
                            excelCell = row.CreateCell(cell4);
                            excelCell.SetCellValue(celVal);
                            excelCell.SetCellType(CellType.Numeric);
                            excelCell.CellStyle = Bajo18CM;
                        }
                    }
                }
                rowIndex+=2;
            }
            string allocation = string.Empty;
            //Subtotal
            var cr = new CellReference("P41");
            var r41 = sheet.GetRow(cr.Row);
            var c15 = r41.GetCell(cr.Col);
            
            if (string.IsNullOrEmpty(subtotal))
            {
                c15.SetCellValue(subtotal);
                c15.SetCellType(CellType.String);
                c15.CellStyle = Bajo18C;
            }
            else
            {
                double celVal = double.Parse(subtotal);
                c15.SetCellValue(celVal);
                c15.SetCellType(CellType.Numeric);
                c15.CellStyle = Bajo18C;
            }
            //Allocation e iva 
            rowIndex = 43;
            foreach (DataRow dr in dt3.Rows)
            {
                string val = dr["Asigned"].ToString();
                allocation += val + ",";
            }

            row = sheet.CreateRow(rowIndex);
            excelCell = row.CreateCell(1);
            excelCell.SetCellValue(string.IsNullOrEmpty(allocation) ? "" : allocation.Substring(0, allocation.Length - 1));
            excelCell.SetCellType(CellType.String);
            excelCell.CellStyle = Centro18C;
            // Iva
            if (string.IsNullOrEmpty(iva))
            {
                excelCell = row.CreateCell(cell4);
                excelCell.SetCellValue(iva);
                excelCell.SetCellType(CellType.String);
                excelCell.CellStyle = Bajo18C;
            }
            else
            {
                double celVal = double.Parse(iva);
                excelCell = row.CreateCell(cell4);
                excelCell.SetCellValue(celVal);
                excelCell.SetCellType(CellType.Numeric);
                excelCell.CellStyle = Bajo18C;
            }

            //Total
            var cr3 = new CellReference("P46");
            var r44 = sheet.GetRow(cr3.Row);
            var celltotal = r44.GetCell(cr3.Col);

            if (string.IsNullOrEmpty(total))
            {
                celltotal.SetCellValue(total);
                celltotal.SetCellType(CellType.String);
                celltotal.CellStyle = Bajo18C;
            }
            else
            {
                double celVal = double.Parse(total);
                celltotal.SetCellValue(celVal);
                celltotal.SetCellType(CellType.Numeric);
                celltotal.CellStyle = Bajo18C;
            }

            //PAyment terms y remarks

            rowIndex = 54;
            row = sheet.CreateRow(rowIndex);
            excelCell = row.CreateCell(1);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("PayTerm")); //PhoneFax supp
            excelCell.CellStyle = Centro20C;

            excelCell = row.CreateCell(12);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("Remarks")); //Date Delivery Comp
            excelCell.CellStyle = Centro16C;


            rowIndex = 65;
            row = sheet.CreateRow(rowIndex);
            excelCell = row.CreateCell(2);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("RequestBy")); //PhoneFax supp
            excelCell.CellStyle = Bajo14;

            excelCell = row.CreateCell(6);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("AuthorizedBy")); //Date Delivery Comp
            excelCell.CellStyle = Bajo14;

            excelCell = row.CreateCell(11);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("ReceivedBy")); //PhoneFax supp
            excelCell.CellStyle = Bajo14;

            excelCell = row.CreateCell(15);
            excelCell.SetCellValue(dt1.Rows[0].Field<string>("ApprovedBy")); //Date Delivery Comp
            excelCell.CellStyle = Bajo14;
            using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
                workbook.Close();
            }

            /*using (FileStream file = new FileStream(viewFile, FileMode.Open, FileAccess.Read))
            {
                workbook = new XSSFWorkbook(file);
                ISheet sourceSheet = workbook.GetSheetAt(0);
                IWorkbook destinationWorkbook = new XSSFWorkbook();
                ISheet destinationSheet = destinationWorkbook.CreateSheet("CopiedSheet");

                // Copy rows from source to destination
                for (int i = sourceSheet.FirstRowNum; i <= sourceSheet.LastRowNum; i++)
                {
                    IRow sourceRow = sourceSheet.GetRow(i);
                    if (sourceRow != null)
                    {
                        IRow destinationRow = destinationSheet.CreateRow(i);

                        // Copy row height
                        destinationRow.Height = sourceRow.Height;
                        //Copy Widths
                        for (int colIndex = 0; colIndex <= sourceSheet.GetRow(0).LastCellNum; colIndex++)
                        {
                            destinationSheet.SetColumnWidth(colIndex, sourceSheet.GetColumnWidth(colIndex));
                        }
                    }
                }
                if (workbook is XSSFWorkbook xssfSourceWorkbook)
                {
                    string printArea = xssfSourceWorkbook.GetPrintArea(0);
                    if (!string.IsNullOrEmpty(printArea))
                    {
                        destinationWorkbook.SetPrintArea(0, printArea);
                    }
                }
                NPOI.SS.UserModel.ICell excelCell;
                //letras
                IFont Arial14B = destinationWorkbook.CreateFont(); Arial14B.FontHeightInPoints = (short)14; Arial14B.FontName = "Arial Narrow"; Arial14B.IsBold = true;
                IFont Arial16B = destinationWorkbook.CreateFont(); Arial16B.FontHeightInPoints = (short)16; Arial16B.FontName = "Arial Narrow"; Arial16B.IsBold = true;
                IFont Arial18B = destinationWorkbook.CreateFont(); Arial18B.FontHeightInPoints = (short)18; Arial18B.FontName = "Arial Narrow"; Arial18B.IsBold = true;
                IFont Arial20B = destinationWorkbook.CreateFont(); Arial20B.FontHeightInPoints = (short)20; Arial20B.FontName = "Arial Narrow"; Arial20B.IsBold = true;
                //estilo
                var dataFormat = destinationWorkbook.CreateDataFormat();

                ICellStyle Bajo14 = destinationWorkbook.CreateCellStyle();
                Bajo14.VerticalAlignment = VerticalAlignment.Bottom; Bajo14.WrapText = false; Bajo14.SetFont(Arial14B);

                ICellStyle Bajo16 = destinationWorkbook.CreateCellStyle();
                Bajo16.VerticalAlignment = VerticalAlignment.Bottom; Bajo16.WrapText = false; Bajo16.SetFont(Arial16B);

                ICellStyle Bajo16C = destinationWorkbook.CreateCellStyle(); Bajo16C.WrapText = false; Bajo16C.Alignment = HorizontalAlignment.Center;
                Bajo16C.VerticalAlignment = VerticalAlignment.Bottom; Bajo16C.SetFont(Arial16B);

                ICellStyle Centro16C = destinationWorkbook.CreateCellStyle(); Centro16C.WrapText = true; Centro16C.Alignment = HorizontalAlignment.Center;
                Centro16C.VerticalAlignment = VerticalAlignment.Center; Centro16C.SetFont(Arial16B);

                ICellStyle Bajo18 = destinationWorkbook.CreateCellStyle(); Bajo18.WrapText = false;
                Bajo18.VerticalAlignment = VerticalAlignment.Bottom; Bajo18.SetFont(Arial18B);

                ICellStyle Bajo18C = destinationWorkbook.CreateCellStyle(); Bajo18C.WrapText = false; Bajo18C.Alignment = HorizontalAlignment.Center;
                Bajo18C.VerticalAlignment = VerticalAlignment.Bottom; Bajo18C.SetFont(Arial18B);
                Bajo18C.DataFormat = dataFormat.GetFormat("#,##0.00");

                ICellStyle Bajo18CM = destinationWorkbook.CreateCellStyle(); Bajo18CM.WrapText = false; Bajo18CM.Alignment = HorizontalAlignment.Center;
                Bajo18CM.VerticalAlignment = VerticalAlignment.Bottom; Bajo18CM.SetFont(Arial18B);
                Bajo18CM.DataFormat = dataFormat.GetFormat("$#,##0.00");

                ICellStyle Bajo18CN = destinationWorkbook.CreateCellStyle(); Bajo18CN.WrapText = false; Bajo18CN.Alignment = HorizontalAlignment.Center;
                Bajo18CN.VerticalAlignment = VerticalAlignment.Bottom; Bajo18CN.SetFont(Arial18B);
                Bajo18CN.DataFormat = dataFormat.GetFormat("#,##0");

                ICellStyle Centro18C = destinationWorkbook.CreateCellStyle(); Centro18C.WrapText = true; Centro18C.Alignment = HorizontalAlignment.Center;
                Centro18C.VerticalAlignment = VerticalAlignment.Center; Centro18C.SetFont(Arial18B);

                ICellStyle Centro20C = destinationWorkbook.CreateCellStyle(); Centro20C.WrapText = true; Centro20C.Alignment = HorizontalAlignment.Center;
                Centro20C.VerticalAlignment = VerticalAlignment.Center; Centro20C.SetFont(Arial20B);

                IRow row = destinationSheet.CreateRow(0);
                int rowIndex = 1;
                row = destinationSheet.CreateRow(rowIndex);
                excelCell = row.CreateCell(16);
                excelCell.SetCellValue(dt1.Rows[0].Field<DateTime>("DateOS").ToString("dd-MMM-yy"));
                excelCell.SetCellType(CellType.String);
                excelCell.CellStyle = Bajo16C;
                rowIndex = 9;
                row = destinationSheet.CreateRow(rowIndex);
                excelCell = row.CreateCell(4);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("NameSupp"));
                excelCell.CellStyle = Bajo16;

                excelCell = row.CreateCell(14);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("NameComp"));
                excelCell.CellStyle = Bajo16;

                rowIndex = 11;
                row = destinationSheet.CreateRow(rowIndex);
                excelCell = row.CreateCell(4);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("AddresSupp"));
                excelCell.CellStyle = Bajo16;

                excelCell = row.CreateCell(14);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("AddresComp"));
                excelCell.CellStyle = Bajo16;

                rowIndex = 13;
                row = destinationSheet.CreateRow(rowIndex);
                excelCell = row.CreateCell(4);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("DirectionSupp"));
                excelCell.CellStyle = Bajo16;

                excelCell = row.CreateCell(14);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("DirectionComp"));
                excelCell.CellStyle = Bajo16;

                rowIndex = 15;
                row = destinationSheet.CreateRow(rowIndex);
                excelCell = row.CreateCell(4);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("AttentionSupp"));
                excelCell.CellStyle = Bajo16;

                excelCell = row.CreateCell(14);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("PhoneComp"));
                excelCell.CellStyle = Bajo16;

                rowIndex = 16;
                row = destinationSheet.CreateRow(rowIndex);
                excelCell = row.CreateCell(4);
                excelCell.SetCellValue(""); //PhoneFax supp
                excelCell.CellStyle = Bajo16;

                excelCell = row.CreateCell(14);
                excelCell.SetCellValue(""); //Date Delivery Comp
                excelCell.CellStyle = Bajo16;

                // Cargar Datos
                rowIndex = 26;
                string[] ColNamesDesc = { "DescriptionOS", "QuantityOs", "UnitPrice", "TotalPrice" };
                int cell1 = 1, cell2 = 10, cell3 = 13, cell4 = 15;
                foreach (DataRow DtRow in dt2.Rows)
                {
                    row = destinationSheet.CreateRow(rowIndex);
                    foreach (string col in ColNamesDesc)
                    {
                        string val = DtRow[col].ToString();

                        if (col == "DescriptionOS")
                        {
                            excelCell = row.CreateCell(cell1);
                            excelCell.SetCellValue(val);
                            excelCell.SetCellType(CellType.String);
                            excelCell.CellStyle = Bajo18;
                        }
                        else if (col == "QuantityOs")
                        {
                            if (string.IsNullOrEmpty(val))
                            {
                                excelCell = row.CreateCell(cell2);
                                excelCell.SetCellValue(val);
                                excelCell.SetCellType(CellType.String);
                                excelCell.CellStyle = Bajo18C;
                            }
                            else
                            {
                                double celVal = double.Parse(val);
                                excelCell = row.CreateCell(cell2);
                                excelCell.SetCellValue(celVal);
                                excelCell.SetCellType(CellType.Numeric);
                                excelCell.CellStyle = Bajo18CN;
                            }
                        }
                        else if (col == "UnitPrice")
                        {
                            if (string.IsNullOrEmpty(val))
                            {
                                excelCell = row.CreateCell(cell3);
                                excelCell.SetCellValue(val);
                                excelCell.SetCellType(CellType.String);
                                excelCell.CellStyle = Bajo18C;
                            }
                            else
                            {
                                double celVal = double.Parse(val);
                                excelCell = row.CreateCell(cell3);
                                excelCell.SetCellValue(celVal);
                                excelCell.SetCellType(CellType.Numeric);
                                excelCell.CellStyle = Bajo18CM;
                            }
                        }
                        else if (col == "TotalPrice")
                        {
                            if (string.IsNullOrEmpty(val))
                            {
                                excelCell = row.CreateCell(cell4);
                                excelCell.SetCellValue(val);
                                excelCell.SetCellType(CellType.String);
                                excelCell.CellStyle = Bajo18C;
                            }
                            else
                            {
                                double celVal = double.Parse(val);
                                excelCell = row.CreateCell(cell4);
                                excelCell.SetCellValue(celVal);
                                excelCell.SetCellType(CellType.Numeric);
                                excelCell.CellStyle = Bajo18CM;
                            }
                        }
                    }
                    rowIndex += 2;
                }
                string allocation = string.Empty;
                //Subtotal
                rowIndex = 40;
                row = destinationSheet.CreateRow(rowIndex);

                if (string.IsNullOrEmpty(subtotal))
                {
                    excelCell.SetCellValue(subtotal);
                    excelCell.SetCellType(CellType.String);
                    excelCell.CellStyle = Bajo18C;
                }
                else
                {
                    double celVal = double.Parse(subtotal);
                    excelCell.SetCellValue(celVal);
                    excelCell.SetCellType(CellType.Numeric);
                    excelCell.CellStyle = Bajo18C;
                }
                //Allocation e iva 
                rowIndex = 43;
                foreach (DataRow dr in dt3.Rows)
                {
                    string val = dr["Asigned"].ToString();
                    allocation += val + ",";
                }

                row = destinationSheet.CreateRow(rowIndex);
                excelCell = row.CreateCell(1);
                excelCell.SetCellValue(allocation.Substring(0, allocation.Length - 1));
                excelCell.SetCellType(CellType.String);
                excelCell.CellStyle = Centro18C;
                // Iva
                if (string.IsNullOrEmpty(iva))
                {
                    excelCell = row.CreateCell(cell4);
                    excelCell.SetCellValue(iva);
                    excelCell.SetCellType(CellType.String);
                    excelCell.CellStyle = Bajo18C;
                }
                else
                {
                    double celVal = double.Parse(iva);
                    excelCell = row.CreateCell(cell4);
                    excelCell.SetCellValue(celVal);
                    excelCell.SetCellType(CellType.Numeric);
                    excelCell.CellStyle = Bajo18C;
                }

                //Total
                rowIndex = 45;
                row = destinationSheet.CreateRow(rowIndex);

                if (string.IsNullOrEmpty(total))
                {
                    excelCell.SetCellValue(total);
                    excelCell.SetCellType(CellType.String);
                    excelCell.CellStyle = Bajo18C;
                }
                else
                {
                    double celVal = double.Parse(total);
                    excelCell.SetCellValue(celVal);
                    excelCell.SetCellType(CellType.Numeric);
                    excelCell.CellStyle = Bajo18C;
                }

                //PAyment terms y remarks

                rowIndex = 54;
                row = destinationSheet.CreateRow(rowIndex);
                excelCell = row.CreateCell(1);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("PayTerm")); //PhoneFax supp
                excelCell.CellStyle = Centro20C;

                excelCell = row.CreateCell(12);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("Remarks")); //Date Delivery Comp
                excelCell.CellStyle = Centro16C;


                rowIndex = 65;
                row = destinationSheet.CreateRow(rowIndex);
                excelCell = row.CreateCell(2);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("RequestBy")); //PhoneFax supp
                excelCell.CellStyle = Bajo14;

                excelCell = row.CreateCell(6);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("AuthorizedBy")); //Date Delivery Comp
                excelCell.CellStyle = Bajo14;

                excelCell = row.CreateCell(11);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("ReceivedBy")); //PhoneFax supp
                excelCell.CellStyle = Bajo14;

                excelCell = row.CreateCell(15);
                excelCell.SetCellValue(dt1.Rows[0].Field<string>("ApprovedBy")); //Date Delivery Comp
                excelCell.CellStyle = Bajo14;
                using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))

                {
                    destinationWorkbook.Write(fs);
                    destinationWorkbook.Close();
                }
                file.Close();
            }*/
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;

namespace ASLeadExtactor
{
	internal class UtilFunctions
	{
		public static string ReadPDF(byte[] input, ref List<Uri> websitesList)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				PdfDictionary pdfDictionary = null;
				using (PdfReader pdfReader = new PdfReader(input))
				{
					for (int num = 1; num <= pdfReader.NumberOfPages; num++)
					{
						try
						{
							stringBuilder.Append(PdfTextExtractor.GetTextFromPage(pdfReader, num));
							pdfDictionary = pdfReader.GetPageN(num);
							PdfArray asArray = pdfDictionary.GetAsArray(PdfName.ANNOTS);
							if (asArray != null && asArray.Length != 0)
							{
								foreach (PdfObject pdfObject in asArray.ArrayList)
								{
									try
									{
										PdfDictionary pdfDictionary2 = (PdfDictionary)PdfReader.GetPdfObject(pdfObject);
										if (pdfDictionary2.Get(PdfName.SUBTYPE).Equals(PdfName.LINK))
										{
											if (pdfDictionary2.Get(PdfName.A) != null)
											{
												PdfDictionary pdfDictionary3 = (PdfDictionary)pdfDictionary2.Get(PdfName.A);
												if (pdfDictionary3.Get(PdfName.S).Equals(PdfName.URI))
												{
													PdfObject pdfObject2 = pdfDictionary3.Get(PdfName.URI);
													if (!pdfObject2.ToString().Contains("@"))
													{
														websitesList.Add(new Uri(pdfObject2.ToString()));
													}
												}
											}
										}
									}
									catch (Exception)
									{
									}
								}
								if (pdfDictionary != null)
								{
									pdfDictionary.Clear();
								}
							}
						}
						catch (Exception)
						{
						}
					}
					if (pdfReader != null)
					{
						pdfReader.Close();
					}
					if (pdfReader != null)
					{
						pdfReader.Dispose();
					}
				}
				if (pdfDictionary != null)
				{
					pdfDictionary.Clear();
				}
				pdfDictionary = null;
			}
			catch (Exception)
			{
			}
			return stringBuilder.ToString();
		}

		public static string ReadPDF(string path)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				using (PdfReader pdfReader = new PdfReader(path))
				{
					for (int i = 1; i <= pdfReader.NumberOfPages; i++)
					{
						stringBuilder.Append(PdfTextExtractor.GetTextFromPage(pdfReader, i));
					}
					if (pdfReader != null)
					{
						pdfReader.Close();
					}
					if (pdfReader != null)
					{
						pdfReader.Dispose();
					}
				}
			}
			catch (Exception)
			{
			}
			return stringBuilder.ToString();
		}

		public static string ReadWordProcessing(byte[] input)
		{
			try
			{
				MemoryStream memoryStream = new MemoryStream(input);
				WordprocessingDocument wordprocessingDocument = WordprocessingDocument.Open(memoryStream, false);
				string innerText = wordprocessingDocument.MainDocumentPart.Document.InnerText;
				if (memoryStream != null)
				{
					memoryStream.Close();
				}
				if (memoryStream != null)
				{
					memoryStream.Dispose();
				}
				if (wordprocessingDocument != null)
				{
					wordprocessingDocument.Dispose();
				}
				return innerText;
			}
			catch (Exception)
			{
			}
			return "";
		}

		public static string ReadWordProcessing(string path)
		{
			try
			{
				WordprocessingDocument wordprocessingDocument = WordprocessingDocument.Open(path, false);
				string innerText = wordprocessingDocument.MainDocumentPart.Document.InnerText;
				if (wordprocessingDocument != null)
				{
					wordprocessingDocument.Dispose();
				}
				return innerText;
			}
			catch (Exception)
			{
			}
			return "";
		}

		public static string ReadExcelFileSAX(byte[] input, string url, WebLeadExtactor MainInstance)
		{
			string text = "";
			try
			{
				MemoryStream memoryStream = new MemoryStream(input);
				using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(memoryStream, false))
				{
					SharedStringTable sharedStringTable = null;
					try
					{
						sharedStringTable = spreadsheetDocument.WorkbookPart.SharedStringTablePart.SharedStringTable;
					}
					catch
					{
					}
					foreach (WorksheetPart worksheetPart in spreadsheetDocument.WorkbookPart.WorksheetParts)
					{
						foreach (SheetData sheetData in worksheetPart.Worksheet.Elements<SheetData>())
						{
							if (sheetData.HasChildren)
							{
								foreach (Row row in sheetData.Elements<Row>())
								{
									foreach (Cell cell in row.Elements<Cell>())
									{
										try
										{
											if (cell.DataType == null || cell.DataType.Value != CellValues.SharedString)
											{
												if (cell.CellValue != null)
												{
													text = text + " " + cell.CellValue.Text;
												}
											}
											else
											{
												int num = int.Parse(cell.CellValue.Text);
												if (num >= 0 && (ulong)sharedStringTable.Count > (ulong)((long)num))
												{
													text = text + " " + sharedStringTable.ElementAt(num).InnerText;
												}
											}
											if (cell.CellFormula != null)
											{
												text = text + "  " + cell.CellFormula.Text;
											}
											if (text.Length > 1048576)
											{
												string text2 = "";
												MainInstance.method_54(text, url, ref text2, ref text2, true);
												text = "";
											}
										}
										catch
										{
										}
									}
								}
							}
						}
					}
					if (sharedStringTable != null)
					{
						sharedStringTable.ClearAllAttributes();
					}
					sharedStringTable = null;
					if (spreadsheetDocument != null)
					{
						spreadsheetDocument.Dispose();
					}
				}
				if (memoryStream != null)
				{
					memoryStream.Close();
				}
				if (memoryStream != null)
				{
					memoryStream.Dispose();
				}
			}
			catch (Exception)
			{
			}
			return text;
		}

		public static string ReadExcelFileSAX(string path)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(path, false))
				{
					SharedStringTable sharedStringTable = null;
					try
					{
						sharedStringTable = spreadsheetDocument.WorkbookPart.SharedStringTablePart.SharedStringTable;
					}
					catch
					{
					}
					foreach (WorksheetPart worksheetPart in spreadsheetDocument.WorkbookPart.WorksheetParts)
					{
						foreach (SheetData sheetData in worksheetPart.Worksheet.Elements<SheetData>())
						{
							if (sheetData.HasChildren)
							{
								foreach (Row row in sheetData.Elements<Row>())
								{
									foreach (Cell cell in row.Elements<Cell>())
									{
										try
										{
											if (cell.DataType == null || cell.DataType.Value != CellValues.SharedString)
											{
												if (cell.CellValue != null)
												{
													stringBuilder.Append(" " + cell.CellValue.Text);
												}
											}
											else
											{
												int num = int.Parse(cell.CellValue.Text);
												if (num >= 0 && (ulong)sharedStringTable.Count > (ulong)((long)num))
												{
													stringBuilder.Append(" " + sharedStringTable.ElementAt(num).InnerText);
												}
											}
											if (cell.CellFormula != null)
											{
												stringBuilder.Append(" " + cell.CellFormula.Text);
											}
										}
										catch
										{
										}
									}
								}
							}
						}
					}
					if (sharedStringTable != null)
					{
						sharedStringTable.ClearAllAttributes();
					}
					sharedStringTable = null;
					if (spreadsheetDocument != null)
					{
						spreadsheetDocument.Dispose();
					}
				}
			}
			catch (Exception)
			{
			}
			return stringBuilder.ToString();
		}
	}
}

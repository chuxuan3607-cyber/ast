using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ASLeadExtactor
{
	internal class ExcelExport
	{
		public string CreateExcelDoc(string fileName, List<string> colsList, int rowCount, WebLeadExtactor extractor)
		{
			try
			{
				using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(fileName, SpreadsheetDocumentType.Workbook))
				{
					WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
					workbookPart.Workbook = new Workbook();
					WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
					worksheetPart.Worksheet = new Worksheet();
					WorkbookStylesPart workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
					workbookStylesPart.Stylesheet = this.method_1();
					workbookStylesPart.Stylesheet.Save();
					List<Column> list = new List<Column>();
					for (int i = 1; i <= colsList.Count; i++)
					{
						UInt32Value uint32Value = Convert.ToUInt32(i);
						Column column = new Column
						{
							Min = uint32Value,
							Max = uint32Value,
							Width = (double)((i != 1 || !(colsList[0] == "Sr#")) ? 40 : 10),
							CustomWidth = true
						};
						list.Add(column);
					}
					Columns columns = new Columns(list);
					worksheetPart.Worksheet.AppendChild<Columns>(columns);
					Sheets sheets = workbookPart.Workbook.AppendChild<Sheets>(new Sheets());
					Sheet sheet = new Sheet
					{
						Id = workbookPart.GetIdOfPart(worksheetPart),
						SheetId = 1U,
						Name = colsList[0]
					};
					sheets.Append(new OpenXmlElement[] { sheet });
					workbookPart.Workbook.Save();
					SheetData sheetData = worksheetPart.Worksheet.AppendChild<SheetData>(new SheetData());
					Row row = new Row();
					foreach (string text in colsList)
					{
						row.Append(new OpenXmlElement[] { this.method_0(text, CellValues.String, 2U) });
					}
					sheetData.AppendChild<Row>(row);
					for (int j = 0; j < rowCount; j++)
					{
						List<string> list2 = extractor.method_95(j);
						if (list2.Count > 0)
						{
							row = new Row();
							foreach (string text2 in list2)
							{
								row.Append(new OpenXmlElement[] { this.method_0(text2, CellValues.String, 1U) });
							}
							sheetData.AppendChild<Row>(row);
						}
					}
					worksheetPart.Worksheet.Save();
				}
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
			return "";
		}

		private Cell method_0(string string_0, CellValues cellValues_0, uint uint_0 = 0U)
		{
			return new Cell
			{
				CellValue = new CellValue(string_0),
				DataType = new EnumValue<CellValues>(cellValues_0),
				StyleIndex = uint_0
			};
		}

		private Stylesheet method_1()
		{
			try
			{
				Fonts fonts = new Fonts(new OpenXmlElement[]
				{
					new Font(new OpenXmlElement[]
					{
						new FontSize
						{
							Val = 12.0
						},
						new FontName
						{
							Val = "Calibri"
						}
					}),
					new Font(new OpenXmlElement[]
					{
						new FontSize
						{
							Val = 12.0
						},
						new Bold(),
						new Color
						{
							Rgb = "FFFFFF"
						},
						new FontName
						{
							Val = "Calibri"
						}
					})
				});
				Fills fills = new Fills(new OpenXmlElement[]
				{
					new Fill(new OpenXmlElement[]
					{
						new PatternFill
						{
							PatternType = PatternValues.None
						}
					}),
					new Fill(new OpenXmlElement[]
					{
						new PatternFill
						{
							PatternType = PatternValues.Gray125
						}
					}),
					new Fill(new OpenXmlElement[]
					{
						new PatternFill(new OpenXmlElement[]
						{
							new ForegroundColor
							{
								Rgb = new HexBinaryValue
								{
									Value = "66666666"
								}
							}
						})
						{
							PatternType = PatternValues.Solid
						}
					})
				});
				Borders borders = new Borders(new OpenXmlElement[]
				{
					new Border(),
					new Border(new OpenXmlElement[]
					{
						new LeftBorder(new OpenXmlElement[]
						{
							new Color
							{
								Auto = true
							}
						})
						{
							Style = BorderStyleValues.Thin
						},
						new RightBorder(new OpenXmlElement[]
						{
							new Color
							{
								Auto = true
							}
						})
						{
							Style = BorderStyleValues.Thin
						},
						new TopBorder(new OpenXmlElement[]
						{
							new Color
							{
								Auto = true
							}
						})
						{
							Style = BorderStyleValues.Thin
						},
						new BottomBorder(new OpenXmlElement[]
						{
							new Color
							{
								Auto = true
							}
						})
						{
							Style = BorderStyleValues.Thin
						},
						new DiagonalBorder()
					})
				});
				CellFormats cellFormats = new CellFormats(new OpenXmlElement[]
				{
					new CellFormat(),
					new CellFormat
					{
						FontId = 0U,
						FillId = 0U,
						BorderId = 1U,
						ApplyBorder = true
					},
					new CellFormat
					{
						FontId = 1U,
						FillId = 2U,
						BorderId = 1U,
						ApplyFill = true
					}
				});
				return new Stylesheet(new OpenXmlElement[] { fonts, fills, borders, cellFormats });
			}
			catch (Exception)
			{
			}
			return null;
		}
	}
}

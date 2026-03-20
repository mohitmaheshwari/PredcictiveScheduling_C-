using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using PdfiumViewer;

namespace PredictiveSchedulingPortal.Helpers
{
    internal class SceenShotHelper
    {
        public static string TakeScreenshotOfPDF(string vAPDFFileName)
        {
            string outputImagePath = Path.Combine(
                Directory.GetCurrentDirectory().Split("Debug").First(),
                "Screenshots",
                Path.GetFileName(vAPDFFileName).Replace(".pdf", ".png")
            );

            if (!Directory.Exists(Path.GetDirectoryName(outputImagePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(outputImagePath));
            }

            using (var pdfDocument = PdfDocument.Load(vAPDFFileName))
            {
                using (var image = pdfDocument.Render(0, 300, 300, true))
                {
                    image.Save(outputImagePath, ImageFormat.Png);
                }
            }
            return outputImagePath;
        }

        public static string TakeScreenshotOfExcel(string excelFilePath)
        {
            string outputImagePath = Path.Combine(
                Directory.GetCurrentDirectory().Split("Debug").First(),
                "Screenshots",
                Path.GetFileName(excelFilePath).Replace(".xlsx", ".png").Replace(".xls", ".png")
            );

            // Ensure the directory exists
            if (!Directory.Exists(Path.GetDirectoryName(outputImagePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(outputImagePath));
            }

            // Read the Excel file using NPOI
            IWorkbook workbook;
            using (var fileStream = new FileStream(excelFilePath, FileMode.Open, FileAccess.Read))
            {
                workbook = new XSSFWorkbook(fileStream);
            }

            ISheet sheet = workbook.GetSheetAt(0); // Get the first sheet
            int rowCount = sheet.LastRowNum + 1;

            // Find the last non-empty row and column to define the boundaries
            int lastRow = 0;
            int lastColumn = 0;

            // Find the last non-empty row
            for (int i = 0; i < rowCount; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row != null && row.Cells.Any(cell => !string.IsNullOrEmpty(cell.ToString())))
                {
                    lastRow = i;
                }
            }

            // Find the last non-empty column
            for (int i = 0; i <= lastRow; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row != null)
                {
                    for (int j = 0; j < row.LastCellNum; j++)
                    {
                        ICell cell = row.GetCell(j);
                        if (cell != null && !string.IsNullOrEmpty(cell.ToString()))
                        {
                            lastColumn = Math.Max(lastColumn, j);
                        }
                    }
                }
            }

            // Calculate the image width and height based on the filled cells
            int cellWidth = 100;
            int cellHeight = 20;
            int imageWidth = (lastColumn + 1) * cellWidth;
            int imageHeight = (lastRow + 1) * cellHeight;

            // Create a bitmap to draw the Excel content
            using (Bitmap bitmap = new Bitmap(imageWidth, imageHeight))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White); // Clear the background

                // Draw cells for filled content
                for (int i = 0; i <= lastRow; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    for (int j = 0; j <= lastColumn; j++)
                    {
                        ICell cell = row.GetCell(j);
                        if (cell == null || string.IsNullOrEmpty(cell.ToString())) continue;

                        // Get the cell value
                        string cellValue = cell.ToString();

                        // Draw cell rectangle
                        int x = j * cellWidth;
                        int y = i * cellHeight;
                        graphics.DrawRectangle(Pens.Black, x, y, cellWidth, cellHeight);

                        // Draw cell text
                        graphics.DrawString(cellValue, new Font("Arial", 10), Brushes.Black, new PointF(x + 5, y + 5));
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputImagePath, ImageFormat.Png);
            }

            return outputImagePath;
        }
    }
}

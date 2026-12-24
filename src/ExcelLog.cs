using System;
using System.IO;
using System.Linq;
using System.Globalization;

namespace RTUDesk
{
    /// <summary>
    /// 通过 Excel COM 创建并写入日志工作簿；停止时释放引用，保留工作簿供用户保存。
    /// </summary>
    public sealed class ExcelLog : IDisposable
    {
        dynamic app;
        dynamic book;
        dynamic sheet;
        int row = 4;
        readonly int[] starts;
        readonly string definition;

        public ExcelLog(DataWindow doc)
        {
            Type excel = Type.GetTypeFromProgID("Excel.Application");
            if (excel == null)
            {
                throw new InvalidOperationException("Microsoft Excel is not installed.");
            }

            try
            {
                app = Activator.CreateInstance(excel);
                book = app.Workbooks.Add();
                sheet = book.Worksheets[1];
                sheet.Name = "RTU Log";
                starts = doc.GroupStarts().ToArray();
                definition = doc.PollDefinition();
                object[,] headers = new object[3, starts.Length + 1];
                headers[0, 0] = "'" + (string.IsNullOrWhiteSpace(doc.State.Title) ? "RTU Log" : doc.State.Title);
                headers[1, 0] = definition;
                for (int i = 0; i < starts.Length; i++)
                {
                    string alias = doc.State.Names[starts[i]];
                    if (!string.IsNullOrEmpty(alias)) headers[2, i + 1] = "'" + alias;
                }

                sheet.Range[sheet.Cells[1, 1], sheet.Cells[3, starts.Length + 1]].Value2 = headers;
                sheet.Columns[1].ColumnWidth = 26;
                sheet.Range[sheet.Cells[3, 2], sheet.Cells[3, starts.Length + 1]].ColumnWidth = 24;
                app.Visible = true;
            }
            catch
            {
                if (app != null)
                {
                    try
                    {
                        app.Quit();
                    }
                    catch
                    {
                    }
                }

                Dispose();
                throw;
            }
        }

        public static object DisplayCell(DataWindow doc, int index)
        {
            string shown = doc.DisplayGroup(index);
            if (shown == "--" || shown == "") return shown;

            int format = doc.IsBitArea ? 0 : doc.DefinitionAt(index).Format;
            // Preserve binary padding and numbers beyond Excel's 15-digit precision.
            double number;
            if (format == 2 || format == 3 || shown.TrimStart('-').Replace(".", "").Length > 15
                || !double.TryParse(shown, NumberStyles.Float, CultureInfo.InvariantCulture, out number)
                || double.IsInfinity(number) || double.IsNaN(number))
                return "'" + shown;

            return number;
        }

        public void Append(DataWindow doc)
        {
            if (row > 1048576)
            {
                throw new IOException("Excel worksheet is full.");
            }

            if (definition != doc.PollDefinition() || !starts.SequenceEqual(doc.GroupStarts()))
                throw new IOException("Poll definition or data columns changed. Restart Excel Log.");

            object[,] data = new object[1, starts.Length + 1];
            data[0, 0] = DateTime.Now.ToOADate();
            for (int i = 0; i < starts.Length; i++)
            {
                data[0, i + 1] = DisplayCell(doc, starts[i]);
            }

            sheet.Cells[row, 1].NumberFormat = "yyyy-mm-dd hh:mm:ss.000";
            sheet.Range[sheet.Cells[row, 1], sheet.Cells[row, starts.Length + 1]].Value2 = data;
            row++;
        }

        public void Dispose()
        {
            foreach (object o in new object[]
            {
                sheet,
                book,
                app
            }

            )
            {
                if (o != null && System.Runtime.InteropServices.Marshal.IsComObject(o))
                {
                    System.Runtime.InteropServices.Marshal.FinalReleaseComObject(o);
                }
            }

            sheet = book = app = null;
        }
    }
}

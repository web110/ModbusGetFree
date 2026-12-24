using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Windows.Forms;

namespace RTUDesk
{
    /// <summary>
    /// 数据导出及文本/Excel 日志启停。
    /// </summary>
    public partial class DataWindow : Form
    {
        public void Export()
        {
            using (var d = new SaveFileDialog
            {
                Filter = "CSV|*.csv",
                FileName = "registers.csv"
            }

            )
            {
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllLines(d.FileName, CsvLines(), System.Text.Encoding.UTF8);
                    }
                    catch (Exception ex)
                    {
                        LocalMessageBox.Show(this, ex.Message);
                    }
                }
            }
        }

        string[] CsvLines()
        {
            var lines = new List<string>
            {
                "ProtocolAddress,Name,RawUInt16,DisplayValue"
            };

            for (int i = 0; i < State.Values.Length; i++)
            {
                lines.Add((State.Address + (EnronActive ? i / 2 : i)) + ",\""
                    + (State.Names[i] ?? "").Replace("\"", "\"\"") + "\"," + State.Values[i] + ",\""
                    + FormatGroup(i) + "\"");
            }

            return lines.ToArray();
        }

        public void ToggleLog()
        {
            if (csvLog != null)
            {
                csvLog = null;
                lastMessage = "Data logging stopped";
                UpdateSummary();
                return;
            }

            using (var d = new SaveFileDialog
            {
                Filter = "CSV|*.csv",
                FileName = "modbus-log.csv"
            }

            )
            {
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        BeginCsvLog(d.FileName);
                        lastMessage = "Logging: " + Path.GetFileName(csvLog);
                        UpdateSummary();
                    }
                    catch (Exception ex)
                    {
                        LocalMessageBox.Show(this, ex.Message);
                    }
                }
            }
        }

        internal string PollDefinition()
        {
            var state = State;
            return string.Format(CultureInfo.InvariantCulture,
                "Poll definition: ID = {0}, Function = {1:00}, Address = {2}, ScanRate = {3}",
                state.Unit, state.Function, state.Address, state.ScanRate);
        }

        int[] csvStarts;
        string csvDefinition;

        static string CsvText(string value)
        {
            value = value ?? "";
            string trimmed = value.TrimStart();
            if (trimmed.Length > 0 && "=+-@".IndexOf(trimmed[0]) >= 0) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        void BeginCsvLog(string path)
        {
            csvStarts = GroupStarts().ToArray();
            csvDefinition = PollDefinition();
            string title = string.IsNullOrWhiteSpace(State.Title) ? "RTU Log" : State.Title;
            string aliases = string.Join(",", csvStarts.Select(i => CsvText(State.Names[i])));
            File.WriteAllLines(path, new[] { CsvText(title), CsvText(csvDefinition), "," + aliases },
                System.Text.Encoding.UTF8);
            csvLog = path;
        }

        string CsvValue(int index)
        {
            string value = DisplayGroup(index);
            return value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0 ? value : CsvText(value);
        }

        void AppendLog()
        {
            if (csvDefinition != PollDefinition() || !csvStarts.SequenceEqual(GroupStarts()))
                throw new IOException("Poll definition or data columns changed. Restart logging.");

            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
            string values = string.Join(",", csvStarts.Select(CsvValue));
            File.AppendAllText(csvLog, now + "," + values + Environment.NewLine, System.Text.Encoding.UTF8);
        }

        public void StartTextLog()
        {
            if (csvLog == null)
            {
                ToggleLog();
            }
        }

        public void StopTextLog()
        {
            csvLog = null;
            lastMessage = "Logging Off";
            UpdateSummary();
        }

        public void StartExcelLog()
        {
            if (excelLog != null)
            {
                return;
            }

            excelLog = new ExcelLog(this);
            FormClosed += (s, e) => StopExcelLog();
            lastMessage = "Excel logging active";
            UpdateSummary();
        }

        public void StopExcelLog()
        {
            if (excelLog != null)
            {
                excelLog.Dispose();
                excelLog = null;
            }

            lastMessage = "Excel Logging Off";
            if (!IsDisposed)
            {
                UpdateSummary();
            }
        }
    }
}

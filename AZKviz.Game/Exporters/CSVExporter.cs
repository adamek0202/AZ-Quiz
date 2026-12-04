using CsvHelper;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;

namespace AZ_Kviz.Exporters
{
    internal static class CSVExporter
    {
        public static bool ExportFromDataTable(string filePath, DataTable sourceTable, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (sourceTable == null || sourceTable.Rows.Count == 0)
            {
                errorMessage = "Zdrojová tabulka neobsahuje žádná data k exportu.";
                return false;
            }

            try
            {
                var options = new CsvWriterOptions
                {
                    Separator = ';',
                    HasHeader = false
                };

                using (var csv = CsvWriter.ToFile(filePath, options))
                {
                    foreach (DataRow row in sourceTable.Rows)
                    {
                        if (row.RowState == DataRowState.Deleted) continue;

                        string questionText = row["text"] != DBNull.Value ? row["text"].ToString() : string.Empty;
                        string answerText = row["answer"] != DBNull.Value ? row["answer"].ToString() : string.Empty;

                        csv.WriteField(questionText);
                        csv.WriteField(answerText);

                        csv.EndRecord();
                    }
                }

                return true;
            }
            catch (IOException ex)
            {
                errorMessage = $"Soubor nelze přepsat. Pravděpodobně je otevřen v jiném programu (např. Excel). Zavřete jej a zkuste to znovu.\n\nDetail: {ex.Message}";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Neočekávaná chyba při exportu: {ex.Message}";
                return false;
            }
        }
    }
}

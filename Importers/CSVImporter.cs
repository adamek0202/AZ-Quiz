using CsvHelper;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;

namespace AZ_Kviz.Importers
{
    internal static class CSVImporter
    {
        public static ImportResult ImportToDataTable(string filePath, DataTable targetTable)
        {
            Log.Information("Zahájen import CSV ze souboru: {FilePath}", filePath);

            try
            {
                var readErrors = new List<string>();
                var config = new CsvReaderOptions
                {
                    HasHeader = false,
                    OnMalformedRecord = context =>
                    {
                        int row = (int)context.RecordNumber;
                        Log.Warning("CSV Import: Chybný formát dat na řádku {RowNumber}", row);
                        readErrors.Add($"Chybný formát dat na řádku {context.LineNumber}.");
                    }
                };

                using var reader = OpenTextReader(filePath, out var encoding);
                using var csv = CsvReader.Create(reader, config);

                var rows = new List<ImportRow>();

                while (csv.Read())
                {
                    var record = csv.Current.ToArray();
                    int rowNumber = (int)csv.RowNumber;

                    // 1. Kontrola počtu sloupců
                    if (record == null || record.Length < Importer.RequiredFieldCount)
                    {
                        Log.Warning("CSV Import: Řádek {RowNumber} neobsahuje dostatečný počet sloupců (nalezeno: {Count}, očekáváno: {Required})",
                            rowNumber, record?.Length ?? 0, Importer.RequiredFieldCount);

                        readErrors.Add($"Řádek {rowNumber}: Chybí sloupce.");
                        continue;
                    }

                    rows.Add(new ImportRow
                    {
                        RowNumber = rowNumber,
                        Text = record[0],
                        Answer = record[1]
                    });
                }

                var result = ImportProcessor.Process(rows, targetTable);
                result.Errors.AddRange(readErrors);

                return result;
            }
            catch (IOException ex)
            {
                var result = new ImportResult();
                Log.Error(ex, "CSV Import: Soubor {FilePath} nelze otevřít nebo přečíst", filePath);
                result.Errors.Add("Soubor nelze přečíst (může být otevřen v jiném programu).");
                return result;
            }
            catch (Exception ex)
            {
                var result = new ImportResult();
                Log.Error(ex, "CSV Import: Neočekávaná výjimka při zpracování souboru {FilePath}", filePath);
                result.Errors.Add("Chyba importu");
                return result;
            }
        }

        private static StreamReader OpenTextReader(string filePath, out Encoding encoding)
        {
            var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            try
            {
                byte[] bom = new byte[4];
                int bytesRead = stream.Read(bom, 0, bom.Length);

                int bomLength = 0;

                // UTF-32 BE
                if (bytesRead >= 4 &&
                    bom[0] == 0x00 && bom[1] == 0x00 &&
                    bom[2] == 0xFE && bom[3] == 0xFF)
                {
                    encoding = new UTF32Encoding(true, false);
                    bomLength = 4;
                }
                // UTF-32 LE
                else if (bytesRead >= 4 &&
                         bom[0] == 0xFF && bom[1] == 0xFE &&
                         bom[2] == 0x00 && bom[3] == 0x00)
                {
                    encoding = new UTF32Encoding(false, false);
                    bomLength = 4;
                }
                // UTF-8
                else if (bytesRead >= 3 &&
                         bom[0] == 0xEF &&
                         bom[1] == 0xBB &&
                         bom[2] == 0xBF)
                {
                    encoding = new UTF8Encoding(false);
                    bomLength = 3;
                }
                // UTF-16 LE
                else if (bytesRead >= 2 &&
                         bom[0] == 0xFF &&
                         bom[1] == 0xFE)
                {
                    encoding = Encoding.Unicode;
                    bomLength = 2;
                }
                // UTF-16 BE
                else if (bytesRead >= 2 &&
                         bom[0] == 0xFE &&
                         bom[1] == 0xFF)
                {
                    encoding = Encoding.BigEndianUnicode;
                    bomLength = 2;
                }
                else
                {
                    // Bez BOM – ověření platnosti UTF-8
                    stream.Position = 0;

                    try
                    {
                        var strictUtf8 = new UTF8Encoding(false, true);

                        using var validator = new StreamReader(
                            stream,
                            strictUtf8,
                            detectEncodingFromByteOrderMarks: false,
                            bufferSize: 4096,
                            leaveOpen: true);

                        char[] buffer = new char[4096];

                        while (validator.Read(buffer, 0, buffer.Length) > 0)
                        {
                        }

                        encoding = new UTF8Encoding(false);
                    }
                    catch (DecoderFallbackException)
                    {
                        Log.Warning(
                            "CSV má neplatné UTF-8 kódování, používám Windows-1250");

                        encoding = Encoding.GetEncoding(1250);
                    }
                }

                // Přeskočení BOM a návrat na začátek dat
                stream.Position = bomLength;

                return new StreamReader(
                    stream,
                    encoding,
                    detectEncodingFromByteOrderMarks: false);
            }
            catch
            {
                stream.Dispose();
                throw;
            }
        }
    }
}
